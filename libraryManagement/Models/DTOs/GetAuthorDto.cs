namespace libraryManagement.Models.DTOs;

public class GetAuthorDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly DateOfBirth { get; set; }
}