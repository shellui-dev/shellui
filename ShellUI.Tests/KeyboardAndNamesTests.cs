using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using ShellUI.Components;

namespace ShellUI.Tests;

public class KeyboardAndNamesTests : BunitContext
{
    public KeyboardAndNamesTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static RenderFragment Text(string text) => b => b.AddContent(0, text);

    private static RenderFragment Part<T>(string text) where T : IComponent => b =>
    {
        b.OpenComponent<T>(0);
        b.AddAttribute(1, "ChildContent", Text(text));
        b.CloseComponent();
    };

    private IRenderedComponent<Dropdown> Menu() => Render<Dropdown>(p => p.AddChildContent(b =>
    {
        b.AddContent(0, Part<DropdownTrigger>("Menu"));
        b.AddContent(1, Part<DropdownContent>("Items"));
    }));

    [Fact]
    public void Trigger_WithPlainContentIsAButton()
    {
        var trigger = Menu().Find("[role=button]");

        Assert.Equal("0", trigger.GetAttribute("tabindex"));
        Assert.Equal("false", trigger.GetAttribute("aria-expanded"));
    }

    [Fact]
    public void Trigger_AroundAButtonIsNotASecondTabStop()
    {
        JSInterop.Setup<bool>("ShellUI.initTrigger", _ => true).SetResult(true);

        var menu = Menu();

        Assert.Empty(menu.FindAll("[role=button], [tabindex]"));
    }

    // The script turns the key into a click, so handling the key here as well would close the menu again.
    [Fact]
    public void Trigger_LeavesKeysToTheScript()
    {
        var menu = Menu();

        menu.Find("[role=button]").KeyDown("Enter");
        Assert.DoesNotContain("Items", menu.Markup);

        menu.Find("[role=button]").Click();
        Assert.Contains("Items", menu.Markup);
        Assert.Equal("true", menu.Find("[role=button]").GetAttribute("aria-expanded"));
    }

    [Theory]
    [InlineData("Enter")]
    [InlineData(" ")]
    public void Trigger_HandlesKeysWithoutTheScript(string key)
    {
        JSInterop.Mode = JSRuntimeMode.Strict;
        var menu = Menu();

        menu.Find("[role=button]").KeyDown("Tab");
        Assert.DoesNotContain("Items", menu.Markup);

        menu.Find("[role=button]").KeyDown(key);
        Assert.Contains("Items", menu.Markup);
    }

    [Fact]
    public void Collapsible_OpensWithoutBinding()
    {
        var section = Render<Collapsible>(p => p.AddChildContent(b =>
        {
            b.AddContent(0, Part<CollapsibleTrigger>("More"));
            b.AddContent(1, Part<CollapsibleContent>("Details"));
        }));

        section.Find("[role=button]").Click();

        Assert.Contains("Details", section.Markup);
    }

    private static void AssertNamed(IRenderedComponent<IComponent> overlay, string selector)
    {
        var panel = overlay.Find(selector);
        Assert.Equal("Title", overlay.Find("#" + panel.GetAttribute("aria-labelledby")).TextContent.Trim());
        Assert.Equal("Description", overlay.Find("#" + panel.GetAttribute("aria-describedby")).TextContent.Trim());
    }

    private static RenderFragment Panel<TContent, TTitle, TDescription>() where TContent : IComponent where TTitle : IComponent where TDescription : IComponent => b =>
    {
        b.OpenComponent<TContent>(0);
        b.AddAttribute(1, "ChildContent", (RenderFragment)(c =>
        {
            c.AddContent(0, Part<TTitle>("Title"));
            c.AddContent(1, Part<TDescription>("Description"));
        }));
        b.CloseComponent();
    };

    [Fact]
    public void Overlays_AreNamedByTheirTitleAndDescription()
    {
        AssertNamed(Render<Dialog>(p => p.Add(c => c.Open, true).AddChildContent(Panel<DialogContent, DialogTitle, DialogDescription>())), "[role=dialog]");
        AssertNamed(Render<Sheet>(p => p.Add(c => c.Open, true).AddChildContent(Panel<SheetContent, SheetTitle, SheetDescription>())), "[role=dialog]");
        AssertNamed(Render<Drawer>(p => p.Add(c => c.Open, true).AddChildContent(Panel<DrawerContent, DrawerTitle, DrawerDescription>())), "[role=dialog]");
        AssertNamed(Render<AlertDialog>(p => p.Add(c => c.IsOpen, true).AddChildContent(Panel<AlertDialogContent, AlertDialogTitle, AlertDialogDescription>())), "[role=alertdialog]");

        AssertNamed(Render<Sheet>(p => p.Add(c => c.Open, true).Add(c => c.Title, "Title").Add(c => c.Description, "Description")), "[role=dialog]");
        AssertNamed(Render<Drawer>(p => p.Add(c => c.Open, true).Add(c => c.Title, "Title").Add(c => c.Description, "Description")), "[role=dialog]");
    }

    [Fact]
    public void Tooltip_ShowsOnFocusAndHidesOnEscape()
    {
        var tooltip = Render<Tooltip>(p => p.Add(c => c.Trigger, Text("Save")).Add(c => c.Content, Text("Ctrl+S")));

        tooltip.Find("div").FocusIn();
        Assert.Equal("Ctrl+S", tooltip.Find("[role=tooltip]").TextContent.Trim());

        tooltip.Find("div").KeyDown("Escape");
        Assert.Empty(tooltip.FindAll("[role=tooltip]"));
    }

    [Fact]
    public void FileUpload_InputTakesFocusUnlessDisabled()
    {
        var input = Render<FileUpload>().Find("input[type=file]");
        Assert.Contains("sr-only", input.ClassList);
        Assert.False(input.HasAttribute("disabled"));

        Assert.True(Render<FileUpload>(p => p.Add(c => c.Disabled, true)).Find("input[type=file]").HasAttribute("disabled"));
    }

    [Fact]
    public void IconButtons_HaveNames()
    {
        var picker = Render<DatePicker>();
        picker.Find("button").Click();
        var range = Render<DateRangePicker>();
        range.Find("button").Click();
        var rendered = new IRenderedComponent<IComponent>[]
        {
            picker, range, Render<Calendar>(), Render<CarouselNext>(), Render<CarouselPrevious>(), Render<CarouselDots>(p => p.Add(c => c.TotalSlides, 3)),
        };

        foreach (var button in rendered.SelectMany(r => r.FindAll("button")).Where(b => b.TextContent.Trim().Length == 0))
            Assert.False(string.IsNullOrEmpty(button.GetAttribute("aria-label")), button.OuterHtml);
        Assert.Equal(new[] { "Previous month", "Next month" }, picker.FindAll("button[aria-label]").Select(b => b.GetAttribute("aria-label")));
    }

    // Without a type a button submits the form around it, so changing the month in a Calendar would send the form.
    [Fact]
    public void EveryButtonElement_SetsItsType()
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "ShellUI.slnx"))) root = Path.GetDirectoryName(root)!;

        var missing = Directory.GetFiles(Path.Combine(root, "src", "ShellUI.Components", "Components"), "*.razor")
            .Where(f => Regex.IsMatch(File.ReadAllText(f), @"<button(?=\s)(?![^<]*?\stype=)"))
            .Select(Path.GetFileName);

        Assert.Empty(missing);
    }
}
