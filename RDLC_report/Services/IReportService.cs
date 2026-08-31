namespace RDLC_report.Services
{
    public interface IReportService
    {
        byte[] GenerateEmployeeReport(string department = null);
    }
}