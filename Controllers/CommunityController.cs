using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class CommunityController : Controller
{
    public IActionResult Index()
    {
        return View(new CommunityViewModel
        {
            VerifiedThisWeek = 12480,
            PeerAcknowledgements = 38,
            Items =
            [
                new() { Officer = "Rohan Kulkarni", Initials = "RK", Action = "completed a verification milestone", Detail = "2,000 permit records checked at Pimpri", Time = "12 min ago", Accent = "blue" },
                new() { Officer = "Meera Joshi", Initials = "MJ", Action = "shared a field note", Detail = "A thoughtful way to reduce queue time at Hadapsar", Time = "48 min ago", Accent = "sage" },
                new() { Officer = "Vikram Patil", Initials = "VP", Action = "received peer appreciation", Detail = "For consistent accuracy in weekly tax reconciliation", Time = "2 hrs ago", Accent = "peach" },
                new() { Officer = "Sana Sheikh", Initials = "SS", Action = "completed a verification milestone", Detail = "1,500 registration applications verified", Time = "Yesterday", Accent = "lavender" }
            ]
        });
    }
}
