using RDLC_report.Models;

namespace RDLC_report
{
    public class EmployeeRepository
    {
        private static List<Employee> employees = new List<Employee>();

        static EmployeeRepository()
        {
            employees = new List<Employee>
                {
                    new Employee { EmployeeID = 1, Name = "Alice Johnson", Department = "HR", Salary = 60000 },
                    new Employee { EmployeeID = 2, Name = "Bob Smith", Department = "IT", Salary = 80000 },
                    new Employee { EmployeeID = 3, Name = "Charlie Brown", Department = "Finance", Salary = 75000 },
                    new Employee { EmployeeID = 4, Name = "David Wilson", Department = "IT", Salary = 82000 },
                    new Employee { EmployeeID = 5, Name = "Emma Davis", Department = "Marketing", Salary = 70000 },
                    new Employee { EmployeeID = 6, Name = "Frank Miller", Department = "IT", Salary = 85000 },
                    new Employee { EmployeeID = 7, Name = "Grace Lee", Department = "HR", Salary = 62000 },
                    new Employee { EmployeeID = 8, Name = "Hannah Martin", Department = "Finance", Salary = 78000 },
                    new Employee { EmployeeID = 9, Name = "Ian Clark", Department = "Marketing", Salary = 71000 },
                    new Employee { EmployeeID = 10, Name = "Jane Lewis", Department = "Finance", Salary = 76000 }
                };

            //SqlDataAdapter da = new SqlDataAdapter("Select * From Employees", "server=(local)\\sqlexpress;database=Tanmoy;Trusted_Connection=Yes");

            //DataTable dt = new DataTable();
            //da.Fill(dt);            

            //foreach (DataRow row in dt.Rows)
            //{
            //    Employee emp = new Employee
            //    {
            //        EmpId = Convert.ToInt32(row["EmpId"]),
            //        Name = row["Name"].ToString(),
            //        Dept = row["Dept"].ToString(),
            //        Salary = Convert.ToDouble(row["Salary"])
            //    };
            //    employees.Add(emp);
            //}


        }

        public List<Employee> GetEmployees()
        {
            //connect to database
            return employees;
        }

        public int AddEmployee(Employee employee)
        {
            employee.EmployeeID = employees.Max(e => e.EmployeeID) + 1;

            employees.Add(employee);

            return employee.EmployeeID;
        }
    }
}
