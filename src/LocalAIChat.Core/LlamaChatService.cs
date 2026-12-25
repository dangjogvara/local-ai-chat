using System.Runtime.CompilerServices;
using LLama;
using LLama.Common;
using LLama.Exceptions;
using LLama.Sampling;
using LLama.Transformers;

namespace LocalAIChat.Core;

public sealed class LlamaChatService : IChatService
{
    private LLamaWeights? _weights;
    private ModelParams? _modelParams;

    public bool IsLoaded => _weights is not null;

    public async Task LoadModelAsync(string modelPath, CancellationToken cancellationToken = default)
    {
        // 1. Guard clauses: check path exists and ends with .gguf
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
        {
            throw new ModelLoadException($"Model file not found: '{modelPath}'.");
        }

        if (!modelPath.EndsWith(".gguf", StringComparison.OrdinalIgnoreCase))
        {
            throw new ModelLoadException("Unsupported model format. Only .gguf files are supported.");
        }

        // 2. Configure Vulkan GPU offload for the Intel Arc B580 (GPU 0)
        var parameters = new ModelParams(modelPath)
        {
            ContextSize = 4096,
            GpuLayerCount = 99,
            MainGpu = 0,
        };

        _weights?.Dispose();
        _weights = null;
        _modelParams = null;

        // 3. Load asynchronously so we never freeze the UI thread
        try
        {
            _weights = await LLamaWeights.LoadFromFileAsync(parameters, cancellationToken);
            _modelParams = parameters;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex) when (ex is LoadWeightsFailedException or OutOfMemoryException)
        {
            throw new ModelLoadException(
                "Failed to load model. The file may be corrupted, unsupported, or too large for your GPU's VRAM.",
                ex);
        }
    }

    public async IAsyncEnumerable<string> StreamReplyAsync(
        IReadOnlyList<ChatMessage> history,
        GenerationSettings? settings = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (_weights is null || _modelParams is null)
        {
            throw new InvalidOperationException("No model is loaded. Call LoadModelAsync first.");
        }

        settings ??= new GenerationSettings();

        var prompt = FormatPrompt(_weights, history, settings.SystemPrompt);
        var executor = new StatelessExecutor(_weights, _modelParams);
        var inferenceParams = new InferenceParams
        {
            MaxTokens = settings.MaxTokens,
            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = settings.Temperature,
            },
        };

        await foreach (var token in executor.InferAsync(prompt, inferenceParams, cancellationToken))
        {
            yield return token;
        }
    }

    private static string FormatPrompt(
        LLamaWeights weights,
        IReadOnlyList<ChatMessage> history,
        string systemPrompt)
    {
        var template = new LLamaTemplate(weights) { AddAssistant = true };

        if (!string.IsNullOrWhiteSpace(systemPrompt) &&
            !history.Any(m => m.Role == ChatRole.System))
        {
            template.Add("system", systemPrompt);
        }

        foreach (var message in history)
        {
            var role = message.Role switch
            {
                ChatRole.System => "system",
                ChatRole.User => "user",
                ChatRole.Assistant => "assistant",
                _ => "user"
            };

            template.Add(role, message.Content);
        }

        return PromptTemplateTransformer.ToModelPrompt(template);
    }
    public void Dispose()
    {
        _weights?.Dispose();
        _weights = null;
        _modelParams = null;
    }
}