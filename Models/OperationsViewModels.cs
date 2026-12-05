namespace TransportDashboard.Models;

public sealed class RegistrationViewModel
{
    public int NewRegistrations { get; init; }
    public int OwnershipTransfers { get; init; }
    public int FitnessCertificates { get; init; }
    public int HypothecationCases { get; init; }
    public IReadOnlyList<QueueItemViewModel> Queue { get; init; } = [];
}

public sealed class LicenseViewModel
{
    public int LearnerLicenses { get; init; }
    public int DrivingLicenses { get; init; }
    public int Renewals { get; init; }
    public int InternationalPermits { get; init; }
    public IReadOnlyList<QueueItemViewModel> Queue { get; init; } = [];
}

public sealed class QueueItemViewModel
{
    public string Applicant { get; init; } = string.Empty;
    public string Reference { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Time { get; init; } = string.Empty;
}

public sealed class CheckReportsViewModel
{
    public int InspectionsToday { get; init; }
    public int CompliantVehicles { get; init; }
    public int FlaggedVehicles { get; init; }
    public IReadOnlyList<InspectionViewModel> Inspections { get; init; } = [];
}

public sealed class InspectionViewModel
{
    public string Checkpost { get; init; } = string.Empty;
    public string Vehicle { get; init; } = string.Empty;
    public string Permit { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Time { get; init; } = string.Empty;
}

public sealed class FeesViewModel
{
    public decimal ApplicationFees { get; init; }
    public decimal ServiceFees { get; init; }
    public decimal CardFees { get; init; }
    public IReadOnlyList<ReceiptViewModel> Receipts { get; init; } = [];
}

public sealed class ReceiptViewModel
{
    public string Reference { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Time { get; init; } = string.Empty;
}
