using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_BankLedger.Exceptions;


namespace _02_BankLedger.Models
{
    public class CurrentAccount : Account
    {
        public double OverdraftLimit { get; set; }

        public CurrentAccount(string accountNo, double balance, double overdraftLimit)
            : base(accountNo, balance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new InvalidAmountError("Amount must be positive.");

            double available = GetBalance() + OverdraftLimit;

            if (amount > available)
                throw new InsufficientFundsError("Overdraft Limit Exceeded");

            double balance = GetBalance();
            double newBalance = balance - amount;

            SetBalance(newBalance);

            LogTransaction("Withdraw", amount);
        }

        public override void ApplyMonthlyUpdate()
        {
            Console.WriteLine($"Current Account {AccountNo} monthly update");
        }
    }
}
