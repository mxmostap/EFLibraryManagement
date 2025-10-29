using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;

namespace libraryManagement.Services;

public interface IBookService
{
    Task<List<GetBookDto>> GetAllBooksAsync();
    Task<List<GetBookDto>> GetBooksPublishedAfterYearAsync(int year);
    Task<GetBookDto> GetBookByIdAsync(int id);
    Task<Book> AddBookAsync(CreateBookDto bookDto);
    Task<Book?> UpdateBookAsync(int id, CreateBookDto bookDto);
    Task<bool> DeleteBookAsync(int id);
}