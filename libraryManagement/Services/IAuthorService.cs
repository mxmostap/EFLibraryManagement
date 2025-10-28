using libraryManagement.Models.DTOs;
using libraryManagement.Models.Entities;

namespace libraryManagement.Services;

public interface IAuthorService
{
    Task<List<Author>> GetAllAuthorsAsync();
    Task<Author?> GetAuthorByIdAsync(int id);
    Task<Author> AddAuthorAsync(CreateAuthorDto authorDto);
    Task<Author?> UpdateAuthorAsync(int id, CreateAuthorDto authorDto);
    Task<bool> DeleteAuthorAsync(int id);
}