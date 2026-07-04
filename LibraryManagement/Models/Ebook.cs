using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Ebook : Book
    {
        public double FileSize { get; set; }

        public Ebook() { }

        public Ebook(string title, string author, string isbn, double fileSize) : base(title,author,isbn) {

            FileSize = fileSize;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Book Type : Ebook | Title : {Title} | Author : {Author} | ISBN : {ISBN} | File Size : {FileSize} | Borrowed : {IsBorrowed} | Borrowed Count : {BorrowCount}");

        }
    }
}
