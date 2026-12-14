# Azura

A .NET 10 Blazor component library for building cloud-portal style user interfaces (blades, command bars, resource menus, browse grids, create wizards, notifications…), plus a demo app that is itself laid out with the library.

- **Plain Blazor + CSS.** No third-party UI libraries. One small JavaScript module is loaded on demand for popups, focus, clipboard, resize and drag.
- **Works in Server, WebAssembly and Auto render modes.** The components depend only on `IJSRuntime` and the services registered by `AddAzura()`.
- **Themes.** Light, Dark and High contrast through CSS custom properties, switchable at runtime; follows `prefers-color-scheme` by default.
- **Accessible.** Keyboard operable, ARIA roles and labels, visible focus, Escape closes overlays and focus returns to the opener.

The look follows portal / Fluent conventions (Segoe UI stack, 4px grid, compact density, blue accent) but the implementation, icons and artwork are original. No Microsoft or Azure branding or product icons are included.

## Solution layout

```
Azura.slnx
src/Azura.Components         Razor class library (net10.0) – components, services, azura.css, azura.js
samples/Azura.Demo           Blazor Web App (net10.0, global Interactive Server) – the showcase portal
tests/Azura.Components.Tests bUnit + xUnit tests
```

## Run the demo

```
dotnet run --project samples/Azura.Demo
```

Then open <http://localhost:5210>. Run the tests with `dotnet test`.

## Use the library

1. Reference the project (or package) from your Blazor app:

   ```xml
   <ProjectReference Include="..\..\src\Azura.Components\Azura.Components.csproj" />
   ```

2. Register the services in `Program.cs`:

   ```csharp
   using Azura.Components;

   builder.Services.AddAzura();   // theme, blade, dialog, toast and notification services
   ```

3. Add the stylesheets to `App.razor` (`<head>`). The second link is your app's own scoped-CSS bundle, which also carries the library's component styles:

   ```html
   <script src="_content/Azura.Components/azura-theme-init.js"></script> <!-- optional: applies the stored theme before first paint -->
   <link rel="stylesheet" href="_content/Azura.Components/azura.css" />
   <link rel="stylesheet" href="YourApp.styles.css" />
   ```

   No script tag is needed for `azura.js`; components import it when they first need it.

4. Add `@using Azura.Components` to `_Imports.razor` and build your layout:

   ```razor
   <AzPortalShell>
       <TopBar>
           <AzTopBar Brand="Acme Cloud" OnMenuClick="() => _menu = !_menu">
               <ChildContent><AzGlobalSearch Search="SearchAsync" /></ChildContent>
               <Actions><AzTopBarButton Icon="@AzIcons.Bell" Label="Notifications" Badge="_unread" OnClick="() => _panel = !_panel" /></Actions>
               <Account><AzAccountMenu Name="Avery Stone" Email="avery@example.com" /></Account>
           </AzTopBar>
       </TopBar>
       <Nav>
           <AzPortalMenu @bind-Open="_menu">
               <AzNavItem Text="Home" Icon="@AzIcons.Home" Href="" Match="NavLinkMatch.All" />
               <AzNavItem Text="All resources" Icon="@AzIcons.Grid" Href="resources" ShowFavorite="true" />
           </AzPortalMenu>
       </Nav>
       <ChildContent>@Body</ChildContent>
       <Panels><AzNotificationPanel @bind-Open="_panel" /></Panels>
   </AzPortalShell>
   ```

   `AzPortalShell` includes the dialog and toast hosts. Without the shell, place `<AzDialogHost />` and `<AzToastHost />` in your layout yourself.

## Conventions

- Every component is prefixed `Az` and accepts `Class`, `Style` and any extra attributes (passed through to the root element, or to the native input for form controls).
- Inputs support `@bind-Value`, work with or without `EditForm`, and show `DataAnnotations` errors. Wrap them in `AzFormField` for the label, required mark, info balloon, description and validation message.
- Content goes in `RenderFragment` slots (`ChildContent`, `Footer`, `Menu`, `CommandBar`, …); interactions are `EventCallback`s.
- Public parameters have XML documentation (IntelliSense).

## Services

