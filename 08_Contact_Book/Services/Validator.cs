using System;
using System.Text.RegularExpressions;

public static class Validator
{
    public static (bool, string) ValidatePhone(string phone)
    {
        foreach (char ch in phone)
        {
            if (!char.IsDigit(ch))
            {
                return (false, "Phone contains Non-digit characters");
            }
        }

        if (phone.Length != 10)
        {
            return (false, "Phone should contain exactly 10 digits");
        }

        return (true, "");
    }

    public static (bool, string) ValidateEmail(string email)
    {
        string pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

        if (Regex.IsMatch(email, pattern))
        {
            return (true, "");
        }

        return (false, "Invalid Email Format");
    }
}