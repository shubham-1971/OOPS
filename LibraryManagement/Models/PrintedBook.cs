using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class PrintedBook : Book
    {
        public string ShelfNumber { get; set; }
        public PrintedBook() { }

        public PrintedBook(string title, string author, string isbn, string shelfNumber) : base(title,author,isbn)
        {
            ShelfNumber = shelfNumber;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Book Type : PrintedBook | Title : {Title} | Author : {Author} | ISBN : {ISBN} | Shelf Number : {ShelfNumber} | Borrowed : {IsBorrowed} | Borrowed Count : {BorrowCount}");

        }

    }
}
