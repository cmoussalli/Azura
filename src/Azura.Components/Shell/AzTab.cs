using Microsoft.AspNetCore.Components;

namespace Azura.Components;

/// <summary>A tab of an <c>AzTabs</c> control.</summary>
public sealed class AzTab : ComponentBase, IDisposable
{
    [CascadingParameter] private AzTabs? Tabs { get; set; }

    /// <summary>Tab header text.</summary>
    [Parameter, EditorRequired] public string Title { get; set; } = "";
    /// <summary>Key used for <c>ActiveKey</c>; defaults to the title.</summary>
    [Parameter] public string? Key { get; set; }
    /// <summary>Icon name.</summary>
    [Parameter] public string? Icon { get; set; }
    /// <summary>Disables the tab.</summary>
    [Parameter] public bool Disabled { get; set; }
    /// <summary>Shows an error dot on the tab header.</summary>
    [Parameter] public bool HasError { get; set; }
    /// <summary>Count shown after the title.</summary>
    [Parameter] public int? Count { get; set; }
    /// <summary>Tab content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    internal string EffectiveKey => Key ?? Title;

    /// <inheritdoc />
    protected override void OnInitialized() => Tabs?.Add(this);

    /// <inheritdoc />
    public void Dispose() => Tabs?.Remove(this);
}
