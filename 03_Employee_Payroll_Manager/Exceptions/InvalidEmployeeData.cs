using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_Employee_Payroll_Manager.Exceptions
{
    using System;

    public class InvalidEmployeeData : Exception
    {
        public InvalidEmployeeData()
            : base("Invalid employee data.")
        {
        }

        public InvalidEmployeeData(string message)
            : base(message)
        {
        }
    }
}
