using MimeKit;

namespace NerdHerdApi.Models;

// Not to be saved in the database
public class Message
{
    public List<MailboxAddress> To { get; set; } = [];
    public string Subject { get; set; } = null!;
    public string Content { get; set; } = null!;

    public Message(IEnumerable<string> to, string subject, string content)
    {
        To = [];
        To.AddRange(to.Select(addr => new MailboxAddress("NerdHerd", addr)));
        Subject = subject;
        Content = content;
    }
}
