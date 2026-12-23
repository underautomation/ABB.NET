using System.Globalization;
using UnderAutomation.ABB;
using UnderAutomation.ABB.Common;
using UnderAutomation.ABB.Egm;
using UnderAutomation.ABB.Egm.Data;
using UnderAutomation.ABB.Egm.Internal;
using UnderAutomation.ABB.Motion;
using UnderAutomation.Robotics.Geometry;
using UnderAutomation.Robotics.Motion;

public partial class EgmControl : UserControl, IUserControl
{
    // Limits of this page. They stay below the 20 degrees/s allowed by the RAPID modules, so that the robot
    // can follow the planned motions.
    private const double MaxAxisSpeed = 15;       // degrees/s
    private const double MaxSineSpeed = 10;       // degrees/s
    private const double MaxToolSpeed = 50;       // mm/s

    // Longest distance between the robot and a target of the jog
    private const double MaxJogAngle = 10;        // degrees
    private const double MaxJogDistance = 40;     // mm

    // The client refuses a reference that is further from the robot than these distances
    private const double MaxJointDeviation = 15;  // degrees
    private const double MaxPositionDeviation = 60; // mm

    // Distance between the center and the border of the tracking pad
    private const double TrackingAngle = 5;       // degrees
    private const double TrackingDistance = 30;   // mm

    // Name of the signal that the rectangle switches, see Client_SignalReached
    private const string ToolSignal = "ToolOn";

    private readonly AbbController _robot;

    // Client opened by this page when the robot connection has no EGM. It needs no connection to the controller.
    private readonly EgmClient _pageClient = new EgmClient();

    // Client in use: the one of the robot connection, or the one of this page
    private EgmClientBase _client;
    private EgmStatusView _status;

    private bool _connecting;

    public EgmControl(AbbController robot)
    {
        _robot = robot;
        _client = _pageClient;
        _status = new EgmStatusView(_client);

        InitializeComponent();

        FillLists();
        ShowSineSpeed();
        ShowCorrection();
        gridStatus.SelectedObject = _status;

        var parameters = Config.Current.ConnectParameters;
        txtAddress.Text = parameters?.Address;
        ShowConnectionSettings(parameters?.Egm ?? new EgmConnectParameters());

        Disposed += (sender, e) => _pageClient.Dispose();
    }

    private void FillLists()
    {
        foreach (var combo in new[] { cboJogAxis, cboSineAxis, cboMoveAxis })
        {
            combo.Items.AddRange(new object[] { "Axis 1", "Axis 2", "Axis 3", "Axis 4", "Axis 5", "Axis 6" });
            combo.SelectedIndex = 0;
        }

        cboJogDirection.Items.AddRange(new object[] { "X", "Y", "Z" });
        cboJogDirection.SelectedIndex = 0;

        cboIdleBehavior.Items.AddRange(new object[] { EgmIdleBehavior.Hold, EgmIdleBehavior.None });

        cboRapidModule.Items.AddRange(new object[] { "EgmPositionStream", "EgmJointGuidance", "EgmPoseGuidance", "EgmPathCorrection", "EgmRapidData" });
        cboRapidModule.SelectedIndex = 0;

        cboTrackingFormat.Items.AddRange(new object[] { "Axes 1 and 3 (EGMRunJoint)", "Tool Y and Z (EGMRunPose)" });
        cboTrackingFormat.SelectedIndex = 0;
    }

    #region IUserControl
    public string Title => "Externally Guided Motion (EGM)";

    public bool FeatureEnabled => _pageClient.Connected || (_robot?.Egm != null && _robot.Egm.Connected);

    public void OnOpen()
    {
        SubscribeEvents(_client);
        SelectClient();
    }

    public void OnClose()
    {
        // The robot must not go on moving when nobody sees this page. The client stays connected and holds the
        // position, so that the RAPID program can be started from another page.
        chkAllowMotion.Checked = false;
        UnsubscribeEvents(_client);
    }

    public void PeriodicUpdate()
    {
        SelectClient();
        UpdateConnectionState();
        UpdateCommands();
        UpdateUseCases();

        _status.Update();
        gridStatus.Refresh();
    }
    #endregion

