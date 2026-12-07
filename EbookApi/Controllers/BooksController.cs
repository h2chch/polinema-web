using EbookApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EbookApi.Controllers;

[ApiController]
[Authorize]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly Store _store;

    public BooksController(Store store)
    {
        _store = store;
    }

    [HttpGet]
    public IActionResult GetBooks()
    {
        lock (_store.Lock)
            return Ok(_store.Books.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetBook(int id)
    {
        lock (_store.Lock)
        {
            var book = _store.Books.FirstOrDefault(item => item.Id == id);
            return book is null ? NotFound() : Ok(book);
        }
    }
}