using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        ContactManager manager = new ContactManager();

        while (true)
        {
            Console.WriteLine("\n1. Add");
            Console.WriteLine("2. Load");
            Console.WriteLine("3. Display");
            Console.WriteLine("4. Search");
            Console.WriteLine("5. Duplicates");
            Console.WriteLine("6. Save");
            Console.WriteLine("7. Exit");

            Console.Write("Choice : ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Name : ");
                string name = Console.ReadLine();

                Console.Write("Phone : ");
                string phone = Console.ReadLine();

                Console.Write("Email : ");
                string email = Console.ReadLine();

                Console.Write("Category : ");
                string category = Console.ReadLine();

                manager.AddContact(
                    new Contact(name, phone, email, category)
                );
            }

            else if (choice == "2")
            {
                manager.LoadContacts();
            }

            else if (choice == "3")
            {
                manager.DisplayContacts();
            }

            else if (choice == "4")
            {
                Console.Write("Enter Name : ");
                string name = Console.ReadLine();

                Contact result = manager.BinarySearch(name);

                if (result != null)
                {
                    result.Display();
                }
                else
                {
                    Console.WriteLine("Not Found");
                }
            }

            else if (choice == "5")
            {
                List<Tuple<string, string, string>> duplicates =
                    manager.FindDuplicates();

                if (duplicates.Count > 0)
                {
                    foreach (Tuple<string, string, string> d in duplicates)
                    {
                        Console.WriteLine(
                            $"({d.Item1}, {d.Item2}, {d.Item3})");
                    }
                }
                else
                {
                    Console.WriteLine("No Duplicate Phone Numbers");
                }
            }

            else if (choice == "6")
            {
                manager.SaveContacts();
            }

            else if (choice == "7")
            {
                break;
            }

            else
            {
                Console.WriteLine("Invalid Choice");
            }
        }
    }
}