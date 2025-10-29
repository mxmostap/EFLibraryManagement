using libraryManagement.Extensions.Mapping;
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

    public async Task<List<GetAuthorDto>> GetAllAuthorsAsync()
    {
        var authors = await _authorRepository.GetAllAuthorsAsync();
        if (!authors.Any())
            throw new NotFoundException("Нет данных ни об одном авторе");
        return authors.ToDtos();
    }
        

    public async Task<GetAuthorDto?> GetAuthorByIdAsync(int id)
    {
        var author = await _authorRepository.GetAuthorByIdAsync(id);
        if (author != null)
            return author.ToDto();
        
        throw new NotFoundException($"Автор с Id {id} не найден.");
    }

    public async Task<GetAuthorBooksDto> GetAuthorBooksAsync(int id)
    {
        var author = await _authorRepository.GetAuthorByIdAsync(id);
        if (author != null)
            return author.ToGetAuthorBooksDto();
        
        throw new NotFoundException($"Автор с Id {id} не найден.");
    }

    public async Task<List<GetAuthorDto>> SearchAuthorsAsync(string name)
    {
        var authors = await _authorRepository.SearchAuthorsAsync(name);
        if (!authors.Any())
            throw new NotFoundException("Поиск не дал результатов");
        
        return authors.ToDtos();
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