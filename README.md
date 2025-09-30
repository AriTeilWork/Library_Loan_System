# Library_Loan_System

A simple library loan system implemented in C# (.NET 8) using object-oriented programming and SOLID principles.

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
