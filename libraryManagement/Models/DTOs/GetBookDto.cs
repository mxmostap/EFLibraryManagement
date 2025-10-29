namespace libraryManagement.Models.DTOs;

public class GetBookDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required int PublishedYear { get; set; }
    public required string AuthorName { get; set; }
}