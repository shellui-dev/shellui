using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class MaskedInputTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "masked-input",
        DisplayName = "Masked Input",
        Description = "Text input that formats as you type, for phone numbers, dates and card numbers",
        Category = ComponentCategory.Form,
        FilePath = "MaskedInput.razor",
        Dependencies = new List<string> { "input-variants", "shellui-js" },
        Tags = new List<string> { "input", "mask", "phone", "date", "card" }
    };

    public static string Content => ComponentSource.Read("Components/MaskedInput.razor", variantsNamespace: true);
}
