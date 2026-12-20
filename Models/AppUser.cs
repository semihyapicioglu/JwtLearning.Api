namespace JwtLearning.Api.Models;

public sealed class AppUser
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
