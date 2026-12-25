using System.Data.Entity;
using LinqKit;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Data.DTOs.Note;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class NoteService(
    INerdHerdDbContextBase dbContext,
    ICurrentNerdService currentNerdService,
    IModerationAPIService moderationAPIService,
    DefaultImagesSettings imagesSettings
) : INoteService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly IModerationAPIService _moderationAPIService = moderationAPIService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<NoteDTO>> CreateNoteAsync(int insightId, NoteCreationOrUpdateDTO dto)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NoteDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var insight = await _dbContext.Insights.FindAsync(insightId);
        if (insight is null)
        {
            return Result<NoteDTO>.Fail(
                ErrorType.NotFound,
                "No insight was found with the provided ID."
            );
        }

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, insight.HerdId);
        if (herdNerd is null)
        {
            return Result<NoteDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to post notes."
            );
        }

        var note = new Note
        {
            Comment = dto.Comment,
            InsightId = insightId,
            NerdId = nerd.Id,
        };

        var nsfwDetectionResult = await _moderationAPIService.DetectNoteNSFW(dto);
        if (!nsfwDetectionResult.Success)
        {
            return Result<NoteDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting the moderation service: {nsfwDetectionResult.Error}"
            );
        }

        note.IsAutoFlaggedNSFW = !nsfwDetectionResult.Data.OmniResult.IsFlagged;
        note.NSFWConfidenceScore = nsfwDetectionResult.Data.OmniResult.Categories.First().Value;

        var nsfwDetectionInterpretation = InterpretNSFWDetectionResult(
            nsfwDetectionResult.Data,
            herdNerd.Herd.AllowNSFW
        );

        switch (nsfwDetectionInterpretation.ModerationStatus)
        {
            case ModerationStatusEnum.Accept:
                break;
            case ModerationStatusEnum.Manual:
                note.Status = StatusEnum.PendingModeration;
                break;
            case ModerationStatusEnum.Reject:
                var message = "The provided tecxt was found to violate our policy.";
                if (nsfwDetectionInterpretation.Labels.Count > 0)
                {
                    message +=
                        $" Found labels: {string.Join(", ", nsfwDetectionInterpretation.Labels)}";
                }
                return Result<NoteDTO>.Fail(ErrorType.BadRequest, message);
        }

        _dbContext.Notes.Add(note);
        await _dbContext.SaveChangesAsync();
        return Result<NoteDTO>.Ok(new NoteDTO(note, _imagesSettings));
    }

    public async Task<Result<List<NoteDTO>>> GetInsightNotesAsync(
        int insightId,
        SortEnum sort = SortEnum.Hot,
        int page = 1,
        int pageSize = 10
    )
    {
        var insight = await _dbContext.Insights.FindAsync(insightId);
        if (insight is null)
        {
            return Result<List<NoteDTO>>.Fail(
                ErrorType.NotFound,
                "No insight was found with the provided ID."
            );
        }

        var notesQuery = _dbContext.Notes.Where(note => note.InsightId == insight.Id);

        notesQuery = sort switch
        {
            SortEnum.Hot => notesQuery.OrderByDescending(note =>
                Note.KudosCountExpr.Invoke(note) - Note.CritsCountExpr.Invoke(note)
            ),
            SortEnum.New => notesQuery.OrderByDescending(note =>
                Math.Log10(
                    Math.Max(
                        Math.Abs(
                            Note.KudosCountExpr.Invoke(note) - Note.CritsCountExpr.Invoke(note)
                        ),
                        1
                    )
                )
                + (
                    (
                        Note.KudosCountExpr.Invoke(note) - Note.CritsCountExpr.Invoke(note) > 0
                            ? 1.0
                        : Note.KudosCountExpr.Invoke(note) - Note.CritsCountExpr.Invoke(note) < 0
                            ? -1.0
                        : 0.0
                    )
                    * (note.CreatedAt - DateTime.MinValue).TotalSeconds
                    / 45000.0
                )
            ),
            SortEnum.Top => notesQuery.OrderByDescending(note => note.CreatedAt),
            _ => notesQuery,
        };

        var notes = await notesQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Result<List<NoteDTO>>.Ok([
            .. notes.Select(note => new NoteDTO(note, _imagesSettings)),
        ]);
    }

    public async Task<Result<List<NoteDTO>>> GetMyNotesAsync(int page = 0, int pageSize = 10)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<List<NoteDTO>>.Fail(
                ErrorType.Unauthorized,
                "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;
        var matchingNotes = await _dbContext
            .Notes.Where(note => note.NerdId == nerd.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<List<NoteDTO>>.Ok([
            .. matchingNotes.Select(note => new NoteDTO(note, _imagesSettings)),
        ]);
    }

    public async Task<Result<TimeStampedMessageDTO>> RemoveNoteAsync(int noteId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var note = await _dbContext.Notes.FindAsync(noteId);
        if (note is null)
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.NotFound,
                "No note was found with the given ID."
            );

        if (note.NerdId != nerd.Id)
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.Forbidden,
                "You are not authorized to remove another person's notes."
            );

        note.Status = StatusEnum.DeletedByNerd;
        await _dbContext.SaveChangesAsync();
        return Result<TimeStampedMessageDTO>.Ok(
            new() { Message = "Note has been deleted successfully.", TimeStamp = DateTime.Now }
        );
    }

    public async Task<Result<NoteDTO>> UpdateNoteAsync(int noteId, NoteCreationOrUpdateDTO dto)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NoteDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var note = await _dbContext.Notes.FindAsync(noteId);
        if (note is null)
            return Result<NoteDTO>.Fail(ErrorType.NotFound, "No note was found with the given ID.");

        if (note.NerdId != nerd.Id)
            return Result<NoteDTO>.Fail(
                ErrorType.Forbidden,
                "You are not authorized to modify another person's notes."
            );

        var nsfwDetectionResult = await _moderationAPIService.DetectNoteNSFW(dto);
        if (!nsfwDetectionResult.Success)
        {
            return Result<NoteDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting  the moderation service: {nsfwDetectionResult.Error}"
            );
        }

        note.IsAutoFlaggedNSFW = !nsfwDetectionResult.Data.OmniResult.IsFlagged;
        note.NSFWConfidenceScore = nsfwDetectionResult.Data.OmniResult.Categories.First().Value;

        var nsfwDetectionInterpretation = InterpretNSFWDetectionResult(
            nsfwDetectionResult.Data,
            note.Insight.Herd.AllowNSFW
        );

        switch (nsfwDetectionInterpretation.ModerationStatus)
        {
            case ModerationStatusEnum.Accept:
                break;
            case ModerationStatusEnum.Manual:
                note.Status = StatusEnum.PendingModeration;
                break;
            case ModerationStatusEnum.Reject:
                var message = "The provided text was found to violate our policy.";
                if (nsfwDetectionInterpretation.Labels.Count > 0)
                {
                    message +=
                        $" Found labels: {string.Join(", ", nsfwDetectionInterpretation.Labels)}";
                }
                return Result<NoteDTO>.Fail(ErrorType.BadRequest, message);
        }

        note.Comment = dto.Comment;

        await _dbContext.SaveChangesAsync();
        return Result<NoteDTO>.Ok(new NoteDTO(note, _imagesSettings));
    }

    private NSFWDetectionInterpretationDTO InterpretNSFWDetectionResult(
        NSFWDetectionResponseDTO dto,
        bool allowNSFW
    )
    {
        if (dto.OmniResult.IsFlagged)
        {
            if (allowNSFW)
            {
                if (dto.ClipResult is not null && dto.ClipResult.IsFlagged)
                {
                    return new()
                    {
                        ModerationStatus = ModerationStatusEnum.Reject,
                        Labels = [.. dto.OmniResult.Categories.Select(category => category.Key)],
                    };
                }
                if (dto.DetoxifyResult.IsFlagged)
                {
                    return new()
                    {
                        ModerationStatus = ModerationStatusEnum.Reject,
                        Labels =
                        [
                            .. dto.DetoxifyResult.Labels.Select(label => label[0].ToString()),
                        ],
                    };
                }
                return new()
                {
                    ModerationStatus = ModerationStatusEnum.Manual,
                    Labels = [.. dto.OmniResult.Categories.Select(category => category.Key)],
                };
            }
            return new()
            {
                ModerationStatus = ModerationStatusEnum.Reject,
                Labels = [.. dto.OmniResult.Categories.Select(category => category.Key)],
            };
        }
        return new() { ModerationStatus = ModerationStatusEnum.Accept };
    }
}
