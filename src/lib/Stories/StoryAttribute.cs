namespace LowlandTech.Components.Xterm.Stories;

public class StoryAttribute(string title) : Attribute
{
    public string Title { get; } = title;
}
