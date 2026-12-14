# Azura – build report

The folder was empty when I started (the earlier agent left nothing), so everything was created from scratch with the default names. It is not a git repository; nothing was committed or pushed.

## Solution layout

```
Azura.slnx
src/Azura.Components           Razor class library, net10.0 (96 .razor components + services, azura.css, azura.js)
samples/Azura.Demo             Blazor Web App, net10.0, global Interactive Server; laid out with AzPortalShell
tests/Azura.Components.Tests   bUnit 2 + xUnit v3 (25 tests)
README.md                      install, setup, services, theming, component list, known limitations
docs/screenshots               screenshots from the verification pass
```

## Run

```
dotnet run --project samples/Azura.Demo      →  http://localhost:5210
dotnet test
```

## Results

- `dotnet build Azura.slnx`: 0 errors. 1 distinct warning, reported once per project that restores it: NU1903, a security advisory on `Microsoft.Extensions.Validation` 10.0.15, a transitive dependency of `Microsoft.AspNetCore.Components.Web`. No compiler warnings.
- `dotnet test`: 25 passed, 0 failed (grid sort/filter/pill/paging/selection/grouping/CSV/loading, dropdown single/multi/filter, number box, EditForm validation, tag editor, wizard validation, tabs, pagination, blade service + stack, confirm-delete dialog, notification service, highlighter).
- Browser check in the Orca browser: all 21 demo routes render with no server exceptions. Verified by interaction: resource blade from the grid, wizard error dots and review step, popups (dropdown, multi-select, calendar, time range, flip at the edge), command bar overflow menu, notifications panel with an in-progress item, confirm-delete dialog (focus goes into the dialog, Escape closes it, focus returns to the opener), light / dark / high contrast.
- The demo app is stopped.

## What is in the library

Everything in the catalog is implemented. Items with reduced depth are marked *(partial)*.

**Portal shell and navigation** – AzPortalShell (top bar, nav, content, right panels, bottom dock) · AzTopBar, AzTopBarButton (count badge), AzGlobalSearch (results dropdown), AzAccountMenu · AzPortalMenu (flyout / docked / collapsed), AzNavItem (favorite star), AzNavDivider · AzBreadcrumb · AzBlade + AzBladeStack + IBladeService (close-to-the-right, pin, maximize, horizontal scroll) · AzResourceMenu / Group / Item (filter, collapsible groups, selected state) · AzCommandBar / Item / Separator (dropdown, split, far items, "..." overflow) · AzPageHeader · AzEssentials / Item (JSON View, edit links, collapse) · AzTabs / AzTab (overflow menu) · AzContextPane (4 widths, footer) · AzDockPanel (resize, minimize, maximize) · AzDashboard (drag reorder, resize handle, tile menu) *(partial: no live preview while resizing a tile)* · AzWizard / AzWizardStep (per-tab validation, error dots, review banner) · AzStepper · AzPagination.

**Basics** – AzButton (primary, default, subtle, link, danger, icon-only, sizes, loading) · AzSplitButton · AzLink · AzMenu / Item / Divider / Header, AzMenuButton, AzContextMenu (nested, keyboard) *(partial: sub-menus do not flip at the viewport edge)* · AzPopup (anchored, flips) · AzIcon + 86-icon starter set · AzThemeSwitcher.

**Data display** – AzDataGrid / AzColumn (sort, text filter, filter pills + "Add filter", column chooser, resize, drag reorder, paging, virtualization, grouping, multi-select + select all, row "..." menu, cell templates, empty state, CSV export, sticky header, loading shimmer) *(partial: in-memory only, no server-side data callback; widths/order not persisted)* · AzFilterPill (with editor) · AzTreeView (lazy loading, tri-state checkboxes, icons) · AzList · AzPropertyList / AzProperty · AzTagList, AzTagEditor (validation) · AzCodeViewer *(partial: line-based highlighting)*, AzJsonViewer (collapsible) · AzLineChart (line/area), AzBarChart, AzDonutChart, AzSparkline, AzMetricsChart (time range + legend) *(partial: native point tooltips only)* · AzMetricTile · AzTimeline (activity log) · AzCard, AzGallery / AzGalleryCard · AzEmptyState · AzStatus, AzBadge, AzPill, AzPersona.

**Forms** – AzFormSection, AzFormField (label, required, info balloon, description, validation; stacked / inline; EditForm + DataAnnotations) · AzTextBox, AzTextArea, AzNumberBox, AzPasswordBox, AzSearchBox · AzDropdown (single, multi, searchable, grouped, footer link) · AzComboBox (list or async) · AzCheckbox, AzRadioGroup (radios / button group), AzToggle · AzSlider (value box) · AzCalendar, AzDatePicker, AzTimePicker, AzDateRangePicker (presets + custom) · AzSubscriptionSelector, AzResourceGroupSelector ("Create new" callout), AzRegionSelector · AzFileUpload (drop zone) · AzCopyField (show/hide, copy, "Copied") · AzValidationSummary.

**Feedback and overlays** – AzMessageBar · INotificationService + AzNotificationPanel, IToastService + AzToastHost · AzDialog, IDialogService + AzDialogHost (alert, confirm, type-the-name delete, custom component) · AzTooltip *(partial: CSS-positioned, can be clipped by a scrolling ancestor)*, AzInfoBalloon, AzCallout · AzSpinner, AzProgressBar, AzShimmer.

**Infrastructure** – `AddAzura()` registers IThemeService, IBladeService, IDialogService, IToastService, INotificationService and the JS module loader · Light / Dark / High contrast via CSS custom properties, `prefers-color-scheme` by default · design tokens page in the demo.

## Not verified

- WebAssembly and Auto render modes. The components use only `IJSRuntime` and scoped services, but the demo runs Interactive Server only.
- Pointer-drag behaviours (column resize and reorder, tile drag and resize, dock resize) and real file drops were not exercised in the browser; they compile and the handlers are wired, but nobody dragged anything.
- Screen-reader output and non-Chromium browsers.
- Prerendering (the demo turns it off).

## Deviation from the brief

Styles are split between scoped CSS (per component) and the single theme stylesheet `azura.css`, which also holds shared primitives (buttons, input box, menus, option lists, popup surface) so that they are not duplicated across components.

## Screenshots (docs/screenshots)

01-dashboard-light · 02-resource-list · 03-resource-blade · 04-create-wizard · 04b-create-wizard-review · 05-forms-inputs · 06-notifications-panel · 06a-toasts · 07-dashboard-dark · 07b-resource-blade-dark · 08-confirm-delete-dialog · 09-commandbar-overflow · 10-high-contrast
