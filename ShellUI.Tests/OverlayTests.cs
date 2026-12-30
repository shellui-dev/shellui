using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ShellUI.Components;
using ShellUI.Templates;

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

    [Theory]
    [InlineData(DrawerSide.Top, false)]
    [InlineData(DrawerSide.Bottom, true)]
    [InlineData(DrawerSide.Left, false)]
    [InlineData(DrawerSide.Right, false)]
    public void Drawer_ShowsTheHandleOnlyAtTheBottom(DrawerSide side, bool shown)
    {
        var parts = Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Side, side).AddChildContent(Content<DrawerContent>()));
        var titled = Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Side, side).Add(c => c.Title, "Goal"));

        Assert.All(new[] { parts, titled }, drawer => Assert.Equal(shown ? 1 : 0, drawer.FindAll("[role=dialog] > .bg-muted").Count));
    }

    [Theory]
    [InlineData(DrawerSide.Bottom)]
    [InlineData(DrawerSide.Left)]
    public void Drawer_CanBeDraggedTowardsItsSide(DrawerSide side)
    {
        Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Side, side).AddChildContent(Content<DrawerContent>()));
        Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Side, side).Add(c => c.Title, "Goal"));

        Assert.All(JSInterop.VerifyInvoke("ShellUI.initDrawerDrag", 2), call => Assert.Equal(side.ToString(), call.Arguments[2]));
        Assert.Contains("initDrawerDrag: function (panel, overlay, side)", ComponentRegistry.GetComponentContent("shellui-js"));
    }

    // The parts have their own padding, and the footer's mt-auto needs the panel as its flex parent.
    [Theory]
    [InlineData(DrawerSide.Bottom, true)]
    [InlineData(DrawerSide.Right, false)]
    public void Drawer_LaysOutItsPartsDirectlyInAPanelWithoutPadding(DrawerSide side, bool centered)
    {
        var drawer = Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Side, side).AddChildContent<DrawerContent>(content => content
            .Add(c => c.ChildContent, b =>
            {
                Content<DrawerHeader>()(b);
                Content<DrawerFooter>()(b);
            })));
        var panel = drawer.Find("[role=dialog]");

        Assert.Contains("flex-col", panel.ClassList);
        Assert.DoesNotContain(panel.ClassList, c => c.StartsWith("p-"));
        Assert.Equal(panel, drawer.Find(".mt-auto").ParentElement);
        Assert.Equal(centered, drawer.Find("[role=dialog] > .grid").ClassList.Contains("text-center"));
    }
}
