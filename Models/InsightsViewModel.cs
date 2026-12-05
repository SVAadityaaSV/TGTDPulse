namespace TransportDashboard.Models;

public sealed class InsightsViewModel
{
    public string SelectedPeriod { get; init; } = "This month";
    public decimal VerificationAccuracy { get; init; }
    public int VerifiedRecords { get; init; }
    public int PendingRecords { get; init; }
    public IReadOnlyList<ChartPointViewModel> Points { get; init; } = [];
}
