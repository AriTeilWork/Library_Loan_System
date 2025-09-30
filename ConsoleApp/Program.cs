using System;
using System.Collections.Generic;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Setup sample data
            var books = new List<Book>
            {
                new Book("Clean Code", "Robert C. Martin", "9780132350884"),
                new Book("The Pragmatic Programmer", "Andrew Hunt", "9780201616224"),
                new Book("Design Patterns", "Erich Gamma", "9780201633610")
            };
            IBookRepository bookRepo = new InMemoryBookRepository(books);
            ILoanService loanService = new LoanService();

            var customer = new Customer("Alice");

            // Borrow a book
            var bookToBorrow = bookRepo.FindByISBN("9780132350884");
            if (bookToBorrow != null && loanService.BorrowBook(bookToBorrow, customer))
                Console.WriteLine($"{customer.Name} borrowed '{bookToBorrow.Title}'.");

            // Try to borrow the same book again
            if (!loanService.BorrowBook(bookToBorrow, customer))
                Console.WriteLine($"'{bookToBorrow.Title}' is already loaned out.");

            // Search for books by author
            var searchResults = bookRepo.Search(author: "Gamma");
            foreach (var book in searchResults)
                Console.WriteLine($"Found: {book.Title} by {book.Author}");

            // Return the book
            if (loanService.ReturnBook(bookToBorrow, customer))
                Console.WriteLine($"{customer.Name} returned '{bookToBorrow.Title}'.");
        }
    }
}
