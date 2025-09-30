using System.Collections.Generic;

namespace ConsoleApp
{
    public interface ILoanService
    {
        bool BorrowBook(Book book, Customer customer);
        bool ReturnBook(Book book, Customer customer);
        bool IsBookLoaned(Book book);
        IEnumerable<Loan> GetLoans();
    }
}