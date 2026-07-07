using System;
using System.Collections.Generic;
using System.IO;

public class ResultProcessor
{
    public List<Student> Students { get; set; }

    public ResultProcessor()
    {
        Students = new List<Student>();
    }

    public void LoadResults()
    {
        
        string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");
        string filename = Path.Combine(BASE_ADD, "results.txt");

        foreach (string line in File.ReadAllLines(filename))
        {
            string[] data = line.Trim().Split(',');

            if (data.Length != 5)
            {
                Logger.Log($"Skipped Record --> {line.Trim()} : Missing Fields");
                continue;
            }

            try
            {
                int roll = int.Parse(data[0]);
                string name = data[1];
                int sub1 = int.Parse(data[2]);
                int sub2 = int.Parse(data[3]);
                int sub3 = int.Parse(data[4]);

                Student student = new Student(roll, name, sub1, sub2, sub3);
                Students.Add(student);
            }
            catch (FormatException)
            {
                Logger.Log($"Skipped Record --> {line.Trim()} : Non-numeric marks");
            }
        }
    }

    public void RankStudents()
    {
        int n = Students.Count;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (Students[j].Total() < Students[j + 1].Total())
                {
                    Student temp = Students[j];
                    Students[j] = Students[j + 1];
                    Students[j + 1] = temp;
                }
            }
        }
    }

    public double ClassAverage()
    {
        int n = Students.Count;

        if (n == 0)
            return 0;

        int total = 0;

        foreach (Student student in Students)
        {
            total += student.Total();
        }

        double avg = (double)total / n;
        return avg;
    }

    public Student Topper()
    {
        int n = Students.Count;

        if (n == 0)
            return null;

        return Students[0];
    }

    public double PassPercentage()
    {
        int total = Students.Count;

        if (total == 0)
            return 0;

        int passCount = 0;

        foreach (Student student in Students)
        {
            if (student.IsPass())
            {
                passCount++;
            }
        }

        return ((double)passCount / total) * 100;
    }

    public void GenerateReportCards()
    {
        //string BASE_ADD = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data");
        ////string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        //string reportCardDir = Path.Combine(BASE_ADD, "ReportCards");

        //Directory.CreateDirectory(reportCardDir);
        string projectPath = Path.GetFullPath(
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..")
);

        string reportCardDir = Path.Combine(projectPath, "Data", "ReportCards");

        Directory.CreateDirectory(reportCardDir);

        Directory.CreateDirectory(reportCardDir);

        foreach (Student student in Students)
        {
            string fileName = Path.Combine(reportCardDir, student.RollNo + ".txt");

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                Console.WriteLine("Base: " + AppDomain.CurrentDomain.BaseDirectory);
                Console.WriteLine("Project: " + projectPath);
                Console.WriteLine("Reports: " + reportCardDir);
                writer.WriteLine("===== Report Card =====");
                writer.WriteLine();

                writer.WriteLine("Roll No : " + student.RollNo);
                writer.WriteLine("Name    : " + student.Name);
                writer.WriteLine();

                writer.WriteLine("Subject 1 : " + student.Sub1);
                writer.WriteLine("Subject 2 : " + student.Sub2);
                writer.WriteLine("Subject 3 : " + student.Sub3);
                writer.WriteLine();

                writer.WriteLine("Total : " + student.Total());
                writer.WriteLine("Average : " + student.Average().ToString("F2"));
                writer.WriteLine("Grade : " + student.GetGrade());

                if (student.IsPass())
                {
                    writer.WriteLine("Result : PASS");
                }
                else
                {
                    writer.WriteLine("Result : FAIL");
                }
            }
        }
    }
}