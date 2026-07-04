using System;
using System.Collections.Generic;
using LibraryManagement.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Services
{
    public class SortHelper
    {
        public List<Book> SortByTitle(Dictionary<string,Book> books)
        {
            List<Book> list = new List<Book>();
            foreach(Book book in books.Values)
            {
                list.Add(book);
            }

            for(int i =0; i<list.Count-1; i++)
            {
                for(int j= 0; j< list.Count - i -1; j++)
                {
                    if (string.Compare(list[j].Title, list[j+1].Title) > 0)
                    {
                        Book temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
            return list;
        }

        public List<Ebook> SortByFileSize(Dictionary<string,Book> books)
        {
            List<Ebook> ebooks = new List<Ebook>();
            foreach(Book book in books.Values)
            {
                if(book is Ebook ebook)
                {
                    ebooks.Add(ebook);
                }
            }

            for(int i =0; i<ebooks.Count -1; i++)
            {
                for(int j =0; j< ebooks.Count - i - 1; j++)
                {
                    if (ebooks[j].FileSize > ebooks[j+1].FileSize)
                    {
                        Ebook temp = ebooks[j];
                        ebooks[j] = ebooks[j+1];
                        ebooks[j+1] = temp;

                    }
                }
            }

            return ebooks;
        }

        public void BorrowSummary(Dictionary<string, Book> books)
        {
            int totalBooks = books.Count;
            int borrowedBooks = 0;
            List<Book> list = new List<Book>();

            foreach(Book book in books.Values)
            {
                list.Add(book);
                if (book.IsBorrowed)
                {
                    borrowedBooks++;
                }
            }

            for(int i =0; i < list.Count; i++)
            {
                for(int j =0; j<list.Count -i - 1; j++)
                {
                    if (list[j].BorrowCount < list[j + 1].BorrowCount)
                    {
                        Book temp = list[j];
                        list[j + 1] = list[j];
                        list[j] = temp;

                    }
                }
            }

            Console.WriteLine("Borrow Summary");
            Console.WriteLine("Total Books : " + totalBooks);
            Console.WriteLine("Total Borrowed Books : " + borrowedBooks);
            Console.WriteLine("Top 3 Most Borrowed :");

            int limit = Math.Min(3, list.Count);
            for(int i =0; i<limit; i++)
            {
                Console.WriteLine(i+1 + ". " + list[i].Title + " (Borrowed " + list[i].BorrowCount + " times.)");
            }
        }
    }
}
