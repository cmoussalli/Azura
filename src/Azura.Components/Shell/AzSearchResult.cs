namespace Azura.Components;

/// <summary>A result shown by <c>AzGlobalSearch</c>.</summary>
public sealed record AzSearchResult(string Title, string Group = "")
{
    /// <summary>Secondary text (resource type, location).</summary>
    public string? Subtitle { get; init; }
    /// <summary>Icon name.</summary>
    public string? Icon { get; init; }
    /// <summary>Address to navigate to when chosen.</summary>
    public string? Href { get; init; }
    /// <summary>Custom payload.</summary>
    public object? Data { get; init; }
}

/// <summary>An entry of an <c>AzBreadcrumb</c>.</summary>
public sealed record AzBreadcrumbItem(string Text, string? Href = null);

/// <summary>How the portal menu is shown.</summary>
public enum AzPortalMenuMode { Flyout, Docked }

/// <summary>State cascaded from <c>AzPortalMenu</c> to its items.</summary>
public sealed record AzPortalMenuState(bool Collapsed, Func<Task> ItemInvoked);

/// <summary>State cascaded from <c>AzResourceMenu</c> to its groups and items.</summary>
public sealed record AzResourceMenuState(string Filter, string? SelectedKey, Func<string, Task> Select);

/// <summary>A step shown by <c>AzStepper</c>.</summary>
public sealed record AzStepInfo(string Title, string? Description = null)
{
    /// <summary>Marks the step as failed.</summary>
    public bool Error { get; init; }
}

/// <summary>A dashboard tile.</summary>
public sealed class AzTile
{
    /// <summary>Unique id.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    /// <summary>Title shown in the tile header.</summary>
    public string Title { get; set; } = "";
    /// <summary>Secondary header text.</summary>
    public string? Subtitle { get; set; }
    /// <summary>Width in grid cells.</summary>
    public int ColSpan { get; set; } = 4;
    /// <summary>Height in grid cells.</summary>
    public int RowSpan { get; set; } = 2;
    /// <summary>Tile content. When null the dashboard's <c>TileTemplate</c> is used.</summary>
    public Microsoft.AspNetCore.Components.RenderFragment? Content { get; set; }
    /// <summary>Custom payload for the tile template.</summary>
    public object? Data { get; set; }
    /// <summary>Address opened when the title is clicked.</summary>
    public string? Href { get; set; }
}
