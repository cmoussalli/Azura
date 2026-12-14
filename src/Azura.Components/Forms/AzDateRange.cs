namespace Azura.Components;

/// <summary>A time range, either relative (a preset such as "Last 24 hours") or custom.</summary>
public sealed record AzDateRange(DateTime Start, DateTime End, string? Preset = null)
{
    /// <summary>Creates a relative range ending now.</summary>
    public static AzDateRange Last(TimeSpan duration, string? label = null)
    {
        var now = DateTime.Now;
        return new AzDateRange(now - duration, now, label ?? $"Last {Describe(duration)}");
    }

    /// <summary>The length of the range.</summary>
    public TimeSpan Duration => End - Start;

    /// <summary>Text shown on the picker.</summary>
    public string Label => Preset ?? $"{Start:MMM d, h:mm tt} - {End:MMM d, h:mm tt}";

    private static string Describe(TimeSpan d) => d.TotalDays >= 1
        ? (d.TotalDays == 1 ? "24 hours" : $"{d.TotalDays:0.#} days")
        : d.TotalHours >= 1 ? (d.TotalHours == 1 ? "hour" : $"{d.TotalHours:0.#} hours") : $"{d.TotalMinutes:0} minutes";
}

/// <summary>A preset offered by <c>AzDateRangePicker</c>.</summary>
public sealed record AzDateRangePreset(string Label, TimeSpan Duration)
{
    /// <summary>The default presets, from 30 minutes to 30 days.</summary>
    public static IReadOnlyList<AzDateRangePreset> Defaults { get; } =
    [
        new("Last 30 minutes", TimeSpan.FromMinutes(30)), new("Last hour", TimeSpan.FromHours(1)), new("Last 4 hours", TimeSpan.FromHours(4)),
        new("Last 12 hours", TimeSpan.FromHours(12)), new("Last 24 hours", TimeSpan.FromHours(24)), new("Last 48 hours", TimeSpan.FromHours(48)),
        new("Last 3 days", TimeSpan.FromDays(3)), new("Last 7 days", TimeSpan.FromDays(7)), new("Last 30 days", TimeSpan.FromDays(30))
    ];
}

/// <summary>A deployment region.</summary>
public sealed record AzRegion(string Name, string DisplayName, string Group)
{
    /// <summary>A generic sample list of regions grouped by geography.</summary>
    public static IReadOnlyList<AzRegion> Defaults { get; } =
    [
        new("eastus", "East US", "Americas"), new("eastus2", "East US 2", "Americas"), new("centralus", "Central US", "Americas"),
        new("westus2", "West US 2", "Americas"), new("canadacentral", "Canada Central", "Americas"), new("brazilsouth", "Brazil South", "Americas"),
        new("northeurope", "North Europe", "Europe"), new("westeurope", "West Europe", "Europe"), new("uksouth", "UK South", "Europe"),
        new("francecentral", "France Central", "Europe"), new("germanywestcentral", "Germany West Central", "Europe"), new("swedencentral", "Sweden Central", "Europe"),
        new("southeastasia", "Southeast Asia", "Asia Pacific"), new("eastasia", "East Asia", "Asia Pacific"), new("japaneast", "Japan East", "Asia Pacific"),
        new("australiaeast", "Australia East", "Asia Pacific"), new("centralindia", "Central India", "Asia Pacific"), new("koreacentral", "Korea Central", "Asia Pacific"),
        new("uaenorth", "UAE North", "Middle East and Africa"), new("southafricanorth", "South Africa North", "Middle East and Africa")
    ];
}
