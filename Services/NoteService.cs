using JwtLearning.Api.Data;
using JwtLearning.Api.DTOs;
using JwtLearning.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JwtLearning.Api.Services;

public sealed class NoteService(AppDbContext dbContext) : INoteService
{
    public async Task<IReadOnlyList<NoteResponse>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Notes
            .AsNoTracking()
            .Where(note => note.UserId == userId)
            .OrderBy(note => note.Id)
            .Select(note => new NoteResponse(note.Id, note.Title, note.Content))
            .ToListAsync(cancellationToken);
    }

    public async Task<NoteResponse?> GetByIdForUserAsync(
        int noteId,
        int userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Notes
            .AsNoTracking()
            .Where(note => note.Id == noteId && note.UserId == userId)
            .Select(note => new NoteResponse(note.Id, note.Title, note.Content))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<NoteResponse> CreateForUserAsync(
        int userId,
        CreateNoteRequest request,
        CancellationToken cancellationToken)
    {
        var note = new Note
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Content = request.Content
        };

        dbContext.Notes.Add(note);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new NoteResponse(note.Id, note.Title, note.Content);
    }
}
