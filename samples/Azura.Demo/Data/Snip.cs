namespace Azura.Demo.Data;

/// <summary>Usage snippets shown on the demo pages.</summary>
public static class Snip
{
    public const string Setup = """
        // Program.cs
        builder.Services.AddAzura();

        <!-- App.razor, inside <head> -->
        <script src="_content/Azura.Components/azura-theme-init.js"></script>
        <link rel="stylesheet" href="_content/Azura.Components/azura.css" />
        <link rel="stylesheet" href="YourApp.styles.css" />

        @* _Imports.razor *@
        @using Azura.Components
        """;

    public const string Button = """
        <AzButton Appearance="AzButtonAppearance.Primary" OnClick="Save">Save</AzButton>
        <AzButton Icon="@AzIcons.Refresh" OnClick="Reload">Refresh</AzButton>
        <AzButton Appearance="AzButtonAppearance.Subtle" Icon="@AzIcons.Add">Add</AzButton>
        <AzButton Appearance="AzButtonAppearance.Danger" Loading="_deleting">Delete</AzButton>
        <AzButton IconOnly="true" Icon="@AzIcons.Settings" AriaLabel="Settings" />
        """;

    public const string Split = """
        <AzSplitButton Text="Deploy" Appearance="AzButtonAppearance.Primary" OnClick="Deploy">
            <AzMenuItem Text="Deploy to staging" OnClick="DeployStaging" />
            <AzMenuItem Text="Schedule deployment" Icon="@AzIcons.Clock" />
        </AzSplitButton>
        """;

    public const string Menu = """
        <AzMenuButton Text="Actions" Icon="@AzIcons.Settings">
            <AzMenuItem Text="Rename" Icon="@AzIcons.Edit" Shortcut="F2" OnClick="Rename" />
            <AzMenuItem Text="Move">
                <SubItems>
                    <AzMenuItem Text="To another resource group" />
                    <AzMenuItem Text="To another subscription" />
                </SubItems>
            </AzMenuItem>
            <AzMenuDivider />
            <AzMenuItem Text="Show hidden types" Checked="_hidden" KeepOpen="true" OnClick="() => _hidden = !_hidden" />
            <AzMenuItem Text="Delete" Icon="@AzIcons.Delete" Danger="true" />
        </AzMenuButton>

        <AzContextMenu>
            <ChildContent>Right-click here</ChildContent>
            <MenuContent><AzMenuItem Text="Copy" /></MenuContent>
        </AzContextMenu>
        """;

    public const string Link = """
        <AzLink Href="resources">All resources</AzLink>
        <AzLink Href="https://example.com" Target="_blank" External="true">Learn more</AzLink>
        <AzLink OnClick="Edit">Edit</AzLink>
        """;

    public const string CommandBar = """
        <AzCommandBar>
            <AzCommandBarItem Text="Create" Icon="@AzIcons.Add" OnClick="Create" />
            <AzCommandBarItem Text="Delete" Icon="@AzIcons.Delete" Disabled="@(!_canDelete)" />
            <AzCommandBarSeparator />
            <AzCommandBarItem Text="Export" Icon="@AzIcons.Download">
                <AzMenuItem Text="CSV" />
                <AzMenuItem Text="JSON" />
            </AzCommandBarItem>
            <AzCommandBarItem Text="Feedback" Icon="@AzIcons.Feedback" Far="true" />
        </AzCommandBar>
        """;

    public const string PageHeader = """
        <AzBreadcrumb Items="_crumbs" />
        <AzPageHeader Title="vm-orders-prod" Subtitle="Virtual machine" Icon="@AzIcons.Monitor"
                      ShowPin="true" @bind-Pinned="_pinned" ShowFavorite="true" @bind-Favorite="_favorite">
            <MenuContent><AzMenuItem Text="Open in new tab" /></MenuContent>
        </AzPageHeader>
        """;

