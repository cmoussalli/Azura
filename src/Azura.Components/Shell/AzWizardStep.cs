using Microsoft.AspNetCore.Components;

namespace Azura.Components;

/// <summary>A step (tab) of an <c>AzWizard</c>.</summary>
public sealed class AzWizardStep : ComponentBase, IDisposable
{
    [CascadingParameter] private AzWizard? Wizard { get; set; }

    /// <summary>Tab title, e.g. "Basics".</summary>
    [Parameter, EditorRequired] public string Title { get; set; } = "";
    /// <summary>Returns whether the step's input is valid. Called when the user leaves the step and before review.</summary>
    [Parameter] public Func<bool>? Validate { get; set; }
    /// <summary>Marks this step as the final "Review + create" step.</summary>
    [Parameter] public bool IsReview { get; set; }
    /// <summary>Step content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    internal bool Visited { get; set; }
    internal bool Valid { get; set; } = true;
    internal bool ShowError => Visited && !Valid;

    internal void Check()
    {
        Visited = true;
        Valid = Validate?.Invoke() ?? true;
    }

    /// <inheritdoc />
    protected override void OnInitialized() => Wizard?.Add(this);

    /// <inheritdoc />
    public void Dispose() => Wizard?.Remove(this);
}
