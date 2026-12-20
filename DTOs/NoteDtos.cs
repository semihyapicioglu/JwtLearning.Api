using System.ComponentModel.DataAnnotations;

namespace JwtLearning.Api.DTOs;

/// <summary>Payload for creating a note owned by the authenticated user.</summary>
public sealed record CreateNoteRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public required string Title { get; init; }

    [StringLength(4000)]
    public string? Content { get; init; }
}

/// <summary>Represents a note returned by the API.</summary>
public sealed record NoteResponse(int Id, string Title, string? Content);