    #region Connection

    // Uses the EGM client of the robot connection when it is open
    private void SelectClient()
    {
        if (_pageClient.Connected) return;

        EgmClientBase client = _robot?.Egm != null && _robot.Egm.Connected ? _robot.Egm : _pageClient;
        if (client == _client) return;

        UnsubscribeEvents(_client);
        SubscribeEvents(client);

        _client = client;
        _status = new EgmStatusView(client);
        gridStatus.SelectedObject = _status;

        if (client.Connected)
        {
            txtAddress.Text = client.Ip;
            numPort.Value = client.Port;
        }
    }

    private void ShowConnectionSettings(EgmConnectParametersBase parameters)
    {
        numPort.Value = parameters.Port;
        numSessionTimeout.Value = parameters.SessionTimeoutMs;
        cboIdleBehavior.SelectedItem = parameters.IdleBehavior;
    }

    private EgmConnectParametersBase ReadConnectionSettings()
    {
        return new EgmConnectParametersBase
        {
            Port = (int)numPort.Value,
            SessionTimeoutMs = (int)numSessionTimeout.Value,
            IdleBehavior = (EgmIdleBehavior)(cboIdleBehavior.SelectedItem ?? EgmIdleBehavior.Hold),
            MaxJointDeviation = MaxJointDeviation,
            MaxPositionDeviation = MaxPositionDeviation
        };
    }

    private async void btnConnect_Click(object? sender, EventArgs e)
    {
        var address = txtAddress.Text;
        var parameters = ReadConnectionSettings();

        // Opens the UDP port and returns at once. The controller sends the first message when its RAPID program
        // starts EGM. An empty address accepts the messages of any controller.
        await ChangeConnection(() => _pageClient.Connect(address, parameters));
    }

    private async void btnDisconnect_Click(object? sender, EventArgs e)
    {
        // The next connection starts without permission to move
        chkAllowMotion.Checked = false;

        // Disconnect first brings the robot to rest, which can take several seconds
        await ChangeConnection(_client.Disconnect);
    }

    // Runs a connection command in the background, so that the page is not blocked
    private async Task ChangeConnection(Action command)
    {
        _connecting = true;
        UpdateCommands();

        try
        {
            await Task.Run(command);
        }
        catch (Exception ex)
        {
            LogError(ex);
        }
        finally
        {
            _connecting = false;
        }
    }

    private void UpdateConnectionState()
    {
        lblState.Text = _client.State switch
        {
            EgmState.Listening => $"Listening on UDP port {_client.Port}, waiting for the RAPID program",
            EgmState.Monitoring => "Monitoring: the PC reads the position of the robot",
            EgmState.Guiding => "Guiding: the robot follows the PC",
            _ => "Disconnected"
        };

        lblState.ForeColor = _client.State switch
        {
            EgmState.Guiding => Color.Green,
            EgmState.Disconnected => Color.Red,
            _ => Color.DarkOrange
        };
    }

    private void UpdateCommands()
    {
        var connected = _client.Connected;
        var canConnect = !connected && !_connecting;
        var canMoveJoints = CanMove(PositionFormat.Joint);
        var canMoveTool = CanMove(PositionFormat.Cartesian);

        txtAddress.Enabled = canConnect;
        numPort.Enabled = canConnect;
        numSessionTimeout.Enabled = canConnect;
        cboIdleBehavior.Enabled = canConnect;
        btnConnect.Enabled = canConnect;
        btnDisconnect.Enabled = connected && !_connecting;
        btnStopMotion.Enabled = connected;

        grpJogJoint.Enabled = canMoveJoints;
        grpJogPose.Enabled = canMoveTool;
        btnReleaseTarget.Enabled = _client.ActiveSource == EgmSource.Target;

        btnStartSine.Enabled = canMoveJoints && !_client.IsCallbackStreaming;
        btnStopSine.Enabled = _client.IsCallbackStreaming;

        grpJointMove.Enabled = canMoveJoints;
        grpShapes.Enabled = canMoveTool;
        grpQueue.Enabled = connected;

        btnStartTracking.Enabled = CanMove(TrackingFormat) && !_client.IsTracking;
        btnStopTracking.Enabled = _client.IsTracking;
        cboTrackingFormat.Enabled = !_client.IsTracking;

        // The first correction is given before the RAPID program starts: the guidance is not required
        grpPathCorrection.Enabled = connected && chkAllowMotion.Checked;
        grpRapidSend.Enabled = connected;
    }

