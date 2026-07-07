using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_BankLedger.Exceptions
{
    public class InsufficientFundsError : Exception
    {
        public InsufficientFundsError()
            : base("Balance is insufficient.")
        {
        }

        public InsufficientFundsError(string message)
            : base(message)
        {
        }
    }
}
