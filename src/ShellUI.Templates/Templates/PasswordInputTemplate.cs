using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class PasswordInputTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "password-input",
        DisplayName = "Password Input",
        Description = "Password field with a button that shows and hides what was typed",
        Category = ComponentCategory.Form,
        FilePath = "PasswordInput.razor",
        Dependencies = new List<string> { "input-variants", "password-toggle" },
        Tags = new List<string> { "input", "password", "login", "signup", "reveal" }
    };

    public static string Content => ComponentSource.Read("Components/PasswordInput.razor", variantsNamespace: true);
}
