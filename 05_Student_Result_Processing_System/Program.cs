using System;

class Program
{
    static void Main(string[] args)
    {
        ResultProcessor processor = new ResultProcessor();

        processor.LoadResults();

        processor.RankStudents();

        Student topper = processor.Topper();

        Console.WriteLine("\n===== RESULT SUMMARY =====");
        Console.WriteLine();

        Console.WriteLine("Topper\n");

        Console.WriteLine(topper.Name + " - " + topper.Total());

        Console.WriteLine();

        Console.WriteLine("Class Average : " + Math.Round(processor.ClassAverage(), 2));

        Console.WriteLine();

        Console.WriteLine("Pass Percentage : " + Math.Round(processor.PassPercentage(), 2) + "%");

        processor.GenerateReportCards();

        Console.WriteLine();

        Console.WriteLine("Report Cards Generated Successfully.");
    }
}