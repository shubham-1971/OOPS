using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;
using LibraryManagement.Services;

namespace LibraryManagement
{
    public class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            while (true)
            {
                Console.WriteLine("-----Library Management-----");
                Console.WriteLine("1. Add Normal Book");
                Console.WriteLine("2. Add Ebook");
                Console.WriteLine("3. Add Printed Book");
                Console.WriteLine("4. Display Books");
                Console.WriteLine("5. Borrow Book");
                Console.WriteLine("6. Return Book");
                Console.WriteLine("7. Search By Title");
                Console.WriteLine("8. Display Books Sorted By Title");
                Console.WriteLine("9. Display Ebooks Sorted By FileSize");
                Console.WriteLine("10. Borrow Summary");
                Console.WriteLine("11. Remove Book");
                Console.WriteLine("0. Exit");

                Console.WriteLine("Enter Choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:

                        AddNormalBook(library);

                        break;

                    case 2:

                        AddEbook(library);

                        break;

                    case 3:

                        AddPrintedBook(library);

                        break;

                    case 4:

                        library.DisplayBooks();

                        break;

                    case 5:

                        Console.Write("Enter ISBN : ");

                        library.BorrowBook(Console.ReadLine());

                        break;

                    case 6:

                        Console.Write("Enter ISBN : ");

                        library.ReturnBook(Console.ReadLine());

                        break;

                    case 7:

                        Console.Write("Enter Title : ");

                        library.SearchByTitle(Console.ReadLine());

                        break;

                    case 8:

                        library.DisplayBooksSortedByTitle();

                        break;

                    case 9:

                        library.DisplayEbooksSortedByFileSize();

                        break;

                    case 10:

                        library.DisplayBorrowSummary();

                        break;

                    case 11:

                        Console.Write("Enter ISBN : ");

                        library.RemoveBook(Console.ReadLine());

                        break;

                    case 0:

                        return;

                    default:

                        Console.WriteLine("Invalid Choice");

                        break;
                }
            }
        }
        static void AddNormalBook(Library library)
        {
            Console.Write("Title : ");
            string title = Console.ReadLine();

            Console.Write("Author : ");
            string author = Console.ReadLine();

            Console.Write("ISBN : ");
            string isbn = Console.ReadLine();

            Book book = new Book(title, author, isbn);

            library.AddBook(book);
        }

        static void AddEbook(Library library)
        {
            Console.Write("Title : ");
            string title = Console.ReadLine();

            Console.Write("Author : ");
            string author = Console.ReadLine();

            Console.Write("ISBN : ");
            string isbn = Console.ReadLine();

            Console.Write("File Size(MB): ");
            double size = Convert.ToDouble(Console.ReadLine());

            Ebook ebook = new Ebook(title, author, isbn, size);

            library.AddBook(ebook);
        }

        static void AddPrintedBook(Library library)
        {
            Console.Write("Title : ");
            string title = Console.ReadLine();

            Console.Write("Author : ");
            string author = Console.ReadLine();

            Console.Write("ISBN : ");
            string isbn = Console.ReadLine();

            Console.Write("Shelf Number : ");
            string shelf = Console.ReadLine();

            PrintedBook printedBook = new PrintedBook(title, author, isbn, shelf);

            library.AddBook(printedBook);
        }

    }
}