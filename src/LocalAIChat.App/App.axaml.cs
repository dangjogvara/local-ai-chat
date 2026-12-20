using System;
using System.IO;
using System.Linq;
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
            var chatService = new LlamaChatService();
            var mainViewModel = new MainViewModel(chatService);

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            // Free GPU VRAM cleanly when the app closes
            desktop.ShutdownRequested += (_, _) => chatService.Dispose();

            // Start loading asynchronously so the window opens immediately without freezing
            _ = mainViewModel.LoadModelAsync(FindDefaultModelPath());
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static string FindDefaultModelPath()
    {
        DirectoryInfo? dir = new DirectoryInfo(Environment.CurrentDirectory);
        while (dir is not null)
        {
            var modelsDir = Path.Combine(dir.FullName, "models");
            if (Directory.Exists(modelsDir))
            {
                var firstModel = Directory.EnumerateFiles(modelsDir, "*.gguf").FirstOrDefault();
                if (firstModel is not null)
                {
                    return firstModel;
                }
            }

            dir = dir.Parent;
        }

        return Path.Combine(Environment.CurrentDirectory, "models");
    }
}