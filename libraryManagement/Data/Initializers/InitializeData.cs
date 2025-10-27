using libraryManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace libraryManagement.Data.Initializers;

public class InitializeData
{
    public static async Task InitializeAuthorsAsync(LibraryDbContext context)
    {
        if (!await context.Authors.AnyAsync())
        {
            var authors = new List<Author>
            {
                new Author
                {
                    Id = 1,
                    Name = "Александр Пушкин",
                    DateOfBirth = new DateOnly(1799, 6, 6),
                    Books = new List<Book>
                    {
                        new Book
                        {
                            Id = 3,
                            Title = "Евгений Онегин",
                            PublishedYear = 2015,
                            AuthorId = 1
                        }
                    }
                },
                new Author
                {
                    Id = 2,
                    Name = "Сергей Есенин",
                    DateOfBirth = new DateOnly(1895, 10, 3),
                    Books = new List<Book>
                    {
                        new Book
                        {
                            Id = 1,
                            Title = "Письмо к женщине",
                            PublishedYear = 2012,
                            AuthorId = 2
                        },
                        new Book
                        {
                            Id = 2,
                            Title = "Клен ты мой опавший",
                            PublishedYear = 2017,
                            AuthorId = 2
                        }
                    }
                }
            };
            context.Authors.AddRange(authors);
            context.SaveChanges();
        }
    }

    public static async Task InitializeBooksAsync(LibraryDbContext context)
    {
        if (!await context.Books.AnyAsync())
        {
            var books = new List<Book>
            {
                new Book
                {
                    Id = 1,
                    Title = "Письмо к женщине",
                    PublishedYear = 2012,
                    AuthorId = 2
                },
                new Book
                {
                    Id = 2,
                    Title = "Клен ты мой опавший",
                    PublishedYear = 2017,
                    AuthorId = 2
                },
                new Book
                {
                    Id = 3,
                    Title = "Евгений Онегин",
                    PublishedYear = 2015,
                    AuthorId = 1
                },
            };
        
            context.Books.AddRange(books);
            context.SaveChanges();
        }
    }
}