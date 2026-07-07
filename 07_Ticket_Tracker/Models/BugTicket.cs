using System;

public class BugTicket : Ticket
{
    public string Severity { get; set; }

    public BugTicket(string ticketId, string title, string priority, string status, string severity)
        : base(ticketId, title, priority, status)
    {
        Severity = severity;
    }

    public override string Summary()
    {
        return $"{TicketId} | {Title} | {Priority} | {Status} | Severity : {Severity}";
    }
}