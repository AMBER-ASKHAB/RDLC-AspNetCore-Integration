namespace RDLC_report.Models
{
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public int EmployeeID { get; set; }

        public double Salary { get; set; }
        public override string ToString()
        {
            return $"Employee ID: {EmployeeID}, Name: {Name}, Age: {Age}, Department: {Department}, Salary: {Salary}";
        }

    }
}
