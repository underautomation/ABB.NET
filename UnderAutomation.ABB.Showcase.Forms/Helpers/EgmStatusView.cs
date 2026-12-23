using System.ComponentModel;
using System.Globalization;
using UnderAutomation.ABB.Common;
using UnderAutomation.ABB.Egm.Data;
using UnderAutomation.ABB.Egm.Internal;

// What the EGM page shows in its property grid. Every read of the grid takes the current values of the client.
public class EgmStatusView
{
    private const string ClientCategory = "Client";
    private const string RobotCategory = "Robot";
    private const string StatisticsCategory = "Statistics";

    private readonly EgmClientBase _client;
    private EgmFeedback? _feedback;
    private EgmStatistics _statistics;

    public EgmStatusView(EgmClientBase client)
    {
        _client = client;
        _statistics = client.Statistics;
        Update();
    }

    // Takes one snapshot, so that all the rows of the grid belong to the same cycle
    public void Update()
    {
        _feedback = _client.LastFeedback;
        _statistics = _client.Statistics;
    }

    #region Client
    [Category(ClientCategory), DisplayName("State")]
    public EgmState State => _client.State;

    [Category(ClientCategory), DisplayName("Active source")]
    public EgmSource ActiveSource => _client.ActiveSource;

    [Category(ClientCategory), DisplayName("Cycle time (ms)")]
    public string CycleTime => Milliseconds(_client.CycleTime);

    [Category(ClientCategory), DisplayName("Format")]
    public string Format => _client.HasActiveFormat ? _client.ActiveFormat.ToString() : "";

    [Category(ClientCategory), DisplayName("Queued motions")]
    public int QueuedMotions => _client.QueuedMotionCount;

    [Category(ClientCategory), DisplayName("Sessions")]
    public int Sessions => _client.SessionCount;
    #endregion

    #region Robot
    [Category(RobotCategory), DisplayName("Axes 1 to 3 (deg)")]
    public string Axes1To3 => Text(_feedback?.Joints?.RobotAxes, a => Join(a.Axis1, a.Axis2, a.Axis3));

    [Category(RobotCategory), DisplayName("Axes 4 to 6 (deg)")]
    public string Axes4To6 => Text(_feedback?.Joints?.RobotAxes, a => Join(a.Axis4, a.Axis5, a.Axis6));

    [Category(RobotCategory), DisplayName("X, Y, Z (mm)")]
    public string Position => Text(_feedback?.Pose, p => Join(p.X, p.Y, p.Z));

    [Category(RobotCategory), DisplayName("Orientation")]
    public string Orientation => Text(_feedback?.Pose?.Orientation, FormatQuaternion);

    [Category(RobotCategory), DisplayName("Motors")]
    public string Motors => $"{_feedback?.MotorsState}";

    [Category(RobotCategory), DisplayName("EGM motion")]
    public string Motion => $"{_feedback?.MotionState}";

    [Category(RobotCategory), DisplayName("RAPID program")]
    public string Rapid => $"{_feedback?.RapidState}";

    [Category(RobotCategory), DisplayName("Converged")]
    public string Converged => $"{_feedback?.IsConverged}";

    [Category(RobotCategory), DisplayName("Utilization (%)")]
    public string Utilization => Format1(_feedback?.UtilizationRate);
    #endregion

    #region Statistics
    [Category(StatisticsCategory), DisplayName("Received")]
    public long Received => _statistics.ReceivedCount;

    [Category(StatisticsCategory), DisplayName("Sent")]
    public long Sent => _statistics.SentCount;

    [Category(StatisticsCategory), DisplayName("Lost")]
    public long Lost => _statistics.LostCount;

    [Category(StatisticsCategory), DisplayName("Refused senders")]
    public long RefusedMessages => _statistics.RefusedMessageCount;

    [Category(StatisticsCategory), DisplayName("Late cycles")]
    public long LateCycles => _statistics.LateCycleCount;

    [Category(StatisticsCategory), DisplayName("Refused references")]
    public long RefusedReferences => _statistics.RefusedReferenceCount;

    [Category(StatisticsCategory), DisplayName("Mean interval (ms)")]
    public string MeanInterval => Milliseconds(_statistics.MeanReceiveInterval);

    [Category(StatisticsCategory), DisplayName("Jitter (ms)")]
    public string Jitter => Milliseconds(_statistics.ReceiveIntervalDeviation);

    [Category(StatisticsCategory), DisplayName("Longest answer (ms)")]
    public string LongestAnswer => Milliseconds(_statistics.MaxProcessingTime);
    #endregion

    #region Formatting
    private static string Text<T>(T? value, Func<T, string> format) where T : class => value == null ? "" : format(value);

    private static string Join(double a, double b, double c)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0:0.00}, {1:0.00}, {2:0.00}", Round(a), Round(b), Round(c));
    }

    // The sum turns a negative zero into 0
    private static double Round(double value) => Math.Round(value, 2) + 0.0;

    private static string FormatQuaternion(Quaternion q)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0:0.000}, {1:0.000}, {2:0.000}, {3:0.000}", q.Q1, q.Q2, q.Q3, q.Q4);
    }

    private static string Milliseconds(double seconds) => (seconds * 1000).ToString("0.00", CultureInfo.InvariantCulture);

    private static string Format1(double? value) => value?.ToString("0.0", CultureInfo.InvariantCulture) ?? "";
    #endregion
}
