using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class MarqueeTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "marquee",
        DisplayName = "Marquee",
        Description = "Looping row or column of logos or quotes",
        Category = ComponentCategory.Motion,
        FilePath = "Marquee.razor",
        Dependencies = new List<string> { "shellui-js" },
        Tags = new List<string> { "motion", "logos", "testimonials", "ticker", "landing" }
    };

    public static string Content => ComponentSource.Read("Components/Marquee.razor");
}
