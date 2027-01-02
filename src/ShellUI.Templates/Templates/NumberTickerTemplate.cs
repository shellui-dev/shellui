using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class NumberTickerTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "number-ticker",
        DisplayName = "Number Ticker",
        Description = "Counts up to a number when it scrolls into view",
        Category = ComponentCategory.Motion,
        FilePath = "NumberTicker.razor",
        Dependencies = new List<string> { "shellui-js" },
        Tags = new List<string> { "motion", "number", "counter", "stat" }
    };

    public static string Content => ComponentSource.Read("Components/NumberTicker.razor");
}
