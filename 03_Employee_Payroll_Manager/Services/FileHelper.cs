using System;
using System.Collections.Generic;
using System.IO;
using _03_Employee_Payroll_Manager.Exceptions;
using _03_Employee_Payroll_Manager.Models;

namespace _03_Employee_Payroll_Manager.Services
{
    

    public static class FileHelper
    {
        public static List<Manager> ReadEmployees(string fileName)
        {
            List<Manager> employees = new List<Manager>();

            try
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    int lineNo = 0;

                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNo++;

                        line = line.Trim();

                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        try
                        {
                            string[] parts = line.Split(',');

                            if (parts.Length != 4)
                                throw new InvalidEmployeeData("Malformed row");

                            string name = parts[0];
                            int empId = Convert.ToInt32(parts[1]);
                            double salary = Convert.ToDouble(parts[2]);
                            string department = parts[3];

                            Manager emp = new Manager(name, empId.ToString(), salary, department);

                            employees.Add(emp);
                        }
                        catch (Exception ex)
                        {
                            Logger.LogError($"Line {lineNo}: {line} --> {ex.Message}");
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Employee file not found.");
            }

            return employees;
        }

        public static void WritePayslips(string fileName, List<Manager> employees)
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("------ PAYSLIPS ------");
                writer.WriteLine();

                foreach (Manager emp in employees)
                {
                    writer.WriteLine($"Employee   : {emp.Name}");
                    writer.WriteLine($"ID         : {emp.EmpId}");
                    writer.WriteLine($"Department : {emp.Department}");
                    writer.WriteLine($"Salary     : {emp.CalculateSalary():F2}");
                    writer.WriteLine("-----------------------------");
                }
            }
        }
    }
}
