using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using ShellUI.Components;
using ShellUI.Components.Models;

namespace ShellUI.Tests;

public class PackageBehaviorTests
{
    [Fact]
    public void CarouselDots_ReportsTheClickedDot()
    {
        using var ctx = new BunitContext();
        var clicked = new List<int>();

        var dots = ctx.Render<CarouselDots>(p => p
            .Add(c => c.TotalSlides, 3)
            .Add(c => c.CurrentSlide, 0)
            .Add(c => c.OnDotClick, EventCallback.Factory.Create<int>(this, clicked.Add)));

        dots.FindAll("button")[1].Click();
        dots.FindAll("button")[2].Click();

        Assert.Equal(new[] { 1, 2 }, clicked);
    }

    [Fact]
    public void Command_RunsTheItemActionThenRaisesCommandSelected()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var calls = new List<string>();
        var item = new CommandItem { Title = "Go home", Action = () => { calls.Add("action"); return Task.CompletedTask; } };

        var command = ctx.Render<Command>(p => p
            .Add(c => c.IsOpen, true)
            .Add(c => c.Commands, new List<CommandItem> { item })
            .Add(c => c.CommandSelected, EventCallback.Factory.Create<CommandItem>(this, _ => calls.Add("selected"))));

        command.Find("[role=option]").Click();

