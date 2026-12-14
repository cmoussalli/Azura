namespace Azura.Components;

/// <summary>Small formatting helpers used by the components.</summary>
public static class AzFormat
{
    /// <summary>Formats a timestamp relative to now ("a few seconds ago", "5 minutes ago", ...).</summary>
    public static string Relative(DateTimeOffset time)
    {
        var span = DateTimeOffset.Now - time;
        if (span.TotalSeconds < 45) return "a few seconds ago";
        if (span.TotalMinutes < 1.5) return "a minute ago";
        if (span.TotalMinutes < 60) return $"{span.TotalMinutes:0} minutes ago";
        if (span.TotalHours < 1.5) return "an hour ago";
        if (span.TotalHours < 24) return $"{span.TotalHours:0} hours ago";
        if (span.TotalDays < 1.5) return "a day ago";
        if (span.TotalDays < 30) return $"{span.TotalDays:0} days ago";
        return time.ToString("d");
    }

    /// <summary>Formats a number compactly (1.2K, 3.4M).</summary>
    public static string Compact(double value) => Math.Abs(value) switch
    {
        >= 1_000_000_000 => $"{value / 1_000_000_000:0.##}B",
        >= 1_000_000 => $"{value / 1_000_000:0.##}M",
        >= 1_000 => $"{value / 1_000:0.##}K",
        _ => value.ToString("0.##")
    };
}
