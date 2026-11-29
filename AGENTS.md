# AGENTS.md

Guidance for AI coding agents working in this repository.

## Project

LocalAIChat is a desktop chat app that runs AI models locally. It's built with Avalonia UI and .NET 10. The target hardware is an **Intel Arc B580** GPU (Xe2 / Battlemage, 12 GB VRAM).

## Commands

```bash
dotnet build LocalAIChat.slnx          # build everything
dotnet run --project src/LocalAIChat.App   # run the desktop app
```

There are no tests yet. When a test project is added, list its command here.

## Layout

- `src/LocalAIChat.App`: Avalonia desktop UI. Views in `Views/`, view models in `ViewModels/`, models in `Models/`. `ViewLocator` maps `XxxViewModel` to `XxxView`.
- `src/LocalAIChat.Core`: app logic (chat, model loading, inference). **Must not reference Avalonia or any UI package.** The App project depends on Core, never the other way round.

## Conventions

- Target `net10.0` with nullable reference types enabled. Fix nullable warnings; don't suppress them.
- MVVM uses CommunityToolkit.Mvvm source generators: `[ObservableProperty]` on `partial` properties and `[RelayCommand]` for commands. Avoid hand-written `INotifyPropertyChanged`.
- Views use compiled bindings (`x:DataType`). Keep logic out of code-behind (`*.axaml.cs`).
- Long-running work (model loading, token generation) is `async` and must not block the UI thread. Stream tokens to the UI as they arrive.

## Hardware constraints

- The GPU is **Intel**, not NVIDIA. Don't add CUDA-only or NVIDIA-specific dependencies or code paths.
- The inference backend hasn't been chosen yet. Candidates are OpenVINO, llama.cpp (SYCL or Vulkan backend) and ONNX Runtime with the OpenVINO execution provider. Once one is chosen, record it here.
- Size models for 12 GB of VRAM.

## Don'ts

- Never commit model weights (`*.gguf`, `*.safetensors`, `*.onnx`, `*.bin`, `models/`). They are git-ignored on purpose.
- Don't commit `bin/`, `obj/` or IDE folders (`.idea/`, `.vs/`).
