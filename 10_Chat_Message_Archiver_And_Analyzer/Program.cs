using System;

class Program
{
    static void Main(string[] args)
    {
        ChatAnalyzer chat = new ChatAnalyzer();

        chat.LoadMessages("chat_log.txt");

        chat.WriteErrors("errors.log");

        chat.SortMessages();

        chat.ExportChat("clean_chat_log.txt");

        Console.WriteLine("Top 5 Words Per Sender");
        Console.WriteLine("----------------------");

        chat.TopFiveWords();

        Console.WriteLine();

        chat.LongestSilence();
    }
}