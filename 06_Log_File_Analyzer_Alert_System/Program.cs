using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        LogAnalyzer analyzer = new LogAnalyzer();

        analyzer.LoadLogs("app.log");

        Console.WriteLine("Level Frequency");

        Dictionary<string, int> frequency = analyzer.LevelFrequency();

        foreach (KeyValuePair<string, int> item in frequency)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }

        Console.WriteLine();

        analyzer.ShowInvalid();

        Console.WriteLine();

        analyzer.WriteErrors("errors_only.log");

        analyzer.ErrorAlert();

        Console.WriteLine();

        analyzer.MostCommonError();
    }
}