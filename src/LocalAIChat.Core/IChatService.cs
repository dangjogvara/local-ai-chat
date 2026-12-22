namespace LocalAIChat.Core;

public interface IChatService : IDisposable
{
    bool IsLoaded { get; }

    Task LoadModelAsync(string modelPath, CancellationToken cancellationToken = default);

    IAsyncEnumerable<string> StreamReplyAsync(IReadOnlyList<ChatMessage> history, GenerationSettings? settings = null, CancellationToken cancellationToken = default);
}
