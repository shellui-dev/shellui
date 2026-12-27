using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class TriggerAreaTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "trigger-area",
        DisplayName = "Trigger Area",
        Description = "Mouse and keyboard handling shared by the triggers",
        Category = ComponentCategory.Overlay,
        FilePath = "TriggerArea.razor",
        IsAvailable = false,
        Dependencies = new List<string> { "shellui-js" }
    };

    public static string Content => ComponentSource.Read("Components/TriggerArea.razor");
}
