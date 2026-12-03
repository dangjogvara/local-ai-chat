namespace LocalAIChat.App.Models;

public enum ChatRole
{
    User,
    Assistant
}

public class ChatMessage(ChatRole role, string content)
{
    public ChatRole Role { get; } = role;
    public string Content { get; } = content;
    public bool IsUser => Role == ChatRole.User;
}