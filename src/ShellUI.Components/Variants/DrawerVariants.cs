using System.Collections.Generic;

namespace ShellUI.Components;

public enum DrawerSide
{
    Top,
    Bottom,
    Left,
    Right
}

public static class DrawerVariants
{
    private static readonly Dictionary<DrawerSide, string> SideClasses = new()
    {
        { DrawerSide.Top, "inset-x-0 top-0 max-h-[80vh] rounded-b-lg border-b slide-in-from-top" },
        { DrawerSide.Bottom, "inset-x-0 bottom-0 max-h-[80vh] rounded-t-lg border-t slide-in-from-bottom" },
        { DrawerSide.Left, "inset-y-0 left-0 h-full w-3/4 border-r sm:max-w-sm slide-in-from-left" },
        { DrawerSide.Right, "inset-y-0 right-0 h-full w-3/4 border-l sm:max-w-sm slide-in-from-right" }
    };

    public static string Get(DrawerSide side = DrawerSide.Bottom, string? className = null)
    {
        var baseClasses = "fixed z-50 m-0 flex h-auto flex-col overflow-y-auto border-border bg-background transition ease-in-out animate-in";
        return Shell.Cn(baseClasses, SideClasses.GetValueOrDefault(side, SideClasses[DrawerSide.Bottom]), className);
    }

    internal static string? HeaderAlignment(DrawerSide side) =>
        side is DrawerSide.Left or DrawerSide.Right ? null : "text-center sm:text-left";
}

