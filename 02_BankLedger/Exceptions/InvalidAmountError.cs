using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_BankLedger.Exceptions
{
    public class InvalidAmountError : Exception
    {
        public InvalidAmountError()
            : base("Amount is invalid.")
        {
        }

        public InvalidAmountError(string message)
            : base(message)
        {
        }
    }
}
