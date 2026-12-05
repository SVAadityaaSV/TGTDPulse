using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class TaxController : Controller
{
    public IActionResult GreenTax() => View("Index", BuildTax("Green Tax", 684500m, 82600m, 2108));
    public IActionResult QuarterlyTax() => View("Index", BuildTax("Quarterly Tax", 1289200m, 154300m, 3846));
    public IActionResult LifeTax() => View("Index", BuildTax("Life Tax", 2074600m, 218900m, 5982));

    public IActionResult RoadSafetyCess()
    {
        return View(new TaxViewModel
        {
            TaxType = "Road Safety CESS",
            TotalCollected = 482600m,
            PendingAmount = 32600m,
            Transactions = 1864,
            Districts = BuildDistricts()
        });
    }

    private static TaxViewModel BuildTax(string type, decimal total, decimal pending, int transactions) => new()
    {
        TaxType = type,
        TotalCollected = total,
        PendingAmount = pending,
        Transactions = transactions,
        Districts = BuildDistricts()
    };

    private static IReadOnlyList<TaxDistrictViewModel> BuildDistricts() =>
    [
        new() { District = "Pune", Vehicles = 1248, Collected = 284500m, Pending = 18400m, Compliance = 98.2m },
        new() { District = "Pimpri-Chinchwad", Vehicles = 982, Collected = 216800m, Pending = 12600m, Compliance = 96.8m },
        new() { District = "Satara", Vehicles = 644, Collected = 124300m, Pending = 9400m, Compliance = 94.7m },
        new() { District = "Solapur", Vehicles = 528, Collected = 98600m, Pending = 7600m, Compliance = 93.6m },
        new() { District = "Kolhapur", Vehicles = 476, Collected = 84600m, Pending = 5100m, Compliance = 95.1m },
        new() { District = "Sangli", Vehicles = 394, Collected = 72300m, Pending = 4300m, Compliance = 92.8m }
    ];
}
