using libraryManagement.extensions.mapping;
using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;
using libraryManagement.Models.Exceptions;
using libraryManagement.Repositories;

namespace libraryManagement.Services.Implementation;

public class AuthorService: IAuthorService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly IBookRepository _bookRepository;

    public AuthorService(IAuthorRepository authorRepository, IBookRepository bookRepository)
    {
        _authorRepository = authorRepository;
        _bookRepository = bookRepository;
    }

    public async Task<List<Author>> GetAllAuthorsAsync()
        => await _authorRepository.GetAllAuthorsAsync();

    public async Task<Author?> GetAuthorByIdAsync(int id)
    {
        var author = await _authorRepository.GetAuthorByIdAsync(id);
        if (author != null)
            return author;
        
        throw new NotFoundException($"Автор с Id {id} не найден.");
    }

    public async Task<Author> AddAuthorAsync(CreateAuthorDto authorDto)
    {
        if (await _authorRepository.AuthorExistsAsync(authorDto.Name))
            throw new BusinessException("Автор с таким именем уже существует");

        return await _authorRepository.AddAuthorAsync(authorDto.ToEntity());
    }

    public async Task<Author?> UpdateAuthorAsync(int id, CreateAuthorDto authorDto)
    {
        var existingAuthor = await _authorRepository.GetAuthorByIdAsync(id);
        var author = authorDto.ToEntity();
        if (existingAuthor != null)
            return await _authorRepository.UpdateAuthorAsync(author);

        throw new NotFoundException($"Автор с Id {id} не найден.");
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var author = await _authorRepository.GetAuthorByIdAsync(id);
        if (author != null)
            return await _authorRepository.DeleteAuthorAsync(id);
         
        throw new NotFoundException($"Автор с Id {id} не найден.");
    }
}