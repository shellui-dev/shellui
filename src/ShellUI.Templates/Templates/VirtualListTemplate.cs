using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class VirtualListTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "virtual-list",
        DisplayName = "Virtual List",
        Description = "Scrolling list that renders only the rows in view, for thousands of items",
        Category = ComponentCategory.DataDisplay,
        FilePath = "VirtualList.razor",
        Tags = new List<string> { "list", "virtualize", "scroll", "performance" }
    };

    public static string Content => ComponentSource.Read("Components/VirtualList.razor");
}
