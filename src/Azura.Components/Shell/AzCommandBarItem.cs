using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Azura.Components;

/// <summary>A command in an <c>AzCommandBar</c>. Give it child <c>AzMenuItem</c>s to make it a dropdown.</summary>
public class AzCommandBarItem : ComponentBase, IDisposable
{
    [CascadingParameter] private AzCommandBar? Bar { get; set; }

    /// <summary>Command text.</summary>
    [Parameter] public string? Text { get; set; }
    /// <summary>Icon name.</summary>
    [Parameter] public string? Icon { get; set; }
    /// <summary>Tooltip; defaults to the text.</summary>
    [Parameter] public string? Title { get; set; }
    /// <summary>Disables the command.</summary>
    [Parameter] public bool Disabled { get; set; }
    /// <summary>Renders the command as a link.</summary>
    [Parameter] public string? Href { get; set; }
    /// <summary>Places the command at the far (right) side; far commands never overflow.</summary>
    [Parameter] public bool Far { get; set; }
    /// <summary>Renders a vertical separator instead of a button.</summary>
    [Parameter] public bool Separator { get; set; }
    /// <summary>Shows only the icon (the text is still used as the accessible name).</summary>
    [Parameter] public bool IconOnly { get; set; }
    /// <summary>With menu items: the main part runs <see cref="OnClick"/> and a separate chevron opens the menu.</summary>
    [Parameter] public bool Split { get; set; }
    /// <summary>Raised when the command is clicked.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }
    /// <summary>Menu items; turns the command into a dropdown.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    internal ElementReference AnchorEl;
    internal bool MenuOpen;

    /// <inheritdoc />
    protected override void OnInitialized() => Bar?.Add(this);

    /// <inheritdoc />
    public void Dispose()
    {
        Bar?.Remove(this);
        GC.SuppressFinalize(this);
    }
}

/// <summary>A vertical separator in an <c>AzCommandBar</c>.</summary>
public sealed class AzCommandBarSeparator : AzCommandBarItem
{
    /// <summary>Creates the separator.</summary>
    public AzCommandBarSeparator() => Separator = true;
}
