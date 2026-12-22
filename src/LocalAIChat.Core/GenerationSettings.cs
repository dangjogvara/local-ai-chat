namespace LocalAIChat.Core;

public record GenerationSettings(
    string SystemPrompt = "You are a helpful assistant.",
    float Temperature = 0.7f,
    int MaxTokens = 1024
);