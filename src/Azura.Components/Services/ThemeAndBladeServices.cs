using Microsoft.AspNetCore.Components;

namespace Azura.Components;

/// <summary>Switches between the Light, Dark and High contrast themes at runtime.</summary>
public interface IThemeService
{
    /// <summary>The selected theme. <see cref="AzTheme.System"/> follows the OS preference.</summary>
    AzTheme Theme { get; }
    /// <summary>Raised when the theme changes.</summary>
    event Action? Changed;
    /// <summary>Reads the stored preference from the browser. Call after the first render.</summary>
    Task InitializeAsync();
    /// <summary>Applies and stores a theme.</summary>
    Task SetThemeAsync(AzTheme theme);
}

internal sealed class ThemeService(AzuraJs js) : IThemeService
{
    private bool _initialized;
    public AzTheme Theme { get; private set; } = AzTheme.System;
    public event Action? Changed;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;
        var stored = await js.InvokeAsync<string>("getTheme");
        Theme = stored switch { "light" => AzTheme.Light, "dark" => AzTheme.Dark, "contrast" => AzTheme.HighContrast, _ => AzTheme.System };
        Changed?.Invoke();
    }

    public async Task SetThemeAsync(AzTheme theme)
    {
        Theme = theme;
        _initialized = true;
        await js.InvokeVoidAsync("setTheme", theme switch { AzTheme.Light => "light", AzTheme.Dark => "dark", AzTheme.HighContrast => "contrast", _ => "system" });
        Changed?.Invoke();
    }
}

/// <summary>Options for a blade opened through <see cref="IBladeService"/>.</summary>
public sealed class AzBladeOptions
{
    /// <summary>Text under the title (usually the resource type).</summary>
    public string? Subtitle { get; set; }
    /// <summary>Icon name shown in the header.</summary>
    public string? Icon { get; set; }
    /// <summary>Blade width.</summary>
    public AzSize Size { get; set; } = AzSize.Large;
    /// <summary>Shows the pin button.</summary>
    public bool ShowPin { get; set; }
    /// <summary>Removes the default padding around the content.</summary>
    public bool NoPadding { get; set; }
    /// <summary>The component renders its own <c>AzBlade</c> (so it can fill the menu and command bar slots).</summary>
    public bool OwnChrome { get; set; }
    /// <summary>Keeps the blades that are already open instead of closing those to the right of the opener.</summary>
    public bool Append { get; set; }
}

/// <summary>A blade opened through <see cref="IBladeService"/>.</summary>
public sealed class AzBladeInstance
{
    internal AzBladeInstance(BladeService owner) => Owner = owner;
    internal BladeService Owner { get; }
    /// <summary>Unique id.</summary>
    public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
    /// <summary>Blade title.</summary>
    public string Title { get; set; } = "";
    /// <summary>Options the blade was opened with.</summary>
    public AzBladeOptions Options { get; init; } = new();
    /// <summary>Component rendered as the blade (it normally renders an <c>AzBlade</c> itself or plain content).</summary>
    public Type? ComponentType { get; init; }
    /// <summary>Parameters for <see cref="ComponentType"/>.</summary>
    public IDictionary<string, object?>? Parameters { get; init; }
    /// <summary>Content, when the blade was opened from a render fragment.</summary>
    public RenderFragment? Content { get; init; }
    /// <summary>Whether the blade is maximized.</summary>
    public bool Maximized { get; set; }
    /// <summary>Whether the blade is pinned.</summary>
    public bool Pinned { get; set; }
    /// <summary>Closes this blade and every blade to its right.</summary>
    public void Close() => Owner.Close(this);
}

/// <summary>Opens and closes blades in the <c>AzBladeStack</c>.</summary>
public interface IBladeService
{
    /// <summary>Open blades, left to right.</summary>
    IReadOnlyList<AzBladeInstance> Blades { get; }
    /// <summary>Raised when blades are opened or closed.</summary>
    event Action? Changed;
    /// <summary>Opens a blade hosting <typeparamref name="TComponent"/>. Blades to the right of <paramref name="after"/> are closed first.</summary>
    AzBladeInstance Open<TComponent>(string title, IDictionary<string, object?>? parameters = null, AzBladeOptions? options = null, AzBladeInstance? after = null) where TComponent : IComponent;
    /// <summary>Opens a blade showing a render fragment.</summary>
    AzBladeInstance Open(string title, RenderFragment content, AzBladeOptions? options = null, AzBladeInstance? after = null);
    /// <summary>Closes a blade and every blade to its right.</summary>
    void Close(AzBladeInstance blade);
    /// <summary>Closes all blades.</summary>
    void CloseAll();
    /// <summary>Asks hosts to re-render (after changing a blade's title, etc.).</summary>
    void Refresh();
}

internal sealed class BladeService : IBladeService
{
    private readonly List<AzBladeInstance> _blades = [];
    public IReadOnlyList<AzBladeInstance> Blades => _blades;
    public event Action? Changed;

    public AzBladeInstance Open<TComponent>(string title, IDictionary<string, object?>? parameters = null, AzBladeOptions? options = null, AzBladeInstance? after = null) where TComponent : IComponent
        => Add(new AzBladeInstance(this) { Title = title, ComponentType = typeof(TComponent), Parameters = parameters, Options = options ?? new() }, after);

    public AzBladeInstance Open(string title, RenderFragment content, AzBladeOptions? options = null, AzBladeInstance? after = null)
        => Add(new AzBladeInstance(this) { Title = title, Content = content, Options = options ?? new() }, after);

    private AzBladeInstance Add(AzBladeInstance blade, AzBladeInstance? after)
    {
        if (!blade.Options.Append)
        {
            var index = after is null ? -1 : _blades.IndexOf(after);
            if (_blades.Count > index + 1) _blades.RemoveRange(index + 1, _blades.Count - index - 1);
        }
        _blades.Add(blade);
        Changed?.Invoke();
        return blade;
    }

    public void Close(AzBladeInstance blade)
    {
        var index = _blades.IndexOf(blade);
        if (index < 0) return;
        _blades.RemoveRange(index, _blades.Count - index);
        Changed?.Invoke();
    }

    public void CloseAll()
    {
        if (_blades.Count == 0) return;
        _blades.Clear();
        Changed?.Invoke();
    }

    public void Refresh() => Changed?.Invoke();
}
