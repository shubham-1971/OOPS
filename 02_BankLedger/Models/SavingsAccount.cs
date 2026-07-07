using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_BankLedger.Models
{
    public class SavingsAccount : Account
    {
        public double InterestRate { get; set; }

        public SavingsAccount(string accountNo, double balance, double interestRate)
            : base(accountNo, balance)
        {
            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            double interest = GetBalance() * InterestRate / 100;
            Deposit(interest);
        }

        public override void ApplyMonthlyUpdate()
        {
            Console.WriteLine($"Applying interest to {AccountNo}");
            ApplyInterest();
        }
    }
}
