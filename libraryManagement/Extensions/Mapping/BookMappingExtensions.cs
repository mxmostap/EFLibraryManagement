using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;

namespace libraryManagement.Extensions.Mapping;

public static class BookMappingExtensions
{
    public static Book ToEntity(this CreateBookDto dto)
    {
        return new Book
        {
            Title = dto.Title.Trim(),
            PublishedYear = dto.PublishedYear,
            AuthorId = dto.AuthorId
        };
    }
    
    public static Book ToEntity(this CreateBookDto dto, int id)
    {
        return new Book
        {
            Id = id,
            Title = dto.Title.Trim(),
            PublishedYear = dto.PublishedYear,
            AuthorId = dto.AuthorId
        };
    }
    
    public static GetBookDto ToDto(this Book book)
    {
        return new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            PublishedYear = book.PublishedYear,
            AuthorName = book.Author.Name
        };
    }

    public static List<GetBookDto> ToDtos(this List<Book> books)
        => books.Select(b => b.ToDto()).ToList();
    
    public static BookDto ToBookDto(this Book book)
    {
        return new BookDto
        {
            Title = book.Title,
            PublishedYear = book.PublishedYear,
        };
    }
    public static List<BookDto> ToBookDtos(this List<Book> books)
        => books.Select(b => b.ToBookDto()).ToList();
}