namespace Azura.Components;

/// <summary>A node of an <c>AzTreeView</c>.</summary>
public sealed class AzTreeNode
{
    /// <summary>Creates a node.</summary>
    public AzTreeNode() { }
    /// <summary>Creates a node with text, an optional icon and children.</summary>
    public AzTreeNode(string text, string? icon = null, params AzTreeNode[] children)
    {
        Text = text;
        Icon = icon;
        Children.AddRange(children);
    }

    /// <summary>Node text.</summary>
    public string Text { get; set; } = "";
    /// <summary>Icon name.</summary>
    public string? Icon { get; set; }
    /// <summary>CSS colour of the icon.</summary>
    public string? IconColor { get; set; }
    /// <summary>Child nodes.</summary>
    public List<AzTreeNode> Children { get; } = [];
    /// <summary>True when children should be loaded on first expand.</summary>
    public bool HasChildren { get; set; }
    /// <summary>Whether the node is expanded.</summary>
    public bool Expanded { get; set; }
    /// <summary>Checked state; null is indeterminate.</summary>
    public bool? Checked { get; set; } = false;
    /// <summary>Custom payload.</summary>
    public object? Data { get; set; }
    internal bool Loaded { get; set; }
    internal bool Loading { get; set; }
    internal AzTreeNode? Parent { get; set; }
}

/// <summary>An entry of an <c>AzTimeline</c> / activity log.</summary>
public sealed record AzTimelineEntry(string Title, DateTimeOffset Timestamp)
{
    /// <summary>Details.</summary>
    public string? Description { get; init; }
    /// <summary>Status shown by the marker.</summary>
    public AzStatusKind Status { get; init; } = AzStatusKind.Info;
    /// <summary>Who started the operation.</summary>
    public string? User { get; init; }
    /// <summary>Makes the title a link.</summary>
    public string? Href { get; init; }
}

/// <summary>A data point of a time series.</summary>
public readonly record struct AzChartPoint(DateTime X, double Y);

/// <summary>A series of a line / area chart.</summary>
public sealed record AzChartSeries(string Name, IReadOnlyList<AzChartPoint> Points)
{
    /// <summary>CSS colour; defaults to the chart palette.</summary>
    public string? Color { get; init; }
}

/// <summary>A labelled value for bar and donut charts.</summary>
public sealed record AzChartItem(string Label, double Value)
{
    /// <summary>CSS colour; defaults to the chart palette.</summary>
    public string? Color { get; init; }
}
