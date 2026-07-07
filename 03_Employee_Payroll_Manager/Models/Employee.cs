using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_Employee_Payroll_Manager.Models
{
    public class Employee
    {
        public string Name { get; set; }
        public string EmpId { get; set; }
        public double BaseSalary { get; set; }

        public Employee(string name, string empId, double baseSalary)
        {
            Name = name;
            EmpId = empId;
            BaseSalary = baseSalary;
        }

        public virtual double CalculateSalary()
        {
            return BaseSalary;
        }

        public override string ToString()
        {
            return $"{EmpId} - {Name} - {CalculateSalary():F2}";
        }
    }
}
