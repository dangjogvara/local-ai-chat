using System;
using System.Collections.Generic;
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
            var mainViewModel = new MainViewModel(chatService, new JsonSettingsStore());

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            // Free GPU VRAM cleanly when the app closes
            desktop.ShutdownRequested += (_, _) => chatService.Dispose();

            // Discover local models and load the saved/default model asynchronously
            mainViewModel.InitializeModels(FindAvailableModels());
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static IReadOnlyList<string> FindAvailableModels()
    {
        DirectoryInfo? dir = new DirectoryInfo(Environment.CurrentDirectory);
        while (dir is not null)
        {
            var modelsDir = Path.Combine(dir.FullName, "models");
            if (Directory.Exists(modelsDir))
            {
                return Directory.EnumerateFiles(modelsDir, "*.gguf")
                    .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            dir = dir.Parent;
        }

        return [];
    }
}