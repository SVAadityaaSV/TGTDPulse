using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class SettingsController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new SettingsViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(SettingsViewModel model)
    {
        TempData["SettingsMessage"] = "Your preferences have been saved.";
        return View(model);
    }
}
