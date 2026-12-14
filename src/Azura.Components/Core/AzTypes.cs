namespace Azura.Components;

/// <summary>Visual style of a button.</summary>
public enum AzButtonAppearance { Default, Primary, Subtle, Danger, Link }

/// <summary>Generic size scale.</summary>
public enum AzSize { Small, Medium, Large, XLarge, Full }

/// <summary>Severity used by message bars, toasts and status visuals.</summary>
public enum AzSeverity { Info, Success, Warning, Error }

/// <summary>Kinds of resource / operation status.</summary>
public enum AzStatusKind { Neutral, Info, Success, Warning, Error, InProgress }

/// <summary>Layout direction.</summary>
public enum AzOrientation { Horizontal, Vertical }

/// <summary>Where a popup is placed relative to its anchor. It flips when there is not enough room.</summary>
public enum AzPlacement { BottomStart, Bottom, BottomEnd, TopStart, Top, TopEnd, RightStart, Right, LeftStart, Left }

/// <summary>Colour theme.</summary>
public enum AzTheme { System, Light, Dark, HighContrast }

/// <summary>An option for dropdowns, radio groups and similar pickers.</summary>
public sealed record AzOption<TValue>(TValue Value, string Text)
{
    /// <summary>Optional group header the option is listed under.</summary>
    public string? Group { get; init; }
    /// <summary>Optional secondary text.</summary>
    public string? Description { get; init; }
    /// <summary>Optional icon name.</summary>
    public string? Icon { get; init; }
    /// <summary>Disables the option.</summary>
    public bool Disabled { get; init; }
}

/// <summary>Factory helpers for <see cref="AzOption{TValue}"/>.</summary>
public static class AzOption
{
    /// <summary>Creates string options whose value equals their text.</summary>
    public static List<AzOption<string>> From(params string[] values) => values.Select(v => new AzOption<string>(v, v)).ToList();
    /// <summary>Creates string options from a sequence.</summary>
    public static List<AzOption<string>> From(IEnumerable<string> values) => values.Select(v => new AzOption<string>(v, v)).ToList();
    /// <summary>Creates options for every value of an enum.</summary>
    public static List<AzOption<TEnum>> FromEnum<TEnum>() where TEnum : struct, Enum
        => Enum.GetValues<TEnum>().Select(v => new AzOption<TEnum>(v, v.ToString())).ToList();
}

/// <summary>A name/value tag.</summary>
public sealed class AzTag
{
    /// <summary>Tag name.</summary>
    public string Name { get; set; } = "";
    /// <summary>Tag value.</summary>
    public string Value { get; set; } = "";
    /// <summary>Creates an empty tag.</summary>
    public AzTag() { }
    /// <summary>Creates a tag.</summary>
    public AzTag(string name, string value) { Name = name; Value = value; }
}

internal static class AzExt
{
    public static string Js(this AzPlacement p) => p switch
    {
        AzPlacement.BottomStart => "bottom-start", AzPlacement.Bottom => "bottom-center", AzPlacement.BottomEnd => "bottom-end",
        AzPlacement.TopStart => "top-start", AzPlacement.Top => "top-center", AzPlacement.TopEnd => "top-end",
        AzPlacement.RightStart => "right-start", AzPlacement.Right => "right-center",
        AzPlacement.LeftStart => "left-start", _ => "left-center"
    };

    public static string Css(this AzSeverity s) => s.ToString().ToLowerInvariant();
    public static string Css(this AzStatusKind s) => s.ToString().ToLowerInvariant();
    public static string Css(this AzSize s) => s.ToString().ToLowerInvariant();

    public static string Icon(this AzSeverity s) => s switch
    {
        AzSeverity.Success => AzIcons.Success, AzSeverity.Warning => AzIcons.Warning, AzSeverity.Error => AzIcons.Error, _ => AzIcons.Info
    };

    public static string Px(this double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
}
