using System.Net;
using System.Net.Mail;

public sealed class GmailSmtpServiceClient : IGmailSmtpServiceClient
{
    public async Task SendAsync(
        string host,
        int port,
        string gmailAddress,
        string appPassword,
        string recipientEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        using var message = new MailMessage(gmailAddress, recipientEmail, subject, body);
        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(gmailAddress, appPassword)
        };

        await client.SendMailAsync(message, cancellationToken);
    }
}
