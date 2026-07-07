using System;
using System.IO;

public static class Logger
{
    public static void Log(string message)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string fileName = Path.Combine(baseDir, "invalid_log.txt");

        using (StreamWriter writer = new StreamWriter(fileName, true))
        {
            writer.WriteLine(message);
        }
    }
}