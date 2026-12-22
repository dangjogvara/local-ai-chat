using System;
using System.Runtime.CompilerServices;

namespace LocalAIChat.Core;

public sealed class FakeChatService : IChatService
{
    public bool IsLoaded => true;

    public void Dispose() { }

    public Task LoadModelAsync(string modelPath, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public async IAsyncEnumerable<string> StreamReplyAsync(IReadOnlyList<ChatMessage> history, GenerationSettings? settings = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var lastUserMessage = history.
        LastOrDefault(m => m.Role == ChatRole.User)?.Content ?? "";

        var reply = $"Echo: {lastUserMessage}. " +
            "This is a simulated streaming response so we can test live token updates and the stop button before connecting a real model.";

        var words = reply.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (var i = 0; i < words.Length; i++)
        {
            await Task.Delay(100, cancellationToken);
            var token = i == 0 ? words[i] : " " + words[i];
            yield return token;
        }
    }
}
