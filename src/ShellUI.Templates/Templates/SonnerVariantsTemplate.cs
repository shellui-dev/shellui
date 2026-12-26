using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public class SonnerVariantsTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "sonner-variants",
        DisplayName = "Sonner Variants",
        Description = "Position variants for Sonner toast component",
        Category = ComponentCategory.Overlay,
        FilePath = "Variants/SonnerVariants.cs",
        IsAvailable = false,
        Tags = new List<string> { "sonner", "toast", "variants", "overlay" }
    };

    public static string Content => @"using System.Collections.Generic;

namespace YourProjectNamespace.Components;

public enum SonnerPosition
{
    TopLeft,
    TopCenter,
    TopRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}

public static class SonnerVariants
{
    private static readonly Dictionary<SonnerPosition, (string Container, string Animation)> PositionClasses = new()
    {
        { SonnerPosition.TopLeft, (""top-0 left-0 p-4"", ""slide-in-from-top-2"") },
        { SonnerPosition.TopCenter, (""top-0 left-1/2 -translate-x-1/2 p-4"", ""slide-in-from-top-2"") },
        { SonnerPosition.TopRight, (""top-0 right-0 p-4"", ""slide-in-from-top-2"") },
        { SonnerPosition.BottomLeft, (""bottom-0 left-0 p-4"", ""slide-in-from-bottom-2"") },
        { SonnerPosition.BottomCenter, (""bottom-0 left-1/2 -translate-x-1/2 p-4"", ""slide-in-from-bottom-2"") },
        { SonnerPosition.BottomRight, (""bottom-0 right-0 p-4"", ""slide-in-from-bottom-2"") }
    };

    public static string GetContainerClasses(SonnerPosition position)
    {
        var (container, _) = PositionClasses.GetValueOrDefault(position, PositionClasses[SonnerPosition.TopCenter]);
        return ""fixed z-50 group "" + container + "" grid auto-rows-max max-h-screen w-[380px] gap-2 hover:gap-4 overflow-x-hidden overflow-y-auto transition-all duration-300 ease-out"";
    }

    // Collapsed toasts share one grid cell, so the stack doesn't depend on their height; hovering gives each its own row.
    public static string GetStackClasses(SonnerPosition position)
    {
        var isTop = position is SonnerPosition.TopLeft or SonnerPosition.TopCenter or SonnerPosition.TopRight;
        return ""col-start-1 row-start-1 group-hover:row-start-auto ""
            + (isTop ? ""top-[var(--stack-offset)] group-hover:top-0"" : ""order-[var(--stack-order)] bottom-[var(--stack-offset)] group-hover:bottom-0"");
    }

    public static string GetToastAnimation(SonnerPosition position)
    {
        var (_, animation) = PositionClasses.GetValueOrDefault(position, PositionClasses[SonnerPosition.TopCenter]);
        return animation;
    }
}
";
}
