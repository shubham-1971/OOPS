using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool IsBorrowed {  get; set; }
        public int BorrowCount { get; set; }


        public Book()
        {

        }
        public Book(string title, string author,string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            IsBorrowed = false;
            BorrowCount = 0;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Book Type : Normal Book | Title : {Title} | Author : {Author} | ISBN : {ISBN} | Borrowed : {IsBorrowed} | Borrowed Count : {BorrowCount}");

        }
    }
}
