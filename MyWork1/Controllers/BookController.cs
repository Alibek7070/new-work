using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWork1.BLL.Services.IServices;
using MyWork1.Shared.Dtos.BookDto;

namespace MyWork1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;
    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAllBook()
    {
        var books =  await _bookService.GetAllBooksAsync();
        return Ok(books);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdBook( int id)
    {
        var books = await _bookService.GetByIdBookAsync(id);
        if (books == null) 
        {
            return NotFound($"{id}lik kitob topilmadi!");
        }
        return Ok(books);
}
    //[Authorize(Roles = "Admin")]
    [HttpPost("{id}")]
    public async Task<IActionResult> CreateBooks(int id, [FromBody] CreateBookDto dto)
    {
        await _bookService.AddBookAsync(dto);
        await _bookService.SaveBookChangesAsync();
        return Ok();
    }
    //[Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooks(int id,[FromBody] UpdateBookDto dto)
    {
        if(id != dto.Id)
        {
            return BadRequest($"Id Mismatch");
        }
        _bookService.UpdateBook(dto);
        await _bookService.SaveBookChangesAsync();
        return Ok();
    }
    //[Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeeteBooks(int id)
    {
        _bookService.DeleteBookAsync(id);
        await _bookService.SaveBookChangesAsync();
        return Ok();
    }
}