#if NET11_0_OR_GREATER
using Microsoft.AspNetCore.Components;
using ShellUI.Components;

namespace ShellUI.Tests;

public class FrameworkNameClashTests
{
    // Every Blazor app imports these, so a component of the same name there is ambiguous with ours.
    private static readonly string[] ImportedNamespaces =
    {
        "Microsoft.AspNetCore.Components", "Microsoft.AspNetCore.Components.Forms", "Microsoft.AspNetCore.Components.Routing",
        "Microsoft.AspNetCore.Components.Web", "Microsoft.AspNetCore.Components.Web.Virtualization",
    };

    // Label is told apart by its parameters: ours has HtmlFor.
    [Fact]
    public void OnlyLabelSharesItsNameWithAFrameworkComponent()
    {
        var framework = new[] { typeof(ComponentBase).Assembly, typeof(Microsoft.AspNetCore.Components.Forms.EditForm).Assembly, typeof(Microsoft.AspNetCore.Components.Forms.InputText).Assembly }
            .SelectMany(a => a.GetExportedTypes())
            .Where(t => typeof(IComponent).IsAssignableFrom(t) && ImportedNamespaces.Contains(t.Namespace))
            .Select(t => t.Name.Split('`')[0]);
        var ours = typeof(Label).Assembly.GetExportedTypes().Where(t => typeof(IComponent).IsAssignableFrom(t)).Select(t => t.Name.Split('`')[0]);

        Assert.Equal(new[] { "Label" }, ours.Intersect(framework));
    }
}
#endif
