namespace NerdHerdApi.Models;

public class HerdField: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int HerdId { get; set; }
    public Herd Herd { get; set; } = null!;

    public int FieldId { get; set; }
    public Field Field { get; set; } = null!;
}