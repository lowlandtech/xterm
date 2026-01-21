using LowlandTech.Components.StoryBook.Models;

namespace LowlandTech.Components.StoryBook.Services;

public class StoryRegistry
{
    public List<Story> Stories { get; } = [];

    public void RegisterStories<TComponent>()
    {
        var componentType = typeof(TComponent);
        
        Stories.AddRange(new[]
        {
            new Story("Default", "The default interactive terminal with auto-start enabled", componentType.Name),
            new Story("PowerShell", "Interactive terminal configured to use PowerShell", componentType.Name),
            new Story("CMD", "Interactive terminal configured to use Windows Command Prompt", componentType.Name),
            new Story("ManualStart", "Terminal with auto-start disabled. Use Start/Stop buttons to control shell process", componentType.Name),
            new Story("CustomSize", "Terminal with custom font size and dimensions", componentType.Name),
            new Story("Multi-Tiered Solution Creator", "Demonstration of creating a multi-tiered .NET solution using dotnet CLI commands", componentType.Name),
            new Story("Quick Start Demo", "One-click demo that automatically runs a simple echo command", componentType.Name),
        });
    }

    public void RegisterStory<TComponent>(string name, string? description)
    {
        Stories.Add(new Story(name, description, typeof(TComponent).Name));
    }
}
