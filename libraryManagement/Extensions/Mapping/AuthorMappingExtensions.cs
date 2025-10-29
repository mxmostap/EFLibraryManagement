using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;

namespace libraryManagement.Extensions.Mapping;

public static class AuthorMappingExtensions
{
    public static Author ToEntity(this CreateAuthorDto dto)
    {
        return new Author
        {
            Name = dto.Name.Trim(),
            DateOfBirth = dto.DateOfBirth,
        };
    }
    
    public static Author ToEntity(this CreateAuthorDto dto, int id)
    {
        return new Author
        {
            Id = id,
            Name = dto.Name.Trim(),
            DateOfBirth = dto.DateOfBirth,
        };
    }

    public static GetAuthorDto ToDto(this Author author)
    {
        return new GetAuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            DateOfBirth = author.DateOfBirth
        };
    }

    public static List<GetAuthorDto> ToDtos(this List<Author> authors)
        => authors.Select(a => a.ToDto()).ToList();
    
    public static GetAuthorBooksDto ToGetAuthorBooksDto(this Author author)
    {
        return new GetAuthorBooksDto
        {
            Name = author.Name,
            Books = author.Books.ToBookDtos()
        };
    }
}