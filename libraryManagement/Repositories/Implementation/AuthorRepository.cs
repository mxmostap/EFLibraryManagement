using libraryManagement.Data;
using libraryManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace libraryManagement.Repositories.Implementation;

public class AuthorRepository: IAuthorRepository
{
    private readonly LibraryDbContext _context;
    
    public AuthorRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Author>> GetAllAuthorsAsync()
    {
        return await _context.Authors
            .Include(a => a.Books)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Author?> GetAuthorByIdAsync(int id)
    {
        return await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }
    
    public async Task<List<Author>> SearchAuthorsAsync(string name)
    {
        return await _context.Authors
            .Where(a => a.Name.StartsWith(name))
            .ToListAsync();
    }

    public async Task<Author> AddAuthorAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }
    
    public async Task<Author?> UpdateAuthorAsync(Author author)
    {
        var existingAuthor = await _context.Authors
            .FirstOrDefaultAsync(a => a.Id == author.Id);

        if (existingAuthor == null)
            return null;
        
        _context.Entry(existingAuthor).CurrentValues.SetValues(author);
        await _context.SaveChangesAsync();
        return existingAuthor;
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var author = await _context.Authors
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null)
            return false;

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AuthorExistsAsync(int id)
    {
        return await _context.Authors
            .AnyAsync(a => a.Id == id);
    }
    
    public async Task<bool> AuthorExistsAsync(string name)
    {
        return await _context.Authors
            .AnyAsync(a => a.Name == name);
    }
}