        Assert.Equal(new[] { "action", "selected" }, calls);
    }

    [Fact]
    public void Popover_ClosesOnEscape()
    {
        using var ctx = new BunitContext();
        bool? open = null;

        var popover = ctx.Render<Popover>(p => p
            .Add(c => c.IsOpen, true)
            .Add(c => c.IsOpenChanged, EventCallback.Factory.Create<bool>(this, v => open = v))
            .Add(c => c.Trigger, "Open")
            .Add(c => c.ChildContent, "Body"));

        popover.Find("div.relative").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.False(open);
        Assert.DoesNotContain("Body", popover.Markup);
    }

    [Fact]
    public void Dropdown_ClosesOnEscapeButNotOnOtherKeys()
    {
        using var ctx = new BunitContext();
        var changes = new List<bool>();

        var dropdown = ctx.Render<Dropdown>(p => p
            .Add(c => c.IsOpen, true)
            .Add(c => c.IsOpenChanged, EventCallback.Factory.Create<bool>(this, v => changes.Add(v)))
            .Add(c => c.Trigger, "Menu")
            .Add(c => c.ChildContent, "Item"));

        dropdown.Find("div.relative").KeyDown(new KeyboardEventArgs { Key = "a" });
        Assert.Empty(changes);

        dropdown.Find("div.relative").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.Equal(new[] { false }, changes);
    }

    [Fact]
    public void DialogContent_TrapsFocusWhileOpenAndReleasesItOnClose()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var dialog = ctx.Render<Dialog>(p => p
            .Add(c => c.Open, true)
            .AddChildContent<DialogContent>(c => c.AddChildContent("Body")));

        var trap = ctx.JSInterop.VerifyInvoke("ShellUI.trapFocus");
        ctx.JSInterop.VerifyNotInvoke("ShellUI.releaseFocus");

        dialog.Render(p => p.Add(c => c.Open, false));

        var release = ctx.JSInterop.VerifyInvoke("ShellUI.releaseFocus");
        Assert.Equal(trap.Arguments[0], release.Arguments[0]);
    }

    [Fact]
    public void SheetContent_TrapsFocusWhileOpen()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        ctx.Render<Sheet>(p => p
            .Add(c => c.Open, true)
            .AddChildContent<SheetContent>(c => c.AddChildContent("Body")));

        ctx.JSInterop.VerifyInvoke("ShellUI.trapFocus");
    }

    [Fact]
    public void LegacySheet_TrapsFocusAndReleasesItWhenEscapeCloses()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        bool? open = null;

        var sheet = ctx.Render<Sheet>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.Title, "Settings")
            .Add(c => c.OpenChanged, EventCallback.Factory.Create<bool>(this, v => open = v))
            .AddChildContent("Body"));

        ctx.JSInterop.VerifyInvoke("ShellUI.trapFocus");

        sheet.Find("[role=dialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.False(open);
        ctx.JSInterop.VerifyInvoke("ShellUI.releaseFocus");
    }

    [Theory]
    [InlineData("overlay")]
    [InlineData("escape")]
    public void LegacyDrawer_ClosesAndRerendersWithoutTheDialog(string how)
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        bool? open = null;

        var drawer = ctx.Render<Drawer>(p => p
            .Add(c => c.Open, true)
            .Add(c => c.Title, "Filters")
            .Add(c => c.OpenChanged, EventCallback.Factory.Create<bool>(this, v => open = v))
            .AddChildContent("Body"));

        if (how == "overlay") drawer.Find("div.fixed.inset-0").Click();
        else drawer.Find("[role=dialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        Assert.False(open);
        Assert.Empty(drawer.FindAll("[role=dialog]"));
    }

    [Fact]
    public void FileUpload_HighlightsTheZoneWhileAFileIsDraggedOverIt()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var upload = ctx.Render<FileUpload>();
        var zone = () => upload.Find("label");

        zone().DragOver();
        Assert.Contains("border-primary bg-primary/10", zone().ClassName);

        zone().DragLeave();
        Assert.DoesNotContain("bg-primary/10", zone().ClassName);
    }

    [Fact]
    public void RadioGroup_SelectsTheClickedItemButNotADisabledOne()
    {
        using var ctx = new BunitContext();
        var changes = new List<string>();

        var group = ctx.Render<RadioGroup>(p => p
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<string>(this, v => changes.Add(v)))
            .AddChildContent<RadioGroupItem>(i => i.Add(c => c.Value, "a").AddChildContent("A"))
            .AddChildContent<RadioGroupItem>(i => i.Add(c => c.Value, "b").Add(c => c.Disabled, true).AddChildContent("B")));

        var buttons = group.FindAll("button");
        buttons[1].Click();
        buttons[0].Click();

        Assert.Equal(new[] { "a" }, changes);
    }

    [Fact]
    public void Pagination_RaisesBothCallbacksAndIgnoresTheCurrentPage()
    {
        using var ctx = new BunitContext();
        var bound = new List<int>();
        var legacy = new List<int>();

        var pagination = ctx.Render<Pagination>(p => p
            .Add(c => c.CurrentPage, 2)
            .Add(c => c.TotalPages, 3)
            .Add(c => c.CurrentPageChanged, EventCallback.Factory.Create<int>(this, v => bound.Add(v)))
            .Add(c => c.OnPageChange, EventCallback.Factory.Create<int>(this, v => legacy.Add(v))));

        pagination.FindAll("button").Single(b => b.TextContent.Trim() == "2").Click();
        pagination.FindAll("button").Single(b => b.TextContent.Trim() == "3").Click();

        Assert.Equal(new[] { 3 }, bound);
        Assert.Equal(new[] { 3 }, legacy);
    }

    [Fact]
    public void DatePicker_PlacesTheFirstOfTheMonthUnderItsWeekday()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        // 1 October 2026 is a Thursday, so four blank cells precede it.
        var picker = ctx.Render<DatePicker>(p => p.Add(c => c.Value, new DateTime(2026, 10, 15)));

        picker.Find("button").Click();

        var grid = picker.FindAll("div.grid.grid-cols-7")[1];
        var cells = grid.Children;
        Assert.Equal(4, cells.TakeWhile(c => c.TagName == "DIV").Count());
        Assert.Equal("1", cells[4].TextContent.Trim());
    }

    [Theory]
    [InlineData(null, null, "max-height: 400px;")]
    [InlineData("200px", null, "height: 200px; max-height: none;")]
    [InlineData(null, "300px", "max-height: 300px;")]
    public void ScrollArea_SizesTheScrollingElement(string? height, string? maxHeight, string expected)
    {
        using var ctx = new BunitContext();

        var area = ctx.Render<ScrollArea>(p => p
            .Add(c => c.Height, height)
            .Add(c => c.MaxHeight, maxHeight)
            .AddChildContent("Body"));

        Assert.Equal(expected, area.Find("div.overflow-auto").GetAttribute("style"));
    }

    [Fact]
    public void CompositionalStepper_ShowsTheActiveStepAfterNext()
    {
        using var ctx = new BunitContext();
        var changes = new List<int>();

        var stepper = ctx.Render<Stepper>(p => p
            .Add(c => c.TotalSteps, 2)
            .Add(c => c.CurrentStepChanged, EventCallback.Factory.Create<int>(this, v => changes.Add(v)))
            .AddChildContent<StepperList>(l => l
                .AddChildContent<StepperStep>(s => s.Add(c => c.Value, "0").Add(c => c.Title, "Account"))
                .AddChildContent<StepperStep>(s => s.Add(c => c.Value, "1").Add(c => c.Title, "Profile")))
            .AddChildContent<StepperContent>(c => c.Add(x => x.Value, "0").AddChildContent("First"))
            .AddChildContent<StepperContent>(c => c.Add(x => x.Value, "1").AddChildContent("Second")));

        Assert.Contains("First", stepper.Markup);
        stepper.FindAll("button").Single(b => b.TextContent.Trim() == "Next").Click();

        Assert.Equal(new[] { 1 }, changes);
        Assert.Contains("Second", stepper.Markup);
        Assert.DoesNotContain("First", stepper.Markup);
    }

    [Fact]
    public void TimePicker_ShowsASetValue()
    {
        using var ctx = new BunitContext();

        var picker = ctx.Render<TimePicker>(p => p.Add(c => c.Value, new TimeSpan(9, 5, 0)));

        Assert.Contains("09:05", picker.Markup);
    }

    [Fact]
    public async Task Sonner_ClearFadesEveryToastThenRemovesIt()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddShellUISonner();
        var service = ctx.Services.GetRequiredService<ShellUI.Components.Services.SonnerService>();
        var sonner = ctx.Render<Sonner>();

        await sonner.InvokeAsync(() => service.Show("Saved", duration: TimeSpan.Zero));
        await sonner.InvokeAsync(() => service.Error("Failed", duration: TimeSpan.Zero));
        await sonner.InvokeAsync(service.Clear);

        Assert.All(service.Toasts, t => Assert.True(t.Dismissing));
        Assert.Equal(2, sonner.FindAll(".opacity-0").Count);
        sonner.WaitForAssertion(() => Assert.Empty(service.Toasts), TimeSpan.FromSeconds(10));
        Assert.DoesNotContain("Saved", sonner.Markup);
    }

    [Fact]
    public void Label_RendersHtmlForAndTheOlderForAsTheForAttribute()
    {
        using var ctx = new BunitContext();
        Assert.Equal("email", ctx.Render<Label>(p => p.Add(c => c.HtmlFor, "email")).Find("label").GetAttribute("for"));
        Assert.Equal("name", ctx.Render<Label>(p => p.Add(c => c.For, "name")).Find("label").GetAttribute("for"));
        Assert.False(ctx.Render<Label>().Find("label").HasAttribute("for"));
    }

    // A negative margin only fits toasts of one height and pushes shorter ones off the screen.
    [Theory]
    [InlineData(SonnerPosition.TopCenter)]
    [InlineData(SonnerPosition.BottomRight)]
    public async Task Sonner_StacksToastsInOneCell_WithoutNegativeMargins(SonnerPosition position)
    {
        using var ctx = new BunitContext();
        ctx.Services.AddShellUISonner();
        var service = ctx.Services.GetRequiredService<ShellUI.Components.Services.SonnerService>();
        var sonner = ctx.Render<Sonner>(p => p.Add(c => c.Position, position));

        for (var i = 0; i < 5; i++)
            await sonner.InvokeAsync(() => service.Show("Saved", duration: TimeSpan.Zero));

        var toasts = sonner.FindAll("div[style]");
        Assert.Equal(5, toasts.Count);
        Assert.All(toasts, t => Assert.Contains("row-start-1", t.ClassList));
        Assert.DoesNotContain(toasts, t => t.ClassList.Any(c => c.StartsWith("-m")));
        // The offset stops growing, so a long stack can't make the container scroll.
        Assert.Contains("--stack-offset: 0px", toasts[2].GetAttribute("style"));
        Assert.EndsWith("--stack-offset: 8px", toasts[4].GetAttribute("style"));
    }

    [Fact]
    public void ContextMenuOption_Destructive_ReplacesTheAccentColours()
    {
        using var ctx = new BunitContext();
        var option = ctx.Render<ContextMenuOption>(p => p.Add(c => c.Destructive, true).Add(c => c.ChildContent, "Delete"));

        var classes = option.Find("button").ClassList;
        Assert.Contains("text-destructive", classes);
        Assert.Contains("hover:bg-destructive/10", classes);
        Assert.DoesNotContain("hover:bg-accent", classes);
    }

    [Fact]
    public void ContextMenu_DestructiveItem_IsRed()
    {
        using var ctx = new BunitContext();
        var menu = ctx.Render<ContextMenu>(p => p
            .Add(c => c.IsOpen, true)
            .Add(c => c.Items, new List<ContextMenuItem> { new() { Label = "Edit" }, new() { Label = "Delete", Destructive = true } }));

        var buttons = menu.FindAll("button");
        Assert.DoesNotContain("text-destructive", buttons[0].ClassList);
        Assert.Contains("text-destructive", buttons[1].ClassList);
    }

    [Fact]
    public void PromptSuggestions_RaisesTheClickedSuggestion()
    {
        using var ctx = new BunitContext();
        var picked = new List<string>();

        var chips = ctx.Render<PromptSuggestions>(p => p
            .Add(c => c.Suggestions, new[] { "Summarise this", "Write a test" })
            .Add(c => c.OnSelect, EventCallback.Factory.Create<string>(this, v => picked.Add(v))));

        chips.FindAll("button")[1].Click();

        Assert.Equal(new[] { "Write a test" }, picked);
    }

    [Fact]
    public void Reasoning_OpensWhileStreamingAndClosesWhenDone()
    {
        using var ctx = new BunitContext();

        var reasoning = ctx.Render<Reasoning>(p => p
            .Add(c => c.IsStreaming, true)
            .Add(c => c.Text, "Looking at the data"));

        Assert.Contains("Thinking", reasoning.Find("button").TextContent);
        Assert.Contains("Looking at the data", reasoning.Markup);

        reasoning.Render(p => p
            .Add(c => c.IsStreaming, false)
            .Add(c => c.Duration, TimeSpan.FromSeconds(3)));

        Assert.Contains("Thought for 3 seconds", reasoning.Find("button").TextContent);
        Assert.DoesNotContain("Looking at the data", reasoning.Markup);

        reasoning.Find("button").Click();
        Assert.Contains("Looking at the data", reasoning.Markup);
    }

    [Theory]
    [InlineData("running", "Running", "text-primary")]
    [InlineData("done", "Done", "text-emerald-600")]
    [InlineData("error", "Error", "text-destructive")]
    [InlineData("pending", "Pending", "text-muted-foreground")]
    public void ToolCall_ShowsItsState(string state, string label, string colour)
    {
        using var ctx = new BunitContext();

        var tool = ctx.Render<ToolCall>(p => p.Add(c => c.Name, "search").Add(c => c.State, state));

        var badge = tool.FindAll("button span").Single(s => s.TextContent.Trim() == label);
        Assert.Contains(colour, badge.ClassList);
    }

    [Fact]
    public void ToolCall_ShowsArgumentsAndResultWhenOpened()
    {
        using var ctx = new BunitContext();

        var tool = ctx.Render<ToolCall>(p => p
            .Add(c => c.Name, "search")
            .Add(c => c.Arguments, "{\"q\":\"blazor\"}")
            .Add(c => c.Result, "3 results"));

        Assert.DoesNotContain("3 results", tool.Markup);
        tool.Find("button").Click();

        Assert.Contains("{\"q\":\"blazor\"}", tool.Markup);
        Assert.Contains("3 results", tool.Markup);
    }

    [Fact]
    public void Field_LinksTheLabelAndShowsDescriptionAndError()
    {
        using var ctx = new BunitContext();

        var field = ctx.Render<Field>(p => p
            .Add(c => c.Label, "Email")
            .Add(c => c.LabelFor, "email")
            .Add(c => c.Required, true)
            .Add(c => c.Description, "We never share it.")
            .Add(c => c.Error, "Email is required.")
            .AddChildContent("<input id=\"email\" />"));

        Assert.Equal("email", field.Find("label").GetAttribute("for"));
        Assert.Contains("*", field.Find("label").TextContent);
        Assert.Contains("We never share it.", field.Markup);
        Assert.Equal("Email is required.", field.Find("p.text-destructive").TextContent.Trim());
    }

    private sealed class Person
    {
        public string? Name { get; set; }
        public Person? Manager { get; set; }
    }

    [Fact]
    public void FieldAndFormField_RenderWhenTheirModelBecomesNull()
    {
        using var ctx = new BunitContext();
        Person? person = new() { Manager = new Person() };

        var field = ctx.Render<Field>(p => p.Add(c => c.For, () => person!.Name));
        var nested = ctx.Render<Field>(p => p.Add(c => c.For, () => person!.Manager!.Name));
        var formField = ctx.Render<FormField>(p => p.Add(c => c.For, () => person!.Name));
        Assert.Equal("Name", formField.Instance.Field.FieldName);

        person = null;
        field.Render();
        nested.Render();
        formField.Render();

        Assert.Null(formField.Instance.Field.Model);
    }

    [Fact]
    public void JsonViewer_RendersTheTreeAndCollapsesBeyondExpandDepth()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var viewer = ctx.Render<JsonViewer>(p => p
            .Add(c => c.Json, "{\"name\":\"ShellUI\",\"tags\":[\"blazor\",\"ui\"],\"meta\":{\"stars\":42}}")
            .Add(c => c.ExpandDepth, 1));

        Assert.Contains("\"ShellUI\"", viewer.Markup);
        Assert.Contains("2 items", viewer.Markup);
        Assert.DoesNotContain("42", viewer.Find("div").TextContent);

        viewer.FindAll("button[aria-expanded]").Single(b => b.TextContent.Contains("meta")).Click();

        Assert.Contains("42", viewer.Find("div").TextContent);
    }

    private static IRenderedComponent<ResizablePanelGroup> RenderPanels(BunitContext ctx, string direction, Action<double[]>? onLayout = null) =>
        ctx.Render<ResizablePanelGroup>(p => p
            .Add(c => c.Direction, direction)
            .Add(c => c.OnLayout, EventCallback.Factory.Create<double[]>(new object(), v => onLayout?.Invoke(v)))
            .AddChildContent<ResizablePanel>(x => x.Add(c => c.DefaultSize, 20).Add(c => c.MinSize, 10).AddChildContent("Nav"))
            .AddChildContent<ResizableHandle>(x => x.Add(c => c.WithHandle, true))
            .AddChildContent<ResizablePanel>(x => x.AddChildContent("Main"))
            .AddChildContent<ResizableHandle>()
            .AddChildContent<ResizablePanel>(x => x.AddChildContent("Aside")));

    [Fact]
    public void ResizablePanelGroup_SharesWhatIsLeftBetweenPanelsWithoutADefault()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var group = RenderPanels(ctx, "horizontal");

        Assert.Equal(new[] { 20d, 40d, 40d }, group.Instance.Layout);
        var panels = group.FindAll("[data-panel]");
        Assert.Equal("flex: 20 1 0px;", panels[0].GetAttribute("style"));
        Assert.Equal("10", panels[0].GetAttribute("data-min-size"));
        Assert.Equal("40", panels[1].GetAttribute("data-size"));
    }

    [Fact]
    public void ResizableHandle_IsASeparatorWiredToTheBrowser()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var group = RenderPanels(ctx, "vertical");

        var handles = group.FindAll("[role=separator]");
        Assert.Equal(2, handles.Count);
        Assert.Equal("horizontal", handles[0].GetAttribute("aria-orientation"));
        Assert.Equal("20", handles[0].GetAttribute("aria-valuenow"));
        Assert.Equal("40", handles[1].GetAttribute("aria-valuenow"));
        Assert.Contains("cursor-row-resize", handles[0].ClassList);
        Assert.Equal(2, ctx.JSInterop.Invocations.Count(i => i.Identifier == "ShellUI.initResizeHandle"));
    }

    [Fact]
    public async Task ResizableHandle_AppliesTheLayoutTheBrowserReports()
    {
        using var ctx = new BunitContext();
        ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        double[]? reported = null;

        var group = RenderPanels(ctx, "horizontal", v => reported = v);
        var handle = group.FindComponents<ResizableHandle>()[0];

        await group.InvokeAsync(() => handle.Instance.OnLayoutChanged(new[] { 35d, 25d, 40d }));

        Assert.Equal(new[] { 35d, 25d, 40d }, reported);
        Assert.Equal("flex: 35 1 0px;", group.FindAll("[data-panel]")[0].GetAttribute("style"));
        Assert.Equal("35", group.FindAll("[role=separator]")[0].GetAttribute("aria-valuenow"));
    }

    [Fact]
    public void JsonViewer_ReportsInvalidJson()
    {
        using var ctx = new BunitContext();

        var viewer = ctx.Render<JsonViewer>(p => p.Add(c => c.Json, "{ nope"));

        Assert.Contains("Invalid JSON", viewer.Find("p.text-destructive").TextContent);
    }
}
