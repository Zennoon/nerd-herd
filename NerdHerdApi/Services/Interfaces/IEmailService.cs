using NerdHerdApi.Models;

namespace NerdHerdApi.Services.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(Message message);
}