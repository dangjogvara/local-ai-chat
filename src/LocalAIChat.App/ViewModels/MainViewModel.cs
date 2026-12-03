using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalAIChat.App.Models;

namespace LocalAIChat.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<ChatMessage> Messages { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    public partial string InputText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    public partial bool IsReplying { get; set; }

    private bool CanSend() => !IsReplying && !string.IsNullOrWhiteSpace(InputText);

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendAsync()
    {
        var userText = InputText.Trim();
        InputText = "";

        Messages.Add(new ChatMessage(ChatRole.User, userText));

        IsReplying = true;
        try
        {
            await Task.Delay(500);
            Messages.Add(new ChatMessage(ChatRole.Assistant, $"Echo: {userText}"));
        }
        finally
        {
            IsReplying = false;
        }
    }
}