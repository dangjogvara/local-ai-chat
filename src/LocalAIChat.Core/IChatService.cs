namespace LocalAIChat.Core;

public interface IChatService
{
    IAsyncEnumerable<string> StreamReplyAsync(IReadOnlyList<ChatMessage> history, CancellationToken cancellationToken = default);
}
