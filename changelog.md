# Changelog

## 0.9.305

- Calculator's operators are set apart in a darker grey, = is the default, in the accent, so Return answers, and the operator waiting for its second number stays checked until you type the next one.

## 0.9.304

- In the dark look, a checked button, such as Settings' chosen dock option, is light grey with dark text, so it stands out from the buttons beside it.

## 0.9.303

- Buttons' labels sit in the middle of the button, where they used to ride a little high.
- Calculator's project sets its operators apart in a darker grey, makes = the default, so Return answers, and darkens the operator that's waiting for its second number. Calculator shows them once its project is built into the system.

## 0.9.302

- The dock floats a little above the bottom of the screen, on a rounded shelf with a thin bright rim, and windows zoom to just above it.
- The dock, toasts, the notification history, and status panels lose the bright band across their top half; it's the menu bar's alone.
- Buttons' labels are heavier, so they stand out as Tiger's did.

## 0.9.301

- Return presses a window's default button, as it now does an alert's OK or Trust, unless you're typing in a text field or text area.
- Apps can name their default button with `default="true"`, drawn in the accent, and set a group of buttons apart with `tone="alternate"`, a darker grey in the light look and a lighter one in the dark.
- A checked button, such as a chosen option in Settings, goes dark with white text, in place of the accent ring.

## 0.9.300

- Buttons are gel: rounded pills, lit by a highlight across the top and glowing toward the bottom, clear in the light look and graphite in the dark, as Aqua's were. An alert's answering button stays the accent, and a button with its own color is gel in that color. A checked button is held down and ringed in the accent.
- Gel everywhere, sliders' and progress bars' rails and the traffic lights included, has the new highlight.

## 0.9.205

- Two new wallpapers, Airo and Venture: Amtrak's first Airo trainset near Alta, California, by George Luchs, and Caltrans' Venture cab car 9303 at Sacramento, by Nate Rider, both under CC0. About VentureOS and [Credits](Credits.md) credit them.

## 0.9.203

- Settings ▸ Appearance chooses the menu bar, Classic or Translucent, beside Scroll bars, and turns Reduce transparency on and off.

## 0.9.201

- Settings' project has the menu bar's choice, Classic or Translucent, beside Scroll bars, and a Reduce transparency toggle under them, in Appearance; Settings shows them once its project is built into the system. Its pictures of scroll bars are smaller, to fit side by side.

## 0.9.200

- Gel: an alert's answering button, such as OK or Trust, is the accent lit from above and glowing from below, with its label in the highlighted text; the other button stays plain. Sliders' and progress bars' filled rails and the traffic lights are gel too, in place of the gloss they had.

## 0.9.105

- The credits for the fonts and wallpapers have moved from the README to [Credits](Credits.md).

## 0.9.103

- The menu bar can be glass: `appearance --menubar translucent`, or `menubar = "translucent"` through `venture.setAppearance`, shows the wallpaper through it, blurred. Its text turns dark or light to read on what's behind, so over a dark wallpaper even the light look's bar is dark glass with white text. Reduce Transparency, or `--menubar classic`, keeps the opaque bar.

## 0.9.102

- The dock, toasts, the notification history, and status items' panels are glass: what's behind them shows through, blurred, under a tint and a bright band over their top half. A toast's tint thickens over a busy or bright backdrop until its text reads, so light toasts stay nearly white over all but light wallpapers.
- `appearance --transparency reduced`, or `transparency = "reduced"` through `venture.setAppearance`, draws them opaque on the window's own surface instead.

## 0.9.100

- `appearance.xml` keeps two new choices, `menubar` (`classic` or `translucent`) and `reduceTransparency`, which `appearance --menubar` and `--transparency` and `venture.setAppearance{ menubar, transparency }` set. Nothing draws with them yet. `appearance` prints both, so its lines are realigned.

## 0.8.504

- Pressing a status item that opens a menu or a panel, with vdb's `act` or an app test's `app:press`, now says why it can't, since a click opens those; use what's in them by name. A status item that's a button is pressed as before.

## 0.8.503

- Settings has a Startup pane: the apps that open with the desktop, Remove to take one off, and every other installed app to add.
- System Monitor has a sidebar, with a Processes pane listing each running app, how long it's run, and whether it's kept, and End to end one.
- vdb's `windows`, and `vdb mcp`'s `windows` tool, mark an app's status item `kind=statusItem`, and `act` presses, chooses from, and uses the panel of one by name.
- Roundhouse's Run and `--render` draw a status item as the menu bar shows it, with its menu or panel open.
- `venture.desktop.apps(true)` lists the apps out of the dock too, each saying whether it's `docked`.

## 0.8.502

- Apps can put status items in the menu bar, left of the bell: open a `.uix` whose root is `<StatusItem>`. One that holds nothing is a button; one with menus drops them down; one with controls opens a panel of them under it, which Escape, a click outside, or the item again closes. It belongs to its app, leaving the bar when the app ends, and `setTitle` changes its text.

## 0.8.501

- Apps can open with the desktop, after Files and the Dock, from the list in `/mnt/user/settings/startup.xml`. One that quits, is closed, or crashes stays ended; one that's missing or won't open is told in a toast. `venture.startupItems()` and `venture.setStartupItem(app, on)` read and change the list.
- An app can ask to open at startup with `venture.ui.askToOpenAtStartup`: VentureOS asks in an alert only you can answer.
- An app can stay out of the dock, with `dock="hidden"` in its `Info.xml` or `venture.ui.setShownInDock(false)`.

## 0.8.416

- Roundhouse designs sliders again: Insert ▸ Slider and the library add one, the inspector offers `minValue`, `maxValue`, and `step`, and the canvas draws it as VentureOS does.

## 0.8.415

- App tests move sliders with `app:slide(name, value)`, and `app:value` reads them.
- vdb's `act` slides a slider (`act 3 slide volume 40`), as does `vdb mcp`'s `act` tool, and a snapshot gives each slider's value.

## 0.8.414

- `<Slider>` is back, for choosing a value: drag its knob, click its track, or, once it's clicked, use the arrow keys, Home, and End. With `step`, it only lands on whole steps. Apps hear `changed` as it moves and `committed` when it's let go, and read and set it with `value` and `setValue`.
- Sliders and progress bars share a new rail: thin and round-ended, sunk into the window, filled in the accent with Tiger's gloss.

## 0.8.410

- vdb says so in a toast when it installs an app, and when a computer connects for the first time since VentureOS started.
- vdb's `notifications` command, and `vdb mcp`'s `notifications` tool, list the notification history, so an agent can see what was posted.

## 0.8.409

- A bell beside the clock opens the notification history, with a dot beside it while something arrived that you haven't seen. So does VentureOS ▸ Notifications (Ctrl+Shift+N).
- The history is a column of cards down the right edge: each app's notifications stacked, newest on top, with how many more are under it; click a stack to see them all, and again to fold it. Clear All empties it. It scrolls when there's more than fits, and Escape or a click outside closes it. While it's open, no toasts show; what arrives goes into it.

## 0.8.408

- `vdb mcp` says goodbye when its agent goes, so VentureOS takes the next computer at once rather than calling itself busy for up to 30 seconds.

## 0.8.407

- Toasts: notifications slide into the top-right corner, under the menu bar, three at most, newest on top, and slide out after 5 seconds; a click dismisses one. Each shows its app's icon and name, how long ago it came, and up to three lines of text.
- An app that crashed, or didn't start, says so in a toast rather than an alert to dismiss.