| Service | Purpose |
| --- | --- |
| `IThemeService` | `SetThemeAsync(AzTheme.Light / Dark / HighContrast / System)`; used by `AzThemeSwitcher`. |
| `IBladeService` | `Open<TComponent>(title, parameters, options, after)`, `Close`, `CloseAll`; rendered by `AzBladeStack`. |
| `IDialogService` | `AlertAsync`, `ConfirmAsync`, `ConfirmDeleteAsync` (type the name to confirm), `ShowAsync<TComponent>`. |
| `INotificationService` | Long-running operations: `Add`, `Update(progress / status)`, `Dismiss`, `DismissAll`, `UnreadCount`. |
| `IToastService` | Transient toasts: `Show(title, message, status, timeoutMs)`. |

## Theming

All colours, type and spacing are CSS custom properties on `:root` (`--az-accent`, `--az-bg`, `--az-fg`, `--az-border`, `--az-topbar-bg`, `--az-success`, `--az-chart-1`…`8`, `--az-font`, `--az-control-height`, …). The theme is chosen by the `data-az-theme` attribute on `<html>` (`light`, `dark`, `contrast`); without it the OS preference applies. Override tokens in your own stylesheet to re-brand:

```css
:root { --az-accent: #8764b8; --az-primary-bg: #8764b8; --az-topbar-bg: #5c2e91; }
```

The Theming page of the demo lists the tokens with live swatches.

## Components

**Portal shell and navigation** – `AzPortalShell`, `AzTopBar`, `AzTopBarButton`, `AzGlobalSearch`, `AzAccountMenu`, `AzPortalMenu` (flyout / docked / collapsed), `AzNavItem` (favorite star), `AzNavDivider`, `AzBreadcrumb`, `AzBlade`, `AzBladeStack`, `AzResourceMenu` / `AzResourceMenuGroup` / `AzResourceMenuItem`, `AzCommandBar` / `AzCommandBarItem` / `AzCommandBarSeparator` (overflow menu), `AzPageHeader`, `AzEssentials` / `AzEssentialsItem`, `AzTabs` / `AzTab` (overflow menu), `AzContextPane`, `AzDockPanel`, `AzDashboard` (+ `AzTile`), `AzWizard` / `AzWizardStep`, `AzStepper`, `AzPagination`.

**Basics** – `AzButton`, `AzSplitButton`, `AzLink`, `AzMenu` / `AzMenuItem` / `AzMenuDivider` / `AzMenuHeader`, `AzMenuButton`, `AzContextMenu`, `AzPopup`, `AzIcon` (+ `AzIcons` starter set), `AzThemeSwitcher`.

**Data display** – `AzDataGrid` / `AzColumn`, `AzFilterPill`, `AzTreeView`, `AzList`, `AzPropertyList` / `AzProperty`, `AzTagList`, `AzTagEditor`, `AzCodeViewer`, `AzJsonViewer`, `AzLineChart`, `AzBarChart`, `AzDonutChart`, `AzSparkline`, `AzMetricsChart`, `AzMetricTile`, `AzTimeline`, `AzCard`, `AzGallery` / `AzGalleryCard`, `AzEmptyState`, `AzStatus`, `AzBadge`, `AzPill`, `AzPersona`.

**Forms** – `AzFormSection`, `AzFormField`, `AzTextBox`, `AzTextArea`, `AzNumberBox`, `AzPasswordBox`, `AzSearchBox`, `AzDropdown` (single, multi, searchable, grouped, footer), `AzComboBox`, `AzCheckbox`, `AzRadioGroup` (radios or button group), `AzToggle`, `AzSlider`, `AzCalendar`, `AzDatePicker`, `AzTimePicker`, `AzDateRangePicker`, `AzSubscriptionSelector`, `AzResourceGroupSelector`, `AzRegionSelector`, `AzFileUpload`, `AzCopyField`, `AzValidationSummary`.

**Feedback and overlays** – `AzMessageBar`, `AzNotificationPanel`, `AzToastHost`, `AzDialog`, `AzDialogHost`, `AzTooltip`, `AzInfoBalloon`, `AzCallout`, `AzSpinner`, `AzProgressBar`, `AzShimmer`.

## Known limitations

- Sub-menus open to the right and do not flip at the viewport edge; tooltips are CSS-positioned and can be clipped by a scrolling ancestor.
- `AzDataGrid` sorts, filters and pages in memory; there is no server-side data callback yet. Column widths and order are not persisted.
- `AzCodeViewer` highlights line by line (multi-line comments and strings are not tracked).
- Dashboard tile resize gives no live preview while dragging; the size is applied when the pointer is released.
- Charts are static SVG: hover shows native point tooltips only; there is no zoom or crosshair.
- Verified in Interactive Server mode. The components avoid server-only APIs, but WebAssembly and Auto modes have not been exercised by the demo.
