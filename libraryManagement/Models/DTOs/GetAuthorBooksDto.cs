namespace libraryManagement.Models.DTOs;

public class GetAuthorBooksDto
{
    public required string Name { get; set; }
    public List<BookDto> Books { get; set; }
}