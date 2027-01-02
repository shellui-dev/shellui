<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="images/Shellui-dark.png">
    <source media="(prefers-color-scheme: light)" srcset="images/Shellui-light.png">
    <img alt="ShellUI Logo" src="images/Shellui-light.png" width="120">
  </picture>
</p>

<h1 align="center">ShellUI</h1>

<p align="center">
  A CLI-first Blazor component library inspired by <a href="https://ui.shadcn.com/">shadcn/ui</a>.<br/>
  Copy component source into your project or reference the components package.
</p>

<p align="center">
  <a href="https://github.com/shellui-dev/shellui"><img src="https://img.shields.io/github/stars/shellui-dev/shellui?style=flat-square" alt="GitHub stars"></a>
  <a href="https://www.nuget.org/packages/ShellUI.Components"><img src="https://img.shields.io/nuget/v/ShellUI.Components?style=flat-square&logo=nuget&color=004880" alt="ShellUI.Components on NuGet"></a>
  <a href="https://www.nuget.org/packages/ShellUI.CLI"><img src="https://img.shields.io/nuget/v/ShellUI.CLI?style=flat-square&logo=nuget&label=CLI&color=004880" alt="ShellUI.CLI on NuGet"></a>
  <a href="LICENSE.txt"><img src="https://img.shields.io/badge/license-MIT-blue?style=flat-square" alt="MIT license"></a>
</p>

## Status

| Channel | Version | Notes |
|---|---|---|
| Latest stable (recommended) | `0.5.1` | Tailwind CSS `4.3.2` |
| Previous stable | `0.4.2` | Patches come from `release/v0.4` |
| Older | `0.3.6` | Patches come from `release/v0.3` |

The CLI runs on .NET 8 or later and works in Blazor projects on .NET 8, 9, 10 and 11. The `ShellUI.Components` NuGet package targets the same four. (The 0.4 line supports .NET 8, 9 and 10; the 0.3 line and the 0.4 prereleases need .NET 10.)

