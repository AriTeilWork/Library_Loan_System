using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp
{
    public class LoanService : ILoanService
    {
        private readonly List<Loan> _loans = new();
        public bool BorrowBook(Book book, Customer customer)
        {
            if (IsBookLoaned(book)) return false;
            _loans.Add(new Loan(book, customer));
            return true;
        }
        public bool ReturnBook(Book book, Customer customer)
        {
            var loan = _loans.FirstOrDefault(l => l.Book == book && l.Customer == customer);
            if (loan == null) return false;
            _loans.Remove(loan);
            return true;
        }
        public bool IsBookLoaned(Book book) => _loans.Any(l => l.Book == book);
        public IEnumerable<Loan> GetLoans() => _loans;
    }
}