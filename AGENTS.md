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

## Workflow

Work is tracked in GitHub issues and lands through pull requests.

- Start from an issue: `gh issue view <N>` for the task and its acceptance checklist.
- Branch from `main` as `<type>/<N>-short-name`, for example `feature/4-stream-tokens`. Types: `feature`, `fix`, `chore`, `docs`.
- Keep each PR to one issue. Put `Closes #<N>` in the PR description (one keyword per issue) so the issue closes on merge.
- The Build workflow must pass before merging.
- Don't push directly to `main`, and don't merge PRs: the owner reviews and merges.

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
- The inference backend is **llama.cpp (Vulkan backend)** via `LLamaSharp` (`LLamaSharp` + `LLamaSharp.Backend.Vulkan.Linux` and `LLamaSharp.Backend.Vulkan.Windows`), using `.gguf` models. Keep all three packages on the same version. (Recorded in #1: ~114 tok/s on Qwen2.5-3B Q4_K_M with Xe2 `KHR_coopmat` active. Windows is about the same: ~120 tok/s.)
- The app runs on Windows and Linux. In WSL2 the Vulkan backend can't see the B580 and falls back to the CPU, so don't measure GPU speed there.
- Size models for 12 GB of VRAM.

## Don'ts

- Never commit model weights (`*.gguf`, `*.safetensors`, `*.onnx`, `*.bin`, `models/`). They are git-ignored on purpose.
- Don't commit `bin/`, `obj/` or IDE folders (`.idea/`, `.vs/`).
