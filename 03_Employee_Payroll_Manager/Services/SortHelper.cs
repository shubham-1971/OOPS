using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using _03_Employee_Payroll_Manager.Models;

namespace _03_Employee_Payroll_Manager.Services
{

    public static class SortHelper
    {
        public static List<Manager> BubbleSort(List<Manager> employees)
        {
            int n = employees.Count;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (employees[j].CalculateSalary() >
                        employees[j + 1].CalculateSalary())
                    {
                        Manager temp = employees[j];
                        employees[j] = employees[j + 1];
                        employees[j + 1] = temp;
                    }
                }
            }

            return employees;
        }
    }
}
