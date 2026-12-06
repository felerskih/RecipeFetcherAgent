namespace RecipeRecommender;

public static class AgentFactoryResolver
{
    private const string AnthropicProvider = "anthropic";

    public static IAgentFactory Resolve(string provider)
    {
        return provider.Trim().ToLowerInvariant() switch
        {
            AnthropicProvider => new AnthropicAgentFactory(),
            _ => throw UnsupportedAgentProviderException.ForProvider(provider, AnthropicProvider)
        };
    }
}
