using System.Collections.Generic;

namespace ConsoleApp
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book? FindByISBN(string isbn);
        IEnumerable<Book> Search(string? title = null, string? author = null);
    }
}