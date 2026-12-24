namespace Library.Core.Models;

public class User
{
    public int Id { get; init; }
    public required string FullName { get; init; }
    public required string Email { get; init; }
}
