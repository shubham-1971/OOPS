using System;

public class FeatureTicket : Ticket
{
    public int Effort { get; set; }

    public FeatureTicket(string ticketId, string title, string priority, string status, int effort)
        : base(ticketId, title, priority, status)
    {
        Effort = effort;
    }

    public override string Summary()
    {
        return $"{TicketId} | {Title} | {Priority} | {Status} | Effort : {Effort}";
    }
}