    public const string Tabs = """
        <AzTabs @bind-ActiveKey="_tab">
            <AzTab Title="Overview">...</AzTab>
            <AzTab Title="Settings" Icon="@AzIcons.Settings">...</AzTab>
            <AzTab Title="Issues" Count="3" HasError="true">...</AzTab>
        </AzTabs>
        """;

    public const string Stepper = """
        <AzStepper Steps="_steps" Current="_current" OnStepClick="i => _current = i" />

        private readonly List<AzStepInfo> _steps = [new("Validate"), new("Deploy", "About 2 minutes"), new("Verify")];
        """;

    public const string Pagination = """
        <AzPagination @bind-Page="_page" @bind-PageSize="_size" TotalItems="1234" PageSizeOptions="[10, 25, 50]" />
        """;

    public const string ResourceMenu = """
        <AzResourceMenu @bind-SelectedKey="_view">
            <AzResourceMenuItem Text="Overview" Icon="@AzIcons.Home" />
            <AzResourceMenuItem Text="Access control (IAM)" Icon="@AzIcons.People" />
            <AzResourceMenuGroup Title="Settings">
                <AzResourceMenuItem Text="Configuration" Icon="@AzIcons.Settings" />
                <AzResourceMenuItem Text="Locks" Icon="@AzIcons.Lock" />
            </AzResourceMenuGroup>
        </AzResourceMenu>
        """;

    public const string Shell = """
        <AzPortalShell>
            <TopBar>
                <AzTopBar Brand="Azura" OnMenuClick="() => _menu = !_menu">
                    <ChildContent><AzGlobalSearch Search="SearchAsync" /></ChildContent>
                    <Actions><AzTopBarButton Icon="@AzIcons.Bell" Label="Notifications" Badge="3" /></Actions>
                    <Account><AzAccountMenu Name="Avery Stone" Email="avery@acme.example" /></Account>
                </AzTopBar>
            </TopBar>
            <Nav>
                <AzPortalMenu @bind-Open="_menu">
                    <AzNavItem Text="Home" Icon="@AzIcons.Home" Href="" Match="NavLinkMatch.All" />
                    <AzNavItem Text="All resources" Icon="@AzIcons.Grid" Href="resources" ShowFavorite="true" />
                </AzPortalMenu>
            </Nav>
            <ChildContent>@Body</ChildContent>
            <Panels><AzNotificationPanel @bind-Open="_notifications" /></Panels>
            <Dock><AzDockPanel @bind-Open="_shell" Title="Cloud Shell" /></Dock>
        </AzPortalShell>
        """;

    public const string Blades = """
        @inject IBladeService Blades

        <AzBladeStack>
            <AzBlade Title="Resource groups" Size="AzSize.Medium" ShowClose="false">
                <AzButton OnClick="Open">Open blade</AzButton>
            </AzBlade>
        </AzBladeStack>

        void Open() => Blades.Open<DetailsBlade>("rg-web-prod",
            new Dictionary<string, object?> { ["Name"] = "rg-web-prod" },
            new AzBladeOptions { Subtitle = "Resource group", Size = AzSize.Medium });

        // inside DetailsBlade: open a child to the right of this blade
        [CascadingParameter] AzBladeInstance? Blade { get; set; }
        void OpenChild() => Blades.Open<ChildBlade>("Child", after: Blade);
        """;

    public const string Essentials = """
        <AzEssentials OnJsonView="ShowJson">
            <AzEssentialsItem Label="Resource group" Value="rg-web-prod" Href="resources" EditText="move" OnEdit="Move" />
            <AzEssentialsItem Label="Status"><AzStatus Kind="AzStatusKind.Success" Text="Running" /></AzEssentialsItem>
            <AzEssentialsItem Label="Location" Value="East US" />
        </AzEssentials>
        """;

