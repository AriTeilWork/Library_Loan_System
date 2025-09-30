using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books;
        public InMemoryBookRepository(IEnumerable<Book> books)
        {
            _books = books.ToList();
        }
        public IEnumerable<Book> GetAll() => _books;
        public Book? FindByISBN(string isbn) => _books.FirstOrDefault(b => b.ISBN == isbn);
        public IEnumerable<Book> Search(string? title = null, string? author = null)
        {
            return _books.Where(b =>
                (title == null || b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)) &&
                (author == null || b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)));
        }
    }
}