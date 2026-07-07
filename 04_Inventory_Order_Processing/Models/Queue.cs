using System;
using System.Collections.Generic;

public class Queue
{
    private List<Order> items;

    public Queue()
    {
        items = new List<Order>();
    }

    public void Enqueue(Order item)
    {
        items.Add(item);
    }

    public Order Dequeue()
    {
        if (IsEmpty())
            return null;

        Order item = items[0];
        items.RemoveAt(0);
        return item;
    }

    public Order Front()
    {
        if (IsEmpty())
            return null;

        return items[0];
    }

    public int Size()
    {
        return items.Count;
    }

    public void Display()
    {
        Console.WriteLine("Pending Orders");
        foreach (Order item in items)
        {
            Console.WriteLine(item);
        }
    }

    public bool IsEmpty()
    {
        return items.Count == 0;
    }
}