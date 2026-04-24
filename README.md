# Library Management API

A complete ASP.NET Core Web API for managing a library system using Entity Framework Core and PostgreSQL.

## Features

- ✅ **Audit Interceptor**: Automatically logs all database operations to `AuditLog` table
- ✅ **Book Management**: Add books with ISBN uniqueness and title length constraints
- ✅ **Member Registration**: Register members with email uniqueness and auto-activation
- ✅ **Book Borrowing**: Borrow books with availability checking and copy decrement
- ✅ **Loan Tracking**: View all active loans with book and member details
- ✅ **PostgreSQL Integration**: Full database support with Docker
- ✅ **DBeaver Compatible**: Easy database inspection and management

## Tech Stack

- **ASP.NET Core 10** - Web API framework
- **Entity Framework Core 10** - ORM with PostgreSQL provider
- **PostgreSQL 16** - Database with Docker container
- **DBeaver** - Database management tool

## Database Schema

### Tables
- **Books**: Library inventory (Id, Title, Author, ISBN, AvailableCopies)
- **Members**: Library members (Id, FullName, Email, IsActive)
- **Loans**: Borrowing records (Id, BookId, MemberId, BorrowedAt, DueDate)
- **AuditLogs**: Automatic audit trail (Id, EntityName, Action, OccurredAt)

### Constraints
- Books.ISBN: Unique, Required
- Books.Title: Max 150 characters, Required
- Members.Email: Unique, Max 200 characters, Required
- Members.IsActive: Default true
- Global query filter on Members.IsActive = true

## Setup Instructions

### 1. Start PostgreSQL
```bash
docker-compose up -d
```

### 2. Run the API
```bash
dotnet run
```

The API will be available at `http://localhost:5242`

### 3. View API Documentation
Visit `http://localhost:5242/swagger` for interactive API docs.

### 4. Connect DBeaver
- **Host**: localhost
- **Port**: 5433
- **Database**: LibraryDb
- **User**: postgres
- **Password**: postgres

## API Endpoints

### Books
```http
POST /api/books
Content-Type: application/json

{
  "title": "The Great Gatsby",
  "author": "F. Scott Fitzgerald",
  "isbn": "978-0-7432-7356-5",
  "availableCopies": 5
}
```

### Members
```http
POST /api/members
Content-Type: application/json

{
  "fullName": "John Doe",
  "email": "john.doe@example.com"
}
```

### Loans
```http
POST /api/loans
Content-Type: application/json

{
  "bookId": 1,
  "memberId": 1
}

GET /api/loans
```

### Audit Logs
```http
GET /api/auditlogs
```

## Testing the Audit Interceptor

1. Add a book → Creates 1 AuditLog entry (Books, Added)
2. Register a member → Creates 1 AuditLog entry (Members, Added)
3. Borrow a book → Creates 2 AuditLog entries:
   - (Loans, Added) for the new loan
   - (Books, Modified) for the updated AvailableCopies

## Project Structure

```
LibrayAPI/
├── Controllers/
│   ├── BooksController.cs
│   ├── MembersController.cs
│   ├── LoansController.cs
│   └── AuditLogsController.cs
├── Data/
│   ├── LibraryDbContext.cs
│   └── Interceptors/
│       └── AuditInterceptor.cs
├── Models/
│   ├── Book.cs
│   ├── Member.cs
│   ├── Loan.cs
│   └── AuditLog.cs
├── Migrations/
│   ├── Initial migration files
│   └── Model snapshot
├── Program.cs
├── docker-compose.yml
└── LibrayAPI.http (test requests)
```

## Key Implementation Details

### Audit Interceptor
- Automatically fires on every `SaveChangesAsync()`
- Loops through `ChangeTracker.Entries()` for Added/Modified/Deleted states
- Creates `AuditLog` entries before calling `base.SavingChangesAsync()`
- Never called manually - completely transparent

### Fluent API Configuration
- Book.Title: MaxLength(150), Required
- Book.ISBN: Required, Unique index
- Member.Email: Required, MaxLength(200), Unique index
- Member.IsActive: HasDefaultValue(true)
- Member: HasQueryFilter(m => m.IsActive) - excludes inactive members automatically

### Loan Logic
- Validates book and member existence
- Checks AvailableCopies > 0
- Decrements AvailableCopies
- Sets DueDate to 14 days from BorrowedAt
- Uses EF Core change tracking for automatic updates

