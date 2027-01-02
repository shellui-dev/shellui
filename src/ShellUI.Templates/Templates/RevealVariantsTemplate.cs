using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class RevealVariantsTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "reveal-variants",
        DisplayName = "Reveal Variants",
        Description = "RevealDirection enum and classes for Reveal",
        Category = ComponentCategory.Utility,
        FilePath = "Variants/RevealVariants.cs",
        IsAvailable = false,
        Dependencies = new List<string>(),
        Tags = new List<string> { "motion", "variants" }
    };

    public static string Content => ComponentSource.Read("Variants/RevealVariants.cs", variantsNamespace: true);
}
