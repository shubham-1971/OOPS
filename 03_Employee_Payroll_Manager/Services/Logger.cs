using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;
namespace _03_Employee_Payroll_Manager.Services
{
    

    public static class Logger
    {
        // Equivalent to Python's BASE_DIR
        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;

        public static void LogError(string message)
        {
            string fileName = Path.Combine(BaseDirectory, "errors.log");

            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine(message);
            }
        }
    }
}
