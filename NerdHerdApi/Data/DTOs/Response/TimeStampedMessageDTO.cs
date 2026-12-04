namespace NerdHerdApi.Data.DTOs.Response;

public class TimeStampedMessageDTO(string message, DateTime timeStamp)
{
    public required string Message { get; set; } = message;
    public DateTime TimeStamp { get; set; } = timeStamp;
}