using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View(new DashboardViewModel
        {
            CollectedAmount = 2486750m,
            TrendPercentage = 12.8m,
            Metrics =
            [
                new() { Title = "Application Fees", Subtitle = "1,248 applications", Amount = 485200m, Progress = 72, Accent = "blue", Icon = "description" },
                new() { Title = "Service Fees", Subtitle = "834 services", Amount = 326800m, Progress = 58, Accent = "sage", Icon = "support_agent" },
                new() { Title = "Card Fees", Subtitle = "612 cards issued", Amount = 184500m, Progress = 44, Accent = "lavender", Icon = "badge" },
                new() { Title = "Tax Amount", Subtitle = "2,108 paid records", Amount = 916400m, Progress = 81, Accent = "peach", Icon = "account_balance" },
                new() { Title = "Tax Arrears Amount", Subtitle = "146 follow-ups", Amount = 128650m, Progress = 31, Accent = "rose", Icon = "pending_actions" },
                new() { Title = "Penalty Amount", Subtitle = "328 resolved cases", Amount = 207800m, Progress = 52, Accent = "gold", Icon = "gavel" },
                new() { Title = "Penalty Arrears Amount", Subtitle = "74 open cases", Amount = 54200m, Progress = 18, Accent = "mint", Icon = "schedule" },
                new() { Title = "Compounding Fees", Subtitle = "92 compounded cases", Amount = 16200m, Progress = 26, Accent = "slate", Icon = "calculate" }
            ],
            ChartPoints =
            [
                new() { Label = "Mon", Value = 280000m }, new() { Label = "Tue", Value = 410000m },
                new() { Label = "Wed", Value = 335000m }, new() { Label = "Thu", Value = 520000m },
                new() { Label = "Fri", Value = 465000m }, new() { Label = "Sat", Value = 298000m },
                new() { Label = "Sun", Value = 178000m }
            ]
        });
    }
}
