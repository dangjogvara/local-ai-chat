# LocalAIChat

A desktop chat app for running AI models locally, built with [Avalonia UI](https://avaloniaui.net/) and .NET 10. The target hardware is an Intel Arc B580 GPU.

> Early work in progress.

## Projects

| Project | Description |
| --- | --- |
| `src/LocalAIChat.App` | Avalonia desktop UI (MVVM with CommunityToolkit.Mvvm) |
| `src/LocalAIChat.Core` | Core logic, independent of the UI |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows or Linux
- An Intel Arc GPU (developed on a B580) with up-to-date drivers
- On Linux, the `libgomp1` package: `sudo apt install libgomp1` on Ubuntu

In WSL2 the app runs on the CPU, because the Vulkan backend can't see the GPU there. Run it directly on Windows or Linux to use the GPU.

## Build and run

```bash
dotnet run --project src/LocalAIChat.App
```

Put a `.gguf` model in a `models/` folder in the project root and the app loads it at startup, or pick one with **Browse...**.

Model files (`*.gguf`, `*.safetensors`, etc.) and a `models/` folder are git-ignored, so weights stay on your machine.

## License

[MIT](LICENSE)
