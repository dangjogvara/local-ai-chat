using CommunityToolkit.Mvvm.ComponentModel;
using LocalAIChat.Core;

namespace LocalAIChat.App.ViewModels;

public partial class MessageViewModel(ChatRole role, string content = "") : ViewModelBase
{

    public ChatRole Role { get; } = role;


    [ObservableProperty]
    public partial string Content { get; set; } = content;

    public bool IsUser => Role == ChatRole.User;
}