    public const string ContextPane = """
        <AzContextPane @bind-Open="_open" Title="Edit tags" Size="AzSize.Medium">
            <ChildContent>...</ChildContent>
            <Footer>
                <AzButton Appearance="AzButtonAppearance.Primary" OnClick="Save">Save</AzButton>
                <AzButton OnClick="() => _open = false">Cancel</AzButton>
            </Footer>
        </AzContextPane>
        """;

    public const string Dialog = """
        @inject IDialogService Dialogs

        if (await Dialogs.ConfirmAsync("Restart", "Restart the virtual machine?")) { ... }
        if (await Dialogs.ConfirmDeleteAsync("vm-orders-prod")) { ... }
        await Dialogs.AlertAsync("Quota reached", "You cannot create more resources in this region.");
        var result = await Dialogs.ShowAsync<RenameDialog>("Rename", new Dictionary<string, object?> { ["Name"] = name });

        <AzDialog @bind-Open="_open" Title="Declarative dialog">
            <ChildContent>...</ChildContent>
            <Footer><AzButton OnClick="() => _open = false">Close</AzButton></Footer>
        </AzDialog>
        """;

    public const string Dock = """
        <AzDockPanel @bind-Open="_open" Title="Cloud Shell" Icon="@AzIcons.Terminal" @bind-Height="_height">
            <Toolbar><AzButton Appearance="AzButtonAppearance.Subtle" Size="AzSize.Small">Restart</AzButton></Toolbar>
            <ChildContent>...</ChildContent>
        </AzDockPanel>
        """;

    public const string Grid = """
        <AzDataGrid TItem="Resource" Items="_resources" PageSize="20" DefaultSortKey="Name"
                    SelectionMode="AzSelectionMode.Multiple" @bind-SelectedItems="_selected">
            <ChildContent>
                <AzColumn Title="Name" Field="r => r.Name" Width="260">
                    <AzLink OnClick="() => Open(context)">@context.Name</AzLink>
                </AzColumn>
                <AzColumn Title="Type" Field="r => r.Type" Filterable="true" FilterPinned="true" Groupable="true" />
                <AzColumn Title="Status" Field="r => r.Status" Filterable="true">
                    <AzStatus Kind="context.StatusKind" Text="@context.Status" />
                </AzColumn>
                <AzColumn Title="Created" Field="r => r.Created" Format="d" AlignEnd="true" />
            </ChildContent>
            <RowMenu Context="r">
                <AzMenuItem Text="Delete" Icon="@AzIcons.Delete" OnClick="() => Delete(r)" />
            </RowMenu>
        </AzDataGrid>
        """;

    public const string GridVirtual = """
        <AzDataGrid TItem="Resource" Items="_tenThousand" Virtualize="true" Height="420px">
            ...
        </AzDataGrid>
        """;

    public const string FilterPill = """
        <AzFilterPill Label="Location" Options="_locations" @bind-Values="_selected" Removable="true" OnRemove="Remove" />
        """;

    public const string Tree = """
        <AzTreeView Nodes="_nodes" ShowCheckboxes="true" LoadChildren="LoadAsync" @bind-SelectedNode="_selected" />

        private readonly List<AzTreeNode> _nodes =
        [
            new("Production", AzIcons.Key, new AzTreeNode("rg-web-prod", AzIcons.Cube), new AzTreeNode("rg-data-prod", AzIcons.Cube)),
            new("Archive", AzIcons.Folder) { HasChildren = true }   // loaded on first expand
        ];
        """;

    public const string Lists = """
        <AzList TItem="Resource" Items="_resources" OnItemClick="Open" Context="r">
            <AzIcon Name="@r.Icon" /> <span>@r.Name</span>
        </AzList>

        <AzPropertyList>
            <AzProperty Label="Resource ID" Value="@id" Copyable="true" />
            <AzProperty Label="Resource group" Value="rg-web-prod" Href="resources" />
        </AzPropertyList>
        """;

    public const string Tags = """
        <AzTagList Tags="_tags" MaxVisible="3" />
        <AzTagEditor @bind-Tags="_tags" NameSuggestions="_names" OnValidityChanged="v => _valid = v" />
        """;

