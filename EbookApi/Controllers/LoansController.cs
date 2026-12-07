using System.Security.Claims;
using EbookApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EbookApi.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class LoansController : ControllerBase
{
    private readonly Store _store;

    public LoansController(Store store)
    {
        _store = store;
    }

    [HttpPost("books/{id:int}/borrow")]
    public IActionResult BorrowBook(int id)
    {
        var userId = CurrentUserId();
        lock (_store.Lock)
        {
            var book = _store.Books.FirstOrDefault(item => item.Id == id);
            if (book is null) return NotFound();
            if (_store.Loans.Any(loan => loan.UserId == userId && loan.BookId == id && loan.ReturnedAt is null))
                return Conflict("You have already borrowed this book.");
            if (book.AvailableCopies < 1)
                return Conflict("No copies available.");

            book.AvailableCopies--;
            var now = DateTime.UtcNow;
            var loan = new Loan { Id = _store.NextLoanId(), UserId = userId, BookId = id, BorrowedAt = now, DueAt = now.AddDays(14) };
            _store.Loans.Add(loan);
            return Ok(loan);
        }
    }

    [HttpPost("books/{id:int}/return")]
    public IActionResult ReturnBook(int id)
    {
        var userId = CurrentUserId();
        lock (_store.Lock)
        {
            var loan = _store.Loans.FirstOrDefault(item => item.UserId == userId && item.BookId == id && item.ReturnedAt is null);
            if (loan is null) return NotFound("You have not borrowed this book.");

            loan.ReturnedAt = DateTime.UtcNow;
            _store.Books.First(book => book.Id == id).AvailableCopies++;
            return Ok(loan);
        }
    }

    [HttpGet("my/loans")]
    public IActionResult GetMyLoans()
    {
        var userId = CurrentUserId();
        lock (_store.Lock)
        {
            var loans = _store.Loans
                .Where(loan => loan.UserId == userId && loan.ReturnedAt is null)
                .Select(loan => new { loan.Id, loan.BookId, Title = _store.Books.First(book => book.Id == loan.BookId).Title, loan.BorrowedAt, loan.DueAt })
                .ToList();
            return Ok(loans);
        }
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue("sub")!);
}