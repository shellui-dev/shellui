using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using ShellUI.Components;

namespace ShellUI.Tests;

public class VirtualListTests
{
    private static RenderFragment<string> Row => item => builder => builder.AddContent(0, item);

    [Fact]
    public void RendersEachItemInARowOfItemSize()
    {
        using var ctx = new BunitContext();
        var list = ctx.Render<VirtualList<string>>(p => p
            .Add(c => c.Items, new[] { "Ann", "Ben" })
            .Add(c => c.ItemSize, 40)
            .Add(c => c.Height, "20rem")
            .Add(c => c.ChildContent, Row));

        var rows = list.FindAll("[role=listitem]");
        Assert.Equal(new[] { "Ann", "Ben" }, rows.Select(r => r.TextContent));
        Assert.All(rows, r => Assert.Equal("height: 40px", r.GetAttribute("style")));
        Assert.Equal("height: 20rem", list.Find("[role=list]").GetAttribute("style"));
        Assert.Equal(40, list.FindComponent<Virtualize<string>>().Instance.ItemSize);
    }

    [Fact]
    public void RowHeight_UsesADotInEveryCulture()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            using var ctx = new BunitContext();
            var list = ctx.Render<VirtualList<string>>(p => p
                .Add(c => c.Items, new[] { "Ann" })
                .Add(c => c.ItemSize, 40.5f)
                .Add(c => c.ChildContent, Row));

            Assert.Equal("height: 40.5px", list.Find("[role=listitem]").GetAttribute("style"));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void EmptyList_ShowsTheTextOrTheContent()
    {
        using var ctx = new BunitContext();
        var list = ctx.Render<VirtualList<string>>(p => p
            .Add(c => c.Items, Array.Empty<string>())
            .Add(c => c.EmptyText, "No people yet.")
            .Add(c => c.ChildContent, Row));
        Assert.Contains("No people yet.", list.Markup);

        list.Render(p => p.Add(c => c.EmptyContent, "<b>Add someone</b>"));
        Assert.Equal("Add someone", list.Find("b").TextContent);
        Assert.DoesNotContain("No people yet.", list.Markup);
    }

    [Fact]
    public async Task ItemsProvider_ShowsLoadingRowsUntilTheFirstLoad()
    {
        using var ctx = new BunitContext();
        var first = new TaskCompletionSource<ItemsProviderResult<string>>();
        var list = ctx.Render<VirtualList<string>>(p => p
            .Add(c => c.ItemsProvider, _ => new ValueTask<ItemsProviderResult<string>>(first.Task))
            .Add(c => c.ChildContent, Row));
        Assert.Equal(3, list.FindAll(".animate-pulse").Count);

        await list.InvokeAsync(() => first.SetResult(new ItemsProviderResult<string>(new[] { "Ann" }, 1)));

        list.WaitForAssertion(() => Assert.Equal("Ann", Assert.Single(list.FindAll("[role=listitem]")).TextContent));
        Assert.Empty(list.FindAll(".animate-pulse"));
    }

    [Fact]
    public async Task RefreshAsync_LoadsFromTheProviderAgain()
    {
        using var ctx = new BunitContext();
        var people = new List<string> { "Ann" };
        ItemsProviderDelegate<string> provider = request =>
            ValueTask.FromResult(new ItemsProviderResult<string>(people.Skip(request.StartIndex).Take(request.Count).ToList(), people.Count));
        var list = ctx.Render<VirtualList<string>>(p => p
            .Add(c => c.ItemsProvider, provider)
            .Add(c => c.ChildContent, Row));
        list.WaitForAssertion(() => Assert.Single(list.FindAll("[role=listitem]")));

        people.Add("Ben");
        await list.InvokeAsync(list.Instance.RefreshAsync);

        list.WaitForAssertion(() => Assert.Equal(2, list.FindAll("[role=listitem]").Count));
    }

    [Fact]
    public void ClassAndItemClass_OverrideTheDefaults()
    {
        using var ctx = new BunitContext();
        var list = ctx.Render<VirtualList<string>>(p => p
            .Add(c => c.Items, new[] { "Ann" })
            .Add(c => c.Class, "border-0")
            .Add(c => c.ItemClass, "px-2")
            .AddUnmatched("aria-label", "People")
            .Add(c => c.ChildContent, Row));

        var box = list.Find("[role=list]");
        Assert.Contains("border-0", box.ClassList);
        Assert.DoesNotContain("border", box.ClassList);
        Assert.Equal("People", box.GetAttribute("aria-label"));
        Assert.Contains("px-2", list.Find("[role=listitem]").ClassList);
        Assert.DoesNotContain("px-4", list.Find("[role=listitem]").ClassList);
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void ItemComparer_ReachesVirtualize()
    {
        using var ctx = new BunitContext();
        var list = ctx.Render<VirtualList<string>>(p => p
            .Add(c => c.ItemsProvider, _ => ValueTask.FromResult(new ItemsProviderResult<string>(new[] { "Ann" }, 1)))
            .Add(c => c.ItemComparer, StringComparer.OrdinalIgnoreCase)
            .Add(c => c.ChildContent, Row));

        Assert.Same(StringComparer.OrdinalIgnoreCase, list.FindComponent<Virtualize<string>>().Instance.ItemComparer);
    }
#endif
}
