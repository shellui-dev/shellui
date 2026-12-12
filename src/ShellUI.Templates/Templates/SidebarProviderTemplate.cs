using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class SidebarProviderTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "sidebar-provider",
        DisplayName = "Sidebar Provider",
        Description = "State provider for Sidebar (manages open/collapsed/mobile state)",
        Category = ComponentCategory.Layout,
        FilePath = "SidebarProvider.razor",
        IsAvailable = false,
        Dependencies = new List<string> { "sidebar-models", "shellui-js" }
    };

    public static string Content => ComponentSource.Read("Components/SidebarProvider.razor");
}
