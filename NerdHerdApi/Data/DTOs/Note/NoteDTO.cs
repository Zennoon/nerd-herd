using LinqKit;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Note;

public class NoteDTO(Models.Note note, DefaultImagesSettings imagesSettings)
{
    public int Id { get; set; } = note.Id;
    public DateTime CreatedAt { get; set; } = note.CreatedAt;
    public string Comment { get; set; } = note.Comment;
    public bool IsEdited { get; set; } = note.IsEdited;
    public bool IsAutoFlaggedNSFW { get; set; } = note.IsAutoFlaggedNSFW;
    public StatusEnum Status { get; set; } = note.Status;
    public int Kudos { get; set; } = Models.Note.KudosCountExpr.Invoke(note);
    public int Crits { get; set; } = Models.Note.CritsCountExpr.Invoke(note);
    public NerdDTO? Nerd { get; set; } = note.Nerd is null ? null : new(note.Nerd, imagesSettings);
    public InsightDTO? Insight { get; set; } = note.Insight is null ? null : new(note.Insight, imagesSettings);
}