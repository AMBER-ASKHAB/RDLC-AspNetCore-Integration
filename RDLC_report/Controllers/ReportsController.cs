using Microsoft.AspNetCore.Mvc;
using Microsoft.Reporting.NETCore;
using RDLC_report.Models;

namespace RDLC_report.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult ExportMyReportPdf(string dept)
        {
            // register encoding (needed on some environments) //Done in program.cs
            //System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            // Fetch data
            var repo = new EmployeeRepository();
            List<Employee> employees = repo.GetEmployees();

            // Filter by department
            if (!string.IsNullOrEmpty(dept))
                employees = employees.FindAll(emp => string.Equals(emp.Department, dept, StringComparison.OrdinalIgnoreCase));

            string rdlcFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "EmployeeReport.rdlc");
            if (!System.IO.File.Exists(rdlcFilePath))
                return Content($"Report file not found: {rdlcFilePath}");   

            // Configure LocalReport
            LocalReport report = new LocalReport();
            using (var fs = System.IO.File.OpenRead(rdlcFilePath))
            {
                report.LoadReportDefinition(fs);
            }

            // dataset name must match RDLC
            ReportDataSource rds = new ReportDataSource("DataSetEmployee", employees);
            report.DataSources.Add(rds);

            // (Optional) Parameters:
            report.SetParameters(new ReportParameter("MyParamName", "Sudipto: " + DateTime.Now));

            // Render PDF
            byte[] pdfBytes = report.Render("PDF");

            return File(pdfBytes, "application/pdf", $"My-Report-{DateTime.Now}.pdf");
        }
    }
}
