using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class NotFound01Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "not-found-01",
        DisplayName = "Not Found 01",
        Description = "Page for addresses that do not exist (404), in place of the template's NotFound page",
        Category = ComponentCategory.Layout,
        FilePath = "NotFound.razor",
        IsPageBlock = true,
        Dependencies = new List<string> { "button" },
        Tags = new List<string> { "page", "block", "404", "not-found", "error" }
    };

    public static string Content => """
@page "/not-found"

<PageTitle>Page not found</PageTitle>

<div class="flex flex-1 flex-col items-center justify-center gap-3 px-6 py-24 text-center">
    <p class="text-sm font-medium text-muted-foreground">404</p>
    <h1 class="text-3xl font-semibold tracking-tight">Page not found</h1>
    <p class="max-w-md text-muted-foreground">This page doesn't exist, or it has moved.</p>
    <a href="" class="@ButtonVariants.Get(className: "mt-3")">Go to the home page</a>
</div>

""";
}
