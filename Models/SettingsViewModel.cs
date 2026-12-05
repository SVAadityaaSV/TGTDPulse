namespace TransportDashboard.Models;

public sealed class SettingsViewModel
{
    public string OfficerName { get; init; } = "Ananya Deshmukh";
    public string Email { get; init; } = "ananya.deshmukh@transport.maha.gov.in";
    public string DefaultMood { get; init; } = "Calm";
    public string DefaultChartType { get; init; } = "Bar Graph";
    public string ExportFormat { get; init; } = "Excel (.xlsx)";
    public bool DailyDigest { get; init; } = true;
    public bool VerificationAlerts { get; init; } = true;
    public bool PeerUpdates { get; init; }
}
