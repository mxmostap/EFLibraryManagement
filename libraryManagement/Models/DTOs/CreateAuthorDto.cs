using libraryManagement.Models.Entities;

namespace libraryManagement.Models.DTOs;

public class CreateAuthorDto
{
    public required string Name { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public List<int> Books { get; set; }
}