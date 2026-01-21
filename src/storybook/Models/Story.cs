using LowlandTech.Components.Xterm.Components;

namespace LowlandTech.Components.StoryBook.Models;

public record Story(
    string Name,
    string? Description,
    string? ComponentTypeName
);