## 0.8.406

- `venture.ui.toast(text)` posts a notification: from an app, with its name and icon; from any other script, from VentureOS. They're kept in a history until restart, and printed while the desktop is hidden. They don't show on the desktop yet; toasts and the history arrive in the next builds.

## 0.8.404

- vdb's `install.sh` builds every time, incrementally, so it never installs a stale vdb, and `--rebuild` cleans the build first. It runs from any folder, stops at the first failure, and says when `~/.local/bin` isn't on your `PATH`.

## 0.8.403

- `vdb mcp`: an MCP server, on standard input and output, through which an agent lists VentureOS's app windows, reads their controls, presses, types, submits, and chooses by name, presses keys, takes screenshots, and installs and opens apps. Add it to an agent as a stdio server. It connects when a tool first needs VentureOS, and again once the connection has gone quiet.
- `vdb identity --lua` adds `venture.startDesktop()`, so your builds boot straight to the desktop, where vdb is heard.

## 0.8.402

- `venture.startDesktop()`, in `init.lua` or a developer's `developer.local.lua`, opens the desktop when boot finishes, in place of the prompt; leaving it lands at the prompt. Add it to your `developer.local.lua` to boot straight to the desktop.
- vdb's `ui` feature: a trusted computer can list app windows, read their controls, press, type, submit, and choose by name, press keys, and take screenshots. Panels and VentureOS's own windows, such as the Trust alert, stay out of reach. The `vdb` tool learns to use it next.

## 0.8.309

- Settings is redesigned around grids, after macOS's Appearance. Style shows pictures of Auto, Light, and Dark, with Auto's times only while it's chosen; the accent colors are circles, the chosen one named under it, with a custom color that opens the `#RRGGBB` field; Scroll bars shows pictures of Classic and Automatic. Wallpaper shows every wallpaper, the sky first, not only five. The window is larger, and resizable.

## 0.8.308

- `venture.wallpapers()` gives each picture's path as the script sees it, so an app run in Roundhouse or tested by airo can show the wallpapers.
- `Roundhouse --render` takes `--scrollbars classic` or `automatic`, showing automatic bars as they look just after scrolling.
- Settings' project is redesigned around grids: pictures of each style and kind of scroll bar, the accent colors as circles with a custom one, and every wallpaper. It reaches the system in the next build.

## 0.8.307

- Wallpapers are plain pictures: `Earthset.png` and `Charger.png` in `/mnt/system/wallpaper`, each named by its file. A chosen wallpaper keeps its name, so a saved look still shows it. The `.wallpaper` bundle, its thumbnail, and its light and dark pictures are gone, and Roundhouse no longer opens one.
- `venture.wallpapers()` gives each wallpaper's `name`, `title`, and `path`, its picture; a grid scales it down, so there's no thumbnail.

## 0.8.306

- Roundhouse designs grids: Insert ▸ Grid adds one, Insert ▸ Grid Item adds an item to the selected grid, and the outline shows each grid's items inside it. Move Into and Move Out only offer what VentureOS reads: an item into a grid, and never out of one.

## 0.8.305

- Interfaces can hold a `<Grid>`: pictures, colors, or plain tiles of one size, in rows that wrap and scroll, one of them chosen. A grid lists its `<Item>`s, or an app fills it with `window:setItems`, pictures by path included, and a click reports the item's index and name (`event.item`). See [the spec](docs/uiscript/README.md#grid).
- App tests choose a grid's item with `app:choose`, by its title or name, and read them with `app:rows` and `app:chosen`.

## 0.8.304

- `appearance --scrollbars classic` or `automatic` chooses the scroll bars, and `appearance` shows which is chosen. Scripts read and set it as `scrollbars` in `venture.appearance()` and `venture.setAppearance{}`.
- An automatic scroll bar shows whenever its list or text scrolls, as when Terminal's output moves along, not only with the wheel.
- Settings' project has a Scroll bars choice in Appearance, Classic or Automatic; it reaches the shipped Settings when the project is built into the system.

## 0.8.303

- TextEdit and Terminal scroll with their own scroll bars, and their text runs to the window's edge where their sliders were.
- Interfaces no longer have `<Slider>`, or buttons that scroll a list (`scrolls` and `direction`): lists and text areas scroll by themselves. An interface that still has one won't open, and says what to change. A level to show is a `<ProgressBar>`.
- App tests lose `app:slide`, and a text area's `changed` event no longer carries a `value`.

## 0.8.302

- The sidebar's scroll bar is always the thin one that shows while it scrolls, whichever style is chosen, so the sidebar's rows keep its full width.

## 0.8.301

- Lists, text areas, and the sidebar's rows show a scroll bar once what they hold doesn't fit, as Aqua's did: a thumb in the accent to drag, the track to page, and an up arrow at the top and a down arrow at the bottom, which repeat while held. Text wraps short of the bar. A list or text area an app scrolls with its own slider keeps it, for now.

## 0.8.210

- A text field's `alignment` works too: its text sits left, centred, or right while it fits, with its caret, selection, and placeholder. Text too long for the field fills it and scrolls, as before.
- A resizable window with a sidebar on the right keeps the same grip in its bottom-right corner as every other window.

## 0.8.209

- A text area's `alignment` works: each line sits left, centred, or right, with its caret and selection, so About VentureOS's credits are centred.
- The Earthset wallpaper is credited, in About VentureOS's credits and the README: NASA's photo from Artemis II, in the public domain.

## 0.8.208

- Roundhouse designs inside a sidebar: with the sidebar, or something in it, selected, Insert adds a control or picture there, centred in it. Move Into (Tab in the outline) takes a control into the sidebar before it, and Move Out takes it back. The outline nests what the sidebar holds, and a sidebar on the right resizes from its left edge, where it meets the content.

## 0.8.207

- A sidebar can hold controls and pictures of its own in place of rows, such as a radio's cover, title, Stop button, and volume beside its stations. They're placed from the sidebar's corner, on either edge, and stay with it when the window resizes. See [the spec](docs/uiscript/README.md#a-sidebar-that-holds-controls).

## 0.8.206

- A sidebar can run down a window's right, with `edge="right"` on `<Sidebar>`, as Shortwave's player does. The traffic lights stay on the left, and the title and toolbar span only the content. Roundhouse's inspector offers the choice, and its designer selects the sidebar where it's drawn.

## 0.8.205

- About VentureOS has a window of its own, after Mojave's About This Mac: a sidebar with About, which shows what it always did, and Credits. The credits are in `/mnt/system/credits.txt`. Every app's About is unchanged.

## 0.8.204

