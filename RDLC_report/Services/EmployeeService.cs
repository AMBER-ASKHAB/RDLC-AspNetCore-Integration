using RDLC_report.Models;

namespace RDLC_report.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly EmployeeRepository _repository;

        public EmployeeService(EmployeeRepository repository)
        {
            _repository = repository;
        }

        public List<Employee> GetEmployees(string department = null)
        {
            var employees = _repository.GetEmployees();

            if (string.IsNullOrWhiteSpace(department))
                return employees;

            return employees
                .Where(e => string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}