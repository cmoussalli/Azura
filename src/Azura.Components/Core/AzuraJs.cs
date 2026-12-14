using Microsoft.JSInterop;

namespace Azura.Components;

/// <summary>Lazy loader for the Azura JavaScript module (<c>_content/Azura.Components/azura.js</c>).</summary>
public sealed class AzuraJs(IJSRuntime js) : IAsyncDisposable
{
    private Task<IJSObjectReference>? _module;

    private Task<IJSObjectReference> Module => _module ??= js.InvokeAsync<IJSObjectReference>("import", "./_content/Azura.Components/azura.js").AsTask();

    /// <summary>Makes sure the module (and its global keyboard helpers) is loaded.</summary>
    public ValueTask EnsureLoadedAsync() => InvokeVoidAsync("init");

    /// <summary>Invokes a module function, ignoring disconnect errors.</summary>
    public async ValueTask InvokeVoidAsync(string identifier, params object?[] args)
    {
        try
        {
            var module = await Module;
            await module.InvokeVoidAsync(identifier, args);
        }
        catch (JSDisconnectedException) { }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
    }

    /// <summary>Invokes a module function and returns its result (default on disconnect).</summary>
    public async ValueTask<T?> InvokeAsync<T>(string identifier, params object?[] args)
    {
        try
        {
            var module = await Module;
            return await module.InvokeAsync<T>(identifier, args);
        }
        catch (JSDisconnectedException) { return default; }
        catch (OperationCanceledException) { return default; }
        catch (ObjectDisposedException) { return default; }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_module is null) return;
        try
        {
            var module = await _module;
            await module.DisposeAsync();
        }
        catch (Exception) { /* circuit is gone */ }
    }
}
