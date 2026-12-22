namespace LocalAIChat.Core;

public record AppSettings(
    string? ModelPath = null,
    string SystemPrompt = "You are a helpful assistant.",
    float Temperature = 0.7f,
    int MaxTokens = 1024
)
{
    public GenerationSettings ToGenerationSettings() => new(SystemPrompt, Temperature, MaxTokens);
}