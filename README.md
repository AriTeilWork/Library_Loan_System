# Library_Loan_System

I built this small C# (.NET 8) console app to show how basic object-oriented design and SOLID principles work in practice. The library example keeps book storage and search in a repository and borrowing rules in a separate service.

Feel free to use this example as you learn. I hope it helps these ideas make a bit more sense.

## Features

- Manage books (title, author, ISBN)
- Customers can borrow and return books
- Prevents double-loaning of the same book
- Search books by title or author
- Easily extendable (SOLID principles)
- `.gitignore` included for Visual Studio/.NET projects

## How to Run

1. Open the solution in Visual Studio 2022+ or JetBrains Rider.
2. Build and run the ConsoleApp project.
3. The sample usage is in `Program.cs`.

## Project Structure

- `Book.cs` — Book entity
- `Customer.cs` — Customer entity
- `Loan.cs` — Loan entity
- `IBookRepository.cs` — Book repository interface
- `InMemoryBookRepository.cs` — In-memory book repository
- `ILoanService.cs` — Loan service interface
- `LoanService.cs` — Loan service implementation
- `Program.cs` — Demo and entry point

## Class Diagram
<img width="513" height="631" alt="image" src="https://github.com/user-attachments/assets/eb5e329c-c90c-4e47-8f7a-fd7a566fd52c" />
