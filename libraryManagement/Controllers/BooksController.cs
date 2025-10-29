using libraryManagement.Models.DTOs;
using libraryManagement.Models.Exceptions;
using libraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace libraryManagement.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController: ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllBooksAsync()
    {
        var books = await _bookService.GetAllBooksAsync();
        return Ok(books);
    }

    [HttpGet("published-after/{year}")]
    public async Task<IActionResult> GetBooksPublishedAfter(int year)
    {
        var books = await _bookService.GetBooksPublishedAfterYearAsync(year);

        return Ok(books);
    }

    [HttpGet("{id}", Name = "GetBook")]
    public async Task<IActionResult> GetBookByIdAsync(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);

        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBookAsync([FromBody] CreateBookDto bookDto)
    {
        InputDtoValidation(bookDto);
        
        var createdBook = await _bookService.AddBookAsync(bookDto);
        
        return CreatedAtRoute("GetBook", new {id = createdBook.Id}, createdBook);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBookAsync(int id, [FromBody] CreateBookDto bookDto)
    {
        InputDtoValidation(bookDto);
       
        var updatedBook = await _bookService.UpdateBookAsync(id, bookDto);
            
        return Ok(updatedBook);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookAsync(int id)
    {
        var result = await _bookService.DeleteBookAsync(id);

        return NoContent();
    }

    private void InputDtoValidation(CreateBookDto bookDto)
    {
        if (bookDto == null)
            throw new BadRequestException("Данные книги не могут быть пустыми!");

        if (string.IsNullOrWhiteSpace(bookDto.Title))
            throw new BadRequestException("Название книги не может быть пустым!");
        
        if (bookDto.PublishedYear <= 0 || bookDto.PublishedYear > DateTime.Now.Year)
            throw new BadRequestException("Год публикации введен некорректно!");
    }
}