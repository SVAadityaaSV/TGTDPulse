using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class ServicesController : Controller
{
    public IActionResult Registration() => View(new RegistrationViewModel
    {
        NewRegistrations = 864, OwnershipTransfers = 412, FitnessCertificates = 286, HypothecationCases = 154,
        Queue =
        [
            new() { Applicant = "Aarav Motors", Reference = "REG-24816", Status = "Verification", Time = "09:42" },
            new() { Applicant = "Shree Logistics", Reference = "REG-24809", Status = "Documents ready", Time = "09:18" },
            new() { Applicant = "Neha Bhosale", Reference = "REG-24788", Status = "Awaiting review", Time = "Yesterday" }
        ]
    });

    public IActionResult License() => View(new LicenseViewModel
    {
        LearnerLicenses = 742, DrivingLicenses = 638, Renewals = 318, InternationalPermits = 84,
        Queue =
        [
            new() { Applicant = "Ishaan Shah", Reference = "DL-90312", Status = "Biometric check", Time = "10:04" },
            new() { Applicant = "Kavya Nair", Reference = "DL-90277", Status = "Ready to issue", Time = "09:36" },
            new() { Applicant = "Omkar Jadhav", Reference = "DL-90245", Status = "Awaiting review", Time = "Yesterday" }
        ]
    });
}
