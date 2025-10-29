using libraryManagement.Extensions.Mapping;
using libraryManagement.Models.DTOs;
using libraryManagement.Models.Exceptions;
using libraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace libraryManagement.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController: ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAuthorsAsync()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        
        return Ok(authors);
    }

    [HttpGet("search/{name}")]
    public async Task<IActionResult> SearchAuthors(string name)
    {
        var authors = await _authorService.SearchAuthorsAsync(name);

        return Ok(authors);
    }

    [HttpGet("{id}", Name = "GetAuthor")]
    public async Task<IActionResult> GetAuthorByIdAsync(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);

        return Ok(author);
    }

    [HttpGet("author/books/{id:int}")]
    public async Task<IActionResult> GetAuthorBooksAsync(int id)
    {
        var author = await _authorService.GetAuthorBooksAsync(id);

        return Ok(author);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAuthorAsync([FromBody] CreateAuthorDto authorDto)
    {
        InputDtoValidation(authorDto);
        
        var createdAuthor = await _authorService.AddAuthorAsync(authorDto);
        
        return CreatedAtRoute("GetAuthor", new {id = createdAuthor.Id }, createdAuthor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthorAsync(int id, [FromBody] CreateAuthorDto authorDto)
    {
        InputDtoValidation(authorDto);

        var updatedAuthor = await _authorService.UpdateAuthorAsync(id, authorDto);

        return Ok(updatedAuthor);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthorAsync(int id)
    {
        var result = await _authorService.DeleteAuthorAsync(id);

        return NoContent();
    }

    private void InputDtoValidation(CreateAuthorDto authorDto)
    {
        if (authorDto == null)
            throw new BadRequestException("Данные автора не могут быть пустыми!");
        
        if (string.IsNullOrWhiteSpace(authorDto.Name))
            throw new BadRequestException("Имя автора не может быть пустым!");
        
        if (authorDto.DateOfBirth.Year > DateOnly.FromDateTime(DateTime.Now).Year - 10)
            throw new BusinessException("Автор не может быть моложе 10 лет");
    }
}