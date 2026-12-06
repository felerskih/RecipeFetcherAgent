public sealed class MissingConfigurationException : InvalidOperationException
{
    private MissingConfigurationException(string message)
        : base(message)
    {
    }

    public static MissingConfigurationException ForEnvironmentVariables(params string[] variableNames)
    {
        ArgumentNullException.ThrowIfNull(variableNames);
        if (variableNames.Length == 0 || variableNames.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("At least one non-empty variable name is required.", nameof(variableNames));

        return new MissingConfigurationException(
            $"Required environment variables are missing: {string.Join(", ", variableNames)}.");
    }
}
