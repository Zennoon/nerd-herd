using NerdHerdApi.Data.DTOs.Note;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface INoteService
{
    Task<Result<List<NoteDTO>>> GetMyNotesAsync(int page = 0, int pageSize = 10);
    Task<Result<List<NoteDTO>>> GetInsightNotesAsync(int insightId, SortEnum sort = SortEnum.Hot, int page = 1, int pageSize = 10);
    Task<Result<NoteDTO>> CreateNoteAsync(int insightId, NoteCreationOrUpdateDTO dto);
    Task<Result<NoteDTO>> UpdateNoteAsync(int noteId, NoteCreationOrUpdateDTO dto);
    Task<Result<TimeStampedMessageDTO>> RemoveNoteAsync(int noteId);
}