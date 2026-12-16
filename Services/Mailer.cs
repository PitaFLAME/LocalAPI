using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;
using System.Net;
using MimeKit.Utils;

namespace LocalApiNet.Services;

public class Mailer(IConfiguration config)
{
    public async Task SendAsync(string to, string subject, string body)
    {
        var user = config["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User is not set");
        var password = config["Smtp:Password"] ?? throw new InvalidOperationException("Smtp:Password is not set");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Pita Support", user));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        var builder = new BodyBuilder { TextBody = body };

        var image = builder.LinkedResources.Add(Path.Combine(AppContext.BaseDirectory, "Assets", "signature.png"));
        image.ContentId = MimeUtils.GenerateMessageId();

        var html = WebUtility.HtmlEncode(body).ReplaceLineEndings("<br>");
        builder.HtmlBody = $"""<p>{html}</p><img src="cid:{image.ContentId}" alt="Pita.blue Support" width="400">""";

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(user, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}