    // The first command of a session fixes its format: joint positions or poses until the session ends
    private bool CanMove(PositionFormat format)
    {
        return chkAllowMotion.Checked
            && _client.State == EgmState.Guiding
            && (!_client.HasActiveFormat || _client.ActiveFormat == format);
    }

    private void UpdateUseCases()
    {
        lblQueue.Text = $"Motions: {_client.QueuedMotionCount}{(_client.IsPaused ? " (paused)" : "")}";
        lblOverride.Text = $"Override {trkOverride.Value} %";
        txtRapidReceived.Text = DescribeRapidData(_client.LastFeedback);
        picTrackingPad.Invalidate();
    }

    #endregion

    #region Events of the client

    // The events are raised on a thread of the client: Log brings the messages to the thread of the page
    private void SubscribeEvents(EgmClientBase client)
    {
        // Used by the planner, by the tracking and by the client to stop a motion
        client.JointLimits = AbbMotion.CreateJointLimits(MaxAxisSpeed, 60, 300);
        client.CartesianLimits = new CartesianLimits(MaxToolSpeed, 200, 1000, 15, 60, 300);

        client.Override = trkOverride.Value;

        client.StateChanged += Client_StateChanged;
        client.SessionStarted += Client_SessionStarted;
        client.SessionEnded += Client_SessionEnded;
        client.ErrorOccurred += Client_ErrorOccurred;
        client.MotionCompleted += Client_MotionCompleted;
        client.SignalReached += Client_SignalReached;
        client.SetpointRequested += Client_SetpointRequested;
    }

    private void UnsubscribeEvents(EgmClientBase client)
    {
        client.StateChanged -= Client_StateChanged;
        client.SessionStarted -= Client_SessionStarted;
        client.SessionEnded -= Client_SessionEnded;
        client.ErrorOccurred -= Client_ErrorOccurred;
        client.MotionCompleted -= Client_MotionCompleted;
        client.SignalReached -= Client_SignalReached;
        client.SetpointRequested -= Client_SetpointRequested;
    }

    private void Client_StateChanged(object? sender, EgmStateChangedEventArgs e) => Log($"State: {e.PreviousState} to {e.State}");

    private void Client_SessionStarted(object? sender, EgmSessionEventArgs e) => Log($"Session {e.SessionIndex} started by {e.Sender}");

    private void Client_SessionEnded(object? sender, EgmSessionEndedEventArgs e) => Log($"Session {e.SessionIndex} ended: {e.Reason}");

    private void Client_ErrorOccurred(object? sender, EgmErrorEventArgs e) => LogError(e.Exception);

    private void Client_MotionCompleted(object? sender, EgmMotionEventArgs e) => Log($"Motion {e.MotionId} completed");

    // EGM does not write the outputs of the controller. An application writes the signal here, for example with Rws.Io.
    private void Client_SignalReached(object? sender, EgmSignalEventArgs e) => Log($"Motion {e.MotionId}: signal {e.SignalName} = {e.Value}");

    #endregion

    #region Common to the motions

    // Runs a command of the page and shows its error
    private void Execute(Action command)
    {
        try
        {
            command();
        }
        catch (Exception ex)
        {
            LogError(ex);
        }

        UpdateCommands();
    }

    private void chkAllowMotion_CheckedChanged(object? sender, EventArgs e)
    {
        if (!chkAllowMotion.Checked) Execute(StopMotion);
        UpdateCommands();
    }

    private void btnStopMotion_Click(object? sender, EventArgs e) => Execute(StopMotion);

