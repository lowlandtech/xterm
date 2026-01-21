# feat: Create LowlandTech.Components.StoryBook - shadcn/ui styled Storybook alternative

## Overview

Replace BlazingStory with a custom Storybook implementation (`LowlandTech.Components.StoryBook`) that uses LowlandTech's shadcn/ui design system and Tailwind CSS for consistent styling across all projects.

## Motivation

- BlazingStory's styling doesn't match LowlandTech design system
- Need full control over theming and component appearance
- Want tight integration with existing CSS variables and Tailwind setup
- Opportunity to build a reusable component documentation tool

## Project Structure

```
src/storybook/
├── LowlandTech.Components.StoryBook.csproj
├── wwwroot/
│   ├── css/
│   │   └── storybook.css          # Tailwind + shadcn styles
│   └── js/
│       └── storybook.js           # Sidebar, keyboard shortcuts, etc.
├── Components/
│   ├── StoryBookApp.razor         # Main entry point
│   ├── Layout/
│   │   ├── StoryBookLayout.razor  # Main layout with sidebar + content
│   │   ├── Sidebar.razor          # Navigation tree
│   │   ├── SidebarItem.razor      # Tree node
│   │   └── Toolbar.razor          # Top toolbar (zoom, background, etc.)
│   ├── Canvas/
│   │   ├── CanvasPanel.razor      # Story preview area
│   │   ├── CanvasFrame.razor      # Iframe container for isolation
│   │   └── CanvasToolbar.razor    # Canvas-specific controls
│   ├── Controls/
│   │   ├── ControlsPanel.razor    # Args/props editor panel
│   │   ├── TextControl.razor      # String input
│   │   ├── BoolControl.razor      # Checkbox/switch
│   │   ├── NumberControl.razor    # Number input with slider
│   │   ├── SelectControl.razor    # Dropdown
│   │   ├── ColorControl.razor     # Color picker
│   │   └── ObjectControl.razor    # JSON editor
│   ├── Docs/
│   │   ├── DocsPanel.razor        # Documentation tab
│   │   ├── ArgsTable.razor        # Component props table
│   │   ├── SourceCode.razor       # Code snippet display
│   │   └── Description.razor      # Component description from XML docs
│   ├── Addons/
│   │   ├── ActionsPanel.razor     # Event logger
│   │   ├── ViewportSelector.razor # Device size presets
│   │   └── ThemeToggle.razor      # Light/dark mode
│   └── Primitives/
│       ├── Button.razor           # shadcn button
│       ├── Input.razor            # shadcn input
│       ├── Select.razor           # shadcn select
│       ├── Tabs.razor             # shadcn tabs
│       ├── Tree.razor             # shadcn tree view
│       ├── Tooltip.razor          # shadcn tooltip
│       ├── Popover.razor          # shadcn popover
│       ├── ScrollArea.razor       # shadcn scroll area
│       └── ResizablePanel.razor   # Split pane
├── Services/
│   ├── IStoryRegistry.cs          # Story discovery
│   ├── StoryRegistry.cs           # Reflection-based story finder
│   ├── IStoryRenderer.cs          # Render stories in iframe
│   └── StoryRenderer.cs
├── Models/
│   ├── Story.cs                   # Story metadata
│   ├── StoryGroup.cs              # Folder/category
│   ├── StoryArg.cs                # Parameter definition
│   └── StoryContext.cs            # Render context with args
├── Attributes/
│   ├── StoriesAttribute.cs        # [Stories("Category/Name")]
│   ├── StoryAttribute.cs          # [Story("StoryName")]
│   └── ArgTypeAttribute.cs        # [ArgType(Control = ...)]
└── Extensions/
    └── ServiceCollectionExtensions.cs
```

## Implementation Plan

### Phase 1: Core Infrastructure

- [ ] Create project `src/storybook/LowlandTech.Components.StoryBook.csproj`
- [ ] Set up Tailwind CSS build pipeline
- [ ] Copy shadcn/ui CSS variables from LowlandTech design system
- [ ] Implement story discovery via reflection (`StoryRegistry`)
- [ ] Create `Story`, `StoryGroup`, `StoryArg` models
- [ ] Implement `[Stories]` and `[Story]` attributes

### Phase 2: Layout Components (shadcn styled)

- [ ] `StoryBookApp.razor` - main entry, routing
- [ ] `StoryBookLayout.razor` - sidebar + main content split
- [ ] `Sidebar.razor` - collapsible tree navigation
- [ ] `SidebarItem.razor` - tree node with expand/collapse
- [ ] `Toolbar.razor` - top bar with search, theme toggle
- [ ] Keyboard shortcuts (/, Ctrl+K for search, arrow navigation)

