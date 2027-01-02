using System.Collections.Generic;

namespace ShellUI.Components;

public enum RevealDirection
{
    Up,
    Down,
    Left,
    Right,
    None
}

public static class RevealVariants
{
    private static readonly Dictionary<RevealDirection, string> DirectionClasses = new()
    {
        { RevealDirection.Up, "motion-safe:not-data-visible:translate-y-6" },
        { RevealDirection.Down, "motion-safe:not-data-visible:-translate-y-6" },
        { RevealDirection.Left, "motion-safe:not-data-visible:translate-x-6" },
        { RevealDirection.Right, "motion-safe:not-data-visible:-translate-x-6" }
    };

    public static string Get(RevealDirection direction = RevealDirection.Up, bool blur = false, string? className = null)
    {
        // Without scripts, and on paper, nothing would ever show the content.
        var baseClasses = "ease-out motion-safe:transition-[opacity,translate,filter] motion-safe:not-data-visible:opacity-0 noscript:opacity-100! print:opacity-100! print:transition-none!";
        var blurClasses = blur ? "motion-safe:not-data-visible:blur-sm noscript:blur-none! print:blur-none!" : null;
        return Shell.Cn(baseClasses, DirectionClasses.GetValueOrDefault(direction), blurClasses, className);
    }
}