    // Stops what this page moves. A path correction stays: the robot runs a path of its RAPID program.
    private void StopMotion()
    {
        if (_client.ActiveSource == EgmSource.Target) HoldMeasuredPosition();

        _client.StopCallbackStreaming();
        _client.Abort();
    }

    // The robot may still be on its way to the target: the measured position replaces it
    private void HoldMeasuredPosition()
    {
        var feedback = _client.LastFeedback;

        if (_client.ActiveFormat == PositionFormat.Joint) _client.SetJointTarget(feedback.Joints);
        else _client.SetPoseTarget(feedback.Pose);
    }

    // The client accepts one source of references at a time: a target is released before another source starts
    private void ReleaseTarget() => _client.ClearTarget();

    // Position where a new joint motion starts: the end of the queue, or the last position sent to the robot
    private JointTarget GetStartJoints()
    {
        return _client.QueueEndJoints ?? throw new InvalidOperationException("The joint position is not known: no session is active, or this session uses poses.");
    }

    // Same as GetStartJoints for the tool
    private RobTarget GetStartPose()
    {
        return _client.QueueEndPose ?? throw new InvalidOperationException("The pose of the tool is not known: no session is active, or this session uses joint positions.");
    }

    private static JointTarget OffsetAxis(JointTarget start, int axisIndex, double angle)
    {
        var joints = AbbMotion.ToJointValues(start);
        joints.Values[axisIndex] += angle;

        // The start position gives the external axes that are not in use
        return AbbMotion.ToJointTarget(joints, start);
    }

    private static Pose OffsetPosition(Pose start, double x, double y, double z)
    {
        return new Pose(start.X + x, start.Y + y, start.Z + z, start.Orientation);
    }

    #endregion

    #region Jog

    private void btnJogAxisMinus_Click(object? sender, EventArgs e) => Execute(() => JogAxis(-(double)numJogAngle.Value));

    private void btnJogAxisPlus_Click(object? sender, EventArgs e) => Execute(() => JogAxis((double)numJogAngle.Value));

    private void btnJogPoseMinus_Click(object? sender, EventArgs e) => Execute(() => JogTool(-(double)numJogDistance.Value));

    private void btnJogPosePlus_Click(object? sender, EventArgs e) => Execute(() => JogTool((double)numJogDistance.Value));

    private void JogAxis(double step)
    {
        var axis = cboJogAxis.SelectedIndex;
        var target = OffsetAxis(GetStartJoints(), axis, step);

        var measured = AbbMotion.ToJointValues(_client.LastFeedback.Joints).Values[axis];
        CheckJogDistance(AbbMotion.ToJointValues(target).Values[axis] - measured, MaxJogAngle, "degrees");

        _client.SetJointTarget(target);
    }

    private void JogTool(double step)
    {
        var direction = cboJogDirection.SelectedIndex;
        var target = OffsetPosition(GetStartPose(), direction == 0 ? step : 0, direction == 1 ? step : 0, direction == 2 ? step : 0);

        var measured = _client.LastFeedback.Pose;
        var distance = direction switch
        {
            0 => target.X - measured.X,
            1 => target.Y - measured.Y,
            _ => target.Z - measured.Z
        };
        CheckJogDistance(distance, MaxJogDistance, "mm");

        _client.SetPoseTarget(target);
    }

    // Many quick clicks would put the target far ahead of the robot
    private static void CheckJogDistance(double distance, double limit, string unit)
    {
        if (Math.Abs(distance) > limit)
            throw new InvalidOperationException($"The target would be more than {limit} {unit} away from the robot. Wait until the robot arrives.");
    }

    private void btnReleaseTarget_Click(object? sender, EventArgs e) => Execute(ReleaseTarget);

    #endregion

    #region Cyclic setpoints

    // Settings of the sine. The communication thread reads them: a new object replaces them, they never change.
    private sealed record SineSettings(int AxisIndex, double Amplitude, double Period);

    private volatile SineSettings? _sine;

    // Position of the robot at the first cycle, used by the communication thread only
    private JointTarget? _sineStart;

