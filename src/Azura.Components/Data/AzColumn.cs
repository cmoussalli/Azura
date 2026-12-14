using Microsoft.AspNetCore.Components;

namespace Azura.Components;

/// <summary>How rows of an <c>AzDataGrid</c> can be selected.</summary>
public enum AzSelectionMode { None, Single, Multiple }

/// <summary>A column of an <c>AzDataGrid</c>. Child content is the cell template.</summary>
public sealed class AzColumn<TItem> : ComponentBase, IDisposable
{
    [CascadingParameter] private AzDataGrid<TItem>? Grid { get; set; }

    /// <summary>Header text.</summary>
    [Parameter, EditorRequired] public string Title { get; set; } = "";
    /// <summary>Unique key; defaults to the title.</summary>
    [Parameter] public string? Key { get; set; }
    /// <summary>Returns the cell value; used for display, sorting, filtering, grouping and export.</summary>
    [Parameter] public Func<TItem, object?>? Field { get; set; }
    /// <summary>Format string applied to formattable values.</summary>
    [Parameter] public string? Format { get; set; }
    /// <summary>Cell template (link, status, tags...). The value from <see cref="Field"/> is still used for sorting and export.</summary>
    [Parameter] public RenderFragment<TItem>? ChildContent { get; set; }
    /// <summary>Allows sorting by clicking the header.</summary>
    [Parameter] public bool Sortable { get; set; } = true;
    /// <summary>Offers the column in "Add filter".</summary>
    [Parameter] public bool Filterable { get; set; }
    /// <summary>Always shows a filter pill for the column ("Subscription == all").</summary>
    [Parameter] public bool FilterPinned { get; set; }
    /// <summary>Offers the column in "Group by".</summary>
    [Parameter] public bool Groupable { get; set; }
    /// <summary>Allows resizing by dragging the header edge.</summary>
    [Parameter] public bool Resizable { get; set; } = true;
    /// <summary>Allows hiding the column in the column chooser.</summary>
    [Parameter] public bool Hideable { get; set; } = true;
    /// <summary>Whether the column is shown initially.</summary>
    [Parameter] public bool Visible { get; set; } = true;
    /// <summary>Initial width in pixels; columns without a width share the remaining space.</summary>
    [Parameter] public int? Width { get; set; }
    /// <summary>Right-aligns the cells (numbers).</summary>
    [Parameter] public bool AlignEnd { get; set; }

    internal ElementReference HeaderEl;
    internal double? PixelWidth;
    internal bool? VisibleOverride;
    internal bool IsVisible => VisibleOverride ?? Visible;
    internal string EffectiveKey => Key ?? Title;
    internal double? EffectiveWidth => PixelWidth ?? Width;

    internal object? Value(TItem item) => Field?.Invoke(item);

    internal string Text(TItem item) => Field?.Invoke(item) switch
    {
        null => "",
        IFormattable f when Format is not null => f.ToString(Format, System.Globalization.CultureInfo.CurrentCulture),
        var v => v.ToString() ?? ""
    };

    /// <inheritdoc />
    protected override void OnInitialized() => Grid?.AddColumn(this);

    /// <inheritdoc />
    public void Dispose() => Grid?.RemoveColumn(this);
}

internal sealed class AzValueComparer : IComparer<object?>
{
    public static readonly AzValueComparer Instance = new();

    public int Compare(object? x, object? y)
    {
        if (x is null) return y is null ? 0 : -1;
        if (y is null) return 1;
        if (x is string sx && y is string sy) return string.Compare(sx, sy, StringComparison.CurrentCultureIgnoreCase);
        if (x.GetType() == y.GetType() && x is IComparable c) return c.CompareTo(y);
        return string.Compare(x.ToString(), y.ToString(), StringComparison.CurrentCultureIgnoreCase);
    }
}
