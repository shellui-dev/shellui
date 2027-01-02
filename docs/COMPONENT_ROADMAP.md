# ShellUI Component Roadmap

**Goal:** Build the components and tooling needed for a Tailwind-first Blazor design system.

.NET 8, 9, 10 and 11 · Tailwind CSS `4.3.2`

## Current inventory

`ComponentRegistry` is the source of truth for component availability, names, and dependencies. The current registry contains **273 entries**:

- **112 direct CLI targets** shown by `shellui list`
- **161 hidden entries** for sub-components, variants, models, services, and support assets
- **Packable projects:** `ShellUI.CLI` and `ShellUI.Components`

Hidden entries are not counted as direct targets. They can still be installed recursively when a parent target declares them.

### Implemented direct targets (112)

The following categories describe the direct targets in the current registry, not a promise about future scope.

- [x] **Form (29):** Button, ButtonGroup, ChatInput, Checkbox, Combobox, DataPicker, DatePicker, DateRangePicker, Field, FileUpload, Form, Input, InputGroup, InputOTP, Label, MaskedInput, MultiSelect, NumberInput, PasswordInput, RadioGroup, Select, Slider, Switch, TagInput, Textarea, TimePicker, Toggle, ToggleGroup, TypedSelect
- [x] **Layout (21):** Accordion, AspectRatio, AuthLayout01, AuthLayout02, AuthLayout03, AuthLayout04, Breadcrumb, Card, Collapsible, Customers (`crud-01`), DashboardLayout01, DashboardLayout02, Error (`error-01`), LinkCard, Navbar, NotFound (`not-found-01`), Resizable, ScrollArea, Separator, Settings (`settings-01`), Sidebar
- [x] **Feedback (9):** Alert, Callout, EmptyState, Loading, Progress, Skeleton, Sonner, Toast, Tooltip
- [x] **Overlay (9):** AlertDialog, Command, CommandPalette, Dialog, Drawer, Dropdown, HoverCard, Popover, Sheet
- [x] **Navigation (8):** ContextMenu, Menubar, NavigationMenu, Pagination, PrevNextNav, Stepper, Tabs, TreeView
- [x] **Data Display (29):** AreaChart, Avatar, Badge, BarChart, Calendar, Carousel, Chart, ChartSeries, Chat, ChatMessage, ChatMessageActions, CodeBlock, DataTable, DonutChart, JsonViewer, LineChart, Markdown, MultiSeriesChart, PieChart, PromptSuggestions, QrCode, RadarChart, RadialChart, Reasoning, StatCard, Table, Timeline, ToolCall, VirtualList
- [x] **Typography (1):** Kbd
- [x] **Media (1):** ImageViewer
- [x] **Motion (3):** Marquee, NumberTicker, Reveal
- [x] **Utility (2):** CopyButton, ThemeToggle

### Added in 0.4

- [x] **Kbd** — keyboard key hint
- [x] **AspectRatio** — fixed-ratio container
- [x] **ButtonGroup** — joined buttons, horizontal or vertical
- [x] **ToggleGroup** — single or multiple selection (`ToggleGroupItem`)
- [x] **InputGroup** — input with prefix and suffix slots
- [x] **NumberInput** — increment/decrement input with min, max and step
- [x] **StatCard** — KPI tile with value, change and trend
- [x] **Timeline** — vertical event timeline (`TimelineItem`)
- [x] **TreeView** — expandable, selectable tree (`TreeViewItem`)
- [x] **QrCode** — QR code rendered as SVG (QRCoder)
- [x] **ImageViewer** — thumbnail with zoomable lightbox
- [x] **Chat, ChatMessage, ChatInput** — AI chat panel, message bubbles with streaming indicator, and a prompt input (Enter sends, Shift+Enter adds a newline)
- [x] **PromptSuggestions** — clickable suggestion chips for an empty chat
- [x] **Reasoning, ToolCall** — collapsible blocks for streamed model reasoning and tool calls (pending, running, done, error)
- [x] **Field** — label, control, description and validation message as one unit
- [x] **JsonViewer** — collapsible, highlighted JSON tree with copy

### Added after 0.4.0 (in 0.5.0)

