using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class ChatAnalyzer
{
    public List<Message> Messages { get; set; }
    public List<string> InvalidLines { get; set; }

    public ChatAnalyzer()
    {
        Messages = new List<Message>();
        InvalidLines = new List<string>();
    }

    public void LoadMessages(string fileName)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data", fileName);

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found.");
            return;
        }

        foreach (string line in File.ReadLines(path))
        {
            string[] data = line.Split(new string[] { " | " }, StringSplitOptions.None);

            if (data.Length != 3)
            {
                InvalidLines.Add(line.Trim());
                continue;
            }

            Message message = new Message(data[0], data[1], data[2]);
            Messages.Add(message);
        }
    }

    public void WriteErrors(string fileName)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data", fileName);

        using (StreamWriter sw = new StreamWriter(path))
        {
            foreach (string line in InvalidLines)
            {
                sw.WriteLine(line);
            }
        }
    }

    // Insertion Sort
    public void SortMessages()
    {
        for (int i = 1; i < Messages.Count; i++)
        {
            Message current = Messages[i];
            int j = i - 1;

            while (j >= 0 &&
                   String.Compare(Messages[j].Timestamp, current.Timestamp) > 0)
            {
                Messages[j + 1] = Messages[j];
                j--;
            }

            Messages[j + 1] = current;
        }
    }

    public void ExportChat(string fileName)
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data", fileName);

        using (StreamWriter sw = new StreamWriter(path))
        {
            foreach (Message message in Messages)
            {
                sw.WriteLine(message.ToString());
            }
        }
    }

    public Dictionary<string, Dictionary<string, int>> WordFrequency()
    {
        Dictionary<string, Dictionary<string, int>> senderWords =
            new Dictionary<string, Dictionary<string, int>>();

        foreach (Message message in Messages)
        {
            string sender = message.Sender;

            if (!senderWords.ContainsKey(sender))
            {
                senderWords[sender] = new Dictionary<string, int>();
            }

            string[] words = message.Text.ToLower().Split(' ');

            foreach (string w in words)
            {
                string word = w.Trim('.', ',', '!', '?', ';', ':', '"', '\'', '(', ')', '[', ']', '{', '}');

                if (word == "")
                    continue;

                if (senderWords[sender].ContainsKey(word))
                    senderWords[sender][word]++;
                else
                    senderWords[sender][word] = 1;
            }
        }

        return senderWords;
    }

    public void TopFiveWords()
    {
        Dictionary<string, Dictionary<string, int>> senderWords = WordFrequency();

        foreach (var sender in senderWords)
        {
            Console.WriteLine("\nSender : " + sender.Key);

            Dictionary<string, int> temp =
                new Dictionary<string, int>(sender.Value);

            int count = 0;

            while (count < 5 && temp.Count > 0)
            {
                string maxWord = "";
                int maxFreq = -1;

                foreach (var pair in temp)
                {
                    if (pair.Value > maxFreq)
                    {
                        maxFreq = pair.Value;
                        maxWord = pair.Key;
                    }
                }

                Console.WriteLine($"{maxWord} : {maxFreq}");

                temp.Remove(maxWord);
                count++;
            }
        }
    }

    public void LongestSilence()
    {
        if (Messages.Count < 2)
        {
            Console.WriteLine("Not enough messages");
            return;
        }

        double maxGap = 0;

        Message startMessage = null;
        Message endMessage = null;

        for (int i = 1; i < Messages.Count; i++)
        {
            DateTime t1 = DateTime.ParseExact(
                Messages[i - 1].Timestamp,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);

            DateTime t2 = DateTime.ParseExact(
                Messages[i].Timestamp,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture);

            double gap = (t2 - t1).TotalSeconds;

            if (gap > maxGap)
            {
                maxGap = gap;
                startMessage = Messages[i - 1];
                endMessage = Messages[i];
            }
        }

        Console.WriteLine("Longest Silence Gap");
        Console.WriteLine("--------------------");
        Console.WriteLine($"Gap : {maxGap} seconds");

        Console.WriteLine("From :");
        Console.WriteLine(startMessage);

        Console.WriteLine("To :");
        Console.WriteLine(endMessage);
    }
}