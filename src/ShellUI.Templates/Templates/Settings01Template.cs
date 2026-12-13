using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class Settings01Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "settings-01",
        DisplayName = "Settings 01",
        Description = "Settings page with a validated profile form, theme, notification switches and account deletion with a confirmation",
        Category = ComponentCategory.Layout,
        FilePath = "Settings.razor",
        IsPageBlock = true,
        Dependencies = new List<string> { "alert-dialog", "button", "card", "field", "input", "switch", "textarea", "theme-toggle" },
        Tags = new List<string> { "page", "block", "settings", "profile", "form" }
    };

    public static string Content => """
@page "/settings"
@using System.ComponentModel.DataAnnotations
@using Microsoft.AspNetCore.Components.Forms

<PageTitle>Settings</PageTitle>

<div class="mx-auto flex w-full max-w-3xl flex-col gap-6 py-6">
    <div>
        <h1 class="text-2xl font-semibold tracking-tight">Settings</h1>
        <p class="text-sm text-muted-foreground">Manage your profile and preferences.</p>
    </div>

    <Card>
        <EditForm Model="_profile" OnValidSubmit="SaveProfileAsync" OnInvalidSubmit="() => _saved = false" FormName="profile" novalidate>
            <DataAnnotationsValidator />
            <CardHeader>
                <CardTitle Class="text-lg">Profile</CardTitle>
                <CardDescription>How other people see you.</CardDescription>
            </CardHeader>
            <CardContent Class="flex flex-col gap-4">
                <Field Label="Name" LabelFor="name" For="() => _profile.Name">
                    <Input id="name" autocomplete="name" @bind-Value="_profile.Name" />
                </Field>
                <Field Label="Email" LabelFor="email" For="() => _profile.Email">
                    <Input id="email" Type="email" autocomplete="email" @bind-Value="_profile.Email" />
                </Field>
                <Field Label="About" LabelFor="about" Description="Up to 160 characters." For="() => _profile.About">
                    <Textarea id="about" rows="3" @bind-Value="_profile.About" />
                </Field>
            </CardContent>
            <CardFooter Class="gap-3">
                <Button Type="submit">Save</Button>
                <span role="status" class="text-sm text-muted-foreground">@(_saved ? "Saved." : null)</span>
            </CardFooter>
        </EditForm>
    </Card>

    <Card>
        <CardHeader>
            <CardTitle Class="text-lg">Preferences</CardTitle>
            <CardDescription>Changes are applied straight away.</CardDescription>
        </CardHeader>
        <CardContent Class="flex flex-col gap-6">
            <Field Label="Theme" Description="Switch between light and dark." Orientation="horizontal">
                <ThemeToggle Variant="outline" />
            </Field>
            <Field Label="Product updates" LabelFor="updates" Description="News about new features." Orientation="horizontal">
                <Switch id="updates" @bind-Checked="_productUpdates" />
            </Field>
            <Field Label="Security alerts" LabelFor="alerts" Description="Emails about sign-ins from new devices." Orientation="horizontal">
                <Switch id="alerts" @bind-Checked="_securityAlerts" />
            </Field>
        </CardContent>
    </Card>

    <Card Class="border-destructive/50">
        <CardHeader>
            <CardTitle Class="text-lg">Delete account</CardTitle>
            <CardDescription>Deletes your account and all its data. This can't be undone.</CardDescription>
        </CardHeader>
        <CardFooter>
            <Button Variant="ButtonVariant.Destructive" OnClick="() => _confirmDelete = true">Delete account</Button>
        </CardFooter>
    </Card>
</div>

<AlertDialog @bind-IsOpen="_confirmDelete"
             Title="Delete your account?"
             Description="Your account and all its data will be deleted. This can't be undone."
             ConfirmText="Delete account"
             ConfirmVariant="ButtonVariant.Destructive"
             OnConfirm="DeleteAccountAsync" />

@code {
    // Sample data: load and save your own here.
    private readonly Profile _profile = new() { Name = "Ada Lovelace", Email = "ada@example.com" };
    private bool _productUpdates;
    private bool _securityAlerts = true;
    private bool _saved;
    private bool _confirmDelete;

    private Task SaveProfileAsync()
    {
        _saved = true;
        return Task.CompletedTask;
    }

    private Task DeleteAccountAsync() => Task.CompletedTask;

    private class Profile
    {
        [Required(ErrorMessage = "Enter your name.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Enter your email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = "";

        [StringLength(160, ErrorMessage = "Use 160 characters or fewer.")]
        public string About { get; set; } = "";
    }
}

""";
}
