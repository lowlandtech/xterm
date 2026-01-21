using System.Reflection;

namespace LowlandTech.Components.Xterm.Stories;

public static class StoryRegistry
{
    private static List<StoryInfo>? _stories;

    public static IReadOnlyList<StoryInfo> Stories => _stories ?? new List<StoryInfo>();

    public static StoryInfo? FindStory(string typeName, string storyName)
    {
        return Stories.FirstOrDefault(s => 
            s.ComponentName.Equals(typeName, StringComparison.OrdinalIgnoreCase) && 
            s.Title.Equals(storyName, StringComparison.OrdinalIgnoreCase));
    }

    public static void RegisterAssembly(Assembly assembly)
    {
        _stories ??= new List<StoryInfo>();
        
        var storyTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetCustomAttribute<StoryAttribute>() != null)
            .ToList();

        foreach (var storyType in storyTypes)
        {
            var attr = storyType.GetCustomAttribute<StoryAttribute>()!;
            _stories.Add(new StoryInfo(attr.Title, attr.Title, storyType));
        }
    }
}
