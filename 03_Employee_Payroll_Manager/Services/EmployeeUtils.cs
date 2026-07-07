using System;
using System.Collections.Generic;
using _03_Employee_Payroll_Manager.Models;
namespace _03_Employee_Payroll_Manager.Services
{
    

    public static class EmployeeUtils
    {
        public static void DepartmentAverage(List<Manager> employees)
        {
            Dictionary<string, double[]> dept = new Dictionary<string, double[]>();

            foreach (Manager emp in employees)
            {
                if (!dept.ContainsKey(emp.Department))
                {
                    // [0] = Total Salary, [1] = Employee Count
                    dept[emp.Department] = new double[] { 0, 0 };
                }

                dept[emp.Department][0] += emp.CalculateSalary();
                dept[emp.Department][1] += 1;
            }

            Console.WriteLine("\nDepartment Wise Average Salary\n");

            foreach (string d in dept.Keys)
            {
                double total = dept[d][0];
                double count = dept[d][1];

                Console.WriteLine($"{d} : {Math.Round(total / count, 2)}");
            }
        }
    }
}
