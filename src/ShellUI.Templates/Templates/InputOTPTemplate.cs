using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public class InputOTPTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "input-otp",
        DisplayName = "Input OTP",
        Description = "One-time password input component",
        Category = ComponentCategory.Form,
        FilePath = "InputOTP.razor",
        // Shell.Cn is installed by `shellui init` via the shell template, so it is not listed here.
        Dependencies = new List<string> { "shellui-js" },
        Tags = new List<string> { "form", "input", "otp", "password", "verification" }
    };

    public static string Content => ComponentSource.Read("Components/InputOTP.razor");
}
