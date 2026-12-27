using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class AuthLayout04Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "auth-04",
        DisplayName = "Auth 04",
        Description = "Wide card with the form beside a brand panel for the sign-in, sign-up and account recovery pages (shadcn login-04/signup-04 style)",
        Category = ComponentCategory.Layout,
        FilePath = "AuthLayout04.razor",
        IsLayoutBlock = true,
        Dependencies = new List<string> { "password-toggle" },
        Tags = new List<string> { "auth", "login", "signup", "layout", "block", "card", "split" }
    };

    public static string Content => """
@inherits LayoutComponentBase

<div class="flex min-h-svh flex-col items-center justify-center bg-muted p-6 md:p-10">
    <div class="grid w-full max-w-md overflow-hidden rounded-xl border border-border bg-card text-card-foreground shadow-sm md:max-w-4xl md:grid-cols-2">
        <main class="min-w-0 p-6 md:p-8">
            @Body
        </main>
        <div class="hidden flex-col justify-between gap-6 bg-primary p-8 text-primary-foreground md:flex">
            <a href="" class="flex items-center gap-2 self-start font-medium">
                <span class="flex size-6 items-center justify-center rounded-md bg-primary-foreground text-xs font-bold text-primary">A</span>
                My App
            </a>
            <div class="flex flex-col gap-2">
                <p class="text-2xl font-semibold tracking-tight">Welcome to My App</p>
                <p class="text-sm opacity-80">Sign in or create an account to continue.</p>
            </div>
        </div>
    </div>
</div>

""";
}
