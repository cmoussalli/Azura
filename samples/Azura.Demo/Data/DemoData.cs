using Azura.Components;

namespace Azura.Demo.Data;

public sealed class Resource
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Icon { get; init; }
    public required string Color { get; init; }
    public required string ResourceGroup { get; init; }
    public required string Location { get; init; }
    public required string Subscription { get; init; }
    public string Status { get; set; } = "Running";
    public List<AzTag> Tags { get; set; } = [];
    public DateTime Created { get; init; }
    public string Id => $"/subscriptions/00000000-aaaa-bbbb-cccc-{Math.Abs(Name.GetHashCode()) % 1_000_000_000_000:D12}/resourceGroups/{ResourceGroup}/providers/{Type.Replace(" ", "")}/{Name}";

    public AzStatusKind StatusKind => Status switch
    {
        "Running" or "Succeeded" or "Available" => AzStatusKind.Success,
        "Failed" => AzStatusKind.Error,
        "Updating" or "Starting" or "Stopping" => AzStatusKind.InProgress,
        "Degraded" => AzStatusKind.Warning,
        _ => AzStatusKind.Neutral
    };
}

public sealed record DemoPageInfo(string Title, string Href, string Icon, string Group, string Summary);

public static class DemoData
{
    public static readonly string[] Subscriptions = ["Production", "Development", "Sandbox"];
    public static readonly string[] ResourceGroups = ["rg-web-prod", "rg-data-prod", "rg-shared", "rg-dev", "rg-analytics", "rg-network"];
    public static readonly string[] Locations = ["East US", "West Europe", "Southeast Asia", "UK South", "Central US"];

    private static readonly (string Type, string Icon, string Color, string Prefix)[] Types =
    [
        ("Virtual machine", AzIcons.Monitor, "#0078d4", "vm"), ("Storage account", AzIcons.Database, "#038387", "st"), ("Web app", AzIcons.Globe, "#4f6bed", "app"),
        ("SQL database", AzIcons.Database, "#ca5010", "sql"), ("Virtual network", AzIcons.Network, "#498205", "vnet"), ("Function app", AzIcons.Bolt, "#c19c00", "func"),
        ("Key vault", AzIcons.Key, "#8764b8", "kv"), ("Container registry", AzIcons.Cube, "#c239b3", "cr")
    ];

    private static readonly string[] Words = ["orders", "billing", "catalog", "search", "identity", "reports", "media", "ingest", "portal", "gateway", "events", "pricing"];

    public static List<Resource> CreateResources(int count, int seed = 42)
    {
        var random = new Random(seed);
        var list = new List<Resource>(count);
        for (var i = 0; i < count; i++)
        {
            var t = Types[random.Next(Types.Length)];
            var env = random.Next(3) switch { 0 => "prod", 1 => "dev", _ => "test" };
            var status = random.Next(20) switch { 0 => "Failed", 1 or 2 => "Stopped", 3 => "Updating", 4 => "Degraded", _ => "Running" };
            var tags = new List<AzTag> { new("env", env) };
            if (random.Next(2) == 0) tags.Add(new AzTag("owner", random.Next(2) == 0 ? "platform" : "commerce"));
            if (random.Next(4) == 0) tags.Add(new AzTag("cost-center", (1000 + random.Next(9) * 100).ToString()));
            list.Add(new Resource
            {
                Name = $"{t.Prefix}-{Words[random.Next(Words.Length)]}-{env}-{i + 1:000}", Type = t.Type, Icon = t.Icon, Color = t.Color,
                ResourceGroup = ResourceGroups[random.Next(ResourceGroups.Length)], Location = Locations[random.Next(Locations.Length)],
                Subscription = Subscriptions[random.Next(Subscriptions.Length)], Status = status, Tags = tags,
                Created = new DateTime(2026, 1, 1).AddDays(random.Next(330)).AddMinutes(random.Next(1440))
            });
        }
        return list;
    }

    public static List<Resource> Resources { get; } = CreateResources(137);

    public static AzChartSeries Series(string name, AzDateRange range, int seed, double level, double amplitude, int points = 48)
    {
        var random = new Random(seed);
        var step = range.Duration / (points - 1);
        var list = new List<AzChartPoint>(points);
        var value = level;
        for (var i = 0; i < points; i++)
        {
            value = Math.Max(0, level + Math.Sin(i / 5.0 + seed) * amplitude * 0.6 + (random.NextDouble() - 0.5) * amplitude);
            list.Add(new AzChartPoint(range.Start + step * i, Math.Round(value, 1)));
        }
        return new AzChartSeries(name, list);
    }

    public static List<AzTimelineEntry> Activity() =>
    [
        new("Deployment 'app-orders-prod' succeeded", DateTimeOffset.Now.AddMinutes(-4)) { Status = AzStatusKind.Success, User = "avery@acme.example", Description = "3 resources were deployed to rg-web-prod." },
        new("Restart virtual machine", DateTimeOffset.Now.AddMinutes(-31)) { Status = AzStatusKind.InProgress, User = "sam@acme.example" },
        new("Update tags on 'st-media-prod-014'", DateTimeOffset.Now.AddHours(-2)) { Status = AzStatusKind.Success, User = "avery@acme.example" },
        new("Scale out 'app-catalog-prod'", DateTimeOffset.Now.AddHours(-5)) { Status = AzStatusKind.Warning, User = "autoscale", Description = "The instance limit of the plan was reached." },
        new("Delete resource group 'rg-old-test'", DateTimeOffset.Now.AddDays(-1)) { Status = AzStatusKind.Error, User = "jordan@acme.example", Description = "The scope is locked. Remove the lock and try again." },
        new("Create key vault 'kv-identity-prod'", DateTimeOffset.Now.AddDays(-3)) { Status = AzStatusKind.Success, User = "sam@acme.example" }
    ];

    public static readonly DemoPageInfo[] Pages =
    [
        new("Dashboard", "", AzIcons.Dashboard, "Portal", "Tile grid with pinnable, resizable, drag-reorderable tiles."),
        new("All resources", "resources", AzIcons.Grid, "Portal", "Browse grid, blades, resource menu, essentials and command bar."),
        new("Create a resource", "create", AzIcons.Add, "Portal", "Create wizard with per-tab validation and a review step."),
        new("Marketplace", "marketplace", AzIcons.Bag, "Portal", "Gallery of offer cards with search and categories."),
        new("Buttons and menus", "components/buttons", AzIcons.CircleSmall, "Basics", "Button, split button, link, menu button, context menu."),
        new("Command bar and headers", "components/commandbar", AzIcons.More, "Navigation", "Command bar with overflow, page header, breadcrumb."),
        new("Tabs, steps and paging", "components/navigation", AzIcons.List, "Navigation", "Tabs, stepper, pagination, resource menu."),
        new("Blades", "components/blades", AzIcons.Columns, "Navigation", "Blade stack, blade service, essentials panel."),
        new("Panels and dialogs", "components/panels", AzIcons.Restore, "Overlays", "Context pane, dock panel, dialogs, confirm delete."),
        new("Data grid", "components/datagrid", AzIcons.Grid, "Data", "Sorting, filters, grouping, selection, virtualization, export."),
        new("Lists and trees", "components/lists", AzIcons.Folder, "Data", "Tree view, list, property list, tags."),
        new("Code and JSON", "components/code", AzIcons.Braces, "Data", "Code viewer with highlighting, collapsible JSON viewer."),
        new("Charts", "components/charts", AzIcons.Chart, "Data", "Line, area, bar, donut, sparkline, metrics chart, KPI tile."),
        new("Cards and status", "components/cards", AzIcons.Tag, "Data", "Cards, empty state, status, badge, pill, persona, timeline."),
        new("Inputs", "components/inputs", AzIcons.Edit, "Forms", "Text, number, password, search, checkbox, radio, toggle, slider."),
        new("Pickers", "components/pickers", AzIcons.Calendar, "Forms", "Dropdown, combo box, date, time, range, selectors, upload."),
        new("Validation", "components/validation", AzIcons.Shield, "Forms", "EditForm with DataAnnotations and a validation summary."),
        new("Feedback", "components/feedback", AzIcons.Bell, "Overlays", "Message bar, notifications, toasts, tooltip, callout, progress."),
        new("Theming", "components/theming", AzIcons.Contrast, "Basics", "Light, dark and high contrast themes; design tokens."),
        new("Icons", "components/icons", AzIcons.Star, "Basics", "The starter icon set and how to add your own.")
    ];
}
