using LibrayAPI.Data;
using LibrayAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrayAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public LoansController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> BorrowBook([FromBody] LoanRequest request)
    {
        // Find the book
        var book = await _context.Books.FindAsync(request.BookId);
        if (book == null)
        {
            return NotFound("Book not found");
        }

        // Check if copies are available
        if (book.AvailableCopies <= 0)
        {
            return BadRequest("No copies available for this book");
        }

        // Find the member
        var member = await _context.Members.FindAsync(request.MemberId);
        if (member == null)
        {
            return NotFound("Member not found");
        }

        // Create the loan
        var loan = new Loan
        {
            BookId = request.BookId,
            MemberId = request.MemberId,
            BorrowedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14) // 2 weeks due date
        };

        // Decrease available copies
        book.AvailableCopies--;

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        // Return DTO to avoid JSON cycles
        var loanDto = new LoanDto
        {
            Id = loan.Id,
            BookId = loan.BookId,
            MemberId = loan.MemberId,
            BookTitle = book.Title,
            MemberName = member.FullName,
            BorrowedAt = loan.BorrowedAt,
            DueDate = loan.DueDate
        };

        return CreatedAtAction(nameof(BorrowBook), new { id = loan.Id }, loanDto);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetLoans()
    {
        var loans = await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Select(l => new LoanDto
            {
                Id = l.Id,
                BookId = l.BookId,
                MemberId = l.MemberId,
                BookTitle = l.Book!.Title,
                MemberName = l.Member!.FullName,
                BorrowedAt = l.BorrowedAt,
                DueDate = l.DueDate
            })
            .ToListAsync();

        return Ok(loans);
    }
}

public class LoanRequest
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
}
