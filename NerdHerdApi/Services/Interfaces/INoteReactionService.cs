using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Note;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface INoteReactionService
{
    Task<Result<NoteReactionDTO>> LikeNoteAsync(int noteId);
    Task<Result<NoteReactionDTO>> DislikeNoteAsync(int noteId);
}