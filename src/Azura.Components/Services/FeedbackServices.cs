using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Azura.Components;

// ---------- Dialogs ----------

/// <summary>Kind of dialog created by <see cref="IDialogService"/>.</summary>
public enum AzDialogKind { Custom, Alert, Confirm, ConfirmDelete }

/// <summary>Options for service dialogs.</summary>
public sealed class AzDialogOptions
{
    /// <summary>Dialog width.</summary>
    public AzSize Size { get; set; } = AzSize.Medium;
    /// <summary>Text of the confirming button.</summary>
    public string ConfirmText { get; set; } = "OK";
    /// <summary>Text of the cancelling button.</summary>
    public string CancelText { get; set; } = "Cancel";
    /// <summary>Styles the confirming button as destructive.</summary>
    public bool Danger { get; set; }
    /// <summary>Closes the dialog when the backdrop is clicked.</summary>
    public bool LightDismiss { get; set; }
}

/// <summary>A dialog shown through <see cref="IDialogService"/>.</summary>
public sealed class AzDialogInstance
{
    internal TaskCompletionSource<object?> Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    internal DialogService? Owner { get; init; }
    /// <summary>Dialog kind.</summary>
    public AzDialogKind Kind { get; init; }
    /// <summary>Title.</summary>
    public string Title { get; init; } = "";
    /// <summary>Message (for alert / confirm dialogs).</summary>
    public string? Message { get; init; }
    /// <summary>Text the user must type (for confirm-delete dialogs).</summary>
    public string? ExpectedText { get; init; }
    /// <summary>Component type (for custom dialogs).</summary>
    public Type? ComponentType { get; init; }
    /// <summary>Component parameters (for custom dialogs).</summary>
    public IDictionary<string, object?>? Parameters { get; init; }
    /// <summary>Options.</summary>
    public AzDialogOptions Options { get; init; } = new();
    /// <summary>Closes the dialog with a result (null means cancelled).</summary>
    public void Close(object? result = null) => Owner?.Close(this, result);
}

/// <summary>Shows modal dialogs from code. Requires an <c>AzDialogHost</c> (included in <c>AzPortalShell</c>).</summary>
public interface IDialogService
{
    /// <summary>Open dialogs.</summary>
    IReadOnlyList<AzDialogInstance> Dialogs { get; }
    /// <summary>Raised when dialogs open or close.</summary>
    event Action? Changed;
    /// <summary>Shows a component in a dialog. The component receives a cascading <see cref="AzDialogInstance"/> and closes it with a result.</summary>
    Task<object?> ShowAsync<TComponent>(string title, IDictionary<string, object?>? parameters = null, AzDialogOptions? options = null) where TComponent : IComponent;
    /// <summary>Shows a message with a single OK button.</summary>
    Task AlertAsync(string title, string message);
    /// <summary>Asks a yes/no question.</summary>
    Task<bool> ConfirmAsync(string title, string message, string confirmText = "Yes", string cancelText = "No", bool danger = false);
    /// <summary>Asks the user to type <paramref name="resourceName"/> before a destructive action.</summary>
    Task<bool> ConfirmDeleteAsync(string resourceName, string? title = null, string? message = null);
}

internal sealed class DialogService : IDialogService
{
    private readonly List<AzDialogInstance> _dialogs = [];
    public IReadOnlyList<AzDialogInstance> Dialogs => _dialogs;
    public event Action? Changed;

    private AzDialogInstance Add(AzDialogInstance d) { _dialogs.Add(d); Changed?.Invoke(); return d; }

    public Task<object?> ShowAsync<TComponent>(string title, IDictionary<string, object?>? parameters = null, AzDialogOptions? options = null) where TComponent : IComponent
        => Add(new AzDialogInstance { Owner = this, Kind = AzDialogKind.Custom, Title = title, ComponentType = typeof(TComponent), Parameters = parameters, Options = options ?? new() }).Completion.Task;

    public Task AlertAsync(string title, string message)
        => Add(new AzDialogInstance { Owner = this, Kind = AzDialogKind.Alert, Title = title, Message = message, Options = new() { Size = AzSize.Small } }).Completion.Task;

