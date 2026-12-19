using System.ComponentModel.DataAnnotations;

namespace JwtLearning.Api.DTOs;

/// <summary>Payload for registering a new user.</summary>
public sealed record RegisterRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public required string Name { get; init; }

    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}

/// <summary>Payload for signing in an existing user.</summary>
public sealed record LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}

/// <summary>Represents an authenticated user returned by the API.</summary>
public sealed record AuthResponse(int Id, string Name, string Email);

/// <summary>Represents a successful login and access token.</summary>
public sealed record LoginResponse(
    int Id,
    string Name,
    string Email,
    string AccessToken,
    DateTimeOffset ExpiresAt);
