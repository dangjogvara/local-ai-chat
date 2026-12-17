using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LocalAIChat.App.ViewModels;
using LocalAIChat.App.Views;
using LocalAIChat.Core;

namespace LocalAIChat.App;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(new FakeChatService()),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}