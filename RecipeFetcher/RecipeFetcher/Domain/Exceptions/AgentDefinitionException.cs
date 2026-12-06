public sealed class AgentDefinitionException : InvalidOperationException
{
    private AgentDefinitionException(string message)
        : base(message)
    {
    }

    public static AgentDefinitionException MissingFrontmatter(string path) =>
        new($"'{path}' is missing YAML frontmatter delimited by '---'.");

    public static AgentDefinitionException EmptyOrMalformedFrontmatter(string path) =>
        new($"'{path}' has empty or malformed frontmatter.");

    public static AgentDefinitionException MissingRequiredField(string path, string fieldName) =>
        new($"'{path}' frontmatter is missing required field '{fieldName}'.");
}
