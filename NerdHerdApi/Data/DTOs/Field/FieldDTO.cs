namespace NerdHerdApi.Data.DTOs.Field;

public class FieldDTO(Models.Field field)
{
    public int Id { get; set; } = field.Id;
    public DateTime CreatedAt { get; set; } = field.CreatedAt;
    public string Name { get; set; } = field.Name;
}