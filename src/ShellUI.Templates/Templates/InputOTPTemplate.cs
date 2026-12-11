using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public class InputOTPTemplate
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "input-otp",
        DisplayName = "Input OTP",
        Description = "One-time password input component",
        Category = ComponentCategory.Form,
        FilePath = "InputOTP.razor",
        // Shell.Cn is installed by `shellui init` via the shell template, so it is not listed here.
        Dependencies = new List<string> { "shellui-js" },
        Tags = new List<string> { "form", "input", "otp", "password", "verification" }
    };

    public static string Content => @"@namespace YourProjectNamespace.Components.UI
@using Microsoft.JSInterop
@inject IJSRuntime JS

<div role=""group"" aria-label=""One-time code"" class=""@Shell.Cn(""flex items-center gap-2"", Class)"" @attributes=""AdditionalAttributes"">
    @for (int i = 0; i < Length; i++)
    {
        var index = i;

        @if (GroupBy > 0 && i > 0 && i % GroupBy == 0)
        {
            <span class=""text-muted-foreground text-xl font-bold px-1"" aria-hidden=""true"">-</span>
        }

        <input id=""@($""otp-input-{_id}-{index}"")""
               type=""text""
               inputmode=""numeric""
               pattern=""[0-9]*""
               autocomplete=""@(index == 0 ? ""one-time-code"" : ""off"")""
               aria-label=""@($""Digit {index + 1} of {Length}"")""
               value=""@(_typed.TryGetValue(index, out var typed) ? typed : GetDigit(index))""
               @oninput=""@(e => HandleInput(index, e))""
               @onkeydown=""@(e => HandleKeyDown(index, e))""
               @onfocus=""@(() => _focusedIndex = index)""
               disabled=""@Disabled""
               class=""@Shell.Cn(""w-10 h-12 text-center text-lg font-semibold border-2 rounded-md transition-colors focus:outline-none focus:border-ring focus:ring-2 focus:ring-ring focus:ring-offset-2 ring-offset-background"", Disabled ? ""opacity-50 cursor-not-allowed bg-muted"" : ""bg-background"", _focusedIndex == index ? ""border-ring ring-2 ring-ring ring-offset-2"" : ""border-input"")"" />
    }
</div>

@code {
    [Parameter] public string Value { get; set; } = """";
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    // Raised once each time the boxes fill up, not again for the same code.
    [Parameter] public EventCallback<string> OnComplete { get; set; }
    [Parameter] public int Length { get; set; } = 6;
    [Parameter] public int GroupBy { get; set; } = 3;
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public string? Class { get; set; }
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    private int _focusedIndex = -1;
    private string _id = Guid.NewGuid().ToString(""N"")[..8];
    private string? _completed;
    // What a box holds in the browser until the next render replaces it.
    private readonly Dictionary<int, string> _typed = new();

    protected override void OnParametersSet() => Value ??= """";

    private string GetDigit(int index) => index < Value.Length ? Value[index].ToString().Trim() : """";

    private bool IsComplete => Value.Length == Length && !Value.Contains(' ');

    // A box can receive several digits at once (paste or one-time-code autofill); they fill the boxes from that one on.
    private async Task HandleInput(int index, ChangeEventArgs e)
    {
        var text = e.Value?.ToString() ?? """";
        var digits = new string(text.Where(char.IsDigit).ToArray());
        var old = GetDigit(index);

        // Typing into a filled box adds to what's there; keep the new digit.
        if (digits.Length == 2 && old.Length == 1)
        {
            if (digits[0] == old[0]) digits = digits[1..];
            else if (digits[1] == old[0]) digits = digits[..1];
        }

        var chars = Value.PadRight(Length, ' ')[..Length].ToCharArray();
        var start = digits.Length >= Length ? 0 : index;
        var count = Math.Min(digits.Length, Length - start);
        if (text.Length == 0)
        {
            chars[index] = ' ';
        }
        for (var i = 0; i < count; i++)
        {
            chars[start + i] = digits[i];
        }
        var next = new string(chars).TrimEnd();

        // The browser shows what was typed, which a render with an unchanged value wouldn't replace.
        if (text != (index < next.Length ? next[index].ToString().Trim() : """"))
        {
            _typed[index] = text;
            StateHasChanged();
            await Task.Yield();
            _typed.Remove(index);
        }

        if (next != Value)
        {
            Value = next;
            await ValueChanged.InvokeAsync(Value);
        }

        if (count > 0)
        {
            await FocusInput(Math.Min(start + count, Length - 1));
        }
        await RaiseCompleteAsync();
    }

    private async Task HandleKeyDown(int index, KeyboardEventArgs e)
    {
        if (e.Key == ""Backspace"")
        {
            if (string.IsNullOrEmpty(GetDigit(index)) && index > 0)
            {
                await SetDigitAsync(index - 1, ' ');
                await FocusInput(index - 1);
            }
            else if (!string.IsNullOrEmpty(GetDigit(index)))
            {
                await SetDigitAsync(index, ' ');
            }
        }
        else if (e.Key == ""ArrowLeft"" && index > 0)
        {
            await FocusInput(index - 1);
        }
        else if (e.Key == ""ArrowRight"" && index < Length - 1)
        {
            await FocusInput(index + 1);
        }
    }

    private async Task SetDigitAsync(int index, char digit)
    {
        var chars = Value.PadRight(Length, ' ')[..Length].ToCharArray();
        chars[index] = digit;
        Value = new string(chars).TrimEnd();
        await ValueChanged.InvokeAsync(Value);
        await RaiseCompleteAsync();
    }

    private async Task RaiseCompleteAsync()
    {
        if (!IsComplete)
        {
            _completed = null;
            return;
        }
        if (_completed == Value) return;
        _completed = Value;
        await OnComplete.InvokeAsync(Value);
    }

    private async Task FocusInput(int index)
    {
        if (index < 0 || index >= Length) return;
        try
        {
            await JS.InvokeVoidAsync(""ShellUI.focusElement"", $""otp-input-{_id}-{index}"");
        }
        catch (JSException) { }
        catch (JSDisconnectedException) { }
        catch (InvalidOperationException) { }
    }
}
";
}
