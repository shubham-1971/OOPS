using System;
using System.Collections.Generic;
using _02_BankLedger.Models;
using _02_BankLedger;

namespace _02_BankLedger
{

    class Program
    {
        static Dictionary<string, Account> accounts = new Dictionary<string, Account>()
    {
        { "SB101", new SavingsAccount("SB101", 10000, 5) },
        { "CA201", new CurrentAccount("CA201", 5000, 3000) }
    };

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n========== BANK LEDGER ==========");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Show Balance");
                Console.WriteLine("4. Apply Monthly Update");
                Console.WriteLine("5. View Transaction Statement");
                Console.WriteLine("6. Sort Transactions by Amount");
                Console.WriteLine("7. Search Transactions Above Amount");
                Console.WriteLine("8. Exit");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        {
                            Account account = GetAccount();

                            if (account != null)
                            {
                                try
                                {
                                    Console.Write("Enter deposit amount: ");
                                    double amount = Convert.ToDouble(Console.ReadLine());

                                    account.Deposit(amount);
                                    Console.WriteLine("Deposit Successful");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            break;
                        }

                    case "2":
                        {
                            Account account = GetAccount();

                            if (account != null)
                            {
                                try
                                {
                                    Console.Write("Enter withdrawal amount: ");
                                    double amount = Convert.ToDouble(Console.ReadLine());

                                    account.Withdraw(amount);
                                    Console.WriteLine("Withdrawal Successful");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            break;
                        }

                    case "3":
                        {
                            Account account = GetAccount();

                            if (account != null)
                            {
                                account.ShowBalance();
                            }
                            break;
                        }

                    case "4":
                        {
                            Console.WriteLine("\nApplying Monthly Updates...\n");

                            foreach (Account account in accounts.Values)
                            {
                                account.ApplyMonthlyUpdate();
                            }

                            Console.WriteLine("Monthly Update Completed");
                            break;
                        }

                    case "5":
                        {
                            List<string[]> transactions = Utils.ReadTransactions();

                            if (transactions.Count > 0)
                            {
                                Utils.PrintStatement(transactions);
                            }

                            break;
                        }

                    case "6":
                        {
                            List<string[]> transactions = Utils.ReadTransactions();

                            if (transactions.Count > 0)
                            {
                                List<string[]> sortedTransactions =
                                    Utils.SortTransactions(transactions);

                                Utils.PrintStatement(sortedTransactions);
                            }

                            break;
                        }

                    case "7":
                        {
                            List<string[]> transactions = Utils.ReadTransactions();

                            if (transactions.Count > 0)
                            {
                                Console.Write("Enter minimum amount: ");
                                double amount = Convert.ToDouble(Console.ReadLine());

                                List<string[]> result =
                                    Utils.SearchTransactions(transactions, amount);

                                if (result.Count > 0)
                                {
                                    Utils.PrintStatement(result);
                                }
                                else
                                {
                                    Console.WriteLine("No transactions found.");
                                }
                            }

                            break;
                        }

                    case "8":
                        {
                            Console.WriteLine("Thank you for using Bank Ledger.");
                            return;
                        }

                    default:
                        {
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                        }
                }
            }
        }

        static Account GetAccount()
        {
            Console.Write("Enter Account Number: ");
            string accountNo = Console.ReadLine().Trim();

            if (!accounts.ContainsKey(accountNo))
            {
                Console.WriteLine("Account does not exist.");
                return null;
            }

            return accounts[accountNo];
        }
    }
}
