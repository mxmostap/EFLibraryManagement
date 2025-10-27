using System.Text.Json.Serialization;
using libraryManagement.Data;
using libraryManagement.Data.Initializers;
using libraryManagement.Data.TemporaryStorage;
using libraryManagement.Data.TemporaryStorage.Implementation;
using libraryManagement.Models.Entities;
using libraryManagement.Repositories;
using libraryManagement.Repositories.Implementation;
using libraryManagement.Services;
using libraryManagement.Services.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace libraryManagement.Extensions;

public static class DependencyInjectionExtensions
{
    public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.WriteIndented = true;
            });
        services.Configure<RouteOptions>(options => { options.LowercaseUrls = true; });

        services.AddDbContext<LibraryDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IBookRepository, BookRepository>();

        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IBookService, BookService>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v2", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Library API",
                Version = "v2",
                Description = "Web API для управления библиотекой"
            });
        });
    }

    public static async Task ConfigurePipeline(this WebApplication app)
    {
        app.UseGlobalErrorHandling();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

            await dbContext.Database.MigrateAsync();

            await InitializeData.InitializeAuthorsAsync(dbContext);
            await InitializeData.InitializeBooksAsync(dbContext);
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.MapControllers();
    }
}