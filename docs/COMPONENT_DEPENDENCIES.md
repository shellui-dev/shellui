# ShellUI Component Dependencies

`ComponentRegistry` metadata is the authoritative source for component names, availability, source dependencies, NuGet dependencies, and install paths. This document is a readable guide to that metadata; if it ever differs from [`ComponentRegistry.cs`](../src/ShellUI.Templates/ComponentRegistry.cs), the registry wins.

## Registry snapshot

- **273** total registry entries
- **112** direct CLI targets (`IsAvailable = true`)
- **161** hidden entries (`IsAvailable = false`)
- `shellui list` displays the 112 direct targets; hidden sub-components, variants, models, services, and support assets are omitted from the public list.

`Dependencies` contains registry-declared source/template dependencies. `NuGetDependencies` is separate and is used by the installer to add package references. A relationship visible in rendered markup is not automatically a registry dependency, so do not infer a dependency graph from component names or visual composition.

## Direct-target dependency map

The following table summarizes the non-empty `Dependencies` declared by the current direct targets. Empty dependency lists are intentionally not called “standalone” here; consult the registry for the current value.

| Direct target | Declared source dependencies | Declared NuGet dependencies |
|---|---|---|
| `accordion` | `accordion-type`, `accordion-item`, `accordion-trigger`, `accordion-content` | — |
| `alert` | `alert-variants` | — |
| `alert-dialog` | `dialog`, `button`, `alert-dialog-trigger`, `alert-dialog-content`, `alert-dialog-header`, `alert-dialog-title`, `alert-dialog-description`, `alert-dialog-footer`, `alert-dialog-action`, `alert-dialog-cancel` | — |
| `area-chart` | `chart` | — |
| `avatar` | `avatar-variants` | — |
| `badge` | `badge-variants` | — |
| `bar-chart` | `chart` | — |
| `breadcrumb` | `breadcrumb-item`, `breadcrumb-list`, `breadcrumb-link`, `breadcrumb-page`, `breadcrumb-separator`, `breadcrumb-ellipsis` | — |
| `button` | `button-variants` | — |
| `callout` | `callout-variants` | — |
| `card` | `card-header`, `card-title`, `card-description`, `card-content`, `card-footer` | — |
| `carousel` | `carousel-item`, `carousel-content`, `carousel-previous`, `carousel-next`, `carousel-dots`, `carousel-list`, `carousel-slide` | — |
| `chart` | `chart-variants`, `chart-styles` | `Blazor-ApexCharts` `6.0.2` |
| `chart-series` | `chart` | — |
| `chat` | `chat-message`, `chat-input` | — |
| `chat-input` | `chat-models` | — |
| `chat-message-actions` | `copy-button`, `chat-message-action` | — |
| `code-block` | `copy-button` | — |
| `collapsible` | `collapsible-trigger`, `collapsible-content` | — |
| `command` | `command-models`, `command-input`, `command-list`, `command-group`, `command-option`, `command-empty`, `command-separator` | — |
| `command-palette` | `command`, `shellui-js` | — |
| `context-menu` | `context-menu-models`, `context-menu-trigger`, `context-menu-content`, `context-menu-option` | — |
| `copy-button` | `shellui-js` | — |
| `crud-01` | `alert-dialog`, `badge`, `button`, `dialog`, `empty-state`, `field`, `input`, `select`, `table` | — |
| `dashboard-01` | `sidebar`, `breadcrumb`, `separator`, `theme-toggle`, `app-sidebar` | — |
| `dashboard-02` | `sidebar`, `breadcrumb`, `separator`, `theme-toggle`, `app-sidebar` | — |
| `data-table` | `data-table-models` | `System.Linq.Dynamic.Core` `1.7.1` |
| `dialog` | `dialog-trigger`, `dialog-content`, `dialog-header`, `dialog-footer`, `dialog-title`, `dialog-description`, `dialog-close` | — |
| `donut-chart` | `chart` | — |
| `drawer` | `drawer-variants`, `drawer-trigger`, `drawer-content`, `drawer-header`, `drawer-title`, `drawer-description`, `drawer-footer`, `drawer-close` | — |
| `dropdown` | `dropdown-trigger`, `dropdown-content`, `dropdown-item` | — |
| `empty-state` | `button` | — |
| `error-01` | `button` | — |
| `field` | `form-message` | — |
| `file-upload` | `shellui-js` | — |
| `form` | `label`, `input`, `button`, `form-field`, `form-item`, `form-label`, `form-control`, `form-description`, `form-message` | — |
| `hover-card` | `hover-card-trigger`, `hover-card-content` | — |
| `input` | `input-variants` | — |
| `input-otp` | `shellui-js` | — |
| `json-viewer` | `json-viewer-node`, `copy-button` | — |
| `line-chart` | `chart` | — |
| `markdown` | `code-block` | `Markdig` `1.6.0` |
| `marquee` | `shellui-js` | — |
| `masked-input` | `input-variants`, `shellui-js` | — |
| `password-input` | `input-variants`, `password-toggle` | — |
| `menubar` | `menubar-item`, `menubar-menu`, `menubar-trigger`, `menubar-content`, `menubar-separator` | — |
| `multi-series-chart` | `chart`, `chart-series` | — |
| `navigation-menu` | `navigation-menu-item`, `nav-list`, `nav-item`, `nav-trigger`, `nav-content` | — |
| `not-found-01` | `button` | — |
| `number-ticker` | `shellui-js` | — |
| `pagination` | `pagination-content`, `pagination-item`, `pagination-link`, `pagination-previous`, `pagination-next`, `pagination-ellipsis` | — |
| `pie-chart` | `chart` | — |
| `popover` | `popover-trigger`, `popover-content` | — |
| `qr-code` | — | `QRCoder` `1.8.0` |
| `radar-chart` | `chart` | — |
| `radial-chart` | `chart` | — |
| `radio-group` | `radio-group-item` | — |
| `resizable` | `resizable-panel`, `resizable-handle`, `shellui-js` | — |
| `reveal` | `reveal-variants`, `shellui-js` | — |
| `select` | `select-trigger`, `select-content`, `select-item` | — |
| `settings-01` | `alert-dialog`, `button`, `card`, `field`, `input`, `switch`, `textarea`, `theme-toggle` | — |
| `sheet` | `sheet-variants`, `sheet-trigger`, `sheet-content`, `sheet-header`, `sheet-title`, `sheet-description`, `sheet-footer`, `sheet-close` | — |
| `sidebar` | `shell`, `sidebar-models`, `sidebar-provider`, `sidebar-header`, `sidebar-content`, `sidebar-footer`, `sidebar-group`, `sidebar-group-label`, `sidebar-group-content`, `sidebar-menu`, `sidebar-menu-item`, `sidebar-menu-button`, `sidebar-menu-sub`, `sidebar-menu-sub-item`, `sidebar-menu-sub-button`, `sidebar-menu-action`, `sidebar-menu-badge`, `sidebar-separator`, `sidebar-trigger`, `sidebar-inset`, `sidebar-rail` | — |
| `sonner` | `sonner-variants`, `sonner-service` | — |
| `stepper` | `stepper-models`, `stepper-list`, `stepper-step`, `stepper-content` | — |
| `table` | `table-header`, `table-body`, `table-row`, `table-cell`, `table-head` | — |
| `tabs` | `tabs-list`, `tabs-trigger`, `tabs-content`, `tab-models` | — |
| `textarea` | `textarea-variants` | — |
| `theme-toggle` | `shellui-js` | — |
| `timeline` | `timeline-item` | — |
| `toggle` | `toggle-variants` | — |
| `toggle-group` | `toggle-group-item` | — |
| `tree-view` | `tree-view-item` | — |

