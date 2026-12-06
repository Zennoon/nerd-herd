namespace NerdHerdApi.Data.DTOs.Response;

public class TimeStampedMessageDTO
{
    public required string Message { get; set; }
    public DateTime TimeStamp { get; set; }
}