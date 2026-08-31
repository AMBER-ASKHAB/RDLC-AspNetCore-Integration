using Microsoft.Reporting.NETCore;
using RDLC_report.Services;

namespace RDLC_report.Services
{
    public class ReportService : IReportService
    {
        private readonly IEmployeeService _employeeService;
        private readonly IWebHostEnvironment _environment;

        public ReportService(IEmployeeService employeeService, IWebHostEnvironment environment)
        {
            _employeeService = employeeService;
            _environment = environment;
        }

        public byte[] GenerateEmployeeReport(string department = null)
        {
            var employees = _employeeService.GetEmployees(department);

            var reportPath = Path.Combine(_environment.ContentRootPath, "Reports", "EmployeeReport.rdlc");

            if (!File.Exists(reportPath))
                throw new FileNotFoundException("Report definition not found.", reportPath);

            var report = new LocalReport();
            using (var stream = File.OpenRead(reportPath))
            {
                report.LoadReportDefinition(stream);
            }

            report.DataSources.Add(new ReportDataSource("DataSetEmployee", employees));
            report.SetParameters(new ReportParameter("MyParamName", $"Generated {DateTime.Now:dd MMM yyyy HH:mm}"));

            return report.Render("PDF");
        }
    }
}