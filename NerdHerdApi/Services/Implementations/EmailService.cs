using MailKit.Net.Smtp;
using MimeKit;
using NerdHerdApi.Data.Configurations;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;
    private readonly SmtpClient? _smtpClient;

    public EmailService(EmailSettings emailSettings, ILogger<EmailService> logger)
    {
        _emailSettings = emailSettings;
        _logger = logger;
        using var client = new SmtpClient();
        {
            try
            {
                client.Connect(_emailSettings.SmtpServer, _emailSettings.Port, true);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                client.Authenticate(_emailSettings.Username, _emailSettings.Password);

                _smtpClient = client;
            }
            catch (Exception e)
            {
                _logger.Log(LogLevel.Error, e.Message);
                throw e;
            }
        }
    }

    // Dispose of the connection in a destructor
    ~EmailService()
    {
        _smtpClient?.Disconnect(true);
        _smtpClient?.Dispose();
    }

    public async Task SendEmailAsync(Message message)
    {
        var emailMessage = CreateEmailMessage(message);

        await SendAsync(emailMessage);
    }

    private MimeMessage CreateEmailMessage(Message message)
    {
        var emailMessage = new MimeMessage();

        emailMessage.From.Add(new MailboxAddress("Nerd Herd", _emailSettings.From));
        emailMessage.To.AddRange(message.To);
        emailMessage.Subject = message.Subject;
        emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = message.Content };

        return emailMessage;
    }

    private async Task SendAsync(MimeMessage mailMessage)
    {
        if (_smtpClient is not null)
        {
            await _smtpClient.SendAsync(mailMessage);
        }
    }
}