    public const string Code = """
        <AzCodeViewer Code="@source" Language="csharp" Title="Program.cs" MaxHeight="300px" />
        <AzJsonViewer Json="@json" Title="Resource JSON" ExpandDepth="2" />
        """;

    public const string Charts = """
        <AzLineChart Series="_series" Unit="%" Area="true" />
        <AzBarChart Items="_items" Horizontal="true" />
        <AzDonutChart Items="_items" CenterLabel="resources" />
        <AzSparkline Values="_values" />
        <AzMetricsChart Title="CPU (average)" Series="_series" @bind-Range="_range" @bind-Range:after="Reload" Unit="%" />

        private List<AzChartSeries> _series = [new("vm-1", points), new("vm-2", morePoints)];
        private List<AzChartItem> _items = [new("Web app", 17), new("Key vault", 19)];
        """;

    public const string MetricTile = """
        <AzMetricTile Label="Requests" Value="1.2M" Trend="8.4" TrendLabel="vs. last week" Sparkline="_values" />
        """;

    public const string Cards = """
        <AzCard Title="Backup" Subtitle="Not configured" Icon="@AzIcons.Save" Href="backup">Protect your data.</AzCard>

        <AzGallery>
            <AzGalleryCard Title="Web app" Publisher="Azura" Description="Host web apps." Icon="@AzIcons.Globe" OnCreate="Create" />
        </AzGallery>

        <AzEmptyState Title="No resources to display" Description="Create a resource to get started.">
            <Actions><AzButton Appearance="AzButtonAppearance.Primary">Create</AzButton></Actions>
        </AzEmptyState>
        """;

    public const string Status = """
        <AzStatus Kind="AzStatusKind.Success" Text="Running" />
        <AzStatus Kind="AzStatusKind.InProgress" Text="Updating" />
        <AzBadge Kind="AzStatusKind.Error" Text="3" />
        <AzPill Text="env : prod" OnRemove="Remove" />
        <AzPersona Name="Avery Stone" Secondary="Owner" />
        <AzTimeline Items="_entries" />
        """;

    public const string Inputs = """
        <AzFormField Label="Name" Required="true" Info="Shown in the portal." Description="2-40 characters.">
            <AzTextBox @bind-Value="_name" Placeholder="Enter a name" />
        </AzFormField>
        <AzNumberBox TValue="int" @bind-Value="_count" Min="1" Max="10" />
        <AzPasswordBox @bind-Value="_password" />
        <AzSearchBox @bind-Value="_filter" DebounceMs="250" />
        <AzCheckbox @bind-Value="_agree" Label="I agree" />
        <AzRadioGroup TValue="string" @bind-Value="_tier" Items="_tiers" Buttons="true" />
        <AzToggle @bind-Value="_enabled" />
        <AzSlider @bind-Value="_size" Min="0" Max="100" ShowValueBox="true" Unit="GB" />
        """;

    public const string Dropdown = """
        <AzDropdown TValue="string" @bind-Value="_runtime" Items="_runtimes" Searchable="true" />
        <AzDropdown TValue="string" @bind-Values="_regions" Items="_options" Multiple="true" />

        private List<AzOption<string>> _runtimes = [new("net10", ".NET 10") { Group = ".NET" }, new("node24", "Node 24") { Group = "Node" }];
        """;

    public const string Pickers = """
        <AzComboBox @bind-Value="_size" Items="_sizes" />
        <AzDatePicker @bind-Value="_date" />
        <AzTimePicker @bind-Value="_time" />
        <AzDateRangePicker @bind-Value="_range" />
        <AzSubscriptionSelector @bind-Value="_subscription" Subscriptions="_subscriptions" />
        <AzResourceGroupSelector @bind-Value="_group" ResourceGroups="_groups" />
        <AzRegionSelector @bind-Value="_region" />
        <AzFileUpload Multiple="true" Accept=".json,.zip" OnFilesChanged="files => _files = files" />
        <AzCopyField Value="@connectionString" Secret="true" />
        """;

