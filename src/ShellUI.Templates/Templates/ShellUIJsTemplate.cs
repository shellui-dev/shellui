using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class ShellUIJsTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "shellui-js",
        DisplayName = "ShellUI JS",
        Description = "Global JavaScript utilities for ShellUI interactions and sidebar interop",
        Category = ComponentCategory.Utility,
        FilePath = "../../wwwroot/shellui.js",
        IsAvailable = false
    };

    // The host page loads the installed file as a classic script, which can't have exports.
    public static string Content
    {
        get
        {
            var js = ComponentSource.Read("wwwroot/shellui.js");
            return js[..js.IndexOf("// ES module re-exports", StringComparison.Ordinal)].TrimEnd() + Environment.NewLine;
        }
    }
}
