using System;
using System.IO;

public static class Logger
{
    public static void Log(string message)
    {
        string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");
        string filename = Path.Combine(BASE_ADD, "error_log.txt");

        using (StreamWriter writer = new StreamWriter(filename, true))
        {
            writer.WriteLine(message);
        }
    }
}