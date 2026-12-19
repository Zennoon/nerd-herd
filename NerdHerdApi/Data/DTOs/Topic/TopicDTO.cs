namespace NerdHerdApi.Data.DTOs.Topic;

public class TopicDTO(Models.Topic topic)
{
    public int Id { get; set; } = topic.Id;
    public DateTime CreatedAt { get; set; } = topic.CreatedAt;
    public string Name { get; set; } = topic.Name;
}