using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Note;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class NoteReactionService(INerdHerdDbContextBase dbContext, ICurrentNerdService currentNerdService, DefaultImagesSettings imagesSettings): INoteReactionService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<NoteReactionDTO>> DislikeNoteAsync(int noteId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NoteReactionDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var note = await _dbContext.Notes.FindAsync(noteId);
        if (note is null)
        {
            return Result<NoteReactionDTO>.Fail(
                ErrorType.NotFound,
                "No note was found with the provided ID."
            );
        }

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, note.Insight.HerdId);
        if (herdNerd is null)
        {
            return Result<NoteReactionDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to give a kudos or a crit to an note."
            );
        }

        var reaction = await _dbContext.NoteReactions.FindAsync(nerd.Id, note.Id);

        if (reaction is null)
        {
            reaction = new NoteReaction
            {
                Nerd = nerd,
                Note = note,
                Reaction = Reaction.Crit
            };
            _dbContext.NoteReactions.Add(reaction);
        }
        else if (reaction.Reaction == Reaction.Kudos)
        {
            reaction.Reaction = Reaction.Crit;
        }
        else
        {
            _dbContext.NoteReactions.Remove(reaction);
        }
        
        await _dbContext.SaveChangesAsync();
        return Result<NoteReactionDTO>.Ok(new(reaction, _imagesSettings));
    }

    public async Task<Result<NoteReactionDTO>> LikeNoteAsync(int noteId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NoteReactionDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var note = await _dbContext.Notes.FindAsync(noteId);
        if (note is null)
        {
            return Result<NoteReactionDTO>.Fail(
                ErrorType.NotFound,
                "No note was found with the provided ID."
            );
        }

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, note.Insight.HerdId);
        if (herdNerd is null)
        {
            return Result<NoteReactionDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to give a kudos or a crit to an note."
            );
        }

        var reaction = await _dbContext.NoteReactions.FindAsync(nerd.Id, note.Id);

        if (reaction is null)
        {
            reaction = new NoteReaction
            {
                Nerd = nerd,
                Note = note,
                Reaction = Reaction.Kudos
            };
            _dbContext.NoteReactions.Add(reaction);
        }
        else if (reaction.Reaction == Reaction.Crit)
        {
            reaction.Reaction = Reaction.Kudos;
        }
        else
        {
            _dbContext.NoteReactions.Remove(reaction);
        }
        
        await _dbContext.SaveChangesAsync();
        return Result<NoteReactionDTO>.Ok(new(reaction, _imagesSettings));    
    }
}