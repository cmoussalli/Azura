using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Azura.Components;

/// <summary>State shared between an <c>AzFormField</c> and the input placed inside it.</summary>
public sealed class AzFormFieldContext
{
    /// <summary>Id the input should use so the field label points at it.</summary>
    public string InputId { get; set; } = "";
    /// <summary>The bound model field reported by the input (used to show validation messages).</summary>
    public FieldIdentifier? Field { get; set; }
    /// <summary>True when the field shows an explicit validation message.</summary>
    public bool Invalid { get; set; }
}

/// <summary>Base class for Azura inputs. Supports <c>@bind-Value</c> with or without an <c>EditForm</c>.</summary>
public abstract class AzInputBase<TValue> : AzComponentBase, IDisposable
{
    private readonly string _autoId = NewId("az-in");
    private EditContext? _subscribed;

    /// <summary>The current value.</summary>
    [Parameter] public TValue? Value { get; set; }
    /// <summary>Raised when the value changes.</summary>
    [Parameter] public EventCallback<TValue> ValueChanged { get; set; }
    /// <summary>Expression identifying the bound field (supplied by <c>@bind-Value</c>); enables validation.</summary>
    [Parameter] public Expression<Func<TValue>>? ValueExpression { get; set; }
    /// <summary>Element id of the native input. Defaults to the enclosing form field's id.</summary>
    [Parameter] public string? Id { get; set; }
    /// <summary>Disables the input.</summary>
    [Parameter] public bool Disabled { get; set; }
    /// <summary>Makes the input read-only.</summary>
    [Parameter] public bool ReadOnly { get; set; }
    /// <summary>Placeholder text.</summary>
    [Parameter] public string? Placeholder { get; set; }
    /// <summary>Accessible label when there is no visible label.</summary>
    [Parameter] public string? AriaLabel { get; set; }
    /// <summary>Forces the invalid (error) visual state. When null it follows the EditContext.</summary>
    [Parameter] public bool? Invalid { get; set; }

    [CascadingParameter] private EditContext? CascadedEditContext { get; set; }
    [CascadingParameter] private AzFormFieldContext? FieldContext { get; set; }

    /// <summary>The bound field, when a value expression is available.</summary>
    protected FieldIdentifier? Field { get; private set; }
    /// <summary>The cascaded edit context, if any.</summary>
    protected EditContext? EditContext => CascadedEditContext;
    /// <summary>The id to put on the native input.</summary>
    protected string InputId => Id ?? (string.IsNullOrEmpty(FieldContext?.InputId) ? _autoId : FieldContext!.InputId);

    /// <summary>True when the input should render in its error state.</summary>
    protected bool IsInvalid => Invalid ?? (FieldContext?.Invalid == true
        || (CascadedEditContext is not null && Field is not null && CascadedEditContext.GetValidationMessages(Field.Value).Any()));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (ValueExpression is not null)
        {
            Field = FieldIdentifier.Create(ValueExpression);
            if (FieldContext is not null) FieldContext.Field = Field;
        }
        if (!ReferenceEquals(_subscribed, CascadedEditContext))
        {
            if (_subscribed is not null) _subscribed.OnValidationStateChanged -= OnValidationStateChanged;
            _subscribed = CascadedEditContext;
            if (_subscribed is not null) _subscribed.OnValidationStateChanged += OnValidationStateChanged;
        }
    }

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e) => _ = InvokeAsync(StateHasChanged);

    /// <summary>Updates the value, raises <see cref="ValueChanged"/> and notifies the edit context.</summary>
    protected async Task SetValueAsync(TValue? value)
    {
        if (EqualityComparer<TValue>.Default.Equals(value, Value)) return;
        Value = value;
        await ValueChanged.InvokeAsync(value!);
        NotifyFieldChanged();
    }

    /// <summary>Tells the edit context the bound field changed.</summary>
    protected void NotifyFieldChanged()
    {
        if (CascadedEditContext is not null && Field is not null) CascadedEditContext.NotifyFieldChanged(Field.Value);
    }

    /// <inheritdoc />
    public virtual void Dispose()
    {
        if (_subscribed is not null) _subscribed.OnValidationStateChanged -= OnValidationStateChanged;
        GC.SuppressFinalize(this);
    }
}

/// <summary>Helpers for working with <see cref="EditContext"/>.</summary>
public static class AzEditContextExtensions
{
    /// <summary>Validates the model and returns true when none of the named fields has a validation message.</summary>
    public static bool ValidateFields(this EditContext context, params string[] fieldNames)
    {
        context.Validate();
        return fieldNames.All(f => !context.GetValidationMessages(context.Field(f)).Any());
    }
}
