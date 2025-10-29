using libraryManagement.Extensions.Mapping;
using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;
using libraryManagement.Models.Exceptions;
using libraryManagement.Repositories;


namespace libraryManagement.Services.Implementation;

public class BookService: IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;

    public BookService(IBookRepository bookRepository, IAuthorRepository authorService)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorService;
    }

    public async Task<List<GetBookDto>> GetAllBooksAsync()
    {
        var books = await _bookRepository.GetAllBooksAsync();
        return books.ToDtos();
    }

    public async Task<List<GetBookDto>> GetBooksPublishedAfterYearAsync(int year)
    {
        if (year > DateTime.Now.Year)
            throw new BusinessException("Такой год ещё не наступил");
        
        var books = await _bookRepository.GetBooksPublishedAfterYearAsync(year);
        if (books.Count == 0)
            throw new NotFoundException($"Нет книг, опубликованных после {year} года");

        return books.ToDtos();
    }

    public async Task<GetBookDto> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetBookByIdAsync(id);
        if (book != null)
            return book.ToDto();
        
        throw new NotFoundException($"Книга с Id {id} не найдена!");
    }

    public async Task<Book> AddBookAsync(CreateBookDto bookDto)
    {
        if (!await _authorRepository.AuthorExistsAsync(bookDto.AuthorId))
            throw new ArgumentException("Автор с указанным ID не существует!");

        return await _bookRepository.AddBookAsync(bookDto.ToEntity());
    }
    
    public async Task<Book?> UpdateBookAsync(int id, CreateBookDto bookDto)
    {
        var existingBook = await _bookRepository.GetBookByIdAsync(id);
        if (existingBook != null)
        {
            if (!await _authorRepository.AuthorExistsAsync(bookDto.AuthorId))
                throw new ArgumentException("Автор с указанным ID не существует!");

            return await _bookRepository.UpdateBookAsync(bookDto.ToEntity());
        }

        throw new NotFoundException($"Книга с Id {id} не найдена");
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetBookByIdAsync(id);
        if (book != null)
            return await _bookRepository.DeleteBookAsync(id);
        
        throw new NotFoundException($"Книга с Id {id} не найдена.");
    }
}