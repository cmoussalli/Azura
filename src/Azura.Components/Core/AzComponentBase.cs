using Microsoft.AspNetCore.Components;

namespace Azura.Components;

/// <summary>Base class for all Azura components. Adds <c>Class</c>, <c>Style</c> and attribute passthrough.</summary>
public abstract class AzComponentBase : ComponentBase
{
    /// <summary>Additional CSS class names appended to the component's root element.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Inline CSS style applied to the component's root element.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Any other attributes; they are passed through to the root (or native input) element.</summary>
    [Parameter(CaptureUnmatchedValues = true)] public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>Joins the non-empty class names and appends <see cref="Class"/>.</summary>
    protected string Cls(params string?[] parts)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var p in parts)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(p);
        }
        if (!string.IsNullOrWhiteSpace(Class))
        {
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(Class);
        }
        return sb.ToString();
    }

    /// <summary>Creates a short unique element id.</summary>
    protected static string NewId(string prefix = "az") => $"{prefix}-{Guid.NewGuid().ToString("N")[..8]}";
}

/// <summary>Renders its content after sibling components declared before it have initialized.
/// Used by container components that collect child definitions (tabs, columns, command bar items).</summary>
public sealed class AzDefer : ComponentBase
{
    /// <summary>The deferred content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override void BuildRenderTree(Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder)
        => builder.AddContent(0, ChildContent);
}
