using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class InsightsController : Controller
{
    public IActionResult Index(string? period)
    {
        return View(new InsightsViewModel
        {
            SelectedPeriod = string.IsNullOrWhiteSpace(period) ? "This month" : period,
            VerificationAccuracy = 96.4m,
            VerifiedRecords = 12480,
            PendingRecords = 286,
            Points =
            [
                new() { Label = "Week 1", Value = 1960000m }, new() { Label = "Week 2", Value = 2240000m },
                new() { Label = "Week 3", Value = 2080000m }, new() { Label = "Week 4", Value = 2486750m }
            ]
        });
    }
}
