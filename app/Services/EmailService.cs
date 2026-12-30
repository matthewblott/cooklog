namespace Cooklog.Services;

using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;
using MimeKit;

public interface IEmailService
{
  Task SendSignInCodeAsync(string emailAddress, string code, CancellationToken cancellationToken = default);
}

public sealed class EmailService : IEmailService
{
  public string Host { get; init; } = "localhost";
  public int Port { get; init; } = 1025; // 587
  public string Username { get; init; } = string.Empty;
  public string Password { get; init; } = string.Empty;
  public string FromAddress { get; init; } = "cooklog@example.com";
  public string FromName { get; init; } = "Cooklog";

  public async Task SendSignInCodeAsync(string emailAddress, string code, CancellationToken cancellationToken = default)
  {
    var message = new MimeMessage();

    message.From.Add(new MailboxAddress(FromName, FromAddress));
    message.To.Add(MailboxAddress.Parse(emailAddress));
    message.Subject = "Your Cooklog sign-in code";
    message.Body = new TextPart("plain")
    {
      Text = $"Your sign-in code is {code}. It expires in five minutes."
    };

    using var client = new SmtpClient();

    await client.ConnectAsync(Host, Port, SecureSocketOptions.None, cancellationToken);

    if (!string.IsNullOrWhiteSpace(Username))
    {
      await client.AuthenticateAsync(Username, Password, cancellationToken);
    }

    await client.SendAsync(message, cancellationToken);
    await client.DisconnectAsync(true, cancellationToken);
  }
}
