namespace JwtLearning.Api.Models;

public sealed class Note
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Title { get; set; }
    public string? Content { get; set; }
    public AppUser User { get; set; } = null!;
}
