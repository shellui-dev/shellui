using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ShellUI.Components;

namespace ShellUI.Tests;

public class OverlayTests : BunitContext
{
    public OverlayTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static RenderFragment Content<T>() where T : IComponent => b =>
    {
        b.OpenComponent<T>(0);
        b.AddAttribute(1, "ChildContent", (RenderFragment)(c => c.AddContent(0, "Content")));
        b.CloseComponent();
    };

    private IRenderedComponent<IComponent>[] OpenAll() =>
    [
        Render<Dialog>(p => p.Add(c => c.Open, true).AddChildContent(Content<DialogContent>())),
        Render<AlertDialog>(p => p.Add(c => c.IsOpen, true).AddChildContent(Content<AlertDialogContent>())),
        Render<Sheet>(p => p.Add(c => c.Open, true).AddChildContent(Content<SheetContent>())),
        Render<Sheet>(p => p.Add(c => c.Open, true).Add(c => c.Title, "Filters")),
        Render<Drawer>(p => p.Add(c => c.Open, true).AddChildContent(Content<DrawerContent>())),
        Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Title, "Goal")),
        Render<Command>(p => p.Add(c => c.IsOpen, true)),
    ];

    // Blazor ends the connection when this reaches it from OnAfterRenderAsync.
    [Fact]
    public void Overlay_ClosedBeforeItIsFocusedDoesNotThrow()
    {
        JSInterop.SetupVoid("Blazor._internal.domWrapper.focus", _ => true).SetException(new JSException("Unable to focus an invalid element."));

        Assert.All(OpenAll(), overlay => Assert.NotEmpty(overlay.Markup));
    }

    [Fact]
    public void Overlay_ClosedWhileItIsOpeningReleasesFocusAndScroll()
    {
        JSInterop.SetupVoid("ShellUI.trapFocus", _ => true);
        var sheet = Render<Sheet>(p => p.Add(c => c.Open, true).AddChildContent(Content<SheetContent>()));

        sheet.Render(p => p.Add(c => c.Open, false));
        JSInterop.VerifyInvoke("ShellUI.releaseFocus");

        JSInterop.SetupVoid("ShellUI.trapFocus", _ => true).SetVoidResult();
        JSInterop.SetupVoid("ShellUI.lockBodyScroll", _ => true);
        var dialog = Render<Dialog>(p => p.Add(c => c.Open, true).AddChildContent(Content<DialogContent>()));

        dialog.Render(p => p.Add(c => c.Open, false));
        JSInterop.VerifyInvoke("ShellUI.unlockBodyScroll");
    }

    // A space-y-* container gives its children a margin, which also shortens or moves a fixed one.
    [Fact]
    public void Overlay_IgnoresTheMarginOfItsContainer()
    {
        Assert.All(OpenAll().SelectMany(o => o.FindAll(".fixed")).Where(e => !e.ClassList.Contains("top-[15vh]")), e => Assert.Contains("m-0", e.ClassList));

        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "ShellUI.slnx"))) root = Path.GetDirectoryName(root)!;
        Assert.Empty(Directory.GetFiles(Path.Combine(root, "src", "ShellUI.Components", "Components"), "*.razor")
            .Where(f => Regex.IsMatch(File.ReadAllText(f), @"fixed inset-0 (?!m-0)"))
            .Select(Path.GetFileName));
    }
}