    public async Task<bool> ConfirmAsync(string title, string message, string confirmText = "Yes", string cancelText = "No", bool danger = false)
        => await Add(new AzDialogInstance { Owner = this, Kind = AzDialogKind.Confirm, Title = title, Message = message, Options = new() { Size = AzSize.Small, ConfirmText = confirmText, CancelText = cancelText, Danger = danger } }).Completion.Task is true;

    public async Task<bool> ConfirmDeleteAsync(string resourceName, string? title = null, string? message = null)
        => await Add(new AzDialogInstance
        {
            Owner = this, Kind = AzDialogKind.ConfirmDelete, Title = title ?? $"Delete {resourceName}?", ExpectedText = resourceName,
            Message = message ?? "This action cannot be undone. This will permanently delete the resource and everything in it.",
            Options = new() { Size = AzSize.Small, ConfirmText = "Delete", Danger = true }
        }).Completion.Task is true;

    internal void Close(AzDialogInstance dialog, object? result)
    {
        if (!_dialogs.Remove(dialog)) return;
        dialog.Completion.TrySetResult(result);
        Changed?.Invoke();
    }
}

// ---------- Toasts ----------

/// <summary>A transient message shown by <c>AzToastHost</c>.</summary>
public sealed class AzToast
{
    /// <summary>Unique id.</summary>
    public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
    /// <summary>Title.</summary>
    public string Title { get; set; } = "";
    /// <summary>Message.</summary>
    public string? Message { get; set; }
    /// <summary>Status shown by the icon.</summary>
    public AzStatusKind Status { get; set; } = AzStatusKind.Info;
    /// <summary>Progress from 0 to 1 for in-progress toasts; null is indeterminate.</summary>
    public double? Progress { get; set; }
}

/// <summary>Shows toasts. Requires an <c>AzToastHost</c> (included in <c>AzPortalShell</c>).</summary>
public interface IToastService
{
    /// <summary>Visible toasts.</summary>
    IReadOnlyList<AzToast> Toasts { get; }
    /// <summary>Raised when the list changes (may be raised from a timer thread).</summary>
    event Action? Changed;
    /// <summary>Shows a toast; it disappears after <paramref name="timeoutMs"/> (0 keeps it until dismissed).</summary>
    AzToast Show(string title, string? message = null, AzStatusKind status = AzStatusKind.Info, int timeoutMs = 5000);
    /// <summary>Removes a toast.</summary>
    void Dismiss(AzToast toast);
}

internal sealed class ToastService : IToastService
{
    private readonly List<AzToast> _toasts = [];
    private readonly object _gate = new();
    public IReadOnlyList<AzToast> Toasts { get { lock (_gate) return _toasts.ToArray(); } }
    public event Action? Changed;

    public AzToast Show(string title, string? message = null, AzStatusKind status = AzStatusKind.Info, int timeoutMs = 5000)
    {
        var toast = new AzToast { Title = title, Message = message, Status = status };
        lock (_gate) _toasts.Add(toast);
        Changed?.Invoke();
        if (timeoutMs > 0) _ = Task.Delay(timeoutMs).ContinueWith(_ => Dismiss(toast), TaskScheduler.Default);
        return toast;
    }

    public void Dismiss(AzToast toast)
    {
        bool removed;
        lock (_gate) removed = _toasts.Remove(toast);
        if (removed) Changed?.Invoke();
    }
}

// ---------- Notifications ----------

/// <summary>Status of a notification.</summary>
public enum AzNotificationStatus { InProgress, Succeeded, Failed, Info, Warning }

/// <summary>An entry in the notifications panel.</summary>
public sealed class AzNotification
{
    /// <summary>Unique id.</summary>
    public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
    /// <summary>Title.</summary>
    public string Title { get; set; } = "";
    /// <summary>Message.</summary>
    public string? Message { get; set; }
    /// <summary>Status.</summary>
    public AzNotificationStatus Status { get; set; }
    /// <summary>Progress from 0 to 1 while in progress; null shows an indeterminate bar.</summary>
    public double? Progress { get; set; }
    /// <summary>When the notification was created or last updated.</summary>
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.Now;
    /// <summary>Optional action link text.</summary>
    public string? ActionText { get; set; }
    /// <summary>Optional action link target.</summary>
    public string? ActionHref { get; set; }
    /// <summary>Whether the user has seen it (the panel was opened).</summary>
    public bool Read { get; set; }
}

