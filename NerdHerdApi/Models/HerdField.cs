namespace NerdHerdApi.Models;

public class HerdField: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int HerdId { get; set; }
    public required Herd Herd { get; set; }

    public int FieldId { get; set; }
    public required Field Field { get; set; }
}