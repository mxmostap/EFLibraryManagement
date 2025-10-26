using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;

namespace libraryManagement.extensions.mapping;

public static class AuthorMappingExtensions
{
    public static Author ToEntity(this CreateAuthorDto dto)
    {
        return new Author
        {
            Name = dto.Name.Trim(),
            DateOfBirth = dto.DateOfBirth,
            Books = GetBooks(dto.Books)
        };
    }
    
    public static Author ToEntity(this CreateAuthorDto dto, int id)
    {
        return new Author
        {
            Id = id,
            Name = dto.Name.Trim(),
            DateOfBirth = dto.DateOfBirth,
            Books = GetBooks(dto.Books)
        };
    }

    private static List<Book?> GetBooks(List<int> books)
    {
        return null;
    }
}