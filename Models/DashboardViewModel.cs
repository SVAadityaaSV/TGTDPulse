namespace TransportDashboard.Models;

public sealed class DashboardViewModel
{
    public string OfficerName { get; init; } = "Ananya Deshmukh";
    public string Region { get; init; } = "RTO Maharashtra · MH-12";
    public decimal CollectedAmount { get; init; }
    public decimal TrendPercentage { get; init; }
    public string SelectedMood { get; init; } = "Calm";
    public string SelectedChartType { get; init; } = "bar";
    public IReadOnlyList<RevenueMetricViewModel> Metrics { get; init; } = [];
    public IReadOnlyList<ChartPointViewModel> ChartPoints { get; init; } = [];
}

public sealed class RevenueMetricViewModel
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public int Progress { get; init; }
    public string Accent { get; init; } = "sage";
    public string Icon { get; init; } = "payments";
}

public sealed class ChartPointViewModel
{
    public string Label { get; init; } = string.Empty;
    public decimal Value { get; init; }
}
