using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagement.Models;
namespace LibraryManagement.Services
{
    public  class Library
    {
        private Dictionary<string, Book> books;
        private FileManager fileManager;
        private SortHelper sortHelper = new SortHelper();

        public Library()
        {
            fileManager = new FileManager();
            books = fileManager.LoadBooks();
        }

        public void AddBook(Book book)
        {
            if (books.ContainsKey(book.ISBN))
            {
                Console.WriteLine("Book Already Exists");
                return;
            }

            books.Add(book.ISBN, book);
            fileManager.SaveBooks(books);
            Console.WriteLine("Book Added.");
        }

        public void BorrowBook(string isbn)
        {
            if (!books.ContainsKey(isbn))
            {
                Console.WriteLine("Book not found.");
                return;
            }
            Book book = books[isbn];
            if (book.IsBorrowed)
            {
                Console.WriteLine("Book already borrowed.");
                return;
            }
            book.IsBorrowed = true;
            book.BorrowCount++;
            fileManager.SaveBooks(books);
            Console.WriteLine("Borrow Successful.");
        }

        public void ReturnBook(string isbn)
        {
            if (!books.ContainsKey(isbn))
            {
                Console.WriteLine("Book not Available");
                return;
            }
            Book book = books[isbn];
            if (!book.IsBorrowed)
            {
                Console.WriteLine("Book was not Borrowed.");
                return;
            }
            book.IsBorrowed = false;
            fileManager.SaveBooks(books);
            Console.WriteLine("Return Successful.");

        }

        public void SearchByTitle(string title)
        {
            bool found = false;
            foreach(Book book in books.Values)
            {
                if (book.Title.ToLower().Contains(title.ToLower()))
                {
                    book.DisplayInfo();
                    found = true;
                }

            }
            if (!found)
            {
                Console.WriteLine("Book Not found.");
            }
        }

        public void DisplayBooks()
        {
            if(books.Count == 0)
            {
                Console.WriteLine("No books available to display.");
                return;
            }
            foreach(Book book in books.Values)
            {
                book.DisplayInfo();
            }
        }

        public void RemoveBook(string isbn)
        {
            if (!books.ContainsKey(isbn))
            {
                Console.WriteLine("Book Not found.");
                return;
            }
            books.Remove(isbn);
            fileManager.SaveBooks(books);
            Console.WriteLine("Book removed.");
        }

        public Dictionary<string,Book> GetBooks()
        {
            return books;
        }

        public void DisplayBooksSortedByTitle()
        {
            List<Book> booklist = sortHelper.SortByTitle(books);
            foreach(Book book in booklist)
            {
                book.DisplayInfo(); 
            }
        }

        public void DisplayEbooksSortedByFileSize()
        {
            List<Ebook> ebooklist = sortHelper.SortByFileSize(books);

            foreach(Ebook ebook in ebooklist)
            {
                ebook.DisplayInfo();
            }
        }

        public void DisplayBorrowSummary()
        {
            sortHelper.BorrowSummary(books);
        }

    }
}
