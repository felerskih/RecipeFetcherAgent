public interface IGmailSmtpServiceClient
{
    Task SendAsync(
        string host,
        int port,
        string gmailAddress,
        string appPassword,
        string recipientEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default);
}
