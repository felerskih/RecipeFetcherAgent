public sealed class AppSettingsValidationException : InvalidOperationException
{
    public AppSettingsValidationException(string message)
        : base(message)
    {
    }
}
