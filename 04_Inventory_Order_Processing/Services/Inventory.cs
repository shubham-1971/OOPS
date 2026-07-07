using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

public class Inventory
{
    private List<Product> products;
    string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");

    public Inventory()
    {
        products = new List<Product>();
    }

    public void LoadStock()
    {
        
        string filename = Path.Combine(BASE_ADD, "stock.txt");

        if (!File.Exists(filename))
        {
            Console.WriteLine("Stock file not found.");
            return;
        }

        foreach (string line in File.ReadAllLines(filename))
        {
            string[] data = line.Split(',');

            Product product = new Product(
                data[0],
                float.Parse(data[1]),
                int.Parse(data[2])
            );

            products.Add(product);
        }
    }

    public void DisplayProducts()
    {
        Console.WriteLine("Available Products\n");

        foreach (Product product in products)
        {
            Console.WriteLine(product);
        }
    }

    public Product FindProduct(string name)
    {
        foreach (Product product in products)
        {
            if (product.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return product;
            }
        }

        return null;
    }

    public void PlaceOrder(Stack undoStack, Queue shippingQueue)
    {
        Console.Write("Enter Customer Name: ");
        string customer = Console.ReadLine();

        Console.Write("Enter Product Name: ");
        string productName = Console.ReadLine();

        Console.Write("Enter Quantity: ");

        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Invalid Quantity");
            return;
        }

        Product product = FindProduct(productName);

        if (product == null)
        {
            Console.WriteLine("Product not found");
            return;
        }

        if (quantity > product.Quantity)
        {
            Console.WriteLine("Insufficient Stock");
            return;
        }

        product.Quantity -= quantity;

        Order order = new Order(customer);
        order.AddProduct(product, quantity);

        undoStack.Push(order);
        shippingQueue.Enqueue(order);

        
        string filename = Path.Combine(BASE_ADD, "orders.txt");

        float total = product.Price * quantity;

        File.AppendAllText(
            filename,
            $"{customer},{product.Name},{quantity},{total}{Environment.NewLine}"
        );

        Console.WriteLine("Order placed Successfully");
    }

    public void UndoLastOrder(Stack undoStack)
    {
        if (undoStack.IsEmpty())
        {
            Console.WriteLine("No Orders to undo");
            return;
        }

        Order lastOrder = undoStack.Pop();

        foreach (var item in lastOrder.Products)
        {
            item.Product.Quantity += item.Quantity;
        }

        Console.WriteLine("Last order undone Successfully");
    }

    public void ShipOrder(Queue shippingQueue)
    {
        if (shippingQueue.IsEmpty())
        {
            Console.WriteLine("No pending orders");
            return;
        }

        Order order = shippingQueue.Dequeue();

        Console.WriteLine($"\nOrder shipped for {order.CustomerName}");
        Console.WriteLine(order);
    }

    public void DisplayPendingOrders(Queue shippingQueue)
    {
        shippingQueue.Display();
    }

    public void LowStockAlert()
    {
        Console.WriteLine("\nLow Stock Products");

        bool found = false;

        foreach (Product product in products)
        {
            if (product.Quantity < 5)
            {
                Console.WriteLine(product);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No low stock products");
        }
    }

    public List<Product> MergeSort(List<Product> arr)
    {
        if (arr.Count <= 1)
            return arr;

        int mid = arr.Count / 2;

        List<Product> left = MergeSort(arr.GetRange(0, mid));
        List<Product> right = MergeSort(arr.GetRange(mid, arr.Count - mid));

        return Merge(left, right);
    }

    public List<Product> Merge(List<Product> left, List<Product> right)
    {
        List<Product> result = new List<Product>();

        int i = 0;
        int j = 0;

        while (i < left.Count && j < right.Count)
        {
            if (left[i].Price < right[j].Price)
            {
                result.Add(left[i]);
                i++;
            }
            else
            {
                result.Add(right[j]);
                j++;
            }
        }

        while (i < left.Count)
        {
            result.Add(left[i]);
            i++;
        }

        while (j < right.Count)
        {
            result.Add(right[j]);
            j++;
        }

        return result;
    }

    public (Product, Product, float)? ClosestProducts(float budget)
    {
        List<Product> sortedProducts = MergeSort(products);

        int left = 0;
        int right = sortedProducts.Count - 1;

        (Product, Product, float)? bestPair = null;
        float smallestDiff = float.MaxValue;

        while (left < right)
        {
            float total = sortedProducts[left].Price + sortedProducts[right].Price;

            float diff = Math.Abs(budget - total);

            if (diff < smallestDiff)
            {
                smallestDiff = diff;
                bestPair = (sortedProducts[left], sortedProducts[right], total);
            }

            if (total < budget)
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return bestPair;
    }
}