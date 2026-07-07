using System;
using System.Collections.Generic;
using System.IO;

public class TicketManager
{
    public List<Ticket> Tickets { get; set; }

    public TicketManager()
    {
        Tickets = new List<Ticket>();
    }

    public void AddTicket(Ticket ticket)
    {
        Tickets.Add(ticket);
        SaveTickets();
    }

    public bool UpdateStatus(string ticketId, string newStatus)
    {
        foreach (Ticket ticket in Tickets)
        {
            if (ticket.TicketId == ticketId)
            {
                ticket.Status = newStatus;
                SaveTickets();
                return true;
            }
        }

        return false;
    }

    public bool CloseTicket(string ticketId)
    {
        foreach (Ticket ticket in Tickets)
        {
            if (ticket.TicketId == ticketId)
            {
                ticket.Status = "Done";
                SaveTickets();
                return true;
            }
        }

        return false;
    }

    public void SortByPriority()
    {
        Dictionary<string, int> priorityRank = new Dictionary<string, int>()
        {
            { "High", 3 },
            { "Medium", 2 },
            { "Low", 1 }
        };

        int n = Tickets.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                int first = priorityRank[Tickets[j].Priority];
                int second = priorityRank[Tickets[j + 1].Priority];

                if (first < second)
                {
                    Ticket temp = Tickets[j];
                    Tickets[j] = Tickets[j + 1];
                    Tickets[j + 1] = temp;
                }
            }
        }
    }

    public void SaveTickets()
    {
        
        string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");

        string fileName = Path.Combine(BASE_ADD, "tickets.txt");

        using (StreamWriter writer = new StreamWriter(fileName))
        {
            foreach (Ticket ticket in Tickets)
            {
                string line = "";

                if (ticket is BugTicket bug)
                {
                    line = $"Bug,{bug.TicketId},{bug.Title},{bug.Priority},{bug.Status},{bug.Severity}";
                }
                else if (ticket is FeatureTicket feature)
                {
                    line = $"Feature,{feature.TicketId},{feature.Title},{feature.Priority},{feature.Status},{feature.Effort}";
                }

                writer.WriteLine(line);
            }
        }
    }

    public void LoadTickets()
    {
        Tickets.Clear();

        try
        {
            string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");

            string fileName = Path.Combine(BASE_ADD, "tickets.txt");

            foreach (string line in File.ReadAllLines(fileName))
            {
                string[] data = line.Split(',');

                if (data[0] == "Bug")
                {
                    BugTicket ticket = new BugTicket(
                        data[1],
                        data[2],
                        data[3],
                        data[4],
                        data[5]);

                    Tickets.Add(ticket);
                }
                else if (data[0] == "Feature")
                {
                    FeatureTicket ticket = new FeatureTicket(
                        data[1],
                        data[2],
                        data[3],
                        data[4],
                        int.Parse(data[5]));

                    Tickets.Add(ticket);
                }
            }
        }
        catch (FileNotFoundException)
        {
            // Same as Python: pass
        }
    }

    public void DisplayKanban()
    {
        Console.WriteLine("\n===== TO DO =====");

        foreach (Ticket ticket in Tickets)
        {
            if (ticket.Status == "To Do")
            {
                Console.WriteLine(ticket.Summary());
            }
        }

        Console.WriteLine("\n===== IN PROGRESS =====");

        foreach (Ticket ticket in Tickets)
        {
            if (ticket.Status == "In Progress")
            {
                Console.WriteLine(ticket.Summary());
            }
        }

        Console.WriteLine("\n===== DONE =====");

        foreach (Ticket ticket in Tickets)
        {
            if (ticket.Status == "Done")
            {
                Console.WriteLine(ticket.Summary());
            }
        }
    }
}