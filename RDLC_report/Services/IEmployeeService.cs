using RDLC_report.Models;

namespace RDLC_report.Services
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees(string department = null);
    }
}