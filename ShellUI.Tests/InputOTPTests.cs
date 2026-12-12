using Bunit;
using Microsoft.AspNetCore.Components;
using ShellUI.Components;

namespace ShellUI.Tests;

public class InputOTPTests : IDisposable
{
    private readonly BunitContext _ctx = new();
    private readonly List<string> _values = new();
    private readonly List<string> _completed = new();

    public void Dispose() => _ctx.Dispose();

    private IRenderedComponent<InputOTP> Render(string value = "") =>
        _ctx.Render<InputOTP>(p => p
            .Add(c => c.Value, value)
            .Add(c => c.ValueChanged, EventCallback.Factory.Create<string>(this, _values.Add))
            .Add(c => c.OnComplete, EventCallback.Factory.Create<string>(this, _completed.Add)));

    private static string Boxes(IRenderedComponent<InputOTP> otp) =>
        string.Join("|", otp.FindAll("[data-otp-slot]").Select(i => i.GetAttribute("data-char")));

    [Fact]
    public void TypingOneDigitAtATime_FillsTheBoxesAndCompletesOnce()
    {
        var otp = Render();

        for (var i = 1; i <= 6; i++) otp.Find("input").Input("123456"[..i]);

        Assert.Equal("123456", _values[^1]);
        Assert.Equal("1|2|3|4|5|6", Boxes(otp));
        Assert.Equal(new[] { "123456" }, _completed);
    }

    [Theory]
    [InlineData("123456", "123456")]
    [InlineData("123-456", "123456")]
    [InlineData(" 12 34 56 78", "123456")]
    [InlineData("12ab", "12")]
    public void Pasting_KeepsTheDigitsThatFit(string pasted, string expected)
    {
        var otp = Render();

        otp.Find("input").Input(pasted);

        Assert.Equal(expected, _values[^1]);
        Assert.Equal(expected, otp.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void ALetter_IsDropped()
    {
        var otp = Render("1");

        otp.Find("input").Input("1a");

        Assert.Empty(_values);
        Assert.Equal("1", otp.Find("input").GetAttribute("value"));
        Assert.Equal("1|||||", Boxes(otp));
    }

    [Fact]
    public void EditingACompleteCode_CompletesAgainOnlyForANewCode()
    {
        var otp = Render();
        otp.Find("input").Input("123456");

        otp.Find("input").Input("123456");
        otp.Find("input").Input("123457");

        Assert.Equal(new[] { "123456", "123457" }, _completed);
    }

    [Fact]
    public void ClearingTheValue_EmptiesTheBoxes()
    {
        var otp = Render("123456");

        otp.Render(p => p.Add(c => c.Value, ""));

        Assert.Equal("|||||", Boxes(otp));
    }

    [Fact]
    public void Input_OffersOneTimeCodeAutofillAndHasAName()
    {
        var input = Render().Find("input");

        Assert.Equal("one-time-code", input.GetAttribute("autocomplete"));
        Assert.Equal("One-time code", input.GetAttribute("aria-label"));
        // A limit would cut a pasted "123-456" short.
        Assert.Null(input.GetAttribute("maxlength"));
    }

    [Fact]
    public void Attributes_GoToTheInputSoAFormPostsIt()
    {
        var input = _ctx.Render<InputOTP>(p => p.AddUnmatched("name", "Input.Code").AddUnmatched("id", "code")).Find("input");

        Assert.Equal("Input.Code", input.GetAttribute("name"));
        Assert.Equal("code", input.Id);
        // The label for the id names it instead.
        Assert.Null(input.GetAttribute("aria-label"));
    }
}
