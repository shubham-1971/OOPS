using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _02_BankLedger.Exceptions;

namespace _02_BankLedger.Models
{
    public class Account
    {
        public string AccountNo { get; set; }

        // Private balance (equivalent to __balance in Python)
        private double balance;

        public Account(string accountNo, double balance)
        {
            AccountNo = accountNo;
            this.balance = balance;
        }

        public double GetBalance()
        {
            return balance;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new InvalidAmountError("Amount must be positive.");

            balance += amount;
            LogTransaction("Deposit", amount);
        }

        public virtual void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new InvalidAmountError("Amount must be positive.");

            if (amount > GetBalance())
                throw new InsufficientFundsError("Insufficient Balance.");

            balance -= amount;

            // Assuming this typo is unintentional in Python:
            // self.logtransaction(...)
            LogTransaction("Withdraw", amount);
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Balance : {GetBalance()}");
        }

        public void LogTransaction(string transactionType, double amount)
        {
            Transaction t = new Transaction(AccountNo, transactionType, amount);

            using (StreamWriter writer = new StreamWriter("transactions.txt", true))
            {
                writer.WriteLine(t.ToString());
            }
        }

        public virtual void ApplyMonthlyUpdate()
        {
            Console.WriteLine($"No monthly update for Account {AccountNo}");
        }

        // Protected method so child classes can modify private balance
        protected void SetBalance(double newBalance)
        {
            balance = newBalance;
        }
    }
}
