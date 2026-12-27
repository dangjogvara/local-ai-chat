using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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

    private readonly ISettingsStore _settings;

    private readonly string? _savedModelPath;

    private bool _isInitializing = true;
    private CancellationTokenSource? _replyCts;
    public ObservableCollection<MessageViewModel> Messages { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    public partial string InputText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    [NotifyPropertyChangedFor(nameof(CanChangeModel))]
    public partial bool IsReplying { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendCommand))]
    public partial bool IsModelLoaded { get; set; }

    [ObservableProperty] public partial string StatusMessage { get; set; } = "";

    [ObservableProperty] public partial bool IsSettingsOpen { get; set; }
    [ObservableProperty] public partial string SystemPrompt { get; set; } = "You are a helpful assistant.";
    [ObservableProperty] public partial double Temperature { get; set; } = 0.7;
    [ObservableProperty] public partial int MaxTokens { get; set; } = 1024;

    public ObservableCollection<ModelOption> AvailableModels { get; } = [];

    [ObservableProperty] public partial ModelOption? SelectedModel { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanChangeModel))]
    public partial bool IsLoadingModel { get; set; }

    public bool CanChangeModel => !IsLoadingModel && !IsReplying;

    public MainViewModel(IChatService chatService, ISettingsStore settings)
    {
        _chatService = chatService;
        IsModelLoaded = chatService.IsLoaded;

        _settings = settings;
        var saved = _settings.Load();
        _savedModelPath = saved.ModelPath;
        SystemPrompt = saved.SystemPrompt;
        Temperature = saved.Temperature;
        MaxTokens = saved.MaxTokens;
        _isInitializing = false;
    }

    public MainViewModel() : this(new FakeChatService(), new JsonSettingsStore())
    {
    }

    public async Task LoadModelAsync(string modelPath)
    {
        StatusMessage = "Loading model ...";
        IsModelLoaded = false;
        IsLoadingModel = true;

        try
        {
            await _chatService.LoadModelAsync(modelPath);
            IsModelLoaded = _chatService.IsLoaded;
            StatusMessage = $"Loaded: {Path.GetFileName(modelPath)}";
        }
        catch (ModelLoadException ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Unexpected error loading model: {ex.Message}";
        }
        finally
        {
            IsLoadingModel = false;
        }
    }


    private bool CanSend() => IsModelLoaded && !IsReplying && !string.IsNullOrWhiteSpace(InputText);

    private bool CanStop() => IsReplying;

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void Stop()
    {
        _replyCts?.Cancel();
    }

    [RelayCommand]
    private void ToggleSettings() => IsSettingsOpen = !IsSettingsOpen;

    partial void OnSystemPromptChanged(string value) => SaveSettings();
    partial void OnTemperatureChanged(double value) => SaveSettings();
    partial void OnMaxTokensChanged(int value) => SaveSettings();

    private void SaveSettings()
    {
        if (TrySaveSettings() is { } error)
        {
            StatusMessage = error;
        }
    }

    /// <summary>Saves the settings. Returns an error message if that failed, otherwise null.</summary>
    private string? TrySaveSettings()
    {
        if (_isInitializing) return null;

        try
        {
            _settings.Save(new AppSettings(
                SelectedModel?.Path,
                SystemPrompt,
                (float)Temperature,
                MaxTokens));
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"Couldn't save settings: {ex.Message}";
        }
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
            var generationSettings = new GenerationSettings(SystemPrompt, (float)Temperature, MaxTokens);
            await foreach (var token in _chatService.StreamReplyAsync(history, generationSettings, _replyCts.Token))
            {
                assistantMessage.Content += token;
            }

        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            _replyCts.Dispose();
            _replyCts = null;
            IsReplying = false;
        }
    }

    partial void OnSelectedModelChanged(ModelOption? value)
    {
        if (_isInitializing || value is null) return;

        _ = SaveAndLoadModelAsync(value.Path);
    }

    private async Task SaveAndLoadModelAsync(string modelPath)
    {
        var saveError = TrySaveSettings();
        await LoadModelAsync(modelPath);

        // Loading replaces StatusMessage, so add the save error afterwards
        if (saveError is not null)
        {
            StatusMessage += $" ({saveError})";
        }
    }

    public void InitializeModels(IEnumerable<string> modelPaths)
    {
        _isInitializing = true;
        AvailableModels.Clear();

        foreach (var path in modelPaths)
        {
            AvailableModels.Add(new ModelOption(Path.GetFileName(path), path));
        }

        // Prefer the model you picked last session if it still exists
        ModelOption? initial = null;
        if (!string.IsNullOrWhiteSpace(_savedModelPath) && File.Exists(_savedModelPath))
        {
            initial = AvailableModels.FirstOrDefault(
                m => string.Equals(m.Path, _savedModelPath, StringComparison.OrdinalIgnoreCase));

            if (initial is null)
            {
                initial = new ModelOption(Path.GetFileName(_savedModelPath), _savedModelPath);
                AvailableModels.Add(initial);
            }
        }

        initial ??= AvailableModels.FirstOrDefault();
        SelectedModel = initial;
        _isInitializing = false;

        if (initial is not null)
        {
            _ = LoadModelAsync(initial.Path);
        }
        else
        {
            StatusMessage = "No .gguf models found in models/. Click Browse to pick a model.";
        }
    }

    public void SelectModelPath(string modelPath)
    {
        var existing = AvailableModels.FirstOrDefault(
            m => string.Equals(m.Path, modelPath, StringComparison.OrdinalIgnoreCase));

        if (existing is null)
        {
            existing = new ModelOption(Path.GetFileName(modelPath), modelPath);
            AvailableModels.Add(existing);
        }

        SelectedModel = existing;
    }


}

