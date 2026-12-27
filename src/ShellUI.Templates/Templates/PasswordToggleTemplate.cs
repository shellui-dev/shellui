using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class PasswordToggleTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "password-toggle",
        DisplayName = "Password Toggle",
        Description = "Button that shows and hides a password",
        Category = ComponentCategory.Form,
        FilePath = "PasswordToggle.razor",
        IsAvailable = false,
        Dependencies = new List<string> { "shellui-js" },
        Tags = new List<string> { "input", "password" }
    };

    public static string Content => ComponentSource.Read("Components/PasswordToggle.razor");
}
