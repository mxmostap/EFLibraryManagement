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

    public async Task<Author> AddAuthorAsync(Author author)
    {
        foreach (var book in author.Books)
        {
            if (!await _bookRepository.BookExistsAsync(book.Id))
                throw new ArgumentException("Книга с указанным ID не существует!");
        }

        return await _authorRepository.AddAuthorAsync(author);
    }

    public async Task<Author?> UpdateAuthorAsync(Author author)
    {
        var existingAuthor = await _authorRepository.GetAuthorByIdAsync(author.Id);
        if (existingAuthor != null)
        {
            foreach (var book in author.Books)
            {
                if (!await _bookRepository.BookExistsAsync(book.Id))
                    throw new ArgumentException("Книга с указанным ID не существует!");
            }

            return await _authorRepository.UpdateAuthorAsync(author);
        }

        throw new NotFoundException($"Автор с Id {author.Id} не найден.");
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var author = await _authorRepository.GetAuthorByIdAsync(id);
        if (author != null)
            return await _authorRepository.DeleteAuthorAsync(id);
         
        throw new NotFoundException($"Автор с Id {id} не найден.");
    }
}