    // The period is made longer when the amplitude needs too much speed
    private SineSettings ReadSineSettings()
    {
        var amplitude = (double)numSineAmplitude.Value;
        var shortestPeriod = 2 * Math.PI * amplitude / MaxSineSpeed;
        return new SineSettings(cboSineAxis.SelectedIndex, amplitude, Math.Max((double)numSinePeriod.Value, shortestPeriod));
    }

    private void SineSettings_Changed(object? sender, EventArgs e) => ShowSineSpeed();

    private void ShowSineSpeed()
    {
        var sine = ReadSineSettings();
        lblSineSpeed.Text = string.Format(CultureInfo.InvariantCulture, "Period used {0:0.0} s, highest speed {1:0.0} deg/s", sine.Period, 2 * Math.PI * sine.Amplitude / sine.Period);
    }

    private void btnStartSine_Click(object? sender, EventArgs e) => Execute(() =>
    {
        _sine = ReadSineSettings();
        ReleaseTarget();
        _client.StartCallbackStreaming(PositionFormat.Joint);
    });

    private void btnStopSine_Click(object? sender, EventArgs e) => Execute(_client.StopCallbackStreaming);

    // Called on the communication thread at each cycle of the controller: short, and without the controls of the page
    private void Client_SetpointRequested(object? sender, SetpointRequestEventArgs e)
    {
        var sine = _sine;
        if (e.CycleIndex == 0) _sineStart = e.Feedback.Joints;

        if (sine == null || _sineStart == null)
        {
            e.Hold();
            return;
        }

        // The amplitude grows during the first period: the motion starts without a step of speed
        var amplitude = sine.Amplitude * Math.Min(1, e.Time / sine.Period);
        var angle = amplitude * Math.Sin(2 * Math.PI * e.Time / sine.Period);

        e.SetJoints(OffsetAxis(_sineStart, sine.AxisIndex, angle));
    }

    #endregion

    #region Trajectories

    private MotionPlanner CreatePlanner() => new MotionPlanner(_client.JointLimits, _client.CartesianLimits);

    private void Enqueue(Trajectory trajectory)
    {
        var motionId = _client.Enqueue(trajectory);
        Log(string.Format(CultureInfo.InvariantCulture, "Motion {0} added to the queue: {1:0.0} s", motionId, trajectory.Duration));
    }

    private void btnMoveJoint_Click(object? sender, EventArgs e) => Execute(() =>
    {
        ReleaseTarget();

        var start = GetStartJoints();
        var target = OffsetAxis(start, cboMoveAxis.SelectedIndex, (double)numMoveAngle.Value);
        var speed = (double)numMoveSpeed.Value;

        Enqueue(CreatePlanner().CreateJointPath(AbbMotion.ToJointValues(start))
            .MoveJoint(AbbMotion.ToJointValues(target), speed, AbbMotion.Fine())
            .MoveJoint(AbbMotion.ToJointValues(start), speed, AbbMotion.Fine())
            .Build());
    });

    private void btnMoveLine_Click(object? sender, EventArgs e) => EnqueueToolPath(AddLine);

    private void btnMoveCircle_Click(object? sender, EventArgs e) => EnqueueToolPath(AddCircle);

    private void btnMoveRectangle_Click(object? sender, EventArgs e) => EnqueueToolPath(AddRectangle);

    private void btnMoveSequence_Click(object? sender, EventArgs e) => EnqueueToolPath((path, start) =>
    {
        AddLine(path, start);
        AddCircle(path, start);
        AddRectangle(path, start);
    });

    // Every path starts and ends at the same pose, and keeps the orientation of the tool
    private void EnqueueToolPath(Action<CartesianPathBuilder, CartesianPose> addMotions) => Execute(() =>
    {
        ReleaseTarget();

        var start = AbbMotion.ToCartesianPose(GetStartPose());
        var path = CreatePlanner().CreateCartesianPath(start);
        addMotions(path, start);

        Enqueue(path.Build());
    });

    private double ShapeSize => (double)numShapeSize.Value;

    private double ShapeSpeed => (double)numShapeSpeed.Value;

    // Line along Y and back
    private void AddLine(CartesianPathBuilder path, CartesianPose start)
    {
        var target = new CartesianPose(start.X, start.Y + ShapeSize, start.Z, start.Orientation);
        path.MoveLinear(target, ShapeSpeed, AbbMotion.Fine());
        path.MoveLinear(start, ShapeSpeed, AbbMotion.Fine());
    }

    private void AddCircle(CartesianPathBuilder path, CartesianPose start)
    {
        path.AddCircle(CreateHorizontalPlane(start), ShapeSize / 2, ShapeSpeed, AbbMotion.Fine());
    }

    // Rectangle with round corners. The signal is on during the rectangle, as for a glue gun.
    private void AddRectangle(CartesianPathBuilder path, CartesianPose start)
    {
        var signal = AbbMotion.Signal(ToolSignal);

        path.SetIO(signal, true);
        path.AddRectangle(CreateHorizontalPlane(start), ShapeSize, ShapeSize / 2, ShapeSize / 8, ShapeSpeed, AbbMotion.Fine());
        path.SetIO(signal, false);
    }

    // Shapes are drawn around the origin of a plane, and start at half of their size on its X axis.
    // The origin is placed so that this point is the start of the path.
    private CartesianPose CreateHorizontalPlane(CartesianPose start)
    {
        return CartesianPose.FromEuler(start.X - ShapeSize / 2, start.Y, start.Z, 0, 0, 0, EulerConvention.FixedXYZ);
    }

    private void trkOverride_Scroll(object? sender, EventArgs e) => Execute(() => _client.Override = trkOverride.Value);

    private void btnPause_Click(object? sender, EventArgs e) => Execute(_client.Pause);

    private void btnResume_Click(object? sender, EventArgs e) => Execute(_client.Resume);

    private void btnAbort_Click(object? sender, EventArgs e) => Execute(_client.Abort);

    #endregion

    #region Tracking

    // Positions of the robot at the start of the tracking: center of the pad
    private JointTarget? _trackingJoints;
    private Pose? _trackingPose;

    // Position of the target in the pad, from -1 to 1. The second axis goes up.
    private PointF _padTarget;

    private bool IsToolTracking => cboTrackingFormat.SelectedIndex == 1;

    private PositionFormat TrackingFormat => IsToolTracking ? PositionFormat.Cartesian : PositionFormat.Joint;

    private void cboTrackingFormat_SelectedIndexChanged(object? sender, EventArgs e) => ShowModuleOfUseCase();

    private void btnStartTracking_Click(object? sender, EventArgs e) => Execute(() =>
    {
        ReleaseTarget();

        if (IsToolTracking) _trackingPose = GetStartPose();
        else _trackingJoints = GetStartJoints();

        _padTarget = PointF.Empty;
        _client.StartTracking(TrackingFormat, (double)numTrackingSpeed.Value);
    });

    private void btnStopTracking_Click(object? sender, EventArgs e) => Execute(_client.StopTracking);

    private void picTrackingPad_MouseMove(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || !_client.IsTracking) return;

        var size = picTrackingPad.ClientSize;
        _padTarget = new PointF(
            Math.Clamp(2f * e.X / size.Width - 1, -1, 1),
            Math.Clamp(1 - 2f * e.Y / size.Height, -1, 1));

        Execute(SendTrackingTarget);
        picTrackingPad.Invalidate();
    }

    private void SendTrackingTarget()
    {
        if (IsToolTracking && _trackingPose != null)
        {
            _client.SetPoseTrackingTarget(OffsetPosition(_trackingPose, 0, _padTarget.X * TrackingDistance, _padTarget.Y * TrackingDistance));
        }
        else if (_trackingJoints != null)
        {
            var target = OffsetAxis(_trackingJoints, 0, _padTarget.X * TrackingAngle);
            _client.SetJointTrackingTarget(OffsetAxis(target, 2, _padTarget.Y * TrackingAngle));
        }
    }

    // Measured position in the pad, in the same unit as _padTarget
    private PointF? GetMeasuredPadPosition()
    {
        var feedback = _client.LastFeedback;

        if (IsToolTracking)
        {
            if (_trackingPose == null || feedback?.Pose == null) return null;
            return new PointF(
                (float)((feedback.Pose.Y - _trackingPose.Y) / TrackingDistance),
                (float)((feedback.Pose.Z - _trackingPose.Z) / TrackingDistance));
        }

        if (_trackingJoints == null || feedback?.Joints == null) return null;
        return new PointF(
            (float)((feedback.Joints.RobotAxes.Axis1 - _trackingJoints.RobotAxes.Axis1) / TrackingAngle),
            (float)((feedback.Joints.RobotAxes.Axis3 - _trackingJoints.RobotAxes.Axis3) / TrackingAngle));
    }

    private void picTrackingPad_Paint(object? sender, PaintEventArgs e)
    {
        var size = picTrackingPad.ClientSize;
        e.Graphics.DrawLine(Pens.LightGray, size.Width / 2, 0, size.Width / 2, size.Height);
        e.Graphics.DrawLine(Pens.LightGray, 0, size.Height / 2, size.Width, size.Height / 2);

        var labels = IsToolTracking
            ? (Horizontal: $"Y +{TrackingDistance} mm", Vertical: $"Z +{TrackingDistance} mm")
            : (Horizontal: $"Axis 1 +{TrackingAngle} deg", Vertical: $"Axis 3 +{TrackingAngle} deg");
        var width = e.Graphics.MeasureString(labels.Horizontal, Font).Width;
        e.Graphics.DrawString(labels.Horizontal, Font, Brushes.Gray, size.Width - width - 2, size.Height / 2 + 2);
        e.Graphics.DrawString(labels.Vertical, Font, Brushes.Gray, size.Width / 2 + 2, 2);

        if (!_client.IsTracking) return;

        var target = ToPixels(_padTarget);
        e.Graphics.DrawLine(Pens.Blue, target.X - 8, target.Y, target.X + 8, target.Y);
        e.Graphics.DrawLine(Pens.Blue, target.X, target.Y - 8, target.X, target.Y + 8);

        var position = GetMeasuredPadPosition();
        if (position == null) return;

        var measured = ToPixels(position.Value);
        e.Graphics.FillEllipse(Brushes.Green, measured.X - 4, measured.Y - 4, 8, 8);
    }

    private PointF ToPixels(PointF position)
    {
        var size = picTrackingPad.ClientSize;
        return new PointF((position.X + 1) / 2 * size.Width, (1 - position.Y) / 2 * size.Height);
    }

    #endregion

    #region Path correction

    // One step of the sliders is 0.1 mm, and they stop at 5 mm
    private double CorrectionY => trkCorrectionY.Value / 10.0;

    private double CorrectionZ => trkCorrectionZ.Value / 10.0;

    private void ShowCorrection()
    {
        lblCorrectionY.Text = string.Format(CultureInfo.InvariantCulture, "y: {0:0.0} mm", CorrectionY);
        lblCorrectionZ.Text = string.Format(CultureInfo.InvariantCulture, "z: {0:0.0} mm", CorrectionZ);
    }

    private void ResetCorrection()
    {
        trkCorrectionY.Value = 0;
        trkCorrectionZ.Value = 0;
        ShowCorrection();
    }

    // The age of the measurement is 0: the value is read from the slider and sent at once
    private void SendCorrection() => _client.SetPathCorrection(CorrectionY, CorrectionZ, 0);

    private void btnStartCorrection_Click(object? sender, EventArgs e) => Execute(() =>
    {
        ReleaseTarget();
        ResetCorrection();
        SendCorrection();
    });

    private void btnZeroCorrection_Click(object? sender, EventArgs e)
    {
        ResetCorrection();
        SendCorrectionIfStarted();
    }

    private void trkCorrection_Scroll(object? sender, EventArgs e)
    {
        ShowCorrection();
        SendCorrectionIfStarted();
    }

    private void SendCorrectionIfStarted()
    {
        if (_client.ActiveSource == EgmSource.PathCorrection) Execute(SendCorrection);
    }

    private void btnStopCorrection_Click(object? sender, EventArgs e) => Execute(_client.ClearPathCorrection);

    #endregion

    #region RAPID data

    private void btnSendRapidData_Click(object? sender, EventArgs e) => Execute(() =>
        _client.SetRapidData(new[] { (double)numRapidValue1.Value, (double)numRapidValue2.Value, (double)numRapidValue3.Value }));

    private void btnSendRapidSignal_Click(object? sender, EventArgs e) => Execute(() => _client.SetRapidSignal(chkRapidSignal.Checked));

    private void btnClearRapidData_Click(object? sender, EventArgs e) => Execute(_client.ClearRapidData);

    private static string DescribeRapidData(EgmFeedback? feedback)
    {
        var lines = new List<string> { $"Signal: {feedback?.RapidSignal?.ToString() ?? "not received"}" };

        var values = feedback?.RapidData;
        if (values == null || values.Length == 0) lines.Add("Values: not received");
        else lines.AddRange(values.Chunk(5).Select(DescribeRow));

        return string.Join(Environment.NewLine, lines);
    }

    // Five values, after the number of the first one
    private static string DescribeRow(double[] row, int rowIndex)
    {
        return $"{5 * rowIndex + 1}:  {string.Join(", ", row.Select(value => value.ToString(CultureInfo.InvariantCulture)))}";
    }

    #endregion

    #region RAPID module

    private void tabUseCases_SelectedIndexChanged(object? sender, EventArgs e) => ShowModuleOfUseCase();

    // The jog and the trajectories also work with EgmPoseGuidance: the list gives the choice
    private void ShowModuleOfUseCase()
    {
        var tab = tabUseCases.SelectedTab;

        if (tab == tabStart) cboRapidModule.SelectedItem = "EgmPositionStream";
        else if (tab == tabPathCorrection) cboRapidModule.SelectedItem = "EgmPathCorrection";
        else if (tab == tabRapidData) cboRapidModule.SelectedItem = "EgmRapidData";
        else if (tab == tabTracking && IsToolTracking) cboRapidModule.SelectedItem = "EgmPoseGuidance";
        else if (_client.HasActiveFormat && _client.ActiveFormat == PositionFormat.Cartesian) cboRapidModule.SelectedItem = "EgmPoseGuidance";
        else cboRapidModule.SelectedItem = "EgmJointGuidance";
    }

    private void cboRapidModule_SelectedIndexChanged(object? sender, EventArgs e)
    {
        txtRapidModule.Text = ReadRapidModule($"{cboRapidModule.SelectedItem}.mod");
    }

    // The modules are embedded in the application, see the folder Resources\Rapid of the project
    private static string ReadRapidModule(string name)
    {
        using var stream = typeof(EgmControl).Assembly.GetManifestResourceStream(name);
        if (stream == null) return "";

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().ReplaceLineEndings();
    }

    private void btnCopyRapidModule_Click(object? sender, EventArgs e) => Execute(() =>
    {
        Clipboard.SetText(txtRapidModule.Text);
        Log($"{cboRapidModule.SelectedItem}.mod copied to the clipboard");
    });

    #endregion

    #region Messages and statistics

    private void Log(string message) => AddToLog(message, SystemColors.ControlText);

    private void LogError(Exception exception) => AddToLog(exception.Message, Color.Red);

    // Can be called from any thread, and does not wait for the page
    private void AddToLog(string message, Color color)
    {
        if (!IsHandleCreated) return;

        var line = $"{DateTime.Now:HH:mm:ss.fff}  {message}{Environment.NewLine}";

        BeginInvoke(() =>
        {
            // The last message is the first line
            txtLog.Select(0, 0);
            txtLog.SelectionColor = color;
            txtLog.SelectedText = line;
        });
    }

    private void btnClearLog_Click(object? sender, EventArgs e) => txtLog.Clear();

    private void btnResetStatistics_Click(object? sender, EventArgs e) => Execute(_client.ResetStatistics);

    #endregion
}
