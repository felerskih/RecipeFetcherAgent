namespace RecipeFetcher.Tests;

public sealed class RecipeEmailDispatcherTests
{
    [Fact]
    public async Task SendRecommendationsAsync_SendsPersonalizedEmailToEachResidentInOrder()
    {
        var sender = new RecordingRecipeEmailSender();
        var dispatcher = new RecipeEmailDispatcher(sender);
        var residents = new[]
        {
            new Resident { Id = "alex", Name = "Alex", Email = "alex@example.test" },
            new Resident { Id = "jordan", Name = "Jordan", Email = "jordan@example.test" }
        };
        const string recommendations = "### Tomato pasta\nLink: https://example.test/tomato-pasta";

        await dispatcher.SendRecommendationsAsync(residents, recommendations);

        Assert.Collection(
            sender.Messages,
            message =>
            {
                Assert.Equal("alex@example.test", message.RecipientEmail);
                Assert.Equal("Recipe recommendations for your household", message.Subject);
                Assert.Contains("Hi Alex,", message.Body);
                Assert.Contains(recommendations, message.Body);
            },
            message =>
            {
                Assert.Equal("jordan@example.test", message.RecipientEmail);
                Assert.Equal("Recipe recommendations for your household", message.Subject);
                Assert.Contains("Hi Jordan,", message.Body);
                Assert.Contains(recommendations, message.Body);
            });
    }

    [Fact]
    public async Task SendRecommendationsAsync_WhenDeliveryFails_PropagatesFailure()
    {
        var sender = new RecordingRecipeEmailSender
        {
            ExceptionToThrow = new InvalidOperationException("SMTP delivery failed.")
        };
        var dispatcher = new RecipeEmailDispatcher(sender);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => dispatcher.SendRecommendationsAsync(
                [new Resident { Name = "Alex", Email = "alex@example.test" }],
                "Recipe links"));

        Assert.Equal("SMTP delivery failed.", exception.Message);
    }

    private sealed class RecordingRecipeEmailSender : IEmailSender
    {
        public List<SentMessage> Messages { get; } = [];

        public Exception? ExceptionToThrow { get; init; }

        public Task SendAsync(
            string recipientEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default)
        {
            if (ExceptionToThrow is not null)
                throw ExceptionToThrow;

            Messages.Add(new SentMessage(recipientEmail, subject, body));
            return Task.CompletedTask;
        }
    }

    private sealed record SentMessage(string RecipientEmail, string Subject, string Body);
}
