namespace Azura.Components;

/// <summary>The starter icon set. Icons are original 24x24 stroke drawings; register your own with <see cref="Register"/>.</summary>
public static class AzIcons
{
    private const string Circle = "M12 3a9 9 0 1 0 0 18a9 9 0 0 0 0-18z";

#pragma warning disable CS1591
    public const string Menu = "menu", Search = "search", Close = "close", ChevronDown = "chevron-down", ChevronUp = "chevron-up",
        ChevronRight = "chevron-right", ChevronLeft = "chevron-left", Add = "add", Check = "check", More = "more", MoreVertical = "more-vertical",
        Star = "star", StarFilled = "star-filled", Pin = "pin", PinFilled = "pin-filled", Settings = "settings", Bell = "bell", Help = "help", Feedback = "feedback",
        Terminal = "terminal", Person = "person", People = "people", Home = "home", Dashboard = "dashboard", Grid = "grid", List = "list",
        Refresh = "refresh", Delete = "delete", Edit = "edit", Copy = "copy", Download = "download", Upload = "upload", Filter = "filter",
        Columns = "columns", Info = "info", Warning = "warning", Error = "error", Success = "success", Play = "play", Stop = "stop",
        Open = "open", Link = "link", Lock = "lock", Key = "key", Tag = "tag", Eye = "eye", EyeOff = "eye-off", Calendar = "calendar",
        Clock = "clock", Maximize = "maximize", Restore = "restore", Minimize = "minimize", Globe = "globe", Monitor = "monitor",
        Database = "database", Cube = "cube", Network = "network", Bolt = "bolt", Shield = "shield", Chart = "chart", Document = "document",
        Code = "code", Folder = "folder", ArrowUp = "arrow-up", ArrowDown = "arrow-down", ArrowRight = "arrow-right", ArrowLeft = "arrow-left",
        Grip = "grip", Sun = "sun", Moon = "moon", Contrast = "contrast", SignOut = "sign-out", Braces = "braces", Bag = "bag",
        Location = "location", Pulse = "pulse", CircleSmall = "circle-small", Heart = "heart", Save = "save", Move = "move", Wrench = "wrench",
        Cloud = "cloud", Mail = "mail", Sort = "sort", Group = "group", Undo = "undo";
#pragma warning restore CS1591

