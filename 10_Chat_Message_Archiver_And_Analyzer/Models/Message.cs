using System;

public class Message
{
    public string Sender { get; set; }
    public string Timestamp { get; set; }
    public string Text { get; set; }

    public Message(string sender, string timestamp, string text)
    {
        Sender = sender;
        Timestamp = timestamp;
        Text = text;
    }

    public override string ToString()
    {
        return $"{Sender} | {Timestamp} | {Text}";
    }
}