### Phase 3: Primitive Components (shadcn ports)

- [ ] `Button.razor` - variants: default, secondary, outline, ghost, destructive
- [ ] `Input.razor` - text input with label and error state
- [ ] `Select.razor` - dropdown with search
- [ ] `Tabs.razor` - Canvas | Docs tabs
- [ ] `Tree.razor` - sidebar navigation tree
- [ ] `ScrollArea.razor` - custom scrollbars
- [ ] `ResizablePanel.razor` - draggable split panes
- [ ] `Tooltip.razor` - hover tooltips
- [ ] `Popover.razor` - dropdown menus

### Phase 4: Canvas & Preview

- [ ] `CanvasPanel.razor` - story preview container
- [ ] `CanvasFrame.razor` - iframe isolation for stories
- [ ] `CanvasToolbar.razor` - zoom, background color, grid toggle
- [ ] `ViewportSelector.razor` - mobile/tablet/desktop presets
- [ ] Hot reload support for story changes

### Phase 5: Controls Panel

- [ ] `ControlsPanel.razor` - args editor container
- [ ] `TextControl.razor` - string args
- [ ] `BoolControl.razor` - boolean toggle/switch
- [ ] `NumberControl.razor` - number with optional range slider
- [ ] `SelectControl.razor` - enum/options dropdown
- [ ] `ColorControl.razor` - color picker
- [ ] `ObjectControl.razor` - JSON editor for complex types
- [ ] Two-way binding: controls <-> story args <-> component props

### Phase 6: Documentation Panel

- [ ] `DocsPanel.razor` - documentation view
- [ ] `ArgsTable.razor` - props/parameters table with types
- [ ] `SourceCode.razor` - syntax highlighted code blocks
- [ ] `Description.razor` - parse XML doc comments
- [ ] Markdown support for extended docs

### Phase 7: Addons

- [ ] `ActionsPanel.razor` - log EventCallback invocations
- [ ] `ThemeToggle.razor` - light/dark/system
- [ ] Accessibility checker addon (stretch)
- [ ] Measure tool addon (stretch)

### Phase 8: Migration & Integration

- [ ] Update `src/app` to use `LowlandTech.Components.StoryBook`
- [ ] Migrate existing terminal stories
- [ ] Remove BlazingStory dependency
- [ ] Update documentation

## Design Specifications

### Color Palette (from variables.css)

```css
/* Light */
--primary: #6d5cff;      /* Purple */
--secondary: #f66426;    /* Orange */
--background: #fafafa;
--foreground: #1a1a27;
--muted: #f0f0f5;
--border: #e0e0e8;

/* Dark */
--primary: #7e6fff;
--background: #1a1a27;
--foreground: #f4f5ff;
--muted: #2a2a3a;
--border: #2f2a4f;
```

### Component Styling Examples

**Sidebar Item (active)**
```css
.sidebar-item-active {
  background: var(--accent);
  color: var(--accent-foreground);
  border-left: 2px solid var(--primary);
}
```

**Control Input**
```css
.control-input {
  @apply h-9 rounded-md border border-input bg-background px-3 text-sm;
  @apply focus:outline-none focus:ring-2 focus:ring-ring;
}
```

## API Design

### Usage in Stories

```razor
@attribute [Stories("Components/Terminal")]

<Stories TComponent="InteractiveTerminal">
    <Story Name="Default">
        <Template>
            <InteractiveTerminal @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="With Shell">
        <Args>
            <Arg For="c => c.Shell" Value="@("pwsh")" />
            <Arg For="c => c.AutoStart" Value="true" />
        </Args>
        <Template>
            <InteractiveTerminal @attributes="context.Args" />
        </Template>
    </Story>
</Stories>
```

### App Setup

```csharp
// Program.cs
builder.Services.AddStoryBook(options =>
{
    options.Title = "LowlandTech Components";
    options.Assemblies = [typeof(App).Assembly];
    options.Theme = StoryBookTheme.Auto;
});

app.MapStoryBook();  // or app.MapRazorComponents<StoryBookApp>()
```

## Milestones

1. **v0.1** - Basic layout, sidebar, story rendering
2. **v0.2** - Controls panel with all control types
3. **v0.3** - Docs panel with XML doc parsing
4. **v0.4** - Addons (actions, viewport)
5. **v1.0** - Feature parity with BlazingStory, full migration

## Dependencies

```xml
<PackageReference Include="Microsoft.AspNetCore.Components.Web" Version="10.0.2" />
<!-- No external UI libraries - all shadcn-style components built in -->
```

## Out of Scope (for now)

- Visual regression testing
- Chromatic integration
- MDX support (use Razor + Markdown)
- Multi-framework support (Blazor only)
