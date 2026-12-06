public sealed class GmailSmtpEmailSender : IEmailSender
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;

    private readonly string _gmailAddress;
    private readonly string _appPassword;
    private readonly IGmailSmtpServiceClient _transport;

    public GmailSmtpEmailSender(
        string gmailAddress,
        string appPassword,
        IGmailSmtpServiceClient? transport = null)
    {
        if (string.IsNullOrWhiteSpace(gmailAddress))
            throw new ArgumentException("A Gmail sender address is required.", nameof(gmailAddress));
        if (string.IsNullOrWhiteSpace(appPassword))
            throw new ArgumentException("A Gmail app password is required.", nameof(appPassword));

        _gmailAddress = gmailAddress.Trim();
        _appPassword = appPassword.Replace(" ", string.Empty, StringComparison.Ordinal);
        _transport = transport ?? new GmailSmtpServiceClient();
    }

    public static GmailSmtpEmailSender FromEnvironment()
    {
        var gmailAddress = Environment.GetEnvironmentVariable("GMAIL_ADDRESS");
        var appPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");
        if (string.IsNullOrWhiteSpace(gmailAddress) || string.IsNullOrWhiteSpace(appPassword))
            throw new InvalidOperationException(
                "Set GMAIL_ADDRESS and GMAIL_APP_PASSWORD environment variables to enable recipe email delivery.");

        return new GmailSmtpEmailSender(gmailAddress, appPassword);
    }

    public Task SendAsync(
        string recipientEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default) =>
        _transport.SendAsync(
            SmtpHost,
            SmtpPort,
            _gmailAddress,
            _appPassword,
            recipientEmail,
            subject,
            body,
            cancellationToken);
}
