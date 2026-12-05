namespace TransportDashboard.Models;

public sealed class TaxViewModel
{
    public string TaxType { get; init; } = "Green Tax";
    public decimal TotalCollected { get; init; }
    public decimal PendingAmount { get; init; }
    public int Transactions { get; init; }
    public IReadOnlyList<TaxDistrictViewModel> Districts { get; init; } = [];
}

public sealed class TaxDistrictViewModel
{
    public string District { get; init; } = string.Empty;
    public int Vehicles { get; init; }
    public decimal Collected { get; init; }
    public decimal Pending { get; init; }
    public decimal Compliance { get; init; }
}
