using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalAIChat.Core;

namespace LocalAIChat.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    private readonly IChatService _chatService;
    private CancellationTokenSource? _replyCts;
    public ObservableCollection<MessageViewModel> Messages { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    public partial string InputText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    public partial bool IsReplying { get; set; }

    public MainViewModel(IChatService chatService)
    {
        _chatService = chatService;
    }

    public MainViewModel() : this(new FakeChatService()) { }


    private bool CanSend() => !IsReplying && !string.IsNullOrWhiteSpace(InputText);

    private bool CanStop() => IsReplying;

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void Stop()
    {
        _replyCts?.Cancel();
    }

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendAsync()
    {
        var userText = InputText.Trim();
        InputText = "";

        Messages.Add(new MessageViewModel(ChatRole.User, userText));

        var history = Messages
            .Select(m => new ChatMessage(m.Role, m.Content))
            .ToList();

        var assistantMessage = new MessageViewModel(ChatRole.Assistant);
        Messages.Add(assistantMessage);

        IsReplying = true;
        _replyCts = new CancellationTokenSource();
        try
        {
            await foreach (var token in _chatService.StreamReplyAsync(history, _replyCts.Token))
            {
                assistantMessage.Content += token;
            }
        }
        catch (OperationCanceledException)
        {

        }
        finally
        {
            _replyCts.Dispose();
            _replyCts = null;
            IsReplying = false;
        }
    }
}