    private static readonly Dictionary<string, string> Paths = new(StringComparer.OrdinalIgnoreCase)
    {
        [Menu] = "M4 6.5h16M4 12h16M4 17.5h16",
        [Search] = "M10.5 4.5a6 6 0 1 0 0 12a6 6 0 0 0 0-12zM19.5 19.5l-4.7-4.7",
        [Close] = "M6 6l12 12M18 6L6 18",
        [ChevronDown] = "M6 9.5l6 6 6-6",
        [ChevronUp] = "M6 14.5l6-6 6 6",
        [ChevronRight] = "M9.5 6l6 6-6 6",
        [ChevronLeft] = "M14.5 6l-6 6 6 6",
        [Add] = "M12 5v14M5 12h14",
        [Check] = "M5 12.5l4.5 4.5L19 7.5",
        [More] = "M5 12a.6.6 0 1 0 1.2 0a.6.6 0 0 0-1.2 0zM11.4 12a.6.6 0 1 0 1.2 0a.6.6 0 0 0-1.2 0zM17.8 12a.6.6 0 1 0 1.2 0a.6.6 0 0 0-1.2 0z",
        [MoreVertical] = "M11.4 5.6a.6.6 0 1 0 1.2 0a.6.6 0 0 0-1.2 0zM11.4 12a.6.6 0 1 0 1.2 0a.6.6 0 0 0-1.2 0zM11.4 18.4a.6.6 0 1 0 1.2 0a.6.6 0 0 0-1.2 0z",
        [Star] = "M12 3.8l2.5 5.3 5.8.8-4.2 4 1 5.8L12 17l-5.1 2.7 1-5.8-4.2-4 5.8-.8z",
        [StarFilled] = "M12 3.8l2.5 5.3 5.8.8-4.2 4 1 5.8L12 17l-5.1 2.7 1-5.8-4.2-4 5.8-.8z",
        [Pin] = "M9 4h6l-.8 6.2 3.3 3.3h-11l3.3-3.3zM12 13.5V20",
        [PinFilled] = "M9 4h6l-.8 6.2 3.3 3.3h-11l3.3-3.3zM12 13.5V20",
        [Settings] = "M12 5.5a6.5 6.5 0 1 0 0 13a6.5 6.5 0 0 0 0-13zM12 9.5a2.5 2.5 0 1 0 0 5a2.5 2.5 0 0 0 0-5zM12 2.5v3M12 18.5v3M2.5 12h3M18.5 12h3M5.3 5.3l2.1 2.1M16.6 16.6l2.1 2.1M5.3 18.7l2.1-2.1M16.6 7.4l2.1-2.1",
        [Bell] = "M6 16.5V11a6 6 0 0 1 12 0v5.5l1.5 2h-15zM10 20.5a2 2 0 0 0 4 0",
        [Help] = Circle + "M9.5 9.6a2.5 2.5 0 1 1 3.6 2.2c-.7.4-1.1.9-1.1 1.7M12 16.4v.4",
        [Feedback] = "M4 5h16v11H10.5L6 19.5V16H4zM8 9h8M8 12h5",
        [Terminal] = "M3 5h18v14H3zM7 9.5l3 2.5-3 2.5M12.5 15H16",
        [Person] = "M12 4a4 4 0 1 0 0 8a4 4 0 0 0 0-8zM4.5 20a7.5 7.5 0 0 1 15 0",
        [People] = "M9 5a3.5 3.5 0 1 0 0 7a3.5 3.5 0 0 0 0-7zM2.5 20a6.5 6.5 0 0 1 13 0M16 5.5a3 3 0 0 1 0 6M18 14.6c2 .8 3.5 2.8 3.5 5.4",
        [Home] = "M4 11l8-7 8 7M6 9.5V20h12V9.5M10 20v-6h4v6",
        [Dashboard] = "M4 4h7v9H4zM13 4h7v5h-7zM13 11h7v9h-7zM4 15h7v5H4z",
        [Grid] = "M4 4h4v4H4zM10 4h4v4h-4zM16 4h4v4h-4zM4 10h4v4H4zM10 10h4v4h-4zM16 10h4v4h-4zM4 16h4v4H4zM10 16h4v4h-4zM16 16h4v4h-4z",
        [List] = "M8.5 6.5h11M8.5 12h11M8.5 17.5h11M4.5 6.5h.5M4.5 12h.5M4.5 17.5h.5",
        [Refresh] = "M19 12a7 7 0 1 1-2-4.9M17.5 3.5v4h-4",
        [Delete] = "M5 7h14M9.5 7V4.5h5V7M7 7l.8 13h8.4L17 7M10 10.5v6M14 10.5v6",
        [Edit] = "M4 20l1-4.2L16.5 4.3l3.2 3.2L8.2 19zM14.3 6.5l3.2 3.2",
        [Copy] = "M8.5 8.5h11v11.5h-11zM5 15.5V4h10.5",
        [Download] = "M12 4v11M7.5 10.5L12 15l4.5-4.5M5 19.5h14",
        [Upload] = "M12 15.5V4.5M7.5 9L12 4.5 16.5 9M5 19.5h14",
        [Filter] = "M4 5h16l-6 7.5V19l-4-2v-4.5z",
        [Columns] = "M4 5h16v14H4zM9.3 5v14M14.7 5v14",
        [Info] = Circle + "M12 11v5.5M12 7.5v.4",
        [Warning] = "M12 4L2.5 20h19zM12 10v5M12 17.3v.4",
        [Error] = Circle + "M9 9l6 6M15 9l-6 6",
        [Success] = Circle + "M8 12.5l3 3 5-6",
        [Play] = "M7.5 5l11 7-11 7z",
        [Stop] = "M6.5 6.5h11v11h-11z",
        [Open] = "M14 4h6v6M20 4l-9 9M18 14v6H4V6h6",
        [Link] = "M10 14a4 4 0 0 0 5.7 0l3-3A4 4 0 0 0 13 5.3l-1 1M14 10a4 4 0 0 0-5.7 0l-3 3A4 4 0 0 0 11 18.7l1-1",
        [Lock] = "M6 11h12v9H6zM8.5 11V8a3.5 3.5 0 0 1 7 0v3",
        [Key] = "M8 11.5a4 4 0 1 0 0 8a4 4 0 0 0 0-8zM11 12.5L20 4M16.5 7.5l3 3M13.5 10.2l2 2",
        [Tag] = "M4 4h8l8.5 8.5-8 8L4 12zM8.2 8.2h.4",
        [Eye] = "M2.5 12s3.5-6.5 9.5-6.5S21.5 12 21.5 12s-3.5 6.5-9.5 6.5S2.5 12 2.5 12zM12 9a3 3 0 1 0 0 6a3 3 0 0 0 0-6z",
        [EyeOff] = "M2.5 12s3.5-6.5 9.5-6.5S21.5 12 21.5 12s-3.5 6.5-9.5 6.5S2.5 12 2.5 12zM12 9a3 3 0 1 0 0 6a3 3 0 0 0 0-6zM4 4l16 16",
        [Calendar] = "M4 6h16v14H4zM4 10h16M8 3.5v4M16 3.5v4",
        [Clock] = Circle + "M12 7v5l3.5 2",
        [Maximize] = "M5 5h14v14H5z",
        [Restore] = "M8 8h11v11H8zM5 16V5h11",
        [Minimize] = "M5 18h14",
        [Globe] = Circle + "M3 12h18M12 3c3 3.5 3 14.5 0 18M12 3c-3 3.5-3 14.5 0 18",
        [Monitor] = "M3 5h18v11H3zM8.5 20h7M12 16v4",
        [Database] = "M5 6.5C5 5.1 8.1 4 12 4s7 1.1 7 2.5v11c0 1.4-3.1 2.5-7 2.5s-7-1.1-7-2.5zM5 6.5C5 7.9 8.1 9 12 9s7-1.1 7-2.5M5 12c0 1.4 3.1 2.5 7 2.5s7-1.1 7-2.5",
        [Cube] = "M12 3l8 4.5v9L12 21l-8-4.5v-9zM4 7.5l8 4.5 8-4.5M12 12v9",
        [Network] = "M10 3h4v4h-4zM12 7v5M5 15v-3h14v3M12 12v3M3 15h4v4H3zM10 15h4v4h-4zM17 15h4v4h-4z",
        [Bolt] = "M13 3L5 13.5h6L10 21l8.5-11H12z",
        [Shield] = "M12 3l7.5 3v6c0 4.5-3.2 7.8-7.5 9-4.3-1.2-7.5-4.5-7.5-9V6z",
        [Chart] = "M4 4v16h16M7.5 15l4-5 3 3 4.5-6",
        [Document] = "M6 3h9l4 4v14H6zM15 3v4h4M9 12h7M9 16h7",
        [Code] = "M8.5 7l-5 5 5 5M15.5 7l5 5-5 5M13.5 5l-3 14",
        [Folder] = "M3 6h6l2 2.5h10V19H3z",
        [ArrowUp] = "M12 19V5M6.5 10.5L12 5l5.5 5.5",
        [ArrowDown] = "M12 5v14M6.5 13.5L12 19l5.5-5.5",
        [ArrowRight] = "M5 12h14M13.5 6.5L19 12l-5.5 5.5",
        [ArrowLeft] = "M19 12H5M10.5 6.5L5 12l5.5 5.5",
        [Grip] = "M9 6h.5M14.5 6h.5M9 12h.5M14.5 12h.5M9 18h.5M14.5 18h.5",
        [Sun] = "M12 8a4 4 0 1 0 0 8a4 4 0 0 0 0-8zM12 2.5v2.5M12 19v2.5M2.5 12H5M19 12h2.5M5.3 5.3L7 7M17 17l1.7 1.7M5.3 18.7L7 17M17 7l1.7-1.7",
        [Moon] = "M19.5 14.5A8 8 0 0 1 9.5 4.5a8 8 0 1 0 10 10z",
        [Contrast] = Circle + "M12 3v18M12 7l5 0M12 11h8.5M12 15h8M12 19h4",
        [SignOut] = "M10 4H5v16h5M9 12h11M16 8l4 4-4 4",
        [Braces] = "M9 4C7 4 6 5 6 7v2.5C6 11 5 12 4 12c1 0 2 1 2 2.5V17c0 2 1 3 3 3M15 4c2 0 3 1 3 3v2.5c0 1.5 1 2.5 2 2.5-1 0-2 1-2 2.5V17c0 2-1 3-3 3",
        [Bag] = "M5 8h14l-1 12H6zM9 8V6.5a3 3 0 0 1 6 0V8",
        [Location] = "M12 21s-6.5-6.3-6.5-11a6.5 6.5 0 0 1 13 0c0 4.700-6.5 11-6.5 11zM12 7.500a2.500 2.500 0 1 0 0 5a2.500 2.500 0 0 0 0-5z",
        [Pulse] = "M3 12h4l2.500-6 4 12 2.500-6h5",
        [CircleSmall] = "M12 8a4 4 0 1 0 0 8a4 4 0 0 0 0-8z",
        [Heart] = "M12 20s-7.500-4.600-7.500-10A4.200 4.200 0 0 1 12 7.500 4.200 4.200 0 0 1 19.500 10c0 5.400-7.500 10-7.500 10z",
        [Save] = "M5 4h11l3 3v13H5zM8 4v5h7V4M8 20v-6h8v6",
        [Move] = "M12 3v18M3 12h18M9 6l3-3 3 3M9 18l3 3 3-3M6 9l-3 3 3 3M18 9l3 3-3 3",
        [Wrench] = "M14.500 4a4.500 4.500 0 0 0-4.200 6.200L4 16.500 7.500 20l6.300-6.300A4.500 4.500 0 0 0 20 9.500l-3 3-3-.500-.500-3 3-3A4.500 4.500 0 0 0 14.500 4z",
        [Cloud] = "M7 18.500a4 4 0 0 1-.500-8 5.500 5.500 0 0 1 10.700 1.200A3.500 3.500 0 0 1 17 18.500z",
        [Mail] = "M3 6h18v12H3zM3 6.500l9 7 9-7",
        [Sort] = "M8 5v14M4.500 15.500L8 19l3.500-3.500M16 19V5M12.500 8.500L16 5l3.500 3.500",
        [Group] = "M4 5h16v5H4zM4 14h16v5H4z",
        [Undo] = "M5 9h9a5 5 0 0 1 0 10H8M8.500 5.500L5 9l3.500 3.500",
    };

    private static readonly HashSet<string> Filled = new(StringComparer.OrdinalIgnoreCase) { StarFilled, PinFilled, CircleSmall, Play, Stop };

    /// <summary>All registered icon names.</summary>
    public static IEnumerable<string> Names => Paths.Keys;

    /// <summary>Adds or replaces an icon. <paramref name="pathData"/> is SVG path data on a 24x24 grid.</summary>
    public static void Register(string name, string pathData, bool filled = false)
    {
        Paths[name] = pathData;
        if (filled) Filled.Add(name); else Filled.Remove(name);
    }

    internal static string? Get(string? name) => name is not null && Paths.TryGetValue(name, out var d) ? d : null;
    internal static bool IsFilled(string? name) => name is not null && Filled.Contains(name);
}