/// <summary>Tracks portal notifications (long-running operations and their outcome).</summary>
public interface INotificationService
{
    /// <summary>Notifications, newest first.</summary>
    IReadOnlyList<AzNotification> Notifications { get; }
    /// <summary>Number of notifications not seen yet.</summary>
    int UnreadCount { get; }
    /// <summary>Raised when notifications change.</summary>
    event Action? Changed;
    /// <summary>Adds a notification and optionally shows it as a toast.</summary>
    AzNotification Add(string title, string? message = null, AzNotificationStatus status = AzNotificationStatus.Info, bool toast = true);
    /// <summary>Updates a notification (and optionally toasts the new state).</summary>
    void Update(AzNotification notification, AzNotificationStatus? status = null, string? title = null, string? message = null, double? progress = null, bool toast = true);
    /// <summary>Removes a notification.</summary>
    void Dismiss(AzNotification notification);
    /// <summary>Removes all completed notifications.</summary>
    void DismissAll();
    /// <summary>Marks everything as read.</summary>
    void MarkAllRead();
}

internal sealed class NotificationService(IToastService toasts) : INotificationService
{
    private readonly List<AzNotification> _items = [];
    public IReadOnlyList<AzNotification> Notifications => _items;
    public int UnreadCount => _items.Count(n => !n.Read);
    public event Action? Changed;

    internal static AzStatusKind ToStatus(AzNotificationStatus s) => s switch
    {
        AzNotificationStatus.InProgress => AzStatusKind.InProgress, AzNotificationStatus.Succeeded => AzStatusKind.Success,
        AzNotificationStatus.Failed => AzStatusKind.Error, AzNotificationStatus.Warning => AzStatusKind.Warning, _ => AzStatusKind.Info
    };

    public AzNotification Add(string title, string? message = null, AzNotificationStatus status = AzNotificationStatus.Info, bool toast = true)
    {
        var n = new AzNotification { Title = title, Message = message, Status = status };
        _items.Insert(0, n);
        if (toast) toasts.Show(title, message, ToStatus(status));
        Changed?.Invoke();
        return n;
    }

    public void Update(AzNotification notification, AzNotificationStatus? status = null, string? title = null, string? message = null, double? progress = null, bool toast = true)
    {
        var statusChanged = status is not null && status != notification.Status;
        if (status is not null) notification.Status = status.Value;
        if (title is not null) notification.Title = title;
        if (message is not null) notification.Message = message;
        notification.Progress = progress;
        if (statusChanged)
        {
            notification.Timestamp = DateTimeOffset.Now;
            notification.Read = false;
            if (toast) toasts.Show(notification.Title, notification.Message, ToStatus(notification.Status));
        }
        Changed?.Invoke();
    }

    public void Dismiss(AzNotification notification) { if (_items.Remove(notification)) Changed?.Invoke(); }
    public void DismissAll() { _items.RemoveAll(n => n.Status != AzNotificationStatus.InProgress); Changed?.Invoke(); }
    public void MarkAllRead() { foreach (var n in _items) n.Read = true; Changed?.Invoke(); }
}

/// <summary>Service registration for Azura.</summary>
public static class AzuraServiceCollectionExtensions
{
    /// <summary>Registers the Azura services: JS module loader, theme, blade, dialog, toast and notification services.</summary>
    public static IServiceCollection AddAzura(this IServiceCollection services)
    {
        services.AddScoped<AzuraJs>();
        services.AddScoped<IThemeService, ThemeService>();
        services.AddScoped<IBladeService, BladeService>();
        services.AddScoped<IDialogService, DialogService>();
        services.AddScoped<IToastService, ToastService>();
        services.AddScoped<INotificationService, NotificationService>();
        return services;
    }
}
