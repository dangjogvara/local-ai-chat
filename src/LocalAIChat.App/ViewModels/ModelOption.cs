namespace LocalAIChat.App.ViewModels;

public record class ModelOption(string Name, string Path)
{
    public override string ToString() => Name;
}
