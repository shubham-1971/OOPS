using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Inventory_Order_Processing
{

    class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            inventory.LoadStock();

            Stack undoStack = new Stack();
            Queue shippingQueue = new Queue();

            while (true)
            {
                Console.WriteLine("\n===== INVENTORY SYSTEM =====");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Place Order");
                Console.WriteLine("3. Undo Last Order");
                Console.WriteLine("4. Ship Order");
                Console.WriteLine("5. View Pending Orders");
                Console.WriteLine("6. Low Stock Alert");
                Console.WriteLine("7. Find Products By Budget");
                Console.WriteLine("8. Exit");

                Console.Write("Enter Choice : ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        inventory.DisplayProducts();
                        break;

                    case "2":
                        inventory.PlaceOrder(undoStack, shippingQueue);
                        break;

                    case "3":
                        inventory.UndoLastOrder(undoStack);
                        break;

                    case "4":
                        inventory.ShipOrder(shippingQueue);
                        break;

                    case "5":
                        shippingQueue.Display();
                        break;

                    case "6":
                        inventory.LowStockAlert();
                        break;

                    case "7":
                        Console.Write("Enter Budget : ");

                        if (float.TryParse(Console.ReadLine(), out float budget))
                        {
                            var pair = inventory.ClosestProducts(budget);

                            if (pair != null)
                            {
                                Console.WriteLine("\nRecommended Products");

                                Console.WriteLine(pair.Value.Item1);
                                Console.WriteLine(pair.Value.Item2);
                                Console.WriteLine("Total = " + pair.Value.Item3);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Budget");
                        }
                        break;

                    case "8":
                        Console.WriteLine("Thank You");
                        return;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}