    public const string Validation = """
        <EditForm Model="_model" OnValidSubmit="Save">
            <DataAnnotationsValidator />
            <AzValidationSummary />
            <AzFormField Label="Name" Required="true">
                <AzTextBox @bind-Value="_model.Name" />
            </AzFormField>
            <AzButton Type="submit" Appearance="AzButtonAppearance.Primary">Save</AzButton>
        </EditForm>
        """;

    public const string MessageBar = """
        <AzMessageBar Severity="AzSeverity.Warning" Title="Heads up." Dismissible="true">
            The certificate expires in 7 days.
            <Actions><AzLink OnClick="Renew">Renew now</AzLink></Actions>
        </AzMessageBar>
        """;

    public const string Notifications = """
        @inject INotificationService Notifications
        @inject IToastService Toasts

        var n = Notifications.Add("Deployment in progress", "Deploying app-orders...", AzNotificationStatus.InProgress);
        Notifications.Update(n, progress: 0.5);
        Notifications.Update(n, AzNotificationStatus.Succeeded, "Deployment succeeded");

        Toasts.Show("Saved", "Your changes were saved.", AzStatusKind.Success);

        <AzTopBarButton Icon="@AzIcons.Bell" Label="Notifications" Badge="Notifications.UnreadCount" OnClick="() => _open = !_open" />
        <AzNotificationPanel @bind-Open="_open" />
        """;

    public const string Tooltip = """
        <AzTooltip Text="Restart the virtual machine"><AzButton Icon="@AzIcons.Refresh">Restart</AzButton></AzTooltip>
        <AzInfoBalloon Text="Zone-redundant storage copies data across three zones." LinkText="Learn more" LinkHref="https://example.com" />
        <AzCallout @bind-Open="_open" Title="Scale out">
            <Trigger><AzButton>Show callout</AzButton></Trigger>
            <ChildContent>Add instances when CPU is above 70%.</ChildContent>
        </AzCallout>
        """;

    public const string Progress = """
        <AzSpinner Label="Loading resources..." />
        <AzProgressBar Value="0.6" Label="Uploading" Description="3 of 5 files" />
        <AzProgressBar />                       @* indeterminate *@
        <AzShimmer Lines="3" />
        """;

    public const string Theme = """
        @inject IThemeService Theme

        <AzThemeSwitcher />
        await Theme.SetThemeAsync(AzTheme.Dark);

        /* override tokens in your own stylesheet */
        :root { --az-accent: #8764b8; --az-primary-bg: #8764b8; --az-topbar-bg: #5c2e91; }
        """;

    public const string Icons = """
        <AzIcon Name="@AzIcons.Settings" />
        <AzIcon Name="@AzIcons.Warning" Size="24" Color="var(--az-warning)" Title="Warning" />

        // register your own 24x24 path once at startup
        AzIcons.Register("rocket", "M5 19l4-1 9-9a3 3 0 0 0-4-4l-9 9z");
        """;

    public const string SampleCSharp = """
        using Azura.Components;

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        builder.Services.AddAzura(); // theme, blade, dialog, toast and notification services

        var app = builder.Build();
        app.MapStaticAssets();
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
        app.Run();
        """;

    public const string SampleJson = """
        {
          "id": "/subscriptions/0000/resourceGroups/rg-web-prod/providers/WebApp/app-orders-prod",
          "name": "app-orders-prod",
          "type": "Web app",
          "location": "eastus",
          "tags": { "env": "prod", "owner": "commerce" },
          "properties": {
            "state": "Running",
            "enabled": true,
            "hostNames": ["app-orders-prod.azura.example", "orders.acme.example"],
            "sku": { "name": "S1", "tier": "Standard", "capacity": 2 },
            "lastModified": "2026-11-30T08:15:00Z",
            "virtualNetwork": null
          }
        }
        """;
}
