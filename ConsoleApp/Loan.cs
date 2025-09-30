namespace ConsoleApp
{
    public class Loan
    {
        public Book Book { get; }
        public Customer Customer { get; }
        public DateTime LoanDate { get; }
        public Loan(Book book, Customer customer)
        {
            Book = book;
            Customer = customer;
            LoanDate = DateTime.Now;
        }
    }
}