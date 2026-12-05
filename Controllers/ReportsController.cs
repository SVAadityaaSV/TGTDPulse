using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using TransportDashboard.Models;

namespace TransportDashboard.Controllers;

public sealed class ReportsController : Controller
{
    public IActionResult CheckReports() => View(new CheckReportsViewModel
    {
        InspectionsToday = 184,
        CompliantVehicles = 163,
        FlaggedVehicles = 21,
        Inspections =
        [
            new() { Checkpost = "Wakad", Vehicle = "MH 12 AB 4812", Permit = "Valid · Goods", Status = "Compliant", Time = "11:24" },
            new() { Checkpost = "Katraj", Vehicle = "MH 14 GT 0931", Permit = "Renewal due", Status = "Review needed", Time = "10:48" },
            new() { Checkpost = "Pimpri", Vehicle = "MH 12 KL 7720", Permit = "Valid · Passenger", Status = "Compliant", Time = "10:32" },
            new() { Checkpost = "Talegaon", Vehicle = "MH 11 PQ 6119", Permit = "Missing document", Status = "Flagged", Time = "09:56" }
        ]
    });

    public FileResult ExportExcel()
    {
        var csv = new StringBuilder();
        csv.AppendLine("Metric,Amount (INR)");
        csv.AppendLine("Total collected,2486750");
        csv.AppendLine("Application Fees,485200");
        csv.AppendLine("Service Fees,326800");
        csv.AppendLine("Tax Amount,916400");
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", $"transport-pulse-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    public FileResult ExportPdf()
    {
        var text = "Transport Pulse\nRegional revenue report\nTotal collected: INR 2,486,750\nGenerated: " + DateTime.UtcNow.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        var pdf = $"%PDF-1.4\n1 0 obj<< /Type /Catalog /Pages 2 0 R >>endobj\n2 0 obj<< /Type /Pages /Kids [3 0 R] /Count 1 >>endobj\n3 0 obj<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R >>endobj\n4 0 obj<< /Length {text.Length + 42} >>stream\nBT /F1 18 Tf 72 720 Td ({text.Replace("\n", ") Tj 0 -28 Td (")}) Tj ET\nendstream\nendobj\ntrailer<< /Root 1 0 R >>\n%%EOF";
        return File(Encoding.ASCII.GetBytes(pdf), "application/pdf", "transport-pulse-report.pdf");
    }
}
