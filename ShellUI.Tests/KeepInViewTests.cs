using System.Text.RegularExpressions;
using Bunit;
using Microsoft.AspNetCore.Components;
using ShellUI.Components;
using ShellUI.Templates;

namespace ShellUI.Tests;

// shellui.js finds the panels it keeps inside the window by this attribute.
public class KeepInViewTests : BunitContext
{
    private const string Panel = "[data-keep-in-view]";

    public KeepInViewTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    [Fact]
    public void OpenPanels_AreMarked()
    {
        RenderFragment text = b => b.AddContent(0, "Text");

        Assert.Single(Render<Dropdown>(p => p.Add(c => c.IsOpen, true).Add(c => c.Trigger, text).AddChildContent("Items")).FindAll(Panel));
        Assert.Single(Render<Dropdown>(p => p.Add(c => c.IsOpen, true).AddChildContent<DropdownContent>()).FindAll(Panel));
        Assert.Single(Render<Popover>(p => p.Add(c => c.IsOpen, true).AddChildContent<PopoverContent>()).FindAll(Panel));

        var picker = Render<DatePicker>();
        Assert.Empty(picker.FindAll(Panel));
        picker.Find("button").Click();
        Assert.Single(picker.FindAll(Panel));
    }

    // A panel with its own width can stick out; one as wide as its field can't.
    [Fact]
    public void EveryPanelWiderThanItsTrigger_IsMarked()
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "ShellUI.slnx"))) root = Path.GetDirectoryName(root)!;

        // These open inside a sidebar or in the last column of a table, where they fit.
        var fits = new[] { "AppSidebar.razor", "DataTable.razor" };
        var unmarked = Directory.GetFiles(Path.Combine(root, "src", "ShellUI.Components", "Components"), "*.razor")
            .Where(f => !fits.Contains(Path.GetFileName(f)))
            .Where(f => Regex.Matches(File.ReadAllText(f), @"<div [^>]*\babsolute\b[^>]*\b(w-56|w-64|w-72|w-max|min-w-\[)[^>]*").Any(m => !m.Value.Contains("data-keep-in-view")))
            .Select(Path.GetFileName);

        Assert.Empty(unmarked);
    }

    [Fact]
    public void Script_LooksForTheAttribute() =>
        Assert.Contains($"const selector = \"{Panel}\";", ComponentRegistry.GetComponentContent("shellui-js"));
}
