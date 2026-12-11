using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class CarouselNextTemplate
{
    public static readonly ComponentMetadata Metadata = new()
    {
        Name = "carousel-next",
        DisplayName = "Carousel Next",
        Description = "Next button for carousel navigation",
        Category = ComponentCategory.Navigation,
        FilePath = "CarouselNext.razor",
        IsAvailable = false,
        Tags = new List<string> { "carousel", "button", "next", "navigation" }
    };

    public const string Content = """
<button class="@($"absolute right-2 top-1/2 -translate-y-1/2 rounded-full bg-background/80 p-2 shadow-md transition-colors hover:bg-background/90 focus:outline-none focus:ring-2 focus:ring-ring focus:ring-offset-2 ring-offset-background disabled:pointer-events-none disabled:opacity-50 {Class}")"
        disabled="@Disabled"
        @onclick="OnClick">
    <svg class="h-4 w-4" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke="currentColor">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
    </svg>
</button>

@code {
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public EventCallback OnClick { get; set; }
    [Parameter] public string Class { get; set; } = string.Empty;
}
""";
}

