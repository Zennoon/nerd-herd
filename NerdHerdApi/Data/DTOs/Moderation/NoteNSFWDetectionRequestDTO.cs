using NerdHerdApi.Data.DTOs.Note;

namespace NerdHerdApi.Data.DTOs.Moderation;

public class NoteNSFWDetectionRequestDTO(NoteCreationOrUpdateDTO dto)
{
    public string NoteText { get; set; } = dto.Comment;

    public MultipartFormDataContent ToMultipartContent()
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(NoteText), "note_text" }
        };

        return form;
    }
}