using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dummy
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        
    }
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public int EmployeeID { get; set; }

        public double salary { get; set; }
        public override string ToString()
        {
            return $"Employee ID: {EmployeeID},Age : {Age}, Name: {Name}, Age: {Age}, Department: {Department}, Salary: {salary}";
        }

    }
}
