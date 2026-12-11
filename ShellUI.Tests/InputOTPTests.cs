using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using ShellUI.Components;

namespace ShellUI.Tests;

public class InputOTPTests : IDisposable
{
    private readonly BunitContext _ctx = new();
    private readonly List<string> _values = new();
    private readonly List<string> _completed = new();

    public InputOTPTests() => _ctx.JSInterop.Mode = JSRuntimeMode.Loose;

    public void Dispose() => _ctx.Dispose();

    private IRenderedComponent<InputOTP> Render(string value = "") =>
        _ctx.Render<InputOTP>(p => p
            .Add(c => c.Value, value)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<string>(this, _values.Add))
            .Add(c => c.OnComplete, EventCallback.Factory.Create<string>(this, _completed.Add)));

    private static string Boxes(IRenderedComponent<InputOTP> otp) =>
        string.Join("|", otp.FindAll("input").Select(i => i.GetAttribute("value")));

    [Fact]
    public async Task TypingOneDigitAtATime_FillsTheBoxesAndCompletesOnce()
    {
        var otp = Render();

        for (var i = 0; i < 6; i++)
            await otp.FindAll("input")[i].InputAsync(new ChangeEventArgs { Value = (i + 1).ToString() });

        Assert.Equal("123456", _values[^1]);
        Assert.Equal("1|2|3|4|5|6", Boxes(otp));
        Assert.Equal(new[] { "123456" }, _completed);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public async Task AWholeCodeInAnyBox_FillsEveryBox(int box)
    {
        var otp = Render();

        await otp.FindAll("input")[box].InputAsync(new ChangeEventArgs { Value = "123456" });

        Assert.Equal("123456", _values[^1]);
        Assert.Equal("1|2|3|4|5|6", Boxes(otp));
        Assert.Equal(new[] { "123456" }, _completed);
    }

    [Fact]
    public async Task PartOfACode_FillsFromThatBox()
    {
        var otp = Render();

        await otp.FindAll("input")[2].InputAsync(new ChangeEventArgs { Value = "78" });

        Assert.Equal("  78", _values[^1]);
        Assert.Equal("||7|8||", Boxes(otp));
        Assert.Empty(_completed);
    }

    [Fact]
    public async Task TypingOverAFilledBox_KeepsTheNewDigit()
    {
        var otp = Render("123");

        await otp.FindAll("input")[1].InputAsync(new ChangeEventArgs { Value = "29" });

        Assert.Equal("193", _values[^1]);
        Assert.Equal("1|9|3|||", Boxes(otp));
    }

    [Fact]
    public async Task ALetter_IsDropped()
    {
        var otp = Render("1");

        await otp.FindAll("input")[1].InputAsync(new ChangeEventArgs { Value = "a" });

        Assert.Empty(_values);
        Assert.Equal("1|||||", Boxes(otp));
    }

    [Fact]
    public async Task BackspaceOnAnEmptyBox_ClearsTheOneBefore()
    {
        var otp = Render("12");

        await otp.FindAll("input")[2].KeyDownAsync(new KeyboardEventArgs { Key = "Backspace" });

        Assert.Equal("1", _values[^1]);
        Assert.Equal("1|||||", Boxes(otp));
    }

    [Fact]
    public async Task EditingACompleteCode_CompletesAgainOnlyForANewCode()
    {
        var otp = Render();
        await otp.FindAll("input")[0].InputAsync(new ChangeEventArgs { Value = "123456" });

        await otp.FindAll("input")[5].InputAsync(new ChangeEventArgs { Value = "66" });
        await otp.FindAll("input")[5].InputAsync(new ChangeEventArgs { Value = "67" });

        Assert.Equal(new[] { "123456", "123457" }, _completed);
    }

    [Fact]
    public void FirstBox_OffersOneTimeCodeAutofillAndEveryBoxHasAName()
    {
        var otp = Render();
        var boxes = otp.FindAll("input");

        Assert.Equal("one-time-code", boxes[0].GetAttribute("autocomplete"));
        Assert.All(boxes.Skip(1), b => Assert.Equal("off", b.GetAttribute("autocomplete")));
        Assert.Equal("Digit 4 of 6", boxes[3].GetAttribute("aria-label"));
        Assert.Null(boxes[0].GetAttribute("maxlength"));
        Assert.Equal("group", otp.Find("div").GetAttribute("role"));
    }
}
