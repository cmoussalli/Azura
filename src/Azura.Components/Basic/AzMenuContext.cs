namespace Azura.Components;

/// <summary>Cascaded by menu hosts so items can close the popup after they are invoked.</summary>
public sealed class AzMenuContext(Func<Task> close)
{
    /// <summary>Closes the hosting popup.</summary>
    public Task CloseAsync() => close();
}
