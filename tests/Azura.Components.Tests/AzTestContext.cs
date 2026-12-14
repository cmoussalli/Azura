using Bunit;

namespace Azura.Components.Tests;

/// <summary>bUnit context with the Azura services and a loose JS module.</summary>
public abstract class AzTestContext : BunitContext
{
    protected AzTestContext()
    {
        Services.AddAzura();
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/Azura.Components/azura.js").Mode = JSRuntimeMode.Loose;
    }
}

public sealed record Item(string Name, int Size, string Kind);