The table is intentionally limited to the current direct targets. It does not replace the registry, and it should be regenerated when metadata changes. NuGet dependencies are shown where metadata declares them; chart-family targets inherit `chart`'s `Blazor-ApexCharts` dependency through recursive resolution.

## Hidden entries are support entries, not standalone claims

Several entries are deliberately hidden from `shellui list` while remaining part of the dependency graph:

- `button-variants` is hidden and is required by `button`.
- `card-header`, `card-title`, `card-description`, `card-content`, and `card-footer` are hidden card sub-components, not independent public card targets.
- `shell` is a hidden utility installed during `shellui init` and used by the sidebar graph.
- `shellui-js` is a hidden JavaScript support asset. It is used by `copy-button`, `file-upload`, `input-otp`, `masked-input`, `marquee`, `number-ticker`, `reveal`, `theme-toggle`, `command-palette`, `resizable`, the hidden `password-toggle` (behind `password-input` and the `auth` blocks), the hidden `trigger-area` (behind the dialog, alert dialog, sheet, drawer, dropdown, popover and collapsible triggers), and the hidden `sidebar-provider`; it is not a standalone public component.
- `data-table-models`, `chart-variants`, `chart-styles`, `context-menu-models`, and similar entries are hidden support templates used by their registered parents.

A hidden entry can have an empty `Dependencies` list while still being required by a parent. For example, the metadata for `shellui-js` describes the asset itself; it does not turn every component that uses the asset into a dependency of the asset.

## Installation and resolution

When `shellui add` installs a target, the CLI:

1. Looks up the target in `ComponentRegistry`.
2. Installs each declared `Dependencies` entry recursively before the target.
3. Avoids duplicate work in the current batch and skips existing files unless `--force` is supplied.
4. Collects declared `NuGetDependencies` and adds each unique package after source files are written.
5. Wires registered `wwwroot` assets into the host when required by the installer.

For example:

```text
shellui add alert-dialog
```

`alert-dialog` resolves through its declared `dialog` and `button` dependencies, and each dependency is resolved recursively from the same registry. The exact installed set is therefore a registry behavior, not a hand-maintained standalone list.

## Checking the current graph

Use the CLI to inspect the public inventory:

```text
shellui list
```

For dependency changes, update `ComponentMetadata` in the registry and its template metadata together, then update this guide if a human-readable summary is useful. Do not add a dependency claim here unless it is represented by the registry metadata.
