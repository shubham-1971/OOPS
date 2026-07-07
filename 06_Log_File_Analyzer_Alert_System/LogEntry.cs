using System;

public class LogEntry
{
    public string Timestamp { get; set; }
    public string Level { get; set; }
    public string Message { get; set; }

    public LogEntry(string timestamp, string level, string message)
    {
        Timestamp = timestamp;
        Level = level;
        Message = message;
    }

    public override string ToString()
    {
        return $"{Timestamp} | {Level} | {Message}";
    }
}