using System;
using System.Collections.Generic;
using System.IO;
using _03_Employee_Payroll_Manager.Models;
namespace _03_Employee_Payroll_Manager.Services
{
    

    public static class PayrollProcessor
    {
        // Equivalent to Python's BASE_DIR
        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;

        public static void ProcessPayroll(List<Manager> employees)
        {
            Console.WriteLine("\nEmployees Before Sorting\n");

            foreach (Manager emp in employees)
            {
                Console.WriteLine(emp);
            }

            SortHelper.BubbleSort(employees);

            Console.WriteLine("\nEmployees After Sorting\n");

            foreach (Manager emp in employees)
            {
                Console.WriteLine(emp);
            }

            EmployeeUtils.DepartmentAverage(employees);

            string fileName = Path.Combine(BaseDirectory, "payslips.txt");

            FileHelper.WritePayslips(fileName, employees);

            Console.WriteLine("\nPayslips Generated Successfully.");
        }
    }
}