This README and `docs/` describe `0.5.1`. For an older version, read the [v0.4.2](https://github.com/shellui-dev/shellui/tree/v0.4.2) or [v0.3.6](https://github.com/shellui-dev/shellui/tree/v0.3.6) docs.

ShellUI is pre-1.0, so APIs and generated output can still change between minor versions. Validate it in your target Blazor and hosting environments before relying on it.

## Capabilities

- The CLI commands are `init`, `add`, `list`, `remove`, `update`, `doctor` and `migrate`, plus `theme init`, `theme apply`, and `theme update`.
- The component registry has **269 entries**: **109 direct install targets** and **160 hidden dependency entries** (273, 112 and 161 on `main`). `list` shows direct targets; `add` resolves hidden dependencies.
- `0.5.1` adds `password-input` (a password box with a show button), makes menus, dialogs and tooltips work from the keyboard, keeps menus and pickers inside the window, lays Drawer out like shadcn's and lets you drag it closed, darkens the light theme's red so its text is readable, and sets up standalone WebAssembly apps in `init`.
- `0.5.0` adds `markdown` (renders a model's Markdown reply safely, in the theme's styles) and `code-block` (code with a language label and a copy button), `chat-message-actions` (Copy and Regenerate under a message), `virtual-list` (a list that renders only the rows in view), `masked-input` (formats a phone number, date or card number as it's typed), file attachments in `chat-input`, whole pages with `settings-01`, `crud-01`, `not-found-01` and `error-01`, the `auth-04` sign-in layout, and .NET 11. It also removes the CLI templates' deprecated `ClassName` alias, so run `shellui migrate` after `shellui update`. See the [release notes](docs/RELEASE_NOTES.md) for the rest and how to upgrade.
- `0.4.2` is a security patch for .NET 10: it raises `Microsoft.Extensions.Validation` to a version without CVE-2026-136568. Its CLI also restyles the sign-in pages that the latest .NET updates changed.
- `0.4.1` fixes InputOTP paste and one-time-code autofill, keeps the dark theme across enhanced navigation, and gives focus rings the right offset colour in dark mode.
- `0.4.0` adds `kbd`, `aspect-ratio`, `button-group`, `toggle-group`, `input-group`, `number-input`, `stat-card`, `timeline`, `tree-view`, `qr-code`, `image-viewer`, `chat`, `chat-message`, `chat-input`, `prompt-suggestions`, `reasoning`, `tool-call`, `field`, `json-viewer`, and the `auth-01`, `auth-02` and `auth-03` blocks. `resizable` is now a real resizable panel group.
- `0.3.0` added `typed-select`, `command-palette`, `data-picker`, `multi-select`, `tag-input`, `donut-chart`, `radar-chart`, and `radial-chart`.
- `ShellUI.Components` supports a release-generated precompiled CSS bundle and a generated safelist for existing Tailwind builds.
- The CLI can install source with Tailwind's standalone executable or an npm-based build. The current Tailwind baseline is `4.3.2`.
- The repository builds with the .NET 11 SDK (`global.json`). The demo is `NET10/BlazorInteractiveServer`.

## Requirements

- The .NET 8 SDK or later
- A Blazor project on .NET 8, 9, 10 or 11, with the CLI or the NuGet package
- Tailwind CSS `4.3.2` via either:
  - the standalone CLI, which does not require Node.js; or
  - npm, which requires Node.js and npm

## CLI quick start

The published global tool is named `shellui`:

```bash
dotnet tool install --global ShellUI.CLI
shellui --help
```

A local .NET tool is invoked as `dotnet shellui`:

```bash
dotnet new tool-manifest
dotnet tool install --local ShellUI.CLI
dotnet shellui --help
```

The workflow is:

```bash
shellui init
shellui add button card dialog
shellui list
shellui remove button
shellui update
```

Use the same commands with a `dotnet ` prefix when the tool is installed locally. Do not use `dotnet shellui` for a global installation.

New CLI sidebar installs use the host-loaded `shellui.js`; the legacy `sidebar-js` module remains available only for older generated providers.

### Command reference

| Command | Purpose |
|---|---|
| `init` | Set up ShellUI, Tailwind, host wiring, and the generated project structure |
| `add <components...>` | Install one or more direct targets (or `all`) and their hidden dependencies |
| `list` | List direct targets, installed targets, or targets still available |
| `remove <components...>` | Remove named installed components |
| `update [components...]` | Reinstall named or all installed templates, skipping files you changed unless `--force` |
| `doctor` | Check the project's setup and say how to fix each problem |
| `migrate [components...]` | Rewrite your pages for template API changes |
| `theme init <url-or-id>` | Initialize a project and apply a tweakcn theme |
| `theme apply <url-or-id>` | Apply a theme to `wwwroot/input.css` or emit override CSS |
| `theme update` | Re-fetch the source recorded in `shellui.theme.lock` |

The targets added in `0.3.0` can be installed together:

```bash
shellui add typed-select command-palette data-picker multi-select tag-input donut-chart radar-chart radial-chart
```

## Components package

```bash
dotnet add package ShellUI.Components
```

`ShellUI.Core` and `ShellUI.Templates` are internal projects and must not be installed by consumers.

The package supports two CSS workflows.

### Precompiled bundle

Release packaging generates `shellui-all.css`, so the consuming project does not need its own Tailwind build:

```razor
<link href="_content/ShellUI.Components/shellui-all.css" rel="stylesheet" />
```

```razor
@using ShellUI.Components
```

The generated bundle is not checked into the repository. Before packing locally, run `bash scripts/rebuild-precompiled-css.sh`; the release pipeline runs the same script automatically.

### Tailwind safelist

For a project that already builds Tailwind, the package build target writes `wwwroot/shellui-classes.txt`. Reference it from the input stylesheet:

```css
@import "tailwindcss";
@source "./shellui-classes.txt";
```

The safelist lets Tailwind emit the classes used by ShellUI components even when the component assembly is supplied as a compiled package.

## Theme commands

The CLI can fetch public themes from [tweakcn](https://tweakcn.com):

```bash
shellui theme init https://tweakcn.com/themes/THEME_ID
shellui theme apply https://tweakcn.com/themes/THEME_ID
shellui theme apply https://tweakcn.com/themes/THEME_ID --emit-override wwwroot/theme.css
shellui theme update
```

`theme apply` updates the sentinel-marked theme region in `wwwroot/input.css` and preserves content outside that region. `--emit-override` writes standalone theme variables for use after a precompiled stylesheet. The source URL and content hash are recorded in `shellui.theme.lock` so `theme update` can fetch the same theme again.

## Repository development

The solution is `ShellUI.slnx`. It needs the .NET 11 SDK, and the .NET 8 and 10 runtimes to run the tests on every framework:

```bash
dotnet restore ShellUI.slnx
dotnet build ShellUI.slnx
dotnet test ShellUI.slnx
```

The .NET 10 Blazor Interactive Server demo is outside that solution:

```bash
dotnet run --project NET10/BlazorInteractiveServer/BlazorInteractiveServer.csproj
```

`Directory.Build.props` holds the single version used by every project. Only `ShellUI.CLI` and `ShellUI.Components` are packable; `ShellUI.Core`, `ShellUI.Templates`, the test project, and the safelist generator are not published packages.

ShellUI uses semantic Blazor and Tailwind patterns, but accessibility depends on the component, configuration, and host application. Test keyboard use, focus behavior, contrast, and assistive-technology output in the consuming application.

## Documentation

- [Quick start](docs/QUICKSTART.md)
- [CLI installation](docs/CLI_INSTALLATION.md)
- [CLI syntax](docs/CLI_SYNTAX.md)
- [FAQ](docs/FAQ.md)
- [Tailwind setup](docs/tailwind-setup.md)
- [Using ShellUI from a Razor class library](docs/razor-class-library.md)
- [Using ShellIcons with ShellUI](docs/shellicons.md)
- [Contributing](docs/CONTRIBUTING.md)
- [Release notes](docs/RELEASE_NOTES.md)
- [Roadmap](docs/COMPONENT_ROADMAP.md)
- [Releasing](docs/RELEASING.md)

Each section of the release notes describes only the release it is named after.

## License

[MIT](LICENSE.txt)

## Acknowledgments

- Inspired by [shadcn/ui](https://ui.shadcn.com/) for the CLI-first approach
- Forked from [Sysinfocus simple/ui](https://github.com/Sysinfocus/simple-ui) by [@sysinfocus](https://github.com/Sysinfocus)
