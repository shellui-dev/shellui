using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class Error01Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "error-01",
        DisplayName = "Error 01",
        Description = "Page for unhandled server errors with the request ID, in place of the template's Error page",
        Category = ComponentCategory.Layout,
        FilePath = "Error.razor",
        IsPageBlock = true,
        Dependencies = new List<string> { "button" },
        Tags = new List<string> { "page", "block", "500", "error" }
    };

    public static string Content => """
@page "/Error"
@using System.Diagnostics
@using Microsoft.AspNetCore.Http
@implements IDisposable
@inject PersistentComponentState State

<PageTitle>Something went wrong</PageTitle>

<div class="flex flex-1 flex-col items-center justify-center gap-3 px-6 py-24 text-center">
    <p class="text-sm font-medium text-muted-foreground">Error</p>
    <h1 class="text-3xl font-semibold tracking-tight">Something went wrong</h1>
    <p class="max-w-md text-muted-foreground">We couldn't finish your request. Try again in a moment. If it keeps happening, contact support.</p>
    @if (!string.IsNullOrEmpty(_requestId))
    {
        <p class="max-w-full break-all text-xs text-muted-foreground">Request ID: <code class="font-mono">@_requestId</code></p>
    }
    <a href="" class="@ButtonVariants.Get(className: "mt-3")">Go to the home page</a>
</div>

@code {
    [CascadingParameter] private HttpContext? HttpContext { get; set; }

    private string? _requestId;
    private PersistingComponentStateSubscription _persisting;

    // Only the first, static render knows the request, so the ID is handed to the interactive one.
    protected override void OnInitialized()
    {
        if (!State.TryTakeFromJson("requestId", out _requestId))
            _requestId = Activity.Current?.Id ?? HttpContext?.TraceIdentifier;
        _persisting = State.RegisterOnPersisting(() =>
        {
            State.PersistAsJson("requestId", _requestId);
            return Task.CompletedTask;
        });
    }

    public void Dispose() => _persisting.Dispose();
}

""";
}
