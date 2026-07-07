using System;
using System.Collections.Generic;

public class Order
{
    public string CustomerName { get; set; }
    public List<(Product Product, int Quantity)> Products { get; set; }

    public Order(string customerName)
    {
        CustomerName = customerName;
        Products = new List<(Product, int)>();
    }

    public void AddProduct(Product product, int quantity)
    {
        Products.Add((product, quantity));
    }

    public override string ToString()
    {
        string result = $"Customer: {CustomerName}\n";

        foreach (var item in Products)
        {
            result += $"{item.Product.Name} x {item.Quantity}\n";
        }

        return result;
    }
}