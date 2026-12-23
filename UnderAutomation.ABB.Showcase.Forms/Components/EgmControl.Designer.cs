
partial class EgmControl
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlConnection = new Panel();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        lblSessionTimeout = new Label();
        numSessionTimeout = new NumericUpDown();
        lblIdleBehavior = new Label();
        cboIdleBehavior = new ComboBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        lblState = new Label();
        chkAllowMotion = new CheckBox();
        btnStopMotion = new Button();
        splitMain = new SplitContainer();
        splitLeft = new SplitContainer();
        tabUseCases = new TabControl();
        tabStart = new TabPage();
        lblGuide = new Label();
        tabJog = new TabPage();
        grpJogJoint = new GroupBox();
        lblJogAxis = new Label();
        cboJogAxis = new ComboBox();
        lblJogAngle = new Label();
        numJogAngle = new NumericUpDown();
        btnJogAxisMinus = new Button();
        btnJogAxisPlus = new Button();
        grpJogPose = new GroupBox();
        lblJogDirection = new Label();
        cboJogDirection = new ComboBox();
        lblJogDistance = new Label();
        numJogDistance = new NumericUpDown();
        btnJogPoseMinus = new Button();
        btnJogPosePlus = new Button();
        btnReleaseTarget = new Button();
        lblJogHint = new Label();
        tabSine = new TabPage();
        grpSine = new GroupBox();
        lblSineAxis = new Label();
        cboSineAxis = new ComboBox();
        lblSineAmplitude = new Label();
        numSineAmplitude = new NumericUpDown();
        lblSinePeriod = new Label();
        numSinePeriod = new NumericUpDown();
        lblSineSpeed = new Label();
        btnStartSine = new Button();
        btnStopSine = new Button();
        lblSineHint = new Label();
        tabTrajectories = new TabPage();
        grpJointMove = new GroupBox();
        lblMoveAxis = new Label();
        cboMoveAxis = new ComboBox();
        lblMoveAngle = new Label();
        numMoveAngle = new NumericUpDown();
        lblMoveSpeed = new Label();
        numMoveSpeed = new NumericUpDown();
        btnMoveJoint = new Button();
        grpShapes = new GroupBox();
        lblShapeSize = new Label();
        numShapeSize = new NumericUpDown();
        lblShapeSpeed = new Label();
        numShapeSpeed = new NumericUpDown();
        btnMoveLine = new Button();
        btnMoveCircle = new Button();
        btnMoveRectangle = new Button();
        btnMoveSequence = new Button();
        grpQueue = new GroupBox();
        lblQueue = new Label();
        lblOverride = new Label();
        trkOverride = new TrackBar();
        btnPause = new Button();
        btnResume = new Button();
        btnAbort = new Button();
        lblTrajectoryHint = new Label();
        tabTracking = new TabPage();
        picTrackingPad = new PictureBox();
        lblTrackingFormat = new Label();
        cboTrackingFormat = new ComboBox();
        lblTrackingSpeed = new Label();
        numTrackingSpeed = new NumericUpDown();
        btnStartTracking = new Button();
        btnStopTracking = new Button();
        lblTrackingHint = new Label();
        tabPathCorrection = new TabPage();
        grpPathCorrection = new GroupBox();
        lblCorrectionY = new Label();
        trkCorrectionY = new TrackBar();
        lblCorrectionZ = new Label();
        trkCorrectionZ = new TrackBar();
        btnStartCorrection = new Button();
        btnZeroCorrection = new Button();
        btnStopCorrection = new Button();
        lblCorrectionHint = new Label();
        tabRapidData = new TabPage();
        grpRapidSend = new GroupBox();
        lblRapidValue1 = new Label();
        numRapidValue1 = new NumericUpDown();
        lblRapidValue2 = new Label();
        numRapidValue2 = new NumericUpDown();
        lblRapidValue3 = new Label();
        numRapidValue3 = new NumericUpDown();
        btnSendRapidData = new Button();
        chkRapidSignal = new CheckBox();
        btnSendRapidSignal = new Button();
        btnClearRapidData = new Button();
        grpRapidReceive = new GroupBox();
        txtRapidReceived = new TextBox();
        lblRapidHint = new Label();
        txtRapidModule = new TextBox();
        pnlRapidHeader = new Panel();
        lblRapidModule = new Label();
        cboRapidModule = new ComboBox();
        btnCopyRapidModule = new Button();
        gridStatus = new PropertyGrid();
        btnResetStatistics = new Button();
        pnlLog = new Panel();
        txtLog = new RichTextBox();
        btnClearLog = new Button();
        pnlConnection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSessionTimeout).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitLeft).BeginInit();
        splitLeft.Panel1.SuspendLayout();
        splitLeft.Panel2.SuspendLayout();
        splitLeft.SuspendLayout();
        tabUseCases.SuspendLayout();
        tabStart.SuspendLayout();
        tabJog.SuspendLayout();
        grpJogJoint.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numJogAngle).BeginInit();
        grpJogPose.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numJogDistance).BeginInit();
        tabSine.SuspendLayout();
        grpSine.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numSineAmplitude).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSinePeriod).BeginInit();
        tabTrajectories.SuspendLayout();
        grpJointMove.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMoveAngle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMoveSpeed).BeginInit();
        grpShapes.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numShapeSize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numShapeSpeed).BeginInit();
        grpQueue.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkOverride).BeginInit();
        tabTracking.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picTrackingPad).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numTrackingSpeed).BeginInit();
        tabPathCorrection.SuspendLayout();
        grpPathCorrection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkCorrectionY).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trkCorrectionZ).BeginInit();
        tabRapidData.SuspendLayout();
        grpRapidSend.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numRapidValue1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRapidValue2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRapidValue3).BeginInit();
        grpRapidReceive.SuspendLayout();
        pnlRapidHeader.SuspendLayout();
        pnlLog.SuspendLayout();
        SuspendLayout();
        // 
        // pnlConnection
        // 
        pnlConnection.Controls.Add(lblAddress);
        pnlConnection.Controls.Add(txtAddress);
        pnlConnection.Controls.Add(lblPort);
        pnlConnection.Controls.Add(numPort);
        pnlConnection.Controls.Add(lblSessionTimeout);
        pnlConnection.Controls.Add(numSessionTimeout);
        pnlConnection.Controls.Add(lblIdleBehavior);
        pnlConnection.Controls.Add(cboIdleBehavior);
        pnlConnection.Controls.Add(btnConnect);
        pnlConnection.Controls.Add(btnDisconnect);
        pnlConnection.Controls.Add(lblState);
        pnlConnection.Controls.Add(chkAllowMotion);
        pnlConnection.Controls.Add(btnStopMotion);
        pnlConnection.Dock = DockStyle.Top;
        pnlConnection.Location = new Point(0, 0);
        pnlConnection.Name = "pnlConnection";
        pnlConnection.Size = new Size(896, 68);
        pnlConnection.TabIndex = 0;
        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(3, 9);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(60, 15);
        lblAddress.TabIndex = 0;
        lblAddress.Text = "Controller";
        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(68, 5);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(95, 23);
        txtAddress.TabIndex = 1;
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Location = new Point(170, 9);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(48, 15);
        lblPort.TabIndex = 2;
        lblPort.Text = "UDP port";
        // 
        // numPort
        // 
        numPort.Location = new Point(228, 5);
        numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numPort.Name = "numPort";
        numPort.Size = new Size(58, 23);
        numPort.TabIndex = 3;
        numPort.Value = new decimal(new int[] { 6510, 0, 0, 0 });
        // 
        // lblSessionTimeout
        // 
        lblSessionTimeout.AutoSize = true;
        lblSessionTimeout.Location = new Point(294, 9);
        lblSessionTimeout.Name = "lblSessionTimeout";
        lblSessionTimeout.Size = new Size(116, 15);
        lblSessionTimeout.TabIndex = 4;
        lblSessionTimeout.Text = "Session timeout (ms)";
        // 
        // numSessionTimeout
        // 
        numSessionTimeout.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        numSessionTimeout.Location = new Point(424, 5);
        numSessionTimeout.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        numSessionTimeout.Minimum = new decimal(new int[] { 12, 0, 0, 0 });
        numSessionTimeout.Name = "numSessionTimeout";
        numSessionTimeout.Size = new Size(58, 23);
        numSessionTimeout.TabIndex = 5;
        numSessionTimeout.Value = new decimal(new int[] { 200, 0, 0, 0 });
        // 
        // lblIdleBehavior
        // 
        lblIdleBehavior.AutoSize = true;
        lblIdleBehavior.Location = new Point(490, 9);
        lblIdleBehavior.Name = "lblIdleBehavior";
        lblIdleBehavior.Size = new Size(54, 15);
        lblIdleBehavior.TabIndex = 6;
        lblIdleBehavior.Text = "When idle";
        // 
        // cboIdleBehavior
        // 
        cboIdleBehavior.DropDownStyle = ComboBoxStyle.DropDownList;
        cboIdleBehavior.FormattingEnabled = true;
        cboIdleBehavior.Location = new Point(554, 5);
        cboIdleBehavior.Name = "cboIdleBehavior";
        cboIdleBehavior.Size = new Size(76, 23);
        cboIdleBehavior.TabIndex = 7;
        // 
        // btnConnect
        // 
        btnConnect.Location = new Point(646, 4);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(118, 25);
        btnConnect.TabIndex = 8;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        // 
        // btnDisconnect
        // 
        btnDisconnect.Location = new Point(770, 4);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(120, 25);
        btnDisconnect.TabIndex = 9;
        btnDisconnect.Text = "Disconnect";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += btnDisconnect_Click;
        // 
        // lblState
        // 
        lblState.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblState.Location = new Point(3, 42);
        lblState.Name = "lblState";
        lblState.Size = new Size(510, 17);
        lblState.TabIndex = 10;
        lblState.Text = "______";
        // 
        // chkAllowMotion
        // 
        chkAllowMotion.AutoSize = true;
        chkAllowMotion.Location = new Point(646, 41);
        chkAllowMotion.Name = "chkAllowMotion";
        chkAllowMotion.Size = new Size(89, 19);
        chkAllowMotion.TabIndex = 11;
        chkAllowMotion.Text = "Allow motion";
        chkAllowMotion.UseVisualStyleBackColor = true;
        chkAllowMotion.CheckedChanged += chkAllowMotion_CheckedChanged;
        // 
        // btnStopMotion
        // 
        btnStopMotion.Location = new Point(770, 36);
        btnStopMotion.Name = "btnStopMotion";
        btnStopMotion.Size = new Size(120, 25);
        btnStopMotion.TabIndex = 12;
        btnStopMotion.Text = "Stop motion";
        btnStopMotion.UseVisualStyleBackColor = true;
        btnStopMotion.Click += btnStopMotion_Click;
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel2;
        splitMain.Location = new Point(0, 68);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.Controls.Add(splitLeft);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(gridStatus);
        splitMain.Panel2.Controls.Add(btnResetStatistics);
        splitMain.Size = new Size(896, 536);
        splitMain.SplitterDistance = 590;
        splitMain.TabIndex = 1;
        // 
        // splitLeft
        // 
        splitLeft.Dock = DockStyle.Fill;
        splitLeft.Location = new Point(0, 0);
        splitLeft.Name = "splitLeft";
        splitLeft.Orientation = Orientation.Horizontal;
        // 
        // splitLeft.Panel1
        // 
        splitLeft.Panel1.Controls.Add(tabUseCases);
        // 
        // splitLeft.Panel2
        // 
        splitLeft.Panel2.Controls.Add(txtRapidModule);
        splitLeft.Panel2.Controls.Add(pnlRapidHeader);
        splitLeft.Size = new Size(590, 536);
        splitLeft.SplitterDistance = 304;
        splitLeft.TabIndex = 0;
        // 
        // tabUseCases
        // 
        tabUseCases.Controls.Add(tabStart);
        tabUseCases.Controls.Add(tabJog);
        tabUseCases.Controls.Add(tabSine);
        tabUseCases.Controls.Add(tabTrajectories);
        tabUseCases.Controls.Add(tabTracking);
        tabUseCases.Controls.Add(tabPathCorrection);
        tabUseCases.Controls.Add(tabRapidData);
        tabUseCases.Dock = DockStyle.Fill;
        tabUseCases.Location = new Point(0, 0);
        tabUseCases.Name = "tabUseCases";
        tabUseCases.SelectedIndex = 0;
        tabUseCases.Size = new Size(590, 304);
        tabUseCases.TabIndex = 0;
        tabUseCases.SelectedIndexChanged += tabUseCases_SelectedIndexChanged;
        // 
        // tabStart
        // 
        tabStart.Controls.Add(lblGuide);
        tabStart.AutoScroll = true;
        tabStart.Location = new Point(4, 24);
        tabStart.Name = "tabStart";
        tabStart.Padding = new Padding(3);
        tabStart.Size = new Size(582, 276);
        tabStart.TabIndex = 0;
        tabStart.Text = "Start";
        tabStart.UseVisualStyleBackColor = true;
        // 
        // lblGuide
        // 
        lblGuide.Dock = DockStyle.Fill;
        lblGuide.Location = new Point(3, 3);
        lblGuide.Name = "lblGuide";
        lblGuide.Size = new Size(576, 270);
        lblGuide.TabIndex = 0;
        lblGuide.Text = "EGM (Externally Guided Motion) lets the PC read the position of the robot at each cycle, every 4 ms by default, and guide the robot in real time. It needs the RobotWare option Externally Guided Motion (689-1 on RobotWare 6, 3124-1 on RobotWare 7) and a RAPID program.\r\n\r\n1. In the system parameters, topic Communication, create a UDP Unicast device named UCdevice with the address of this PC and the UDP port above. Restart the controller.\r\n2. Click Connect. The PC opens the port and waits, because the controller sends the first message. The firewall of the PC must accept this port.\r\n3. Load the RAPID module below in the motion task, check its settings and start it from main. Each tab selects the module that it needs.\r\n4. The state becomes Monitoring when the messages arrive, and Guiding when the robot follows the PC.\r\n5. Tick \"Allow motion\" to use the other tabs. Make the first test in manual mode at reduced speed, with free space around the robot.";
        // 
        // tabJog
        // 
        tabJog.Controls.Add(grpJogJoint);
        tabJog.Controls.Add(grpJogPose);
        tabJog.Controls.Add(btnReleaseTarget);
        tabJog.Controls.Add(lblJogHint);
        tabJog.AutoScroll = true;
        tabJog.Location = new Point(4, 24);
        tabJog.Name = "tabJog";
        tabJog.Padding = new Padding(3);
        tabJog.Size = new Size(582, 276);
        tabJog.TabIndex = 1;
        tabJog.Text = "Jog";
        tabJog.UseVisualStyleBackColor = true;
        // 
        // grpJogJoint
        // 
        grpJogJoint.Controls.Add(lblJogAxis);
        grpJogJoint.Controls.Add(cboJogAxis);
        grpJogJoint.Controls.Add(lblJogAngle);
        grpJogJoint.Controls.Add(numJogAngle);
        grpJogJoint.Controls.Add(btnJogAxisMinus);
        grpJogJoint.Controls.Add(btnJogAxisPlus);
        grpJogJoint.Location = new Point(6, 6);
        grpJogJoint.Name = "grpJogJoint";
        grpJogJoint.Size = new Size(280, 120);
        grpJogJoint.TabIndex = 0;
        grpJogJoint.TabStop = false;
        grpJogJoint.Text = "Joint target (EGMRunJoint)";
        // 
        // lblJogAxis
        // 
        lblJogAxis.AutoSize = true;
        lblJogAxis.Location = new Point(10, 27);
        lblJogAxis.Name = "lblJogAxis";
        lblJogAxis.Size = new Size(26, 15);
        lblJogAxis.TabIndex = 0;
        lblJogAxis.Text = "Axis";
        // 
        // cboJogAxis
        // 
        cboJogAxis.DropDownStyle = ComboBoxStyle.DropDownList;
        cboJogAxis.FormattingEnabled = true;
        cboJogAxis.Location = new Point(100, 23);
        cboJogAxis.Name = "cboJogAxis";
        cboJogAxis.Size = new Size(80, 23);
        cboJogAxis.TabIndex = 1;
        // 
        // lblJogAngle
        // 
        lblJogAngle.AutoSize = true;
        lblJogAngle.Location = new Point(10, 56);
        lblJogAngle.Name = "lblJogAngle";
        lblJogAngle.Size = new Size(60, 15);
        lblJogAngle.TabIndex = 2;
        lblJogAngle.Text = "Step (deg)";
        // 
        // numJogAngle
        // 
        numJogAngle.DecimalPlaces = 1;
        numJogAngle.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numJogAngle.Location = new Point(100, 52);
        numJogAngle.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
        numJogAngle.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
        numJogAngle.Name = "numJogAngle";
        numJogAngle.Size = new Size(80, 23);
        numJogAngle.TabIndex = 3;
        numJogAngle.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // btnJogAxisMinus
        // 
        btnJogAxisMinus.Location = new Point(100, 84);
        btnJogAxisMinus.Name = "btnJogAxisMinus";
        btnJogAxisMinus.Size = new Size(80, 25);
        btnJogAxisMinus.TabIndex = 4;
        btnJogAxisMinus.Text = "-";
        btnJogAxisMinus.UseVisualStyleBackColor = true;
        btnJogAxisMinus.Click += btnJogAxisMinus_Click;
        // 
        // btnJogAxisPlus
        // 
        btnJogAxisPlus.Location = new Point(188, 84);
        btnJogAxisPlus.Name = "btnJogAxisPlus";
        btnJogAxisPlus.Size = new Size(80, 25);
        btnJogAxisPlus.TabIndex = 5;
        btnJogAxisPlus.Text = "+";
        btnJogAxisPlus.UseVisualStyleBackColor = true;
        btnJogAxisPlus.Click += btnJogAxisPlus_Click;
        // 
        // grpJogPose
        // 
        grpJogPose.Controls.Add(lblJogDirection);
        grpJogPose.Controls.Add(cboJogDirection);
        grpJogPose.Controls.Add(lblJogDistance);
        grpJogPose.Controls.Add(numJogDistance);
        grpJogPose.Controls.Add(btnJogPoseMinus);
        grpJogPose.Controls.Add(btnJogPosePlus);
        grpJogPose.Location = new Point(294, 6);
        grpJogPose.Name = "grpJogPose";
        grpJogPose.Size = new Size(280, 120);
        grpJogPose.TabIndex = 1;
        grpJogPose.TabStop = false;
        grpJogPose.Text = "Pose target (EGMRunPose)";
        // 
        // lblJogDirection
        // 
        lblJogDirection.AutoSize = true;
        lblJogDirection.Location = new Point(10, 27);
        lblJogDirection.Name = "lblJogDirection";
        lblJogDirection.Size = new Size(54, 15);
        lblJogDirection.TabIndex = 0;
        lblJogDirection.Text = "Direction";
        // 
        // cboJogDirection
        // 
        cboJogDirection.DropDownStyle = ComboBoxStyle.DropDownList;
        cboJogDirection.FormattingEnabled = true;
        cboJogDirection.Location = new Point(100, 23);
        cboJogDirection.Name = "cboJogDirection";
        cboJogDirection.Size = new Size(80, 23);
        cboJogDirection.TabIndex = 1;
        // 
        // lblJogDistance
        // 
        lblJogDistance.AutoSize = true;
        lblJogDistance.Location = new Point(10, 56);
        lblJogDistance.Name = "lblJogDistance";
        lblJogDistance.Size = new Size(54, 15);
        lblJogDistance.TabIndex = 2;
        lblJogDistance.Text = "Step (mm)";
        // 
        // numJogDistance
        // 
        numJogDistance.DecimalPlaces = 1;
        numJogDistance.Increment = new decimal(new int[] { 1, 0, 0, 0 });
        numJogDistance.Location = new Point(100, 52);
        numJogDistance.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        numJogDistance.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
        numJogDistance.Name = "numJogDistance";
        numJogDistance.Size = new Size(80, 23);
        numJogDistance.TabIndex = 3;
        numJogDistance.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // btnJogPoseMinus
        // 
        btnJogPoseMinus.Location = new Point(100, 84);
        btnJogPoseMinus.Name = "btnJogPoseMinus";
        btnJogPoseMinus.Size = new Size(80, 25);
        btnJogPoseMinus.TabIndex = 4;
        btnJogPoseMinus.Text = "-";
        btnJogPoseMinus.UseVisualStyleBackColor = true;
        btnJogPoseMinus.Click += btnJogPoseMinus_Click;
        // 
        // btnJogPosePlus
        // 
        btnJogPosePlus.Location = new Point(188, 84);
        btnJogPosePlus.Name = "btnJogPosePlus";
        btnJogPosePlus.Size = new Size(80, 25);
        btnJogPosePlus.TabIndex = 5;
        btnJogPosePlus.Text = "+";
        btnJogPosePlus.UseVisualStyleBackColor = true;
        btnJogPosePlus.Click += btnJogPosePlus_Click;
        // 
        // btnReleaseTarget
        // 
        btnReleaseTarget.Location = new Point(6, 136);
        btnReleaseTarget.Name = "btnReleaseTarget";
        btnReleaseTarget.Size = new Size(130, 25);
        btnReleaseTarget.TabIndex = 2;
        btnReleaseTarget.Text = "Release the target";
        btnReleaseTarget.UseVisualStyleBackColor = true;
        btnReleaseTarget.Click += btnReleaseTarget_Click;
        // 
        // lblJogHint
        // 
        lblJogHint.ForeColor = SystemColors.GrayText;
        lblJogHint.Location = new Point(6, 172);
        lblJogHint.Name = "lblJogHint";
        lblJogHint.Size = new Size(568, 50);
        lblJogHint.TabIndex = 3;
        lblJogHint.Text = "Each click moves the target by one step. The client sends the target at each cycle, and the controller moves the robot to it with its own speed limit: the argument \\MaxSpeedDeviation of the RAPID module. After a release, the client holds the last target.";
        // 
        // tabSine
        // 
        tabSine.Controls.Add(grpSine);
        tabSine.Controls.Add(lblSineHint);
        tabSine.AutoScroll = true;
        tabSine.Location = new Point(4, 24);
        tabSine.Name = "tabSine";
        tabSine.Padding = new Padding(3);
        tabSine.Size = new Size(582, 276);
        tabSine.TabIndex = 2;
        tabSine.Text = "Cyclic setpoints";
        tabSine.UseVisualStyleBackColor = true;
        // 
        // grpSine
        // 
        grpSine.Controls.Add(lblSineAxis);
        grpSine.Controls.Add(cboSineAxis);
        grpSine.Controls.Add(lblSineAmplitude);
        grpSine.Controls.Add(numSineAmplitude);
        grpSine.Controls.Add(lblSinePeriod);
        grpSine.Controls.Add(numSinePeriod);
        grpSine.Controls.Add(lblSineSpeed);
        grpSine.Controls.Add(btnStartSine);
        grpSine.Controls.Add(btnStopSine);
        grpSine.Location = new Point(6, 6);
        grpSine.Name = "grpSine";
        grpSine.Size = new Size(280, 190);
        grpSine.TabIndex = 0;
        grpSine.TabStop = false;
        grpSine.Text = "Sine on one axis (EGMRunJoint)";
        // 
        // lblSineAxis
        // 
        lblSineAxis.AutoSize = true;
        lblSineAxis.Location = new Point(10, 27);
        lblSineAxis.Name = "lblSineAxis";
        lblSineAxis.Size = new Size(26, 15);
        lblSineAxis.TabIndex = 0;
        lblSineAxis.Text = "Axis";
        // 
        // cboSineAxis
        // 
        cboSineAxis.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSineAxis.FormattingEnabled = true;
        cboSineAxis.Location = new Point(130, 23);
        cboSineAxis.Name = "cboSineAxis";
        cboSineAxis.Size = new Size(80, 23);
        cboSineAxis.TabIndex = 1;
        // 
        // lblSineAmplitude
        // 
        lblSineAmplitude.AutoSize = true;
        lblSineAmplitude.Location = new Point(10, 56);
        lblSineAmplitude.Name = "lblSineAmplitude";
        lblSineAmplitude.Size = new Size(88, 15);
        lblSineAmplitude.TabIndex = 2;
        lblSineAmplitude.Text = "Amplitude (deg)";
        // 
        // numSineAmplitude
        // 
        numSineAmplitude.DecimalPlaces = 1;
        numSineAmplitude.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numSineAmplitude.Location = new Point(130, 52);
        numSineAmplitude.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        numSineAmplitude.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
        numSineAmplitude.Name = "numSineAmplitude";
        numSineAmplitude.Size = new Size(80, 23);
        numSineAmplitude.TabIndex = 3;
        numSineAmplitude.Value = new decimal(new int[] { 2, 0, 0, 0 });
        numSineAmplitude.ValueChanged += SineSettings_Changed;
        // 
        // lblSinePeriod
        // 
        lblSinePeriod.AutoSize = true;
        lblSinePeriod.Location = new Point(10, 85);
        lblSinePeriod.Name = "lblSinePeriod";
        lblSinePeriod.Size = new Size(60, 15);
        lblSinePeriod.TabIndex = 4;
        lblSinePeriod.Text = "Period (s)";
        // 
        // numSinePeriod
        // 
        numSinePeriod.DecimalPlaces = 1;
        numSinePeriod.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numSinePeriod.Location = new Point(130, 81);
        numSinePeriod.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
        numSinePeriod.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
        numSinePeriod.Name = "numSinePeriod";
        numSinePeriod.Size = new Size(80, 23);
        numSinePeriod.TabIndex = 5;
        numSinePeriod.Value = new decimal(new int[] { 4, 0, 0, 0 });
        numSinePeriod.ValueChanged += SineSettings_Changed;
        // 
        // lblSineSpeed
        // 
        lblSineSpeed.Location = new Point(10, 114);
        lblSineSpeed.Name = "lblSineSpeed";
        lblSineSpeed.Size = new Size(262, 15);
        lblSineSpeed.TabIndex = 6;
        lblSineSpeed.Text = "______";
        // 
        // btnStartSine
        // 
        btnStartSine.Location = new Point(10, 150);
        btnStartSine.Name = "btnStartSine";
        btnStartSine.Size = new Size(125, 25);
        btnStartSine.TabIndex = 7;
        btnStartSine.Text = "Start";
        btnStartSine.UseVisualStyleBackColor = true;
        btnStartSine.Click += btnStartSine_Click;
        // 
        // btnStopSine
        // 
        btnStopSine.Location = new Point(145, 150);
        btnStopSine.Name = "btnStopSine";
        btnStopSine.Size = new Size(125, 25);
        btnStopSine.TabIndex = 8;
        btnStopSine.Text = "Stop";
        btnStopSine.UseVisualStyleBackColor = true;
        btnStopSine.Click += btnStopSine_Click;
        // 
        // lblSineHint
        // 
        lblSineHint.ForeColor = SystemColors.GrayText;
        lblSineHint.Location = new Point(298, 12);
        lblSineHint.Name = "lblSineHint";
        lblSineHint.Size = new Size(276, 190);
        lblSineHint.TabIndex = 1;
        lblSineHint.Text = "The client raises the event SetpointRequested at each cycle of the controller. The handler computes the position of the cycle and gives it back. It runs on the communication thread: it must be short and must not use the controls of the page.\r\n\r\nThe sine starts from the current position, and its amplitude grows during the first period. The settings are read when you click Start.";
        // 
        // tabTrajectories
        // 
        tabTrajectories.Controls.Add(grpJointMove);
        tabTrajectories.Controls.Add(grpShapes);
        tabTrajectories.Controls.Add(grpQueue);
        tabTrajectories.Controls.Add(lblTrajectoryHint);
        tabTrajectories.AutoScroll = true;
        tabTrajectories.Location = new Point(4, 24);
        tabTrajectories.Name = "tabTrajectories";
        tabTrajectories.Padding = new Padding(3);
        tabTrajectories.Size = new Size(582, 276);
        tabTrajectories.TabIndex = 3;
        tabTrajectories.Text = "Trajectories";
        tabTrajectories.UseVisualStyleBackColor = true;
        // 
        // grpJointMove
        // 
        grpJointMove.Controls.Add(lblMoveAxis);
        grpJointMove.Controls.Add(cboMoveAxis);
        grpJointMove.Controls.Add(lblMoveAngle);
        grpJointMove.Controls.Add(numMoveAngle);
        grpJointMove.Controls.Add(lblMoveSpeed);
        grpJointMove.Controls.Add(numMoveSpeed);
        grpJointMove.Controls.Add(btnMoveJoint);
        grpJointMove.Location = new Point(6, 6);
        grpJointMove.Name = "grpJointMove";
        grpJointMove.Size = new Size(280, 140);
        grpJointMove.TabIndex = 0;
        grpJointMove.TabStop = false;
        grpJointMove.Text = "Joint move (EGMRunJoint)";
        // 
        // lblMoveAxis
        // 
        lblMoveAxis.AutoSize = true;
        lblMoveAxis.Location = new Point(10, 27);
        lblMoveAxis.Name = "lblMoveAxis";
        lblMoveAxis.Size = new Size(26, 15);
        lblMoveAxis.TabIndex = 0;
        lblMoveAxis.Text = "Axis";
        // 
        // cboMoveAxis
        // 
        cboMoveAxis.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMoveAxis.FormattingEnabled = true;
        cboMoveAxis.Location = new Point(130, 23);
        cboMoveAxis.Name = "cboMoveAxis";
        cboMoveAxis.Size = new Size(80, 23);
        cboMoveAxis.TabIndex = 1;
        // 
        // lblMoveAngle
        // 
        lblMoveAngle.AutoSize = true;
        lblMoveAngle.Location = new Point(10, 53);
        lblMoveAngle.Name = "lblMoveAngle";
        lblMoveAngle.Size = new Size(65, 15);
        lblMoveAngle.TabIndex = 2;
        lblMoveAngle.Text = "Angle (deg)";
        // 
        // numMoveAngle
        // 
        numMoveAngle.DecimalPlaces = 1;
        numMoveAngle.Increment = new decimal(new int[] { 1, 0, 0, 0 });
        numMoveAngle.Location = new Point(130, 49);
        numMoveAngle.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        numMoveAngle.Minimum = new decimal(new int[] { 20, 0, 0, -2147483648 });
        numMoveAngle.Name = "numMoveAngle";
        numMoveAngle.Size = new Size(80, 23);
        numMoveAngle.TabIndex = 3;
        numMoveAngle.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // lblMoveSpeed
        // 
        lblMoveSpeed.AutoSize = true;
        lblMoveSpeed.Location = new Point(10, 79);
        lblMoveSpeed.Name = "lblMoveSpeed";
        lblMoveSpeed.Size = new Size(54, 15);
        lblMoveSpeed.TabIndex = 4;
        lblMoveSpeed.Text = "Speed (%)";
        // 
        // numMoveSpeed
        // 
        numMoveSpeed.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numMoveSpeed.Location = new Point(130, 75);
        numMoveSpeed.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numMoveSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numMoveSpeed.Name = "numMoveSpeed";
        numMoveSpeed.Size = new Size(80, 23);
        numMoveSpeed.TabIndex = 5;
        numMoveSpeed.Value = new decimal(new int[] { 50, 0, 0, 0 });
        // 
        // btnMoveJoint
        // 
        btnMoveJoint.Location = new Point(10, 107);
        btnMoveJoint.Name = "btnMoveJoint";
        btnMoveJoint.Size = new Size(260, 25);
        btnMoveJoint.TabIndex = 6;
        btnMoveJoint.Text = "There and back";
        btnMoveJoint.UseVisualStyleBackColor = true;
        btnMoveJoint.Click += btnMoveJoint_Click;
        // 
        // grpShapes
        // 
        grpShapes.Controls.Add(lblShapeSize);
        grpShapes.Controls.Add(numShapeSize);
        grpShapes.Controls.Add(lblShapeSpeed);
        grpShapes.Controls.Add(numShapeSpeed);
        grpShapes.Controls.Add(btnMoveLine);
        grpShapes.Controls.Add(btnMoveCircle);
        grpShapes.Controls.Add(btnMoveRectangle);
        grpShapes.Controls.Add(btnMoveSequence);
        grpShapes.Location = new Point(294, 6);
        grpShapes.Name = "grpShapes";
        grpShapes.Size = new Size(280, 140);
        grpShapes.TabIndex = 1;
        grpShapes.TabStop = false;
        grpShapes.Text = "Tool path (EGMRunPose)";
        // 
        // lblShapeSize
        // 
        lblShapeSize.AutoSize = true;
        lblShapeSize.Location = new Point(10, 27);
        lblShapeSize.Name = "lblShapeSize";
        lblShapeSize.Size = new Size(54, 15);
        lblShapeSize.TabIndex = 0;
        lblShapeSize.Text = "Size (mm)";
        // 
        // numShapeSize
        // 
        numShapeSize.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numShapeSize.Location = new Point(130, 23);
        numShapeSize.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numShapeSize.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
        numShapeSize.Name = "numShapeSize";
        numShapeSize.Size = new Size(80, 23);
        numShapeSize.TabIndex = 1;
        numShapeSize.Value = new decimal(new int[] { 40, 0, 0, 0 });
        // 
        // lblShapeSpeed
        // 
        lblShapeSpeed.AutoSize = true;
        lblShapeSpeed.Location = new Point(10, 53);
        lblShapeSpeed.Name = "lblShapeSpeed";
        lblShapeSpeed.Size = new Size(71, 15);
        lblShapeSpeed.TabIndex = 2;
        lblShapeSpeed.Text = "Speed (mm/s)";
        // 
        // numShapeSpeed
        // 
        numShapeSpeed.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numShapeSpeed.Location = new Point(130, 49);
        numShapeSpeed.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
        numShapeSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numShapeSpeed.Name = "numShapeSpeed";
        numShapeSpeed.Size = new Size(80, 23);
        numShapeSpeed.TabIndex = 3;
        numShapeSpeed.Value = new decimal(new int[] { 20, 0, 0, 0 });
        // 
        // btnMoveLine
        // 
        btnMoveLine.Location = new Point(10, 78);
        btnMoveLine.Name = "btnMoveLine";
        btnMoveLine.Size = new Size(126, 25);
        btnMoveLine.TabIndex = 4;
        btnMoveLine.Text = "Line";
        btnMoveLine.UseVisualStyleBackColor = true;
        btnMoveLine.Click += btnMoveLine_Click;
        // 
        // btnMoveCircle
        // 
        btnMoveCircle.Location = new Point(144, 78);
        btnMoveCircle.Name = "btnMoveCircle";
        btnMoveCircle.Size = new Size(126, 25);
        btnMoveCircle.TabIndex = 5;
        btnMoveCircle.Text = "Circle";
        btnMoveCircle.UseVisualStyleBackColor = true;
        btnMoveCircle.Click += btnMoveCircle_Click;
        // 
        // btnMoveRectangle
        // 
        btnMoveRectangle.Location = new Point(10, 107);
        btnMoveRectangle.Name = "btnMoveRectangle";
        btnMoveRectangle.Size = new Size(126, 25);
        btnMoveRectangle.TabIndex = 6;
        btnMoveRectangle.Text = "Rectangle";
        btnMoveRectangle.UseVisualStyleBackColor = true;
        btnMoveRectangle.Click += btnMoveRectangle_Click;
        // 
        // btnMoveSequence
        // 
        btnMoveSequence.Location = new Point(144, 107);
        btnMoveSequence.Name = "btnMoveSequence";
        btnMoveSequence.Size = new Size(126, 25);
        btnMoveSequence.TabIndex = 7;
        btnMoveSequence.Text = "All in one path";
        btnMoveSequence.UseVisualStyleBackColor = true;
        btnMoveSequence.Click += btnMoveSequence_Click;
        // 
        // grpQueue
        // 
        grpQueue.Controls.Add(lblQueue);
        grpQueue.Controls.Add(lblOverride);
        grpQueue.Controls.Add(trkOverride);
        grpQueue.Controls.Add(btnPause);
        grpQueue.Controls.Add(btnResume);
        grpQueue.Controls.Add(btnAbort);
        grpQueue.Location = new Point(6, 152);
        grpQueue.Name = "grpQueue";
        grpQueue.Size = new Size(568, 88);
        grpQueue.TabIndex = 2;
        grpQueue.TabStop = false;
        grpQueue.Text = "Queue";
        // 
        // lblQueue
        // 
        lblQueue.Location = new Point(10, 25);
        lblQueue.Name = "lblQueue";
        lblQueue.Size = new Size(120, 15);
        lblQueue.TabIndex = 0;
        lblQueue.Text = "______";
        // 
        // lblOverride
        // 
        lblOverride.Location = new Point(136, 25);
        lblOverride.Name = "lblOverride";
        lblOverride.Size = new Size(95, 15);
        lblOverride.TabIndex = 1;
        lblOverride.Text = "______";
        // 
        // trkOverride
        // 
        trkOverride.AutoSize = false;
        trkOverride.BackColor = SystemColors.Window;
        trkOverride.LargeChange = 10;
        trkOverride.Location = new Point(240, 18);
        trkOverride.Maximum = 100;
        trkOverride.Minimum = 1;
        trkOverride.Name = "trkOverride";
        trkOverride.Size = new Size(318, 34);
        trkOverride.TabIndex = 2;
        trkOverride.TickFrequency = 10;
        trkOverride.Value = 100;
        trkOverride.Scroll += trkOverride_Scroll;
        // 
        // btnPause
        // 
        btnPause.Location = new Point(10, 56);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(90, 25);
        btnPause.TabIndex = 3;
        btnPause.Text = "Pause";
        btnPause.UseVisualStyleBackColor = true;
        btnPause.Click += btnPause_Click;
        // 
        // btnResume
        // 
        btnResume.Location = new Point(106, 56);
        btnResume.Name = "btnResume";
        btnResume.Size = new Size(90, 25);
        btnResume.TabIndex = 4;
        btnResume.Text = "Resume";
        btnResume.UseVisualStyleBackColor = true;
        btnResume.Click += btnResume_Click;
        // 
        // btnAbort
        // 
        btnAbort.Location = new Point(202, 56);
        btnAbort.Name = "btnAbort";
        btnAbort.Size = new Size(90, 25);
        btnAbort.TabIndex = 5;
        btnAbort.Text = "Abort";
        btnAbort.UseVisualStyleBackColor = true;
        btnAbort.Click += btnAbort_Click;
        // 
        // lblTrajectoryHint
        // 
        lblTrajectoryHint.ForeColor = SystemColors.GrayText;
        lblTrajectoryHint.Location = new Point(6, 246);
        lblTrajectoryHint.Name = "lblTrajectoryHint";
        lblTrajectoryHint.Size = new Size(568, 30);
        lblTrajectoryHint.TabIndex = 3;
        lblTrajectoryHint.Text = "The planner computes the whole motion before it starts. Click again during a motion to add another one to the queue.";
        // 
        // tabTracking
        // 
        tabTracking.Controls.Add(picTrackingPad);
        tabTracking.Controls.Add(lblTrackingFormat);
        tabTracking.Controls.Add(cboTrackingFormat);
        tabTracking.Controls.Add(lblTrackingSpeed);
        tabTracking.Controls.Add(numTrackingSpeed);
        tabTracking.Controls.Add(btnStartTracking);
        tabTracking.Controls.Add(btnStopTracking);
        tabTracking.Controls.Add(lblTrackingHint);
        tabTracking.AutoScroll = true;
        tabTracking.Location = new Point(4, 24);
        tabTracking.Name = "tabTracking";
        tabTracking.Padding = new Padding(3);
        tabTracking.Size = new Size(582, 276);
        tabTracking.TabIndex = 4;
        tabTracking.Text = "Tracking";
        tabTracking.UseVisualStyleBackColor = true;
        // 
        // picTrackingPad
        // 
        picTrackingPad.BackColor = Color.White;
        picTrackingPad.BorderStyle = BorderStyle.FixedSingle;
        picTrackingPad.Cursor = Cursors.Cross;
        picTrackingPad.Location = new Point(6, 6);
        picTrackingPad.Name = "picTrackingPad";
        picTrackingPad.Size = new Size(260, 260);
        picTrackingPad.TabIndex = 0;
        picTrackingPad.TabStop = false;
        picTrackingPad.Paint += picTrackingPad_Paint;
        picTrackingPad.MouseDown += picTrackingPad_MouseMove;
        picTrackingPad.MouseMove += picTrackingPad_MouseMove;
        // 
        // lblTrackingFormat
        // 
        lblTrackingFormat.AutoSize = true;
        lblTrackingFormat.Location = new Point(278, 15);
        lblTrackingFormat.Name = "lblTrackingFormat";
        lblTrackingFormat.Size = new Size(48, 15);
        lblTrackingFormat.TabIndex = 1;
        lblTrackingFormat.Text = "Guidance";
        // 
        // cboTrackingFormat
        // 
        cboTrackingFormat.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrackingFormat.FormattingEnabled = true;
        cboTrackingFormat.Location = new Point(350, 11);
        cboTrackingFormat.Name = "cboTrackingFormat";
        cboTrackingFormat.Size = new Size(224, 23);
        cboTrackingFormat.TabIndex = 2;
        cboTrackingFormat.SelectedIndexChanged += cboTrackingFormat_SelectedIndexChanged;
        // 
        // lblTrackingSpeed
        // 
        lblTrackingSpeed.AutoSize = true;
        lblTrackingSpeed.Location = new Point(278, 44);
        lblTrackingSpeed.Name = "lblTrackingSpeed";
        lblTrackingSpeed.Size = new Size(54, 15);
        lblTrackingSpeed.TabIndex = 3;
        lblTrackingSpeed.Text = "Speed (%)";
        // 
        // numTrackingSpeed
        // 
        numTrackingSpeed.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numTrackingSpeed.Location = new Point(350, 40);
        numTrackingSpeed.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numTrackingSpeed.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numTrackingSpeed.Name = "numTrackingSpeed";
        numTrackingSpeed.Size = new Size(80, 23);
        numTrackingSpeed.TabIndex = 4;
        numTrackingSpeed.Value = new decimal(new int[] { 50, 0, 0, 0 });
        // 
        // btnStartTracking
        // 
        btnStartTracking.Location = new Point(278, 74);
        btnStartTracking.Name = "btnStartTracking";
        btnStartTracking.Size = new Size(145, 25);
        btnStartTracking.TabIndex = 5;
        btnStartTracking.Text = "Start";
        btnStartTracking.UseVisualStyleBackColor = true;
        btnStartTracking.Click += btnStartTracking_Click;
        // 
        // btnStopTracking
        // 
        btnStopTracking.Location = new Point(429, 74);
        btnStopTracking.Name = "btnStopTracking";
        btnStopTracking.Size = new Size(145, 25);
        btnStopTracking.TabIndex = 6;
        btnStopTracking.Text = "Stop";
        btnStopTracking.UseVisualStyleBackColor = true;
        btnStopTracking.Click += btnStopTracking_Click;
        // 
        // lblTrackingHint
        // 
        lblTrackingHint.ForeColor = SystemColors.GrayText;
        lblTrackingHint.Location = new Point(278, 110);
        lblTrackingHint.Name = "lblTrackingHint";
        lblTrackingHint.Size = new Size(296, 150);
        lblTrackingHint.TabIndex = 7;
        lblTrackingHint.Text = "Hold the left button of the mouse and move the target in the pad. The center is the position of the robot at the start.\r\n\r\nThe client goes to the last target within the limits of speed, acceleration and jerk, and stops on it. The target can change at any time. The blue cross is the target, the green dot is the measured position.";
        // 
        // tabPathCorrection
        // 
        tabPathCorrection.Controls.Add(grpPathCorrection);
        tabPathCorrection.Controls.Add(lblCorrectionHint);
        tabPathCorrection.AutoScroll = true;
        tabPathCorrection.Location = new Point(4, 24);
        tabPathCorrection.Name = "tabPathCorrection";
        tabPathCorrection.Padding = new Padding(3);
        tabPathCorrection.Size = new Size(582, 276);
        tabPathCorrection.TabIndex = 5;
        tabPathCorrection.Text = "Path correction";
        tabPathCorrection.UseVisualStyleBackColor = true;
        // 
        // grpPathCorrection
        // 
        grpPathCorrection.Controls.Add(lblCorrectionY);
        grpPathCorrection.Controls.Add(trkCorrectionY);
        grpPathCorrection.Controls.Add(lblCorrectionZ);
        grpPathCorrection.Controls.Add(trkCorrectionZ);
        grpPathCorrection.Controls.Add(btnStartCorrection);
        grpPathCorrection.Controls.Add(btnZeroCorrection);
        grpPathCorrection.Controls.Add(btnStopCorrection);
        grpPathCorrection.Location = new Point(6, 6);
        grpPathCorrection.Name = "grpPathCorrection";
        grpPathCorrection.Size = new Size(568, 170);
        grpPathCorrection.TabIndex = 0;
        grpPathCorrection.TabStop = false;
        grpPathCorrection.Text = "Correction of a programmed path (EGMMoveL, EGMMoveC)";
        // 
        // lblCorrectionY
        // 
        lblCorrectionY.Location = new Point(10, 29);
        lblCorrectionY.Name = "lblCorrectionY";
        lblCorrectionY.Size = new Size(95, 15);
        lblCorrectionY.TabIndex = 0;
        lblCorrectionY.Text = "______";
        // 
        // trkCorrectionY
        // 
        trkCorrectionY.AutoSize = false;
        trkCorrectionY.BackColor = SystemColors.Window;
        trkCorrectionY.LargeChange = 10;
        trkCorrectionY.Location = new Point(105, 22);
        trkCorrectionY.Maximum = 50;
        trkCorrectionY.Minimum = -50;
        trkCorrectionY.Name = "trkCorrectionY";
        trkCorrectionY.Size = new Size(453, 34);
        trkCorrectionY.TabIndex = 1;
        trkCorrectionY.TickFrequency = 10;
        trkCorrectionY.Value = 0;
        trkCorrectionY.Scroll += trkCorrection_Scroll;
        // 
        // lblCorrectionZ
        // 
        lblCorrectionZ.Location = new Point(10, 79);
        lblCorrectionZ.Name = "lblCorrectionZ";
        lblCorrectionZ.Size = new Size(95, 15);
        lblCorrectionZ.TabIndex = 2;
        lblCorrectionZ.Text = "______";
        // 
        // trkCorrectionZ
        // 
        trkCorrectionZ.AutoSize = false;
        trkCorrectionZ.BackColor = SystemColors.Window;
        trkCorrectionZ.LargeChange = 10;
        trkCorrectionZ.Location = new Point(105, 72);
        trkCorrectionZ.Maximum = 50;
        trkCorrectionZ.Minimum = -50;
        trkCorrectionZ.Name = "trkCorrectionZ";
        trkCorrectionZ.Size = new Size(453, 34);
        trkCorrectionZ.TabIndex = 3;
        trkCorrectionZ.TickFrequency = 10;
        trkCorrectionZ.Value = 0;
        trkCorrectionZ.Scroll += trkCorrection_Scroll;
        // 
        // btnStartCorrection
        // 
        btnStartCorrection.Location = new Point(10, 130);
        btnStartCorrection.Name = "btnStartCorrection";
        btnStartCorrection.Size = new Size(125, 25);
        btnStartCorrection.TabIndex = 4;
        btnStartCorrection.Text = "Start";
        btnStartCorrection.UseVisualStyleBackColor = true;
        btnStartCorrection.Click += btnStartCorrection_Click;
        // 
        // btnZeroCorrection
        // 
        btnZeroCorrection.Location = new Point(145, 130);
        btnZeroCorrection.Name = "btnZeroCorrection";
        btnZeroCorrection.Size = new Size(125, 25);
        btnZeroCorrection.TabIndex = 5;
        btnZeroCorrection.Text = "Back to zero";
        btnZeroCorrection.UseVisualStyleBackColor = true;
        btnZeroCorrection.Click += btnZeroCorrection_Click;
        // 
        // btnStopCorrection
        // 
        btnStopCorrection.Location = new Point(280, 130);
        btnStopCorrection.Name = "btnStopCorrection";
        btnStopCorrection.Size = new Size(125, 25);
        btnStopCorrection.TabIndex = 6;
        btnStopCorrection.Text = "Stop";
        btnStopCorrection.UseVisualStyleBackColor = true;
        btnStopCorrection.Click += btnStopCorrection_Click;
        // 
        // lblCorrectionHint
        // 
        lblCorrectionHint.ForeColor = SystemColors.GrayText;
        lblCorrectionHint.Location = new Point(6, 184);
        lblCorrectionHint.Name = "lblCorrectionHint";
        lblCorrectionHint.Size = new Size(568, 84);
        lblCorrectionHint.TabIndex = 1;
        lblCorrectionHint.Text = "The robot runs the path of its RAPID program, and the controller corrects it with the values of the PC, for example the ones measured by a seam tracker. y is perpendicular to the path. Check the direction with a small value first.\r\nClick Start before the RAPID program: the controller needs a first correction, 0 here, when it reaches EGMMoveL. The module needs an External Motion Interface Data named pathCorr, with Level set to Path.";
        // 
        // tabRapidData
        // 
        tabRapidData.Controls.Add(grpRapidSend);
        tabRapidData.Controls.Add(grpRapidReceive);
        tabRapidData.Controls.Add(lblRapidHint);
        tabRapidData.AutoScroll = true;
        tabRapidData.Location = new Point(4, 24);
        tabRapidData.Name = "tabRapidData";
        tabRapidData.Padding = new Padding(3);
        tabRapidData.Size = new Size(582, 276);
        tabRapidData.TabIndex = 6;
        tabRapidData.Text = "RAPID data";
        tabRapidData.UseVisualStyleBackColor = true;
        // 
        // grpRapidSend
        // 
        grpRapidSend.Controls.Add(lblRapidValue1);
        grpRapidSend.Controls.Add(numRapidValue1);
        grpRapidSend.Controls.Add(lblRapidValue2);
        grpRapidSend.Controls.Add(numRapidValue2);
        grpRapidSend.Controls.Add(lblRapidValue3);
        grpRapidSend.Controls.Add(numRapidValue3);
        grpRapidSend.Controls.Add(btnSendRapidData);
        grpRapidSend.Controls.Add(chkRapidSignal);
        grpRapidSend.Controls.Add(btnSendRapidSignal);
        grpRapidSend.Controls.Add(btnClearRapidData);
        grpRapidSend.Location = new Point(6, 6);
        grpRapidSend.Name = "grpRapidSend";
        grpRapidSend.Size = new Size(280, 206);
        grpRapidSend.TabIndex = 0;
        grpRapidSend.TabStop = false;
        grpRapidSend.Text = "Values sent to RAPID";
        // 
        // lblRapidValue1
        // 
        lblRapidValue1.AutoSize = true;
        lblRapidValue1.Location = new Point(10, 27);
        lblRapidValue1.Name = "lblRapidValue1";
        lblRapidValue1.Size = new Size(43, 15);
        lblRapidValue1.TabIndex = 0;
        lblRapidValue1.Text = "Value 1";
        // 
        // numRapidValue1
        // 
        numRapidValue1.DecimalPlaces = 3;
        numRapidValue1.Location = new Point(130, 23);
        numRapidValue1.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numRapidValue1.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
        numRapidValue1.Name = "numRapidValue1";
        numRapidValue1.Size = new Size(140, 23);
        numRapidValue1.TabIndex = 1;
        numRapidValue1.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // lblRapidValue2
        // 
        lblRapidValue2.AutoSize = true;
        lblRapidValue2.Location = new Point(10, 56);
        lblRapidValue2.Name = "lblRapidValue2";
        lblRapidValue2.Size = new Size(43, 15);
        lblRapidValue2.TabIndex = 2;
        lblRapidValue2.Text = "Value 2";
        // 
        // numRapidValue2
        // 
        numRapidValue2.DecimalPlaces = 3;
        numRapidValue2.Location = new Point(130, 52);
        numRapidValue2.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numRapidValue2.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
        numRapidValue2.Name = "numRapidValue2";
        numRapidValue2.Size = new Size(140, 23);
        numRapidValue2.TabIndex = 3;
        numRapidValue2.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // lblRapidValue3
        // 
        lblRapidValue3.AutoSize = true;
        lblRapidValue3.Location = new Point(10, 85);
        lblRapidValue3.Name = "lblRapidValue3";
        lblRapidValue3.Size = new Size(43, 15);
        lblRapidValue3.TabIndex = 4;
        lblRapidValue3.Text = "Value 3";
        // 
        // numRapidValue3
        // 
        numRapidValue3.DecimalPlaces = 3;
        numRapidValue3.Location = new Point(130, 81);
        numRapidValue3.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numRapidValue3.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
        numRapidValue3.Name = "numRapidValue3";
        numRapidValue3.Size = new Size(140, 23);
        numRapidValue3.TabIndex = 5;
        numRapidValue3.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // btnSendRapidData
        // 
        btnSendRapidData.Location = new Point(10, 112);
        btnSendRapidData.Name = "btnSendRapidData";
        btnSendRapidData.Size = new Size(260, 25);
        btnSendRapidData.TabIndex = 6;
        btnSendRapidData.Text = "Send the values";
        btnSendRapidData.UseVisualStyleBackColor = true;
        btnSendRapidData.Click += btnSendRapidData_Click;
        // 
        // chkRapidSignal
        // 
        chkRapidSignal.AutoSize = true;
        chkRapidSignal.Location = new Point(10, 146);
        chkRapidSignal.Name = "chkRapidSignal";
        chkRapidSignal.Size = new Size(55, 19);
        chkRapidSignal.TabIndex = 7;
        chkRapidSignal.Text = "Signal";
        chkRapidSignal.UseVisualStyleBackColor = true;
        // 
        // btnSendRapidSignal
        // 
        btnSendRapidSignal.Location = new Point(130, 142);
        btnSendRapidSignal.Name = "btnSendRapidSignal";
        btnSendRapidSignal.Size = new Size(140, 25);
        btnSendRapidSignal.TabIndex = 8;
        btnSendRapidSignal.Text = "Send the signal";
        btnSendRapidSignal.UseVisualStyleBackColor = true;
        btnSendRapidSignal.Click += btnSendRapidSignal_Click;
        // 
        // btnClearRapidData
        // 
        btnClearRapidData.Location = new Point(10, 172);
        btnClearRapidData.Name = "btnClearRapidData";
        btnClearRapidData.Size = new Size(260, 25);
        btnClearRapidData.TabIndex = 9;
        btnClearRapidData.Text = "Stop sending";
        btnClearRapidData.UseVisualStyleBackColor = true;
        btnClearRapidData.Click += btnClearRapidData_Click;
        // 
        // grpRapidReceive
        // 
        grpRapidReceive.Controls.Add(txtRapidReceived);
        grpRapidReceive.Location = new Point(294, 6);
        grpRapidReceive.Name = "grpRapidReceive";
        grpRapidReceive.Size = new Size(280, 206);
        grpRapidReceive.TabIndex = 1;
        grpRapidReceive.TabStop = false;
        grpRapidReceive.Text = "Values received from RAPID";
        // 
        // txtRapidReceived
        // 
        txtRapidReceived.Location = new Point(10, 23);
        txtRapidReceived.Multiline = true;
        txtRapidReceived.Name = "txtRapidReceived";
        txtRapidReceived.ReadOnly = true;
        txtRapidReceived.ScrollBars = ScrollBars.Vertical;
        txtRapidReceived.Size = new Size(260, 174);
        txtRapidReceived.TabIndex = 0;
        // 
        // lblRapidHint
        // 
        lblRapidHint.ForeColor = SystemColors.GrayText;
        lblRapidHint.Location = new Point(6, 220);
        lblRapidHint.Name = "lblRapidHint";
        lblRapidHint.Size = new Size(568, 48);
        lblRapidHint.TabIndex = 2;
        lblRapidHint.Text = "Needs RobotWare 6.14 or 7.7, and a guidance. The values go to the array of \\DataFromSensor, and come from the array of \\DataToSensor, 40 values at most. In the module EgmRapidData, 1 in value 3 ends the guidance.";
        // 
        // txtRapidModule
        // 
        txtRapidModule.Dock = DockStyle.Fill;
        txtRapidModule.Font = new Font("Consolas", 9F);
        txtRapidModule.Location = new Point(0, 32);
        txtRapidModule.Multiline = true;
        txtRapidModule.Name = "txtRapidModule";
        txtRapidModule.ReadOnly = true;
        txtRapidModule.ScrollBars = ScrollBars.Both;
        txtRapidModule.Size = new Size(590, 196);
        txtRapidModule.TabIndex = 0;
        txtRapidModule.TabStop = false;
        txtRapidModule.WordWrap = false;
        // 
        // pnlRapidHeader
        // 
        pnlRapidHeader.Controls.Add(lblRapidModule);
        pnlRapidHeader.Controls.Add(cboRapidModule);
        pnlRapidHeader.Controls.Add(btnCopyRapidModule);
        pnlRapidHeader.Dock = DockStyle.Top;
        pnlRapidHeader.Location = new Point(0, 0);
        pnlRapidHeader.Name = "pnlRapidHeader";
        pnlRapidHeader.Size = new Size(590, 32);
        pnlRapidHeader.TabIndex = 1;
        // 
        // lblRapidModule
        // 
        lblRapidModule.AutoSize = true;
        lblRapidModule.Location = new Point(3, 9);
        lblRapidModule.Name = "lblRapidModule";
        lblRapidModule.Size = new Size(216, 15);
        lblRapidModule.TabIndex = 0;
        lblRapidModule.Text = "RAPID module to load on the controller";
        // 
        // cboRapidModule
        // 
        cboRapidModule.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRapidModule.FormattingEnabled = true;
        cboRapidModule.Location = new Point(228, 5);
        cboRapidModule.Name = "cboRapidModule";
        cboRapidModule.Size = new Size(170, 23);
        cboRapidModule.TabIndex = 1;
        cboRapidModule.SelectedIndexChanged += cboRapidModule_SelectedIndexChanged;
        // 
        // btnCopyRapidModule
        // 
        btnCopyRapidModule.Location = new Point(404, 4);
        btnCopyRapidModule.Name = "btnCopyRapidModule";
        btnCopyRapidModule.Size = new Size(90, 25);
        btnCopyRapidModule.TabIndex = 2;
        btnCopyRapidModule.Text = "Copy";
        btnCopyRapidModule.UseVisualStyleBackColor = true;
        btnCopyRapidModule.Click += btnCopyRapidModule_Click;
        // 
        // gridStatus
        // 
        gridStatus.DisabledItemForeColor = SystemColors.ControlText;
        gridStatus.Dock = DockStyle.Fill;
        gridStatus.HelpVisible = false;
        gridStatus.Location = new Point(0, 0);
        gridStatus.Name = "gridStatus";
        gridStatus.PropertySort = PropertySort.Categorized;
        gridStatus.Size = new Size(302, 511);
        gridStatus.TabIndex = 0;
        gridStatus.ToolbarVisible = false;
        // 
        // btnResetStatistics
        // 
        btnResetStatistics.Dock = DockStyle.Bottom;
        btnResetStatistics.Location = new Point(0, 511);
        btnResetStatistics.Name = "btnResetStatistics";
        btnResetStatistics.Size = new Size(302, 25);
        btnResetStatistics.TabIndex = 1;
        btnResetStatistics.Text = "Reset the statistics";
        btnResetStatistics.UseVisualStyleBackColor = true;
        btnResetStatistics.Click += btnResetStatistics_Click;
        // 
        // pnlLog
        // 
        pnlLog.Controls.Add(txtLog);
        pnlLog.Controls.Add(btnClearLog);
        pnlLog.Dock = DockStyle.Bottom;
        pnlLog.Location = new Point(0, 604);
        pnlLog.Name = "pnlLog";
        pnlLog.Size = new Size(896, 97);
        pnlLog.TabIndex = 2;
        // 
        // txtLog
        // 
        txtLog.BackColor = SystemColors.Control;
        txtLog.Dock = DockStyle.Fill;
        txtLog.Location = new Point(0, 0);
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.Size = new Size(896, 72);
        txtLog.TabIndex = 0;
        txtLog.TabStop = false;
        // 
        // btnClearLog
        // 
        btnClearLog.Dock = DockStyle.Bottom;
        btnClearLog.Location = new Point(0, 72);
        btnClearLog.Name = "btnClearLog";
        btnClearLog.Size = new Size(896, 25);
        btnClearLog.TabIndex = 1;
        btnClearLog.Text = "Clear log";
        btnClearLog.UseVisualStyleBackColor = true;
        btnClearLog.Click += btnClearLog_Click;
        // 
        // EgmControl
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(splitMain);
        Controls.Add(pnlConnection);
        Controls.Add(pnlLog);
        Name = "EgmControl";
        Size = new Size(896, 701);
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSessionTimeout).EndInit();
        pnlConnection.ResumeLayout(false);
        pnlConnection.PerformLayout();
        tabStart.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numJogAngle).EndInit();
        grpJogJoint.ResumeLayout(false);
        grpJogJoint.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numJogDistance).EndInit();
        grpJogPose.ResumeLayout(false);
        grpJogPose.PerformLayout();
        tabJog.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numSineAmplitude).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSinePeriod).EndInit();
        grpSine.ResumeLayout(false);
        grpSine.PerformLayout();
        tabSine.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numMoveAngle).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMoveSpeed).EndInit();
        grpJointMove.ResumeLayout(false);
        grpJointMove.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numShapeSize).EndInit();
        ((System.ComponentModel.ISupportInitialize)numShapeSpeed).EndInit();
        grpShapes.ResumeLayout(false);
        grpShapes.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkOverride).EndInit();
        grpQueue.ResumeLayout(false);
        grpQueue.PerformLayout();
        tabTrajectories.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picTrackingPad).EndInit();
        ((System.ComponentModel.ISupportInitialize)numTrackingSpeed).EndInit();
        tabTracking.ResumeLayout(false);
        tabTracking.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkCorrectionY).EndInit();
        ((System.ComponentModel.ISupportInitialize)trkCorrectionZ).EndInit();
        grpPathCorrection.ResumeLayout(false);
        grpPathCorrection.PerformLayout();
        tabPathCorrection.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numRapidValue1).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRapidValue2).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRapidValue3).EndInit();
        grpRapidSend.ResumeLayout(false);
        grpRapidSend.PerformLayout();
        grpRapidReceive.ResumeLayout(false);
        grpRapidReceive.PerformLayout();
        tabRapidData.ResumeLayout(false);
        tabUseCases.ResumeLayout(false);
        pnlRapidHeader.ResumeLayout(false);
        pnlRapidHeader.PerformLayout();
        splitLeft.Panel1.ResumeLayout(false);
        splitLeft.Panel2.ResumeLayout(false);
        splitLeft.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitLeft).EndInit();
        splitLeft.ResumeLayout(false);
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlLog.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlConnection;
    private Label lblAddress;
    private TextBox txtAddress;
    private Label lblPort;
    private NumericUpDown numPort;
    private Label lblSessionTimeout;
    private NumericUpDown numSessionTimeout;
    private Label lblIdleBehavior;
    private ComboBox cboIdleBehavior;
    private Button btnConnect;
    private Button btnDisconnect;
    private Label lblState;
    private CheckBox chkAllowMotion;
    private Button btnStopMotion;
    private SplitContainer splitMain;
    private SplitContainer splitLeft;
    private TabControl tabUseCases;
    private TabPage tabStart;
    private Label lblGuide;
    private TabPage tabJog;
    private GroupBox grpJogJoint;
    private Label lblJogAxis;
    private ComboBox cboJogAxis;
    private Label lblJogAngle;
    private NumericUpDown numJogAngle;
    private Button btnJogAxisMinus;
    private Button btnJogAxisPlus;
    private GroupBox grpJogPose;
    private Label lblJogDirection;
    private ComboBox cboJogDirection;
    private Label lblJogDistance;
    private NumericUpDown numJogDistance;
    private Button btnJogPoseMinus;
    private Button btnJogPosePlus;
    private Button btnReleaseTarget;
    private Label lblJogHint;
    private TabPage tabSine;
    private GroupBox grpSine;
    private Label lblSineAxis;
    private ComboBox cboSineAxis;
    private Label lblSineAmplitude;
    private NumericUpDown numSineAmplitude;
    private Label lblSinePeriod;
    private NumericUpDown numSinePeriod;
    private Label lblSineSpeed;
    private Button btnStartSine;
    private Button btnStopSine;
    private Label lblSineHint;
    private TabPage tabTrajectories;
    private GroupBox grpJointMove;
    private Label lblMoveAxis;
    private ComboBox cboMoveAxis;
    private Label lblMoveAngle;
    private NumericUpDown numMoveAngle;
    private Label lblMoveSpeed;
    private NumericUpDown numMoveSpeed;
    private Button btnMoveJoint;
    private GroupBox grpShapes;
    private Label lblShapeSize;
    private NumericUpDown numShapeSize;
    private Label lblShapeSpeed;
    private NumericUpDown numShapeSpeed;
    private Button btnMoveLine;
    private Button btnMoveCircle;
    private Button btnMoveRectangle;
    private Button btnMoveSequence;
    private GroupBox grpQueue;
    private Label lblQueue;
    private Label lblOverride;
    private TrackBar trkOverride;
    private Button btnPause;
    private Button btnResume;
    private Button btnAbort;
    private Label lblTrajectoryHint;
    private TabPage tabTracking;
    private PictureBox picTrackingPad;
    private Label lblTrackingFormat;
    private ComboBox cboTrackingFormat;
    private Label lblTrackingSpeed;
    private NumericUpDown numTrackingSpeed;
    private Button btnStartTracking;
    private Button btnStopTracking;
    private Label lblTrackingHint;
    private TabPage tabPathCorrection;
    private GroupBox grpPathCorrection;
    private Label lblCorrectionY;
    private TrackBar trkCorrectionY;
    private Label lblCorrectionZ;
    private TrackBar trkCorrectionZ;
    private Button btnStartCorrection;
    private Button btnZeroCorrection;
    private Button btnStopCorrection;
    private Label lblCorrectionHint;
    private TabPage tabRapidData;
    private GroupBox grpRapidSend;
    private Label lblRapidValue1;
    private NumericUpDown numRapidValue1;
    private Label lblRapidValue2;
    private NumericUpDown numRapidValue2;
    private Label lblRapidValue3;
    private NumericUpDown numRapidValue3;
    private Button btnSendRapidData;
    private CheckBox chkRapidSignal;
    private Button btnSendRapidSignal;
    private Button btnClearRapidData;
    private GroupBox grpRapidReceive;
    private TextBox txtRapidReceived;
    private Label lblRapidHint;
    private TextBox txtRapidModule;
    private Panel pnlRapidHeader;
    private Label lblRapidModule;
    private ComboBox cboRapidModule;
    private Button btnCopyRapidModule;
    private PropertyGrid gridStatus;
    private Button btnResetStatistics;
    private Panel pnlLog;
    private RichTextBox txtLog;
    private Button btnClearLog;
}
