using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using JwtLearning.Api.DTOs;
using JwtLearning.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace JwtLearning.Api.Endpoints;

public static class NoteEndpoints
{
    public static WebApplication MapNoteEndpoints(this WebApplication app)
    {
        var notes = app.MapGroup("/api/notes")
            .RequireAuthorization();

        notes.MapGet("", async Task<Results<Ok<IReadOnlyList<NoteResponse>>, UnauthorizedHttpResult>> (
            ClaimsPrincipal user,
            INoteService noteService,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(user, out var userId))
            {
                return TypedResults.Unauthorized();
            }

            var response = await noteService.GetForUserAsync(userId, cancellationToken);
            return TypedResults.Ok(response);
        })
            .WithName("GetNotes")
            .WithSummary("Returns notes owned by the authenticated user")
            .Produces<IReadOnlyList<NoteResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

        notes.MapGet("/{id:int}",
            async Task<Results<Ok<NoteResponse>, NotFound, UnauthorizedHttpResult>> (
                int id,
                ClaimsPrincipal user,
                INoteService noteService,
                CancellationToken cancellationToken) =>
            {
                if (!TryGetUserId(user, out var userId))
                {
                    return TypedResults.Unauthorized();
                }

                var response = await noteService.GetByIdForUserAsync(
                    id,
                    userId,
                    cancellationToken);

                return response is null
                    ? TypedResults.NotFound()
                    : TypedResults.Ok(response);
            })
            .WithName("GetNoteById")
            .WithSummary("Returns a note owned by the authenticated user")
            .Produces<NoteResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        notes.MapPost("", async Task<Results<Created<NoteResponse>, UnauthorizedHttpResult>> (
            CreateNoteRequest request,
            ClaimsPrincipal user,
            INoteService noteService,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetUserId(user, out var userId))
            {
                return TypedResults.Unauthorized();
            }

            var response = await noteService.CreateForUserAsync(
                userId,
                request,
                cancellationToken);

            return TypedResults.Created($"/api/notes/{response.Id}", response);
        })
            .WithName("CreateNote")
            .WithSummary("Creates a note for the authenticated user")
            .Produces<NoteResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesValidationProblem();

        return app;
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out int userId) =>
        int.TryParse(user.FindFirstValue(JwtRegisteredClaimNames.Sub), out userId);
}
