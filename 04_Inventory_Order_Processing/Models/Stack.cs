using System;
using System.Collections.Generic;

public class Stack
{
    private List<Order> items;

    public Stack()
    {
        items = new List<Order>();
    }

    public void Push(Order item)
    {
        items.Add(item);
    }

    public Order Pop()
    {
        if (IsEmpty())
            return null;

        Order item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return item;
    }

    public Order Peek()
    {
        if (IsEmpty())
            return null;

        return items[items.Count - 1];
    }

    public bool IsEmpty()
    {
        return items.Count == 0;
    }

    public void Display()
    {
        Console.WriteLine("Stack (Top to Bottom):");

        for (int i = items.Count - 1; i >= 0; i--)
        {
            Console.WriteLine(items[i]);
        }
    }
}