using JwtLearning.Api.DTOs;

namespace JwtLearning.Api.Services;

public interface INoteService
{
    Task<IReadOnlyList<NoteResponse>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<NoteResponse?> GetByIdForUserAsync(
        int noteId,
        int userId,
        CancellationToken cancellationToken);

    Task<NoteResponse> CreateForUserAsync(
        int userId,
        CreateNoteRequest request,
        CancellationToken cancellationToken);
}
