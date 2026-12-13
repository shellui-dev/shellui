using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class CommandPaletteTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "command-palette",
        DisplayName = "CommandPalette",
        Description = "Cmd+K palette wrapper — binds a global hotkey to open a Command",
        Category = ComponentCategory.Overlay,
        FilePath = "CommandPalette.razor",
        Dependencies = new List<string> { "command", "shellui-js" }
    };

    public static string Content => ComponentSource.Read("Components/CommandPalette.razor");
}
