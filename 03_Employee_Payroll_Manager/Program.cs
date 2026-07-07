using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using _03_Employee_Payroll_Manager.Models;
using _03_Employee_Payroll_Manager.Services;

class Program
{
    static void Main(string[] args)
    {
        Menu();
    }

    static void Menu()
    {
        List<Manager> employees = new List<Manager>();

        while (true)
        {
            Console.WriteLine("\n========== Employee Payroll ==========");
            Console.WriteLine("1. Load Employees");
            Console.WriteLine("2. Process Payroll");
            Console.WriteLine("3. Exit");

            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    {
                        string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");
                        string employeeFile= Path.Combine(BASE_ADD, "Employees.txt");

                        employees = FileHelper.ReadEmployees(employeeFile);

                        Console.WriteLine($"{employees.Count} Employees Loaded");
                        break;
                    }

                case "2":
                    {
                        if (employees.Count == 0)
                        {
                            Console.WriteLine("Load employee data first.");
                        }
                        else
                        {
                            PayrollProcessor.ProcessPayroll(employees);
                        }

                        break;
                    }

                case "3":
                    {
                        Console.WriteLine("Thank You");
                        return;
                    }

                default:
                    {
                        Console.WriteLine("Invalid Choice");
                        break;
                    }
            }
        }
    }
}