using Microsoft.AspNetCore.Mvc;
using RDLC_report.Services;

namespace RDLC_report.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult ExportMyReportPdf(string dept)
        {
            var pdfBytes = _reportService.GenerateEmployeeReport(dept);

            var fileName = $"EmployeeReport-{DateTime.Now:yyyyMMdd-HHmmss}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}