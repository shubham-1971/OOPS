using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_BankLedger.Models
{
    public class Transaction
    {
        public string AccountNo { get; set; }
        public string TransactionType { get; set; }
        public double Amount { get; set; }
        public DateTime Time { get; set; }

        public Transaction(string accountNo, string transactionType, double amount)
        {
            AccountNo = accountNo;
            TransactionType = transactionType;
            Amount = amount;
            Time = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{AccountNo},{TransactionType},{Amount},{Time}";
        }
    }
}
