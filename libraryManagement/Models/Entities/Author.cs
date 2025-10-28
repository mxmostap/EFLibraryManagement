namespace libraryManagement.Models.Entities;

public class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public List<Book> Books { get; set; } = new List<Book>();
}