public sealed class UnsupportedAgentProviderException : InvalidOperationException
{
    private UnsupportedAgentProviderException(string message)
        : base(message)
    {
    }

    public static UnsupportedAgentProviderException ForProvider(
        string provider,
        params string[] supportedProviders)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentNullException.ThrowIfNull(supportedProviders);
        if (supportedProviders.Length == 0 || supportedProviders.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException(
                "At least one non-empty supported provider is required.",
                nameof(supportedProviders));

        return new UnsupportedAgentProviderException(
            $"Unsupported LLM provider '{provider}'. Supported providers: {string.Join(", ", supportedProviders)}.");
    }
}
