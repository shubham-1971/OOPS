using System;
using System.Collections.Generic;
using System.IO;
namespace _02_BankLedger
{

    public static class Utils
    {
        public static List<string[]> ReadTransactions()
        {
            List<string[]> transactions = new List<string[]>();

            try
            {
                using (StreamReader reader = new StreamReader("transactions.txt"))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Trim().Split(',');
                        transactions.Add(data);
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No transactions found");
            }

            return transactions;
        }

        public static List<string[]> SortTransactions(List<string[]> transactions)
        {
            int n = transactions.Count;

            // Bubble Sort
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (Convert.ToDouble(transactions[j][2]) >
                        Convert.ToDouble(transactions[j + 1][2]))
                    {
                        string[] temp = transactions[j];
                        transactions[j] = transactions[j + 1];
                        transactions[j + 1] = temp;
                    }
                }
            }

            return transactions;
        }

        public static List<string[]> SearchTransactions(List<string[]> transactions, double amount)
        {
            List<string[]> result = new List<string[]>();

            foreach (string[] t in transactions)
            {
                if (Convert.ToDouble(t[2]) > amount)
                {
                    result.Add(t);
                }
            }

            return result;
        }

        public static void PrintStatement(List<string[]> transactions)
        {
            Console.WriteLine();
            Console.WriteLine("Account\tType\tAmount\tDate");
            Console.WriteLine(new string('_', 40));

            foreach (string[] t in transactions)
            {
                Console.WriteLine($"{t[0]}\t{t[1]}\t{t[2]}\t{t[3]}");
            }
        }
    }
}
