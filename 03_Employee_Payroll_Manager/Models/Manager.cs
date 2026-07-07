using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_Employee_Payroll_Manager.Models
{

    public class Manager : Employee
    {
        public string Department { get; set; }
        public int TeamSize { get; set; }
        public double BonusPercent { get; set; }

        public Manager(
            string name,
            string empId,
            double baseSalary,
            string department,
            int teamSize = 10,
            double bonusPercent = 20)
            : base(name, empId, baseSalary)
        {
            Department = department;
            TeamSize = teamSize;
            BonusPercent = bonusPercent;
        }

        public override double CalculateSalary()
        {
            double bonus = BaseSalary * BonusPercent / 100;
            return BaseSalary + bonus;
        }
    }
}
