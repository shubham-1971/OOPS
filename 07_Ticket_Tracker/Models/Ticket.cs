using System;

public class Ticket
{
    public string TicketId { get; set; }
    public string Title { get; set; }
    public string Priority { get; set; }
    public string Status { get; set; }

    public Ticket(string ticketId, string title, string priority, string status)
    {
        TicketId = ticketId;
        Title = title;
        Priority = priority;
        Status = status;
    }

    public virtual string Summary()
    {
        return $"{TicketId} | {Title} | {Priority} | {Status}";
    }
}