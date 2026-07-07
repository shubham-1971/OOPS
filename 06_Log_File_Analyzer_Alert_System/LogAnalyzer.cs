using System;
using System.Collections.Generic;
using System.IO;

public class LogAnalyzer
{
    public List<LogEntry> Logs { get; set; }
    public List<string> InvalidLines { get; set; }

    public LogAnalyzer()
    {
        Logs = new List<LogEntry>();
        InvalidLines = new List<string>();
    }

    public void LoadLogs(string fileNameInput)
    {
       
        string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");

        string filename = Path.Combine(BASE_ADD, fileNameInput);

        foreach (string line in File.ReadAllLines(filename))
        {
            string[] data = line.Trim().Split(new string[] { " | " }, StringSplitOptions.None);

            if (data.Length != 3)
            {
                InvalidLines.Add(line.Trim());
                continue;
            }

            string timestamp = data[0];
            string level = data[1];
            string message = data[2];

            LogEntry log = new LogEntry(timestamp, level, message);
            Logs.Add(log);
        }
    }

    public void ShowInvalid()
    {
        Console.WriteLine("Malformed Lines");

        foreach (string line in InvalidLines)
        {
            Console.WriteLine(line);
        }
    }

    public Dictionary<string, int> LevelFrequency()
    {
        Dictionary<string, int> frequency = new Dictionary<string, int>();

        foreach (LogEntry log in Logs)
        {
            if (frequency.ContainsKey(log.Level))
            {
                frequency[log.Level]++;
            }
            else
            {
                frequency[log.Level] = 1;
            }
        }

        return frequency;
    }

    public List<LogEntry> GetErrorLogs()
    {
        List<LogEntry> errors = new List<LogEntry>();

        foreach (LogEntry log in Logs)
        {
            if (log.Level == "ERROR")
            {
                errors.Add(log);
            }
        }

        return errors;
    }

    public void WriteErrors(string fileNameInput)
    {
        
        string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");

        string filename = Path.Combine(BASE_ADD, fileNameInput);

        List<LogEntry> errors = GetErrorLogs();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            foreach (LogEntry log in errors)
            {
                writer.WriteLine(log.ToString());
            }
        }
    }

    public void ErrorAlert()
    {
        int windowSize = 5;

        for (int i = 0; i <= Logs.Count - windowSize; i++)
        {
            int errorCount = 0;

            for (int j = i; j < i + windowSize; j++)
            {
                if (Logs[j].Level == "ERROR")
                {
                    errorCount++;
                }
            }

            if (errorCount >= 3)
            {
                Console.WriteLine("ALERT!");
                Console.WriteLine($"Window {i + 1} to Window {i + windowSize}");

                for (int j = i; j < i + windowSize; j++)
                {
                    Console.WriteLine(Logs[j]);
                }

                Console.WriteLine();
            }
        }
    }

    public void MostCommonError()
    {
        Dictionary<string, int> frequency = new Dictionary<string, int>();

        foreach (LogEntry log in Logs)
        {
            if (log.Level == "ERROR")
            {
                if (frequency.ContainsKey(log.Message))
                {
                    frequency[log.Message]++;
                }
                else
                {
                    frequency[log.Message] = 1;
                }
            }
        }

        int maxCount = 0;
        string maxMessage = "";

        foreach (KeyValuePair<string, int> item in frequency)
        {
            if (item.Value > maxCount)
            {
                maxCount = item.Value;
                maxMessage = item.Key;
            }
        }

        Console.WriteLine("Most Frequent Error");
        Console.WriteLine(maxMessage);
        Console.WriteLine($"Occurred: {maxCount} times");
    }
}