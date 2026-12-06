namespace RecipeFetcher.Tests;

[Collection(EnvironmentVariableTestCollection.Name)]
public sealed class GmailSmtpEmailSenderTests
{
    [Fact]
    public async Task SendAsync_UsesGmailSmtpAndForwardsEmailDetails()
    {
        var transport = new RecordingGmailSmtpServiceClient();
        var sender = new GmailSmtpEmailSender(
            "  sender@gmail.com ",
            "abcd efgh ijkl mnop",
            transport);
        var body = $"Email body {Guid.NewGuid():N}";

        await sender.SendAsync("alex@example.test", "Recipe recommendations", body);

        Assert.Equal("smtp.gmail.com", transport.Host);
        Assert.Equal(587, transport.Port);
        Assert.Equal("sender@gmail.com", transport.GmailAddress);
        Assert.Equal("abcdefghijklmnop", transport.AppPassword);
        Assert.Equal("alex@example.test", transport.RecipientEmail);
        Assert.Equal("Recipe recommendations", transport.Subject);
        Assert.Equal(body, transport.Body);
    }

    [Fact]
    public async Task SendAsync_WhenTransportFails_PropagatesFailure()
    {
        var transport = new RecordingGmailSmtpServiceClient
        {
            ExceptionToThrow = new InvalidOperationException("SMTP delivery failed.")
        };
        var sender = new GmailSmtpEmailSender(
            "sender@gmail.com",
            "app-password",
            transport);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => sender.SendAsync("alex@example.test", "Recipe picks", "Recipe link"));

        Assert.Equal("SMTP delivery failed.", exception.Message);
    }

    [Fact]
    public void FromEnvironment_MissingCredentials_ThrowsMissingConfigurationExceptionWithNames()
    {
        var previousGmailAddress = Environment.GetEnvironmentVariable("GMAIL_ADDRESS");
        var previousAppPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");
        try
        {
            Environment.SetEnvironmentVariable("GMAIL_ADDRESS", null);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", null);

            var exception = Assert.Throws<MissingConfigurationException>(
                () => GmailSmtpEmailSender.FromEnvironment());

            Assert.Contains("GMAIL_ADDRESS", exception.Message);
            Assert.Contains("GMAIL_APP_PASSWORD", exception.Message);
            Assert.Equal(
                "Required environment variables are missing: GMAIL_ADDRESS, GMAIL_APP_PASSWORD.",
                exception.Message);
        }
        finally
        {
            Environment.SetEnvironmentVariable("GMAIL_ADDRESS", previousGmailAddress);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", previousAppPassword);
        }
    }

    [Theory]
    [InlineData("GMAIL_ADDRESS")]
    [InlineData("GMAIL_APP_PASSWORD")]
    public void FromEnvironment_OneMissingCredential_ReportsOnlyMissingVariable(string missingVariable)
    {
        var previousGmailAddress = Environment.GetEnvironmentVariable("GMAIL_ADDRESS");
        var previousAppPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");
        try
        {
            Environment.SetEnvironmentVariable(
                "GMAIL_ADDRESS",
                missingVariable == "GMAIL_ADDRESS" ? null : "sender@gmail.com");
            Environment.SetEnvironmentVariable(
                "GMAIL_APP_PASSWORD",
                missingVariable == "GMAIL_APP_PASSWORD" ? null : "app-password");

            var exception = Assert.Throws<MissingConfigurationException>(
                () => GmailSmtpEmailSender.FromEnvironment());

            Assert.Equal(
                $"Required environment variables are missing: {missingVariable}.",
                exception.Message);
        }
        finally
        {
            Environment.SetEnvironmentVariable("GMAIL_ADDRESS", previousGmailAddress);
            Environment.SetEnvironmentVariable("GMAIL_APP_PASSWORD", previousAppPassword);
        }
    }

    [Theory]
    [InlineData("", "app-password", "gmailAddress")]
    [InlineData("sender@gmail.com", "", "appPassword")]
    public void Constructor_MissingCredentials_ThrowsArgumentException(
        string gmailAddress,
        string appPassword,
        string parameterName)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new GmailSmtpEmailSender(gmailAddress, appPassword));

        Assert.Equal(parameterName, exception.ParamName);
    }

    private sealed class RecordingGmailSmtpServiceClient : IGmailSmtpServiceClient
    {
        public string? Host { get; private set; }

        public int Port { get; private set; }

        public string? GmailAddress { get; private set; }

        public string? AppPassword { get; private set; }

        public string? RecipientEmail { get; private set; }

        public string? Subject { get; private set; }

        public string? Body { get; private set; }

        public Exception? ExceptionToThrow { get; init; }

        public Task SendAsync(
            string host,
            int port,
            string gmailAddress,
            string appPassword,
            string recipientEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default)
        {
            if (ExceptionToThrow is not null)
                throw ExceptionToThrow;

            Host = host;
            Port = port;
            GmailAddress = gmailAddress;
            AppPassword = appPassword;
            RecipientEmail = recipientEmail;
            Subject = subject;
            Body = body;
            return Task.CompletedTask;
        }
    }
}
