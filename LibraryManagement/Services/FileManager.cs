using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class FileManager
    {
        //private readonly string filepath = @"Data\library.txt";
        private readonly string filepath = Path.Combine(
    Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName,
    "Data",
    "library.txt");

        public void SaveBooks(Dictionary<string, Book> books)
        {
            List<string> lines = new List<string>();
            foreach (Book book in books.Values)
            {
                if(book is Ebook ebook)
                {
                    lines.Add($"EBOOK|{ebook.Title}|{ebook.Author}|{ebook.ISBN}|{ebook.FileSize}|{ebook.IsBorrowed}|{ebook.BorrowCount}");
                } else if(book is PrintedBook printedBook)
                {
                    lines.Add($"PRINTEDBOOK|{printedBook.Title}|{printedBook.Author}|{printedBook.ISBN}|{printedBook.ShelfNumber}|{printedBook.IsBorrowed}|{printedBook.BorrowCount}");
                } else
                {
                    lines.Add($"BOOK|{book.Title}|{book.Author}|{book.ISBN}|{book.IsBorrowed}|{book.BorrowCount}");
                }
            }
            File.WriteAllLines(filepath, lines);
        }

        public Dictionary<string, Book> LoadBooks()
        {
            Dictionary<string, Book> books = new Dictionary<string, Book>();
            if (!File.Exists(filepath))
            {
                return books;
            }
            string[] lines = File.ReadAllLines(filepath);

            foreach(string line in lines)
            {
                try
                {
                    string[] data = line.Split('|');
                    if (data[0] == "BOOK")
                    {
                        Book book = new Book
                        {
                            Title = data[1],
                            Author = data[2],
                            ISBN = data[3],
                            IsBorrowed = Convert.ToBoolean(data[4]),
                            BorrowCount = Convert.ToInt32(data[5])
                        };
                        books.Add(book.ISBN, book);
                    } else if (data[0] == "EBOOK")
                    {
                        Ebook ebook = new Ebook
                        {
                            Title = data[1],
                            Author = data[2],
                            ISBN = data[3],
                            FileSize = Convert.ToDouble(data[4]),
                            IsBorrowed = Convert.ToBoolean(data[5]),
                            BorrowCount = Convert.ToInt32(data[6])
                        };
                        books.Add(ebook.ISBN, ebook);
                    }
                    else if(data[0] == "PRINTEDBOOK")
                    {
                        PrintedBook printedBook = new PrintedBook
                        {
                            Title = data[1],
                            Author = data[2],
                            ISBN = data[3],
                            ShelfNumber = data[4],
                            IsBorrowed = Convert.ToBoolean(data[5]),
                            BorrowCount = Convert.ToInt32(data[6])
                        };
                        books.Add(printedBook.ISBN, printedBook);
                    }
                }
                catch (Exception)
                {

                    Console.WriteLine("Invalid line skipped :- " + line);
                }
            }
            return books;
        }
    }
}
