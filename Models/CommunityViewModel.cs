namespace TransportDashboard.Models;

public sealed class CommunityViewModel
{
    public int VerifiedThisWeek { get; init; }
    public int PeerAcknowledgements { get; init; }
    public IReadOnlyList<CommunityItemViewModel> Items { get; init; } = [];
}

public sealed class CommunityItemViewModel
{
    public string Officer { get; init; } = string.Empty;
    public string Initials { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public string Time { get; init; } = string.Empty;
    public string Accent { get; init; } = "sage";
}
