using System;

public class Student
{
    public int RollNo { get; set; }
    public string Name { get; set; }
    public int Sub1 { get; set; }
    public int Sub2 { get; set; }
    public int Sub3 { get; set; }

    public Student(int rollNo, string name, int sub1, int sub2, int sub3)
    {
        RollNo = rollNo;
        Name = name;
        Sub1 = sub1;
        Sub2 = sub2;
        Sub3 = sub3;
    }

    public int Total()
    {
        return Sub1 + Sub2 + Sub3;
    }

    public double Average()
    {
        return Total() / 3.0;
    }

    public bool IsPass()
    {
        return (Sub1 >= 35 && Sub2 >= 35 && Sub3 >= 35);
    }

    public string GetGrade()
    {
        double avg = Average();

        if (avg >= 90)
        {
            return "A+";
        }
        else if (avg >= 80)
        {
            return "A";
        }
        else if (avg >= 70)
        {
            return "B";
        }
        else if (avg >= 60)
        {
            return "C";
        }
        else if (avg >= 50)
        {
            return "D";
        }
        else if (avg >= 35)
        {
            return "E";
        }
        else
        {
            return "F";
        }
    }
}