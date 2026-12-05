using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class FeesController : Controller
{
    public IActionResult Index() => View(new FeesViewModel
    {
        ApplicationFees = 485200m,
        ServiceFees = 326800m,
        CardFees = 184500m,
        Receipts =
        [
            new() { Reference = "RCPT-38421", Description = "Registration application", Amount = 850m, Time = "10:42" },
            new() { Reference = "RCPT-38420", Description = "License renewal", Amount = 450m, Time = "10:17" },
            new() { Reference = "RCPT-38419", Description = "Fitness certificate", Amount = 600m, Time = "09:58" },
            new() { Reference = "RCPT-38418", Description = "Smart card issue", Amount = 200m, Time = "09:41" }
        ]
    });
}
