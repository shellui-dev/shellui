using ShellUI.Core.Models;

namespace ShellUI.Templates.Templates;

public static class Crud01Template
{
    public static ComponentMetadata Metadata => new()
    {
        Name = "crud-01",
        DisplayName = "CRUD 01",
        Description = "List page with search, add and edit in a validated dialog, and delete with a confirmation",
        Category = ComponentCategory.Layout,
        FilePath = "Customers.razor",
        IsPageBlock = true,
        Dependencies = new List<string> { "alert-dialog", "badge", "button", "dialog", "empty-state", "field", "input", "select", "table" },
        Tags = new List<string> { "page", "block", "crud", "list", "table", "form" }
    };

    public static string Content => """
@page "/customers"
@using System.ComponentModel.DataAnnotations
@using Microsoft.AspNetCore.Components.Forms

<PageTitle>Customers</PageTitle>

<div class="flex flex-col gap-6 py-6">
    <div class="flex flex-wrap items-center justify-between gap-4">
        <div>
            <h1 class="text-2xl font-semibold tracking-tight">Customers</h1>
            <p class="text-sm text-muted-foreground">Add, change and delete customers.</p>
        </div>
        <Button OnClick="Add">Add customer</Button>
    </div>

    <Input Type="search" Placeholder="Search by name or email" aria-label="Search customers" Class="max-w-sm" @bind-Value="_search" />

    <div class="rounded-md border border-border">
        @if (Filtered.Count == 0)
        {
            <EmptyState Title="@(_customers.Count == 0 ? "No customers yet" : "No matches")"
                        Description="@(_customers.Count == 0 ? "Add your first customer to see it here." : "Try another name or email.")" />
        }
        else
        {
            <Table>
                <TableHeader>
                    <TableRow>
                        <TableHead>Name</TableHead>
                        <TableHead Class="hidden md:table-cell">Email</TableHead>
                        <TableHead Class="hidden md:table-cell">Status</TableHead>
                        <TableHead><span class="sr-only">Actions</span></TableHead>
                    </TableRow>
                </TableHeader>
                <TableBody>
                    @foreach (var customer in Filtered)
                    {
                        <TableRow @key="customer.Id">
                            <TableCell>
                                <div class="font-medium">@customer.Name</div>
                                <div class="flex flex-col items-start gap-1 md:hidden">
                                    <span class="break-all text-muted-foreground">@customer.Email</span>
                                    <Badge Variant="StatusVariant(customer)">@customer.Status</Badge>
                                </div>
                            </TableCell>
                            <TableCell Class="hidden md:table-cell">@customer.Email</TableCell>
                            <TableCell Class="hidden md:table-cell">
                                <Badge Variant="StatusVariant(customer)">@customer.Status</Badge>
                            </TableCell>
                            <TableCell Class="whitespace-nowrap text-right">
                                <Button Variant="ButtonVariant.Ghost" Size="ButtonSize.Sm" aria-label="@($"Edit {customer.Name}")" OnClick="() => Edit(customer)">Edit</Button>
                                <Button Variant="ButtonVariant.Ghost" Size="ButtonSize.Sm" Class="text-destructive hover:text-destructive" aria-label="@($"Delete {customer.Name}")" OnClick="() => _deleting = customer">Delete</Button>
                            </TableCell>
                        </TableRow>
                    }
                </TableBody>
            </Table>
        }
    </div>
</div>

<Dialog @bind-Open="_formOpen">
    <DialogContent aria-labelledby="customer-form-title">
        <EditForm Model="_form" OnValidSubmit="SaveAsync" FormName="customer" class="grid gap-4" novalidate>
            <DataAnnotationsValidator />
            <DialogHeader>
                <DialogTitle id="customer-form-title">@(_isNew ? "Add customer" : "Edit customer")</DialogTitle>
            </DialogHeader>
            <Field Label="Name" LabelFor="customer-name" For="() => _form.Name">
                <Input id="customer-name" autocomplete="off" @bind-Value="_form.Name" />
            </Field>
            <Field Label="Email" LabelFor="customer-email" For="() => _form.Email">
                <Input id="customer-email" Type="email" autocomplete="off" @bind-Value="_form.Email" />
            </Field>
            <Field Label="Status" LabelFor="customer-status">
                <Select id="customer-status" @bind-Value="_form.Status">
                    <option>Active</option>
                    <option>Paused</option>
                </Select>
            </Field>
            <DialogFooter Class="gap-2 sm:space-x-0">
                <Button Variant="ButtonVariant.Outline" OnClick="() => _formOpen = false">Cancel</Button>
                <Button Type="submit">Save</Button>
            </DialogFooter>
        </EditForm>
    </DialogContent>
</Dialog>

<AlertDialog IsOpen="_deleting != null"
             IsOpenChanged="_ => _deleting = null"
             Title="Delete this customer?"
             Description="@($"{_deleting?.Name} will be deleted. This can't be undone.")"
             ConfirmText="Delete"
             ConfirmVariant="ButtonVariant.Destructive"
             OnConfirm="DeleteAsync" />

@code {
    // Sample data: load, save and delete your own in the methods below.
    private readonly List<Customer> _customers = new()
    {
        new() { Name = "Amara Okafor", Email = "amara@example.com" },
        new() { Name = "Ben Carter", Email = "ben@example.com", Status = "Paused" },
        new() { Name = "Chen Wei", Email = "chen@example.com" },
        new() { Name = "Dina Haddad", Email = "dina@example.com" }
    };

    private string _search = "";
    // A copy, so Cancel leaves the list as it was.
    private Customer _form = new();
    private bool _formOpen;
    private bool _isNew;
    private Customer? _deleting;

    private List<Customer> Filtered => _customers
        .Where(c => c.Name.Contains(_search.Trim(), StringComparison.OrdinalIgnoreCase) || c.Email.Contains(_search.Trim(), StringComparison.OrdinalIgnoreCase))
        .OrderBy(c => c.Name)
        .ToList();

    private static BadgeVariant StatusVariant(Customer customer) =>
        customer.Status == "Active" ? BadgeVariant.Default : BadgeVariant.Secondary;

    private void Add()
    {
        _isNew = true;
        _form = new Customer();
        _formOpen = true;
    }

    private void Edit(Customer customer)
    {
        _isNew = false;
        _form = new Customer { Id = customer.Id, Name = customer.Name, Email = customer.Email, Status = customer.Status };
        _formOpen = true;
    }

    private Task SaveAsync()
    {
        _customers.RemoveAll(c => c.Id == _form.Id);
        _customers.Add(_form);
        _formOpen = false;
        return Task.CompletedTask;
    }

    private Task DeleteAsync()
    {
        _customers.Remove(_deleting!);
        return Task.CompletedTask;
    }

    private class Customer
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        [Required(ErrorMessage = "Enter a name.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Enter an email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = "";

        public string Status { get; set; } = "Active";
    }
}

""";
}
