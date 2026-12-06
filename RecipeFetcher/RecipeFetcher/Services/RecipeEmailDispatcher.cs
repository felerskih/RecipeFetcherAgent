public sealed class RecipeEmailDispatcher
{
    private readonly IEmailSender _emailSender;

    public RecipeEmailDispatcher(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public async Task SendRecommendationsAsync(
        IEnumerable<Resident> residents,
        string recommendations,
        CancellationToken cancellationToken = default)
    {
        foreach (var resident in residents)
        {
            var body = $"Hi {resident.Name},\n\nHere are this week's recipe recommendations:\n\n{recommendations}";
            await _emailSender.SendAsync(
                resident.Email,
                "Recipe recommendations for your household",
                body,
                cancellationToken);
        }
    }
}
