using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class CopyButtonTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "copy-button",
        DisplayName = "Copy Button",
        Description = "One-click copy to clipboard button",
        Category = ComponentCategory.Utility,
        FilePath = "CopyButton.razor",
        Dependencies = new List<string> { "shellui-js" },
        Tags = new List<string> { "utility", "clipboard", "copy", "docs", "code" }
    };

    public static string Content => ComponentSource.Read("Components/CopyButton.razor");
}
