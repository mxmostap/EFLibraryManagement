using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;

namespace libraryManagement.Services;

public interface IAuthorService
{
    Task<List<GetAuthorDto>> GetAllAuthorsAsync();
    Task<GetAuthorDto?> GetAuthorByIdAsync(int id);
    Task<GetAuthorBooksDto> GetAuthorBooksAsync(int id);
    Task<List<GetAuthorDto>> SearchAuthorsAsync(string name);
    Task<Author> AddAuthorAsync(CreateAuthorDto authorDto);
    Task<Author?> UpdateAuthorAsync(int id, CreateAuthorDto authorDto);
    Task<bool> DeleteAuthorAsync(int id);
}