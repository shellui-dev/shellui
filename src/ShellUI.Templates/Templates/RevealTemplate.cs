using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class RevealTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "reveal",
        DisplayName = "Reveal",
        Description = "Fades, slides or blurs its content in when it scrolls into view",
        Category = ComponentCategory.Motion,
        FilePath = "Reveal.razor",
        Dependencies = new List<string> { "reveal-variants", "shellui-js" },
        Tags = new List<string> { "motion", "animation", "scroll", "fade", "landing" }
    };

    public static string Content => ComponentSource.Read("Components/Reveal.razor", variantsNamespace: true);
}