- [x] **Markdown** — renders Markdown such as a model's reply, safely (raw HTML shown as text, unsafe link schemes dropped) and in the theme's styles; code blocks become CodeBlock (Markdig)
- [x] **CodeBlock** — code with a language label, optional filename, copy button and optional line wrapping
- [x] **ChatMessageActions** — Copy and Regenerate buttons for a message, plus your own as `ChatMessageAction`
- [x] **ChatInput attachments** — `AllowAttachments`: an attach button, removable file chips, size and count limits; `OnSend` gets the text and files
- [x] **VirtualList** — a scrolling list that renders only the rows in view (Blazor's `Virtualize`), from memory or loaded as you scroll, with loading rows and an empty state
- [x] **MaskedInput** — formats as you type with a mask such as `+27 ## ### ####` or `##/##/####`, on static pages too; `Unmasked` gives only the typed characters
- [x] **Static SSR pages** — InputOTP, CopyButton, ThemeToggle and the Sidebar (trigger, rail, Ctrl/Cmd+B, phone menu) work on pages without interactivity, such as Identity's `Account/` pages, and InputOTP posts its value with the form
- [x] **Page blocks** — `settings-01`, `crud-01`, `not-found-01` and `error-01` install whole pages into the app's pages folder; the last two replace the template's pages if you haven't edited them
- [x] **auth-04** — sign-in and sign-up pages as a wide card with the form beside a brand panel

### Added in 0.5.1

- [x] **Keyboard and screen readers** — the overlay, menu and Collapsible triggers open with Enter and Space and take one Tab stop; Tooltip and HoverCard show on focus; FileUpload takes focus; dialogs, sheets and drawers are named by their title; icon buttons have names
- [x] **Collapsible** opens without `@bind-IsOpen`
- [x] **Overlays** cover the whole window inside `space-y-*` containers, and closing one while it opens no longer ends the page
- [x] **Menus, popovers, pickers and tooltips** stay inside the left and right of the window
- [x] **Light theme** has a darker red, readable as text
- [x] **`shellui init`** sets up standalone WebAssembly apps
- [x] **PasswordInput** — password box with a show/hide button, on static pages too
- [x] **Identity pages** (`auth` blocks) — a show button on password fields, icons on the login and passkey buttons, and checkbox labels that are easy to click
- [x] **Drawer** is laid out like shadcn's, scrolls long content, and closes when dragged towards its edge
- [x] **Template layout** stays readable after `shellui init` without a dashboard

## Planned

### 0.4.1 (released 2026-12-11, from `release/v0.4`)

Bug fixes only, so 0.4 apps can take them without the 0.5.0 `ClassName` change.

- [x] **InputOTP** — paste and one-time-code autofill fill every box, `OnComplete` is raised once per code, each box has an accessible name, and the focus ring offset follows the theme
- [x] **Theme on enhanced navigation** — the stored theme is put back after Blazor's enhanced navigation, which drops the `dark` class
- [x] **Focus ring offset in dark mode** — Carousel, LinkCard and PrevNextNav
- [x] Fixes already on main: npm Tailwind mode on macOS and Linux, Carousel dots, the `--style` option that did nothing

### 0.4.2 (from `release/v0.4`)

- [x] **Security** — `Microsoft.Extensions.Validation` raised to 10.0.16 on .NET 10 (CVE-2026-136568)
- [x] **Sign-in pages** — `add auth-01` restyles the pages changed by the .NET 8.0.34, 9.0.23 and 10.0.16 templates

### 0.5.0

- [x] Release notes: run `shellui migrate` after `update`, because an old `ClassName=` no longer applies its classes and doesn't fail the build
- [x] Release notes: InputOTP is one input now, so `Value` has no gaps and extra attributes such as `name` and `id` go to that input

### 0.6.0: Motion

Text and layout effects for landing pages, like those in Magic UI, Motion Primitives and 21st.dev. They are CSS animations plus a small scroll observer in `shellui.js`: no animation library, they run on static pages, and all of them stay still under `prefers-reduced-motion`.

- [x] **Reveal** — fades, slides or blurs its content in when it scrolls into view; a `Delay` per item staggers a list
- [x] **NumberTicker** — counts up to a value, also in StatCard (`ValueContent`)
- [x] **Marquee** — a looping row or column of logos or quotes that pauses on hover
- [ ] **TextEffect** — reveals text by word or letter
- [ ] **TypingText** — types one or more phrases in turn
- [ ] **ShinyText** — a light that sweeps across text, for "Thinking…" in chat
- [ ] **BorderBeam** — a light that runs around a card's border
- [ ] **AnimatedList** — items slide in as they're added, for notifications
- [ ] **ScrollProgress** — a reading bar at the top of the page
- [ ] **Backgrounds** — dot and grid patterns

## ShellDocs (done)

Documentation-site components are implemented in [ShellDocs](https://github.com/shellui-dev/shelldocs), which builds on ShellUI. They are not ShellUI CLI targets.

- [x] **CodeBlock** — `CodeGroup`, `CodeTab`, and syntax highlighting via `CodeBlockEnhancer`
- [x] **MarkdownRenderer** — `MarkdownContent`
- [x] **FileTree** — `FileTree`, `FileTreeItem`
- [x] **Full-text SearchDialog** — `SearchDialog` backed by `SearchIndex`
- [x] **TableOfContents**
- [x] **DocsSidebar, DocsHeader, DocsBreadcrumb** wrappers
- [x] **TypeTable** — `TypeTable` and `AutoTypeTable`
- [x] **Tabs (Docs variant)** — `CodeGroup` / `CodeTab`
- [x] **ShellDocs pipeline** — frontmatter parsing, routing, search index, and live previews (`ComponentPreview`, `PreviewFrame`)

ShellUI building blocks used by ShellDocs: Callout, CopyButton, LinkCard, PrevNextNav, Breadcrumb, Tabs, Stepper, Command/CommandPalette, Sidebar, Navbar, ThemeToggle and Table.

## Compositional upgrades (done)

The current registry provides explicit sub-components for these parent components. Where a parent declares them, the installer resolves them recursively; other parents may expose parts through a separate composition path.

- [x] **Tabs** — `TabsList`, `TabsTrigger`, `TabsContent`, value-based state
- [x] **Stepper** — `StepperList`, `StepperStep`, `StepperContent`, optional confirmation on the last step
- [x] **Collapsible** — `CollapsibleTrigger`, `CollapsibleContent`
- [x] **Dialog** — `DialogTrigger`, `DialogContent`, `DialogHeader`, `DialogTitle`, `DialogDescription`, `DialogFooter`, `DialogClose`
- [x] **Card** — `CardHeader`, `CardTitle`, `CardDescription`, `CardContent`, `CardFooter`
- [x] **Accordion** — `AccordionItem`, `AccordionTrigger`, `AccordionContent`
- [x] **Dropdown** — `DropdownTrigger`, `DropdownContent`, `DropdownItem`
- [x] **Popover** — `PopoverTrigger`, `PopoverContent`
- [x] **HoverCard** — `HoverCardTrigger`, `HoverCardContent`
- [x] **Drawer and Sheet** — explicit trigger/content and variant support
- [x] **Select** — `SelectTrigger`, `SelectContent`, `SelectItem` (the native select still works)
- [x] **ContextMenu** — `ContextMenuTrigger`, `ContextMenuContent`, `ContextMenuOption`
- [x] **NavigationMenu** — `NavList`, `NavItem`, `NavTrigger`, `NavContent`
- [x] **Carousel** — `CarouselList`, `CarouselSlide`
- [x] **AlertDialog** — `AlertDialogTrigger`, `AlertDialogContent`, `AlertDialogHeader`, `AlertDialogTitle`, `AlertDialogDescription`, `AlertDialogFooter`, `AlertDialogAction`, `AlertDialogCancel` (0.4)
- [x] **Breadcrumb** — `BreadcrumbList`, `BreadcrumbItem`, `BreadcrumbLink`, `BreadcrumbPage`, `BreadcrumbSeparator`, `BreadcrumbEllipsis` (0.4)
- [x] **Command** — `CommandInput`, `CommandList`, `CommandGroup`, `CommandOption`, `CommandEmpty`, `CommandSeparator` (0.4)
- [x] **Form** — `FormField`, `FormItem`, `FormLabel`, `FormControl`, `FormDescription`, `FormMessage` (0.4)
- [x] **Menubar** — `MenubarMenu`, `MenubarTrigger`, `MenubarContent`, `MenubarItem`, `MenubarSeparator` (0.4)
- [x] **Pagination** — `PaginationContent`, `PaginationItem`, `PaginationLink`, `PaginationPrevious`, `PaginationNext`, `PaginationEllipsis` (0.4)
- [x] **Resizable** — `ResizablePanelGroup`, `ResizablePanel`, `ResizableHandle` (0.4; the old `Resizable` is deprecated)

The intended pattern is explicit child components, cascaded state and callbacks, value/label parameters, and Tailwind utility classes matching the shadcn-style API.

## Unscheduled ideas

These are unscheduled ideas. They are not current registry targets, and no date or release commitment is implied.

### AI

- [ ] **Syntax highlighting for CodeBlock** — theme-aware colours for common languages
- [ ] **Trace** — the steps an agent took as one list: thoughts, commands, tool calls and sources (shadcn's `Trace`); Reasoning and ToolCall are the single-step versions
- [ ] **Questionnaire** — questions asked one at a time with lettered choices, for an agent's questions, onboarding and surveys (shadcn's `Questionnaire`)
- [ ] **Approval** — Allow and Deny buttons on a tool call that waits for a person
- [ ] **Attachment** — a file or image shown in a sent message, to match the chips in ChatInput

### Sign-in and accounts

- [ ] **RecoveryCodes** — codes in a grid with Copy all, Download .txt and an "I've saved them" button
- [ ] **DownloadButton** — saves text as a file (a data URI on static pages, a blob when interactive)
- [ ] **Two-factor blocks** — set-up (QR code, key in groups of four, InputOTP to confirm, recovery codes) and the sign-in step, used by `init --auth Individual`

### Forms and input

- [ ] **Debounced search** — `DebounceMs` on `Input`, raising the change after typing stops
- [ ] **ColorPicker** — swatches and HEX/RGB input
- [ ] **Rating** — star rating input
- [ ] **SignaturePad** — draw-to-sign canvas

### Data and layout

- [ ] **DataTable server mode** — an `ItemsProvider`-style callback taking page, size, sort and filters, returning rows and a total
- [ ] **DataTable paging options** — `PageSizeOptions`, and a labelled rows-per-page select
- [ ] **DataTable CSV export** — walks every page, quotes cells, and guards against spreadsheet formulas
- [ ] **Filter bar block** — status, date range, search and Clear in one row that wraps on phones
- [ ] **InfiniteScroll** — load more on scroll
- [ ] **KanbanBoard** — drag-and-drop columns and cards
- [ ] **SortableList** — drag-and-drop reordering
- [ ] **Item** — a row with media, title, description and actions, for settings and lists (shadcn's `Item`)
- [ ] **BentoGrid** — cards of different sizes in one grid, for landing pages

### Media

- [ ] **VideoPlayer** — video playback with ShellUI controls
- [ ] **AudioPlayer** — audio playback with waveform-style progress
- [ ] **ImageGallery** — grid of images sharing one lightbox with next/previous
- [ ] **Barcode** — barcode display

### Charts ([ShellCharts](https://github.com/shellui-dev/shell-charts))

Charts are drawn in SVG by ShellCharts, a separate package; ShellUI's chart components move onto it once it's stable.

- [ ] **Rose chart** — a pie whose slices differ in radius (Nightingale), as a mode of the pie chart
- [ ] **Map chart** — world choropleth from public-domain Natural Earth shapes keyed by ISO country code, with a colour scale, tooltip, click and pan/zoom; its own package (`ShellCharts.Maps`) so other charts don't carry the map data

### Rich content

- [ ] **RichTextEditor** — WYSIWYG editor

## Roadmap maintenance

- Derive direct counts, names, categories, availability, and dependencies from `ComponentRegistry`.
- Move an idea into the implemented section only when it has a registered target and a working CLI installation path.
- Do not infer that a component is standalone from a prose list; use the dependency metadata described in [COMPONENT_DEPENDENCIES.md](COMPONENT_DEPENDENCIES.md).
- Keep future ideas explicitly unscheduled until a release owner assigns a scope and date.
