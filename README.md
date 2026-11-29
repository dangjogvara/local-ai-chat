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
- An Intel Arc GPU (developed on a B580) with up-to-date drivers

## Build and run

```bash
dotnet run --project src/LocalAIChat.App
```

Model files (`*.gguf`, `*.safetensors`, etc.) and a `models/` folder are git-ignored, so weights stay on your machine.

## License

[MIT](LICENSE)