- A pane can hold pictures: a `<Visual>` inside a `<Pane>` shows only while that pane is selected. Its `<Image>` stays at the top of the document with the other resources. See [the spec](docs/uiscript/README.md#panes).
- Roundhouse's Insert ▸ Picture adds a picture to the window, or to the pane on show, along with the `<Image>` it uses. Move Into now puts a picture into the pane before it instead of refusing.

## 0.8.202

- System Monitor's bundle is now `System Monitor.app`, named after the app, so `airo build --replace` updates it instead of adding a second copy beside it.

## 0.8.201

- Closing or minimizing a window gives the one behind it back its text field, caret and all, as clicking it would. Before, typing went nowhere until you clicked the field again.

## 0.8.114

- Alerts and Quick Look follow dark mode: their text sits on the window's own background instead of a light box.
- Quick Look's labels (Folder, 4 items, 3 bytes) and vdb's Trust This Computer? question come from the desktop's table, `_101_desktop.cst`, with the rest of its words.

## 0.8.113

- The app guide is now [the tutorials](docs/tutorial/README.md): a command-line app, a desktop app that builds on it, and troubleshooting. Roundhouse's new apps and the `venture.cst` and `venture.ui.open` errors point to them.

## 0.8.112

- Roundhouse's and airo's messages stop at what happened. A file that isn't text says `notes.bin isn't text.`, Run and Test without `rootfs/` say just that, and a project without an app says `Counter.rproj has no app yet; add one with New App.`
- Run on VentureOS, when nothing answers, says what VentureOS needs (`./run.sh --vdb`, the desktop open, developer mode on) rather than asking.

## 0.8.111

- `open` with an unknown app says `"apps" lists them.`, as the shell does for commands, and a folder without `Contents/Info.xml` says just that.
- A kept app that didn't start says `Trying again in 4 seconds.`
- An app or interface written for a newer VentureOS says which version or feature it needs, without adding that it needs a newer VentureOS.

## 0.8.110

- An unknown command says `"nope" isn't a command. "help" lists them.`, and boot's messages stop at what happened: `No network device found.`, without "skipping network setup" or "The shell still works."

## 0.8.108

- The boot banner no longer ends with an exclamation mark: `VentureOS 0.8.108 (Build …) booted successfully.`
- A crashed app's message stops at the reason: `Dice crashed: its code failed 3 times within a minute.`

## 0.8.107

- Windows no longer repeat the app's name in their title bar, since the menu bar already shows it. A window shows a title only when its app gives one, such as TextEdit's document or Files' folder. Calculator, Notes, Terminal, and System Monitor now have blank title bars. A subtitle on a blank bar takes the title's place. Alerts and About windows keep their titles.
- For apps: `window:setTitle(nil)` blanks the title bar again, and in app tests `app:title()` gives `nil` for a blank bar.

## 0.8.105

- The app guide's Test your app step puts an app's tests in a Roundhouse Project, written in Lua, and runs them with Run ▸ Test or `airo test`, in place of copying a C# test from VentureOS's own.

## 0.8.104

- Roundhouse's Run ▸ Test (Ctrl+U) runs the open project's tests against its app as you've edited it, saved or not, and lists each result in the Log tab, with the counts in the status line. Roundhouse stays usable while they run, and closing the project stops them.

## 0.8.103

- The built-in apps have Roundhouse Projects, in `projects/`, each with its own tests: `airo test projects/Settings.rproj` runs Settings'. Change an app's design there, and only its own tests have a say. A project ships when it's built into `rootfs/` with `airo build`.
- App tests can type into text areas, choose a row by its text, press menu and toolbar items, use the title bar's field, open a new window or a file, run shell commands, let timers run with `app:wait`, and write files first. See [Testing an app](docs/airo/testing.md).

## 0.8.102

- Apps can have tests: Lua files in a Roundhouse Project's `Tests/` folder, which press buttons, type in fields, choose rows, and check what the app's windows say, as a person would. `airo test Settings.rproj` runs each test on a fresh VentureOS with the project's app in it, prints a line a test and the counts, and exits with 1 when any failed. An error in the app fails the test even if nothing checked for it. See [Testing an app](docs/airo/testing.md).

## 0.8.101

- airo, VentureOS's build tool: `airo build Dice.rproj --output rootfs/user/apps` builds a Roundhouse Project's app into a `.app`, checked as VentureOS reads apps, and prints where it went. `--replace` replaces one that's there; without it, airo leaves it and says so. Roundhouse's Run and Export build apps the same way.

## 0.8.100

- VentureOS 0.8 begins. It has no code name yet.

## 0.7.712

- VentureOS 0.7, Seto, is released. See [the release notes](docs/releases/0.7.md).

## 0.7.709

- New Defaults:
    - Charger wallpaper
    - -5 time zone
    - Style (dark/light) is set to Auto
- System's About window looses the redundant "Okay" button
- Wallpapers moves to its own section
- File's new Home bookmark is now ``/mnt/user``

## 0.7.708

- `lua` gets the rest of the line exactly as typed, so `lua print("hello world")` and `lua venture.setAppearance({wallpaper="Charger"})` work as written; before, the shell took the double quotes away. `lua "code"` still works.

## 0.7.707

- Roundhouse's outline is a tree: what's in a menu or pane is indented under it, and a menu or pane can be folded with Left or a double-click, and opened again with Right or another double-click.
- Edit ▸ Move Into puts the selection in the menu or pane just before it, and Move Out takes it back out; in the outline, Tab and Shift+Tab do the same. A control moved into a pane stops naming it with `pane`.

## 0.7.706

- A `<Pane>` in an interface can hold its controls, rather than each naming its pane with `pane`; both forms work. Settings and every app's menus are now written the nested way.
- Roundhouse adds a control inside the pane on show, and a menu item inside its menu, unless the document names them from outside; moving a control forward or back stays within its pane.
- A new wallpaper, Charger: Amtrak 315 with the southbound Crescent at New Orleans. Choose it in Settings ▸ Appearance.

## 0.7.705

- Submenus open in the menu bar: rest the pointer on one, or use the right arrow, Enter, or its letter, and it opens beside its menu. Left or Esc closes it. Moving the pointer across toward an open submenu keeps it open.
- Notes has Note ▸ Sort By: Order Added, Newest First, and A to Z. It changes only the order the list shows; `notes.txt` and the `note` command keep the order notes were added in.
- A menu opened from the keyboard keeps its highlighted item while the pointer rests elsewhere.

## 0.7.704

- A `<Menu>` in an interface can hold its items and separators, rather than each naming its menu with `menu`; both forms work. A `<Menu>` inside another is a submenu: VentureOS reads it, but the menu bar shows its entry dimmed until a later update opens submenus.
- Roundhouse adds a menu item inside a menu that holds its items, and a duplicated item stays in its menu.

## 0.7.703

- Roundhouse's welcome window has the same blue-to-teal title bar as the main window, with VentureOS's window buttons, in place of the system's title bar over a bar of its own.

## 0.7.702

- An interface with an element inside another, such as a nested menu, now says which element can't be inside which, and opens in Roundhouse for text editing; VentureOS reads nested menus later in 0.7.7xx.

## 0.7.700

- Interfaces no longer need `requires` to use menus, a sidebar, a shelf, or panes; they're ordinary parts of UIScript now. Documents that still name them read as before. Roundhouse's designer stops adding `requires` when you add one.
- The UIScript spec now lives in VentureOS, in `docs/uiscript/`, and Hudini reads a subset of it.

## 0.7.604

- Roundhouse opens on a welcome window when you start it with nothing named: New Interface…, New App…, New Project…, and Open… on the left, your recent projects, apps, and interfaces on the right, and a status bar that says what each one does. Double-click a recent item to open it; one that's gone is dimmed, and right-clicking or Delete takes it off the list. Uncheck "Show at startup" to start on the main window instead.
- File ▸ Close (Ctrl+W) closes what's open and brings the welcome window back; File ▸ Welcome to Roundhouse shows it any time.
- Open… opens a project or an app when you choose its `Project.xml` or `Info.xml`.

## 0.7.603

- Roundhouse's File ▸ New ▸ New Interface (Ctrl+Alt+N) opens a blank interface in the designer at once, so you can start drawing before deciding anything else. The first time you save it, Roundhouse asks where it goes: into the open project's app or its interfaces, into a new project, or as a file of its own. Its images and strings show once it's saved.
- Leaving an untitled interface with changes, or quitting, asks first. Run in Simulation runs it as a window of its own.

## 0.7.602

- Roundhouse has projects: a `.rproj` folder holds an app (in `App/`) and its interfaces (in `Interfaces/`) while you work on them, so a work-in-progress `.app` no longer sits in your Documents. Roundhouse makes the `.app` only to run it, and File ▸ Export… writes it where you choose, such as `rootfs/user/apps/`.
- File ▸ New has New App, which makes a project with its app (or adds the app to the open project), and New Project, which makes an empty one.
- Opening an `.app` outside VentureOS's `rootfs/` offers to make a project from it; File ▸ Open as Project… does the same. The `.app` is left as it was.
- The Run button is a drop-down of Run in Simulation (Ctrl+R) and Run on VentureOS (Ctrl+Alt+R), which also runs a project's app.
- Roundhouse remembers the projects, apps, and interfaces you open, for the welcome window to come.

## 0.7.504

- Roundhouse highlights string tables (`.cst`): keys, values, placeholders such as `%d`, references, and comments each in their own color.
- It checks a table as VentureOS reads it when you open it and as you type: anything wrong, such as a repeated key or a reference to text that isn't there, shows in the status line and the Log, and so does a name no document finds.
- The designer shows a table's unsaved edits when you go back to the interface that uses it.

## 0.7.503

- Apps can show their own text from Lua: `venture.cst.get(table, key)` gives a string from the app's tables or the shared ones, `venture.cst.format(table, key, ...)` fills in its placeholders, such as `%d items`, and `window:string(name, ...)` does the same for a `<String>` a window's document names. Each gives `nil` and why when there's no text.
- Files' item count, such as "3 items", now comes from its string table.

## 0.7.502

- A value in a string table can refer to another table's text, as The Sims Online's do (`U+0002<cst><cst_id>…</cst_id><string_id>…</string_id></cst>`), and VentureOS shows that text, with any arguments the reference gives filling its placeholders. A reference to a missing string, or to another reference, is reported and shows as missing.

## 0.7.501

- A `<Panel>` can have a smallest size, `minWidth` and `minHeight`, as a window can, now that Hudini's UIScript has panels in its core. Before, VentureOS ignored them.

## 0.7.500

- Apps can use VentureOS's shared words: tables numbered 100 and up come from `/mnt/system/strings`, beside an app's own tables, which are numbered below 100. Table 100 holds OK, Cancel, Save, Don't Save, Open, Close, and Delete, so `<String table="100" index="1"/>` reads "OK".
- An app's table numbered 100 or more is now reported and skipped, since that range belongs to the shared tables.

## 0.7.411

- Apps' string tables (`_<id>_<name>.cst`) are read to the full CST specification, by CST.NET: a key on the line above its value, and numbered keys such as `3.label`, now find their text, where before they were reported and skipped.

## 0.7.409

- Roundhouse can run the app you're editing on VentureOS itself: Run ▸ Run on VentureOS (Ctrl+Alt+R) sends it, unsaved edits included, to a VentureOS running under `./run.sh --vdb`, opens it, and shows what it prints in a window until you stop. VentureOS trusts it as the same computer as the vdb tool.

## 0.7.406

- vdb's connections are encrypted: everything after hello is sealed with ChaCha20-Poly1305, with keys made from your computer's identity, so what's sent can't be read or changed on the way. VentureOS knows your computer by its key ID, a hash of the identity, which the Trust alert now shows.
- Your identity crosses the network once, when you choose Trust; trusting it ahead of time in `developer.local.lua` means it never does.
- Breaking: vdb tools and VentureOS builds from before this can't talk to these. Rebuild the tool with `swift build` in `tools/vdb`.

## 0.7.404

- Apps can declare a sidebar's panes in their `.uix`: `requires="sidebar panes"`, a `<Pane name="…" title="…"/>` for each row, and `pane="…"` on each control. The sidebar shows the panes and only the chosen pane's controls, with no Lua.
- Settings is written this way, and looks and works as before.
- Roundhouse's designer draws a sidebar's rows and one pane at a time, where it drew every pane's controls on top of each other. Clicking a pane's row on the canvas, or choosing anything in a pane, shows that pane, and a control added from the library goes into it.

## 0.7.403

- Breaking, for apps that write their own panels: a panel is now `<Panel width="…" height="…" edge="top|bottom">` in place of `<Window role="panel" edge="…">`, which is read as an ordinary window now. The dock and the menu bar use it, and look and work as before.
- Roundhouse's designer resizes a panel by its handles, as it does a window.

## 0.7.402

- Updated to Cosmos 3.0.99.

## 0.7.304

- The dock can hide: Settings ▸ Dock offers Always visible, as before; Hide automatically, which slides it away until the pointer reaches the bottom of the screen; and Hide when a window covers it. A hidden dock lets windows zoom to the bottom of the screen. The choice is saved with the look.
- Scripts can read and set it as `dock` in `venture.appearance()` and `venture.setAppearance{ dock = "always" }`, `"autohide"`, or `"dodge"`.

## 0.7.303

- The menu bar is Files' top panel: it's there while Files runs, which VentureOS sees to, and it looks and works as before, menus, shortcuts, and Alt with a letter included. If Files stops, the bar is back as soon as Files is.
- Only one top panel can be open, the menu bar's; an app opening another is told why.

## 0.7.302

- The dock is an app, Dock, which VentureOS keeps running: it shows the same apps and windows, but as a panel, so zoomed and new windows now stop above it instead of running underneath. If it stops, it's back at once, and `ps` lists it.
- Apps with the `system` scope can do what the dock does with `venture.desktop`: list the apps (`apps()`), open one as the dock does (`open(path)`), list and bring back minimized windows (`minimized()`, `restore(id)`), and hear when any of that changes (`onChange`).

## 0.7.301

- Apps can open panels: a window whose `.uix` says `role="panel"` and `edge="bottom"` or `"top"` is pinned to that edge, with no title bar, above every other window, and never takes the keyboard. New windows open between the panels, and zoom fills the space between them.
- A `<Shelf>` (with `requires="shelf"`) shows a row of icons, as the dock does; an app fills it with `window:setItems`, each item a `title`, an `icon`, `open`, `group`, and `window`, and hears which was clicked.
- Roundhouse's library has a shelf, and its designer shows a panel as designed, with sample icons on an empty shelf.

## 0.7.204

- `ps` lists the running apps: each one's ID, how long it has run, and whether VentureOS keeps it running. `kill` ends one by its ID, name, or identifier, such as `kill 3` or `kill calculator`; an app VentureOS keeps, such as Files, starts again, and it says so.
- Scripts can do the same with `venture.processes()` and `venture.kill(target)`, under the `system` scope.

## 0.7.203

- An app whose code keeps failing, three times within a minute, is closed, and the desktop says it crashed, in front of the errors that led to it. An app that fails now and then carries on, as before.
- Files comes back at once when it's closed or crashes, and if it can't start, VentureOS keeps trying, waiting longer each time, as before.

## 0.7.105

- `vdb`, in `tools/vdb`, sends an app from your computer to a running VentureOS: `vdb install Dice.app --launch` installs and opens it, and `--for 5` or `--follow` prints what it prints. It never asks anything, exits with 1 and VentureOS's reason when something's refused, and `vdb identity --lua` prints the lines that make your own builds trust your computer. See [its README](tools/vdb/README.md).
- The desktop opens without a Files window: Files starts for the menu bar, and its dock icon or New Window opens one.
- vdb says which folders it looked in when it can't find an app to open.

## 0.7.104

- Developer mode, for vdb: Settings ▸ Developer turns it on, and while the desktop runs, VentureOS listens on port 28455 for a computer sending an app. An app sent is checked as apps are at boot, installed in `/mnt/user/apps`, and opened, replacing an open copy, and what it prints goes back to the computer. A computer VentureOS doesn't know is asked about first, with Trust and Deny. Developer mode and trust last until VentureOS restarts.
- Scripts can turn developer mode on and off, trust a computer, and check it with `venture.developer.enable()`, `disable()`, `trust(identity)`, and `status()`, under the `system` scope.
- `init.lua` runs `developer.local.lua` beside it when a build has one, to turn developer mode on at every boot; it's git-ignored, so only your own builds have it.
- `./run.sh --vdb` forwards vdb's port into QEMU.

## 0.6.505

- VentureOS 0.6, Izumo, is released. See [the release notes](docs/releases/0.6.md).

## 0.6.504

- Opening another bundle while one is open in the designer no longer crashes Roundhouse.
- Leaving a bundle with unsaved edits, by opening another, making a new app, or closing Roundhouse, asks first: Save All, Don't Save, or Cancel.
- A bundle's `Info.xml` shows its form above its XML, in the same Text tab an interface's XML is in; each follows the other, and Undo takes back a change made in the form. An `Info.xml` VentureOS can't read shows why in the form's place, over its text to fix. Edit as Text is gone, since the text is always there.
- A Log tab beside Text shows what Roundhouse did and what VentureOS's apps printed in Run, and Roundhouse keeps the same log in a file. An error nothing caught is logged and reported in the status line instead of closing Roundhouse.

## 0.6.503

- Roundhouse's File ▸ New App (Ctrl+N) makes a window app to start from: give it a name, an identifier (suggested from the name), and a place, and it opens in the designer, ready for Run. Its button counts its presses. A name or identifier VentureOS wouldn't take is explained in the dialog, and nothing is made.

## 0.6.502

- Roundhouse shows a bundle's `Info.xml` as a form: name, identifier, version, and description; check boxes for the scopes an app needs; and its main script and icon, chosen from the bundle's own files, with the icon shown as VentureOS's dock shows it. A value VentureOS wouldn't accept, such as an identifier that isn't reverse-DNS, says why under its field, and every change edits only that attribute in the file.
- Edit as Text (or View ▸ Info.xml as Text) shows the file as text instead; an `Info.xml` VentureOS can't read opens as text with the reason.

## 0.6.501

- Roundhouse edits a bundle's other files: Lua in an editor with highlighting, other text as plain text, and pictures shown as they are. A file that isn't text says so.
- Files with unsaved edits are marked ● in the list. File ▸ Save (Ctrl+S) saves the file shown, and Save All (Ctrl+Shift+S) every file with edits.
- Run runs every unsaved edit of the bundle, not only the interface's. Undo and Redo work in whichever editor is showing.

## 0.6.500

- Roundhouse opens a whole bundle, such as an app: open its folder (File ▸ Open Bundle…, Ctrl+Shift+O) or any file in it. Its files are listed over the outline, and choosing one shows it: an interface in the designer. Edits stay while you move between files, until they're saved.
- Run runs the bundle's app from whichever of its files is open.

## 0.6.403

- Roundhouse's designer shows a document's menus above its window, in VentureOS's menu bar, as Xcode shows an app's: the app's name in bold, then its menus. Click a menu to open it and select it, and click an item to select that; Escape or a click elsewhere closes it. A document without menus shows no bar.

## 0.6.402

- Roundhouse's Run runs VentureOS: its desktop in a window beside the designer, at 1024x768, with the menu bar, the dock, Files, and the system's and user's apps, with the app being designed open as it's edited, saved or not. A document outside an app opens as a window of its own.
- Run ▸ Restart (Ctrl+Shift+R) starts a fresh run; Run ▸ Stop (Ctrl+.), closing the window, Return to Shell, or closing the designer ends it. Each run starts from a fresh copy of VentureOS's files, and nothing it changes outlasts it.
- Settings in a run changes the run's look, not the designer's, and the designer's Dark and accent don't change the run.

## 0.6.400

- Roundhouse's bar shows the document and its app on one line, such as `main.uix — Calculator.app`.
- Run ▸ Run (▶ Run, Ctrl+R) opens the window VentureOS will run in, beside the designer. For now it only prepares a fresh copy of VentureOS's files, which goes when the window closes.

## 0.6.308

- Roundhouse comes as packages that need nothing installed: an AppImage and a `.tar.gz` for Linux, a zip for Windows, and `Roundhouse.app` for macOS, Apple silicon and Intel, built by the scripts in `packaging/`.
- Roundhouse has an icon, a placeholder until its own art arrives.

## 0.6.307

- Roundhouse's designer edits the rest of a window: click the title bar to select the window, and drag its right or bottom edge to resize it; click a toolbar item, the title field, or the sidebar to select it, and drag the sidebar's edge to set its width.
- Insert (and Add ▾) also adds a toolbar item, a title field, a menu, a menu item, a menu separator, or a sidebar. A menu or sidebar adds `requires="menus"` or `"sidebar"` for you; a menu item joins the selected menu. Forward and Backward move toolbar items along the bar.

## 0.6.306

- The document's name and its app in Roundhouse's bar are no longer cut off at the bottom.

## 0.6.305

- Roundhouse's bar is laid out like a VentureOS window's title bar: red, orange, and green buttons to close, minimize, and zoom at the left, then ☰, Add, Undo, and Redo; the document's name centred with its app, such as Calculator.app, under it; and 2× and Text at the right.
- On KDE and other Linux desktops, the bar replaces the window manager's title bar instead of sitting under it.

## 0.6.304

- Roundhouse has menus: File, Edit, Insert, Arrange, and View, with their shortcuts. On KDE and macOS they appear in the desktop's global menu bar; elsewhere, the ☰ button opens them.
- A new look, as a desktop IDE has: a blue-to-teal bar across the top, which is also the window's title bar where the desktop allows, with Add, Undo, Redo, 2×, and Text on it; compact panes headed OUTLINE and INSPECTOR; and a status bar showing the caret's line and column. Dark and the accent moved to the View menu, and Duplicate, Delete, Forward, and Backward to Edit and Arrange.

## 0.6.303

- Roundhouse's library: Add ▾ puts a text, button, text field, text area, list, slider, progress bar, or region in the middle of the window, in front, named after its kind, and selects it.
- Duplicate (Ctrl+D) copies the selection just in front of it, set off a little; Delete removes it with the comment above it; Forward (Ctrl+]) and Backward (Ctrl+[) move a control in front of or behind its neighbour. The shortcuts work while the canvas or outline has focus, so they don't get in the way of typing. Anything VentureOS wouldn't read, such as deleting the window, is refused with the reason.

## 0.6.302

- Roundhouse's outline lists every element of the document in order, and selecting one there selects it on the canvas, and back. Styles, strings, and menus, which aren't drawn, are selected here.
- The inspector shows every attribute the selected element can have, grouped into Identity, Frame, Text, Appearance, and Behaviour, with attributes VentureOS doesn't read under Other. Type a value and press Enter, or leave the field; empty it to remove the attribute. A value VentureOS wouldn't accept is explained under its field and changes nothing, and Escape puts the field back.

## 0.6.301

- Roundhouse's designer: click a control on the canvas to select it, drag it to move it, and drag its handles to resize it. The arrow keys move it a pixel at a time, or eight with Shift. Each drag is one change, which Undo takes back, and the text follows it. Clicking the window's background selects the window.
- View the canvas at 100% or 200%.

## 0.6.300

- Roundhouse's window makes room for the designer: an outline on the left, an inspector on the right, and the canvas over the text, which the Text button hides and shows again.

## 0.6.203

- Roundhouse saves a `.uix` exactly as it was opened when you haven't changed it, byte order mark and line endings included, and keeps everything you didn't change when you have.
- When VentureOS can't read a document, Roundhouse's status line also says that only its text can be edited until it can.

## 0.6.103

- Roundhouse opens a `.uix` (`Roundhouse document.uix`, or Open… with Ctrl+O) and shows its text, highlighted, beside the window VentureOS would draw. The window redraws a moment after you stop typing. Text VentureOS wouldn't read keeps the last drawing, and the status line names the line that's wrong. Switch Dark and the accent to see either look, and Save (Ctrl+S) writes the text back.

## 0.6.102

- Roundhouse: `Roundhouse --render document.uix picture.png` draws a `.uix` as VentureOS shows it, in a window over the sky, into a PNG file, in light or `--dark` and with any `--accent`.

## 0.6.100

- Apps open windows without listing `ui` in `needs`. An app or script that still lists it works as before.
- Any script, not just an app, can show a message with `venture.ui.alert(message, title)`, Quick Look a file with `venture.ui.preview(path)`, and open an app with `venture.ui.launch(app, file)`. Without the desktop on the screen, an alert is printed.

## 0.5.506

- VentureOS 0.5, Cassiopeia, is released. See [the release notes](docs/releases/0.5.md).

## 0.5.505

- Automatic dark mode: choose Auto in Settings ▸ Appearance ▸ Style, and the desktop is dark from 7 PM until 7 AM, by the clock, switching on the minute. Change the times beside it, or with `appearance auto --from 20:00 --until 06:30`.

## 0.5.504

- Choose the wallpaper in Settings ▸ Appearance ▸ Wallpaper, from thumbnails: the sky, which follows the accent, or Earthset. The desktop changes at once.
- Scripts: `venture.wallpapers()` lists the wallpapers, and `venture.setAppearance{ wallpaper = "sky" }` chooses one.

## 0.5.502

- Apps: buttons with an `image` show it, ringed in the accent while checked, and `window:setImage(name, path)` changes a picture while the app runs.

## 0.5.501

- Windows have rounded corners, all four, and rounded shadows. Settings ▸ Appearance ▸ Window corners switches them to square.

## 0.5.500

- Scripts: `venture.appearance()` also gives `dark` (whether the look showing is dark), `corners`, `wallpaper`, `darkFrom`, and `darkUntil`, and its `mode` can be `auto`; `venture.setAppearance{ ... }` changes any of them. VentureOS doesn't use the new ones yet.
- Wallpapers are bundles, such as `Earthset.wallpaper`, and can carry a light and a dark picture.

## 0.5.403

- Settings has a sidebar with two panes, Appearance and Clock, as GNOME Settings does, and opens on Appearance.
- In Settings' Clock pane, type only the offset after the "UTC" label, such as `-05:00` or `5:30`.
- An offset without a sign is ahead of UTC, so `clock 5:30` sets UTC+05:30.

## 0.5.402

- Sidebars mark the selected row, and the one under the pointer, with a rounded shade, as Nautilus does.
- Files sets System apart from Home, User, and Apps with a faint line.
- Apps: a sidebar's rows can have icons, drawn in the text's color, and be split into groups, with tables in `window:setItems`, such as `{ text = "Home", icon = "homeIcon" }` and `{ separator = true }`.

## 0.5.300

- Title bars are 30 pixels tall, from 28, which leaves more room to grab and drag a window.
- The desktop takes GNOME's colors: neutral windows, sidebars, and menus in light and dark, with faint lines, and a neutral menu bar. Only the accent carries color.
- Settings offers GNOME's nine accent colors, from Blue, the new standard, to Slate. An accent you chose before still works, shown as Custom.
- Title bars are flat and blend with the window, with a faint line under them and beside the sidebar, as GNOME's do.
- Resizable windows have a green zoom button: it fills the screen below the menu bar, and a second click puts the window back.
- Files shows how many items a folder has under its address.
- Toolbar items are flat, as GNOME's are, shaded only while the pointer's over one or it's pressed.
- Apps: a subtitle under the window's title, with `subtitle` on `<Window>` or `window:setSubtitle(text)`; the bar grows taller for it.
- Apps: toolbar items can sit at the start of the bar (`placement="start"`), and show an icon (`image`) drawn in the text's color, so it follows light and dark, with the item's title as hover text.
- Apps: images in an app's `.uix` files show, from PNG files beside them, such as `<Image name="logo" path="images/logo.png"/>` shown with a `<Visual>`.

## 0.5.201

- The menu bar shows the time on its right, as Tiger did: `Tue 3:45 PM`.
- Set how far your clock is from UTC in Settings ▸ Clock, or with the new `clock` command (`clock -05:00`); the choice is saved. There's no daylight saving, so change it when the clocks change.
- Commands take values that start with a dash and a digit, such as `-05:00`, as arguments rather than options.
- Scripts: `venture.time()` and `venture.setUtcOffset(offset)`, with `system` in `-- Needs:`.

## 0.5.200

- The VentureOS menu shows VentureOS's icon in place of its name, as Tiger showed the Apple, and takes less room. Open, it turns white.
- About VentureOS shows the icon too.
- The menu bar has Tiger's gloss: a bright band over its top half and a sheen along its top edge, in light and dark.
- Icons smoothed against `#00FF01` come out clean: their edges keep the shape's color, partly clear, with no green fringe. Files and Terminal now have shapes of their own.

## 0.5.100

- The desktop has a wallpaper: Earthset, the Earth setting behind the Moon.
- Apps show their icons in the dock and in their About window. Files, Terminal, Notes, and TextEdit have icons; other apps keep their colored tile.
- Icons with a full background are rounded to a tile, as the letter tiles are. An icon can have a shape of its own, such as a folder, by painting what should be clear in exactly `#00FF01`; it gets a soft shadow.
- Apps: `icon` in `Info.xml` names a PNG inside the bundle, drawn at 48 pixels in the dock and 64 in About.

## 0.4.500

- VentureOS 0.4, Pere Marquette, is released. See [the release notes](docs/releases/0.4.md).
- Undo (Ctrl+Z) and Redo (Ctrl+Shift+Z) in the Edit menu, for any text field, text area, or window address. Typing comes back a word at a time; a paste or cut, one at a time.

## 0.4.401

- New commands: `resolve example.com` looks up a host name's address, and `ping 10.0.2.2` sends echo requests and shows how long each reply took (`-c` sets how many, up to 20).
- `net` shows the DNS server the network gave.
- Scripts: `venture.resolve(name)` and `venture.ping(address)`, with `network` in `-- Needs:`.

## 0.4.400

- File, Edit, and Help are always in the menu bar, whatever's open. Items that can't do anything at the moment are dimmed, such as Copy with no text selected.

## 0.4.300

- Every app has Cut (Ctrl+X), Copy (Ctrl+C), Paste (Ctrl+V), and Select All (Ctrl+A) in its Edit menu while you're typing in a text field, a text area, or a window's address. What you copy in one app pastes into any other, until you leave the desktop.
- Pasting into a one-line field turns line breaks into spaces, and stops at the field's length. Password fields can't be cut or copied.

## 0.4.200

- Select text in any text field or text area: drag across it, hold Shift with the arrow keys, Home, or End, or press Ctrl+A for all of it. Typing replaces what's selected, and Backspace or Delete removes it.
- Clicking in a text field puts the caret where you click, rather than at the end.
- Clicking a window's address, or pressing Ctrl+L in Files, selects the whole path, so you can type a new one; press End or an arrow key to edit it instead.

## 0.4.102

- Every app has a File menu with Close Window (Ctrl+W), and a Help menu with About the app, showing its name, version, and what it's for. An app's own File items appear at the top of File.
- App authors: `role="file"`, `"edit"`, `"view"`, or `"help"` on a `<Menu>` adds it to that standard menu, and `description` in `Info.xml` shows in About. A menu titled `File` merges even without a role. Leave out your own Close Window; if you keep one with Ctrl+W, yours is used instead.

## 0.3.18

- VentureOS 0.3 is released. See [the release notes](docs/releases/0.3.md).

## 0.3.15

- Hover text: rest the pointer on a control for half a second to see what it is, such as the name of each accent color in Settings.
- App authors: a control's `tooltip` names a `<String>`, whose text comes from a CST table beside the app's `.uix`, such as `_1_strings.cst`. See docs/writing-apps.md.

## 0.3.14

- New app: Settings, in the dock. Choose light or dark, and an accent color from eight swatches or your own `#RRGGBB`. Changes apply to every window at once.
- The desktop's look is saved in `/mnt/user/settings/appearance.xml`, whether it's changed in Settings or with `appearance`, and restored when VentureOS starts. Like other files, a change lasts until reboot for now; the file that ships sets the look a boot starts with.

## 0.3.13

- Calculator and About read properly in the dark appearance; quieter text in Files, TextEdit, Terminal, and System Monitor follows the appearance too.
- App authors: styles can say what a color or size is for, such as `textColor="secondaryText"` or `fontSize="title"`, and follow the desktop's look; a hex color can have a dark twin, such as `darkTextColor`. See docs/uiscript-styles.md.

## 0.3.12

- The desktop has a dark appearance, and any accent color: `appearance dark`, `appearance light`, or `appearance --accent "#E8922A"` in the shell or Terminal. Windows, the sky, the menu bar, and the dock change at once. The choice lasts until reboot.
- Scripts: `venture.appearance()` and `venture.setAppearance(mode, accent)`, with `system` in `-- Needs:`.

## 0.3.11

- The desktop shows what the pointer rests on: the close and minimize buttons show their × and −, a window's address turns blue, buttons lighten, and sidebar places are shaded.
- Files and TextEdit windows can be resized: drag the dots in the bottom-right corner.
- App authors: `resizable="true"` on `<Window>` makes a window resizable, no smaller than its `minWidth` and `minHeight`; controls follow the edges their edge offsets name.

## 0.3.10

- Files has a sidebar: Home, User, Apps, and System run down the window's left, its full height, with the close and minimize buttons on top.
- App authors: `<Sidebar>`, with `requires="sidebar"`, gives a window a sidebar of its own.

## 0.3.9

- Window titles sit in the middle of the title bar.
- Files' address reads as the window's title until you click it or press Ctrl+L, then becomes a field. Press Enter to go there; the Go button is gone. A long path keeps its end in view.

## 0.3.8

- New app: Terminal, the shell in a window, in Fira Code. Each window has its own current folder; `exit` closes it, and Shell ▸ Clear (Ctrl+K) empties it. `desktop` and the interactive `lua` prompt only work on the text console, and say so.
- A window gets its typing back where it was when you bring it forward again.

## 0.3.7

- New app: TextEdit, in your apps. Type a path in its title bar and press Enter to open a file, or Save (Ctrl+S) to create one.
- Double-clicking a text file in Files opens it in TextEdit.
- App authors: `<TextArea>` is a multi-line text field, and `venture.ui.launch(app, file)` with `venture.ui.onOpenFile` hands a file to an app.

## 0.3.5

- New app: System Monitor shows the version, how long the system has been up, memory in use, and the network, updated every second.
- App authors: `window:every(seconds, fn)` runs code on a schedule while the desktop shows.

## 0.3.4

- Windows have a new title bar: close and minimize on the left, the title, and the window's own buttons on the right. Minimize sends a window to the dock; click its tile, or its app's icon, to bring it back.
- Files has an address bar: type a folder and press Enter or Go. Bookmarks down the left go to Home, User, Apps, and System.
- Notes moved to your apps, in `/mnt/user/apps`. Add and Remove are in its title bar.
- Apps no longer say what they need when they open from the desktop or from your apps.

## 0.3.3

- New app: Calculator, for adding, subtracting, multiplying, and dividing.
- Your own apps live in `/mnt/user/apps`, next to the system's in `/mnt/system/apps`. Unlike system apps, you can change or delete them, and they say what they need each time they open. `apps` shows which is which, and the dock puts yours after a divider.

## 0.3.2

- Double-click a folder, app, or file in Files to open it.
- App authors: double-clicking an item in a selectable list reports `submitted`.

## 0.3.1

- New app: Files. The desktop opens with a Files window. Select something and press Open (Ctrl+O): a folder opens in the window, an app starts, and anything else shows in Quick Look (Ctrl+Y). Go ▸ Enclosing Folder (Ctrl+U) goes back up.
- Quick Look shows a file without opening it: text, an interface (`.uix`), an app's details, or a file's size.
- Files is always there. Closing its last window leaves it running; click it in the dock, or choose Files ▸ New Window (Ctrl+N), for another. If it stops, the desktop starts it again.
- About VentureOS is now in the VentureOS menu, rather than opening with the desktop.

## 0.3.0

VentureOS has a desktop. Type `desktop` at the prompt to open it, and choose VentureOS ▸ Return to Shell (Ctrl+Shift+Q) to come back.

- A Tiger-style desktop at 1024x768: a menu bar, a dock with the system's apps, and windows you can drag, bring to the front, and close.
- Apps open from the dock and can have windows. Notes has one, with a Note menu; closing an app's last window quits it.
- Interfaces are `.uix` files in Hudini's UIScript format, with menus. `desktop <file.uix>` previews one.
- App authors: `venture.ui` and the `ui` scope; see [Writing apps](docs/writing-apps.md).

The 0.2.20 to 0.2.23 entries below describe each step.

## 0.2.23

- Apps can have windows. Notes opens one: type a note and press Enter to add it, select one and press Delete (or Ctrl+D) to remove it, and use the Note menu. The `note` command still works, on the same notes.
- Closing an app's last window quits the app.
- An app's windows stay open when you leave the desktop and come back, and an app opened with `open` shows its window the next time you type `desktop`.
- App authors: `venture.ui` opens windows from `.uix` files, under the new `ui` scope. See [Writing apps](docs/writing-apps.md).

## 0.2.22

- The desktop has a menu bar and a dock. The dock shows the system's apps: click one to open it, and a dot marks the open ones. The app's menu has Quit (Ctrl+Q).
- An interface's own menus appear in the menu bar while its window is in front. Alt and the underlined letter open a menu; shortcuts such as Ctrl+N work from anywhere.
- To leave the desktop, choose VentureOS ▸ Return to Shell, or press Ctrl+Shift+Q. Esc no longer leaves; it closes an open menu.
- Messages from an app you open in the desktop show in a window.

## 0.2.21

- The desktop has windows. It opens with About VentureOS; drag a window by its title bar, click one to bring it to the front, and click its red button to close it.
- `desktop <file.uix>` opens a `.uix` interface in a window, to preview it as you write it. A file that can't be read is reported in the shell, and the desktop doesn't open.

## 0.2.20

- New `desktop` command: a blue desktop with the pointer, drawn at 1024x768. Press Esc to go back to the shell. Windows, the menu bar, and the dock come next.
- The screen is now 1024x768 in the shell too.

## 0.2.19

- VentureOS ships its first app, Notes: `open notes`, then `note <text>` to add a note, `note` to list them, `note -d <number>` to delete one, and `note --clear` to start over. Notes are kept in `notes.txt` in the folder you opened it from.
- New guide: [Writing apps](docs/writing-apps.md).
- When a script or app uses something it hasn't declared, the message now says where to declare it: a script's `-- Needs:` line, or an app's `needs` in `Info.xml`.

## 0.2.18

- Apps: `open <app>` opens an `.app` bundle, `close <app>` closes it and removes everything it added, and `apps` lists the apps and which are open. An app opened from outside the system's apps says what it needs first.

## 0.2.17

- File commands: `ls` (with `-l`), `cat`, `write` (with `-a` to add to the end), `mkdir` (with `-p`), `rm` (with `-r`), `df`, and `pwd`. `--help` explains each one's options.
- `/mnt/system`, the system's own folder, can be read but not changed, so `rm -r` there is refused.
- Lua scripts can work with files through `venture.files`, after declaring `-- Needs: files`.

## 0.2.16

- The shell has a current folder, shown in the prompt (`/mnt> `). `cd <folder>` changes it, `cd ..` goes up, and `cd` on its own goes back to `/mnt`.
- Scripts and Lua code run from the current folder, so relative paths such as `dofile('notes.lua')` start there.

## 0.2.15

- Commands made at the `lua` prompt with `venture.command` can be tried right there: a line starting with `!` runs a shell command, such as `!greet Tony`. They vanish when you `exit`.
- At the prompt, a command can stand in for one of the system's script commands, such as `echo`, until you `exit`. VentureOS says so when it happens.
- `venture.shell("line")` runs a shell command from Lua, in `init.lua` and at the prompt.

## 0.2.14

- `init.lua` can add commands to the shell with `venture.command`, after declaring `-- Needs: shell`. They last until shutdown, and if `init.lua` fails, the commands it added are removed again.
- `help <command>` shows who added a command, such as `From: init.lua`.

## 0.2.13

- VentureOS ships a Lua library in `/mnt/system/lib` that scripts load with `require`. Its first module, `venture.args`, lets a command declare its arguments and options (`--loud`, `-l`, `--times 3`) and handles the rest: clear messages for mistakes, and a generated `--help`.

## 0.2.12

- Typing `lua` on its own opens a Lua prompt, `lua>`, for trying things out. Values carry over between lines, an expression prints its value (`1 + 1` prints `2`), and an unfinished statement continues on the next line. Ctrl+C or Esc stops the line that's running, and `exit` returns to the shell.

## 0.2.11

- Lua scripts declare what they use with a `-- Needs:` line in their header, like an app's permissions: `system` for `venture.uptime()` and `venture.memory()`, and `network` for `venture.net()`. Every script can call `venture.version()`.
- Calling an undeclared function names the line that's missing, and a script that needs a scope VentureOS doesn't offer won't run. `help <command>` shows what a script needs.
- `lua` can still use everything.

## 0.2.10

- Ctrl+C or Esc stops a Lua script that's running, from `lua` or a script command, with `Interrupted.`, and returns to the prompt. This works even if the script catches errors with `pcall` or runs in a coroutine.
- `init.lua` also stops on its own after 10 seconds, so a stuck script can't keep the shell from starting.
- Lua scripts can no longer replace the hook with `debug.sethook`; it reports that it's reserved by VentureOS.

## 0.2.9

- After boot, VentureOS runs `/mnt/system/init.lua`. If it fails, the error is shown and the shell starts anyway. For now it prints the "Type help" hint, which used to be built into the kernel.

## 0.2.8

- `info` and `net` are now Lua scripts in `/mnt/system/commands`, with the same output, except that `net` shows `yes` or `no` for the link and readiness instead of `True` or `False`.
- Lua code, in `lua` and in script commands, can read the system through a `venture` table: `venture.version()`, `venture.uptime()`, `venture.memory()`, and `venture.net()`.

## 0.2.7

- Commands can be written in Lua. A file at `/mnt/system/commands/<name>.lua` runs as the command `name`, with its arguments as `...`, and shows up in `help`. Its first comment line is its description, and a `-- Usage:` comment line its usage.
- `echo` is now one of these Lua scripts, and works as before.
- Lua output, from `lua` and from script commands, now goes through the shell like every other command.
- Boot installs VentureOS's own system files to `/mnt/system`, and says so in the boot messages. They come from the kernel, so changes made to them are lost at reboot.

## 0.2.5

- New `lua` command: runs a line of Lua 5.5, such as `lua "print(6 * 7)"`. Relative paths start at `/mnt`, so `lua "dofile('script.lua')"` runs a script from the RAM disk. Lua errors are shown with a traceback, and the shell carries on.

## 0.2.2

- New `echo` command: prints its arguments on one line, so `echo "a  b" c` shows `a  b c`.

## 0.2.0

- VentureOS reaches alpha: it boots reliably, explains failures, and has a shell with arguments and commands to inspect and control the system. No other changes since 0.1.117.

## 0.1.117

- Commands now take arguments. Quotes group words (`help "net"`), and a missing quote or the wrong number of arguments is explained instead of ignored.
- `help` lists every command with a short description, and `help <command>` shows how to use one.
- New `info` command: version, build, commit, Cosmos version, uptime, and memory.
- New `net` command: the network adapter, its MAC address and link, and its IP address, subnet, and gateway.
- New `reboot` and `shutdown` commands, beside `halt`.
- Command names ignore case, so `HELP` works like `help`.

## 0.1.116

- If a part of the system it can't run without fails at boot (filesystem or timer), VentureOS now stops with a panic screen that names the failed step and the reason, instead of crashing without explanation.
- If networking fails at boot, VentureOS reports it and carries on without the network.
- Boot messages say which step failed, such as the RAM disk's format or mount step, a DHCP timeout, or a missing network card.
- A failing command reports its error and returns to the prompt instead of taking the system down.
- Boot messages, the version, and any panic report are also written to the serial log, prefixed with `[Venture]`, so a headless boot can be followed.
- The version and build are shown at the start of boot as well as when boot finishes.
- Updated to Cosmos 3.0.94.

## 0.1.102

- Filesystem
- Networking

## 0.1.101

Start of the project!
