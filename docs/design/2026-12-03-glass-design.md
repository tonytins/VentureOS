# Glass

**Status:** built, in 0.9, Hikari: 0.9.1xx, glass, and 0.9.2xx, gel and Settings. Settings ships the menu bar's
choice and Reduce Transparency. Gel keeps its middle plain, which this design didn't
say. [The design language's Materials](../design-language/system.md#materials) and [the architecture](../architecture.md)
say how glass works now. [Gel buttons](./2026-12-03-gel-buttons-design.md), approved for 0.9.3xx, takes the
gloss band off the dock and toasts and brings gel to every text button. **Date:** 2026-12-03.

VentureOS's look starts from GNOME's colors and Mac OS X's structure, with Tiger's gloss on the menu bar, the window
buttons, and a slider's rail. This design takes the look further, toward the place where Aqua and Liquid Glass meet:
surfaces that let what's behind them show through, lit from above and glowing from below. It covers the menu bar,
the dock, and toasts, a gel for the few things the accent marks, and a way to turn it all off. 0.9 is the release
for it, by the owner's decision.

## Why

- **Aqua and Liquid Glass are two halves of one idea.** Aqua lit its controls from above, with a bright band across
  the top, and let light gather at the bottom, as through a drop of water. Liquid Glass lights its edges and lets the
  content behind tint and bend through it. Both treat an interface as a material that light passes through. The
  design language already has the first half in its gloss rule; this finishes it.
- **The menu bar is a flat gradient over a wallpaper it hides.** On the owner's Mac, a third-party menu bar app,
  not macOS itself, picks up the wallpaper's color through a dark, frosted bar, with a faint band over its top half
  and a bright line along its bottom edge. VentureOS's is opaque.
- **The dock's shelf is translucent but not frosted,** so busy wallpapers show through sharply behind its icons,
  and the light palette's toasts are opaque white, because their secondary text only just reads on white.
- [Cutefish](https://github.com/cutefishos), an open-source Linux desktop after the same ideas, shows a
  **Reduce Transparency** setting beside its accents. VentureOS draws in software, so a way to turn the glass off is
  a fallback for slow machines as well as for people who need plainer surfaces.

## Goals

- **One material, glass,** for the dock's shelf, toasts and the notification history, and the menu bar when the
  person chooses: what's behind it, blurred, under a tint, with Tiger's gloss band over its top half, a sheen along
  its top edge, and a bright line along its bottom edge.
- **A translucent menu bar as a choice,** as scroll bars are, by the owner's decision: Settings ▸ Appearance offers
  Classic, today's glossy opaque bar, and Translucent, the glass one.
- **Text that reads on any wallpaper.** Glass measures how light its blurred backdrop is, and draws its text dark or
  light to match, as Liquid Glass adapts. The tint is never thinner than it must be for the worst backdrop to reach
  the contrast the design language promises.
- **Honest backdrops.** Glass shows what's really behind it: a window dragged under the dock shows, blurred, in the
  dock, not the wallpaper.
- **Gel, kept to what the accent marks** (by the owner's decision): accent-colored, lit from above and glowing from
  below, on the things that already carry the accent and that the system draws. See [Gel](#gel) for which.
- **Reduce Transparency**, in `appearance.xml` and Settings ▸ Appearance: glass becomes opaque, the palette's own
  surface, with its gloss kept. Off by default.
- **Old apps take it on unchanged.** Everything here is drawn by the system through the palette's roles. No app and
  no UIScript document changes.

## Non-goals

- **Glass on windows, menus, and alerts.** These sit over other windows, and a live blur the size of a window, on
  every redraw, costs more than software drawing can spare. Menus stay near-opaque, as macOS's own nearly are.
- **Refraction,** the bending of what's behind at a surface's edge that Liquid Glass does on the GPU.
- **Cards, segmented controls, and pill search fields** from Cutefish. Apps would ask for them, so they're UIScript
  additions that Hudini would see, and a design of their own.
- **A default button and checkboxes for apps.** UIScript has neither. A `default` attribute on `<Button>` is also a
  UIScript addition, left to a later design; see [Open questions](#open-questions).
- **Motion:** glass doesn't wobble, shimmer, or follow the pointer.

## Anti-goals

- **Text that a wallpaper can make unreadable.** If a backdrop can't be made to reach the contrast promised, the
  tint thickens until it does. Glass that fails this isn't finished.
- **Glass that lies.** A cached wallpaper drawn under something a window covers is worse than no glass.
- **A desktop that feels slower.** The pointer redraws the screen as it moves; if glass makes that visibly slower,
  it isn't done, and Reduce Transparency isn't a fix for the default.
- **Color everywhere.** Gel is the accent's, and only where the accent already was. Surfaces, text, and lines stay
  neutral.
- **Copied code or art.** VentureOS is public domain, under the Unlicense, and Cutefish's code is under the GPL as
  far as the owner knows. Cutefish is studied, not copied: no QML, icons, or wallpapers come over.

## Approaches considered

### Where glass gets its backdrop

| | Approach | Trade-off |
|---|---|---|
| | **The wallpaper, blurred once** when it or the palette changes, and drawn under every glass | Costs nothing per frame. It's exact for the menu bar, since windows can't move above the work area, but lies under the dock and toasts, which can sit over windows. |
| | **What's on the screen, blurred live,** for every glass on every redraw | Always honest. The menu bar is the widest glass, about 28,000 pixels at 1280 across, blurred again on every pointer move, for a backdrop that can only ever be wallpaper. |
| **Proposed** | **Each glass from the backdrop it can have:** the menu bar from the blurred wallpaper, kept with the background the desktop already works out once per palette and wallpaper; the dock, toasts, and history from what's under them, blurred live | Honest everywhere, and the live blur is only over small areas: the dock, about 600 by 72, and toasts, 300 wide. Two sources, one material. |

If timing on a boot shows the live blur is still too slow, the fallback is to blur the dock and toasts live only
while a window overlaps them, and use the cached wallpaper the rest of the time. That's a second path to keep honest,
so it waits on a measurement.

**As built (0.9.1xx):** one source. Every glass, the menu bar's included, reads what's on the screen under it, and
keeps its blur until that changes. Under the menu bar, that's always the wallpaper, so it blurs once per wallpaper
and palette, as the proposed cache would have, with no second path to keep in step.

### The blur

A box blur run three times, across then down, which comes close to a Gaussian, in integer arithmetic over the 0xAARRGGBB
pixels `IPainter.ReadPixels` returns. It needs no floating point per pixel, allocates its buffers once per size, and
runs the same under Cosmos's compiler and on .NET, so Roundhouse's Run shows the same glass. The radius is fixed by
the system, not the palette.

### Gel

UIScript has no default button, radio button, or checkbox, so gel goes on what the accent already marks and the
system draws:

| Where | Today | With gel |
|---|---|---|
| An alert's answering button, the right-hand one | A plain button | The accent, lit from above and glowing from below; text in `highlightedText` |
| A slider's and progress bar's filled rail | The accent, with Tiger's gloss | The same, with the glow added below |
| The traffic lights | Glossed | The same, with the glow added below, so they match |
| The open menu's title in the menu bar, and a menu's highlighted item | A flat accent fill | Unchanged: a highlight that moves with the pointer stays flat, as Aqua's did |

An image button ringed in the accent while checked, as Settings' accent swatches are, keeps its ring; a ring has no
body for gel to fill.

## How it works

### Glass

Glass, drawn the same way for each surface:

1. **The backdrop:** the blurred wallpaper for the menu bar, or what's under it, read and blurred, for the others.
2. **The tint:** the palette's glass color laid over it, darker on dark and lighter on light. Its strength is the
   larger of the palette's and the least that brings the text to the contrast promised over this backdrop.
3. **Tiger's gloss,** as the menu bar has today: a bright band over the top half, and a sheen along the top edge.
4. **The edge:** a bright line along the bottom, as on the owner's Mac's third-party bar, where the menu bar meets the screen.
5. **The text,** dark or light, whichever reads on the tinted backdrop's measured lightness, on the menu bar, which
   measures its strip once per background. The dock's label sits on a dark plate today and keeps it. Toasts, the
   history, and status items' panels, which share a card's body, keep the palette's text and thicken their tint
   instead, measuring each card, so their words read the same as the windows' (decided while building 0.9.1xx).

Glass keeps each pane's backdrop and blur, and blurs again only when what it reads has changed, so a frame where only
the pointer moves costs a read and a comparison. On a boot under QEMU, glass on the dock and two toasts cost about 5 ms
a frame over Reduce Transparency's 9, against 15 before it kept them.

The palette gains the glass colors. It keeps the menu bar's gradient colors, which the classic bar still draws. The
dock's shelf color becomes its glass tint.

### The menu bar's style

`appearance.xml` gains a `menubar` attribute, written as `scrollbars` is:

```xml
<Appearance version="1" mode="auto" accent="#3584E4" menubar="translucent"/>
```

| Value | The bar |
|---|---|
| `classic` | Today's: the palette's gradient, Tiger's gloss and sheen, and a border along the bottom. |
| `translucent` | Glass, from the blurred wallpaper. Its tint, gloss, sheen, bottom edge, and text all come from the palette in use or, when what's behind reads better that way, from the same accent's other palette (`DesktopPalette.Opposite`), so a light look's bar over a night sky is dark glass with white text. |

Without it, or with a value it doesn't know, the bar is classic, so every `appearance.xml` written before reads as
it did, as an unknown scroll bar style stays classic. Choosing Translucent is the person's to do, in Settings ▸
Appearance, which shows the two as pictures, as it does scroll bars, or with `appearance --menubar translucent`.
Whether the `appearance.xml` VentureOS ships with chooses Translucent is the owner's call when the band ships.

### Reduce Transparency

`appearance.xml` also gains an optional attribute:

```xml
<Appearance version="1" mode="auto" accent="#3584E4" reduceTransparency="true"/>
```

Without it, glass is on. With it, every glass, the dock's, toasts', and a translucent menu bar's, is the palette's
opaque surface plus its gloss and edge, with no backdrop, blur, or measurement. It outranks `menubar`: a translucent
bar with Reduce Transparency on draws opaque, and the choice is kept for when it's turned off.

The format's version stays 1 for both: an older reader ignores the attributes, and shows the classic bar and the
dock and toasts as they were. The `appearance` command and the `venture` API read and set both as they do the other
options.

### The contrast promise

The design language's principle becomes "readable on every palette **and every backdrop**." `ShippedContrastTests`
checks glass text against backdrops that bound what a wallpaper can do: all black, all white, and the palette's
own surfaces, on every palette and accent, as well as against each shipped wallpaper, blurred.

## Where the code goes

| What | Where |
|---|---|
| The blur and the lightness measurement | `Venture.OS.Common/Desktop/`, a new `Glass.cs`, with tests |
| The glass colors | `DesktopPalette`, `DesktopTheme` |
| The blurred wallpaper, kept with the background | `DesktopSession` |
| Drawing glass | `MenuBar`, `Shelf`, `NotificationCard` |
| Gel | `DesktopTheme`, beside its gradient helper, used by `DesktopAlert`, the rail in `UIView.Slider`, and `WindowControls` |
| The menu bar's style and Reduce Transparency | `DesktopLook`, `DesktopAppearance`, `ScriptAppearance`, the `appearance` command |
| The menu bar picker and the switch | Settings' project, `projects/Settings.rproj`, with its tests; they reach `rootfs/` when the owner builds it there |
| The words | `rootfs/system/strings/_101_desktop.cst` for anything the desktop says; Settings' own table for the switch |

Nothing in the kernel changes, and nothing is architecture-specific.

## Proposed bands

- **0.9.1xx, glass:** the blur, the material, the dock, toasts and the history, the translucent menu bar, `menubar`
  and Reduce Transparency in `appearance.xml` and the `appearance` command, and the contrast tests.
- **0.9.2xx, gel and Settings:** gel where [Gel](#gel) says, Settings' menu bar picker and Reduce Transparency
  switch, and the design language's Depth, Materials, and principles rewritten.

Both are to be timed on a boot, in light and dark, with a busy wallpaper and with the sky.

## Risks

- **Speed.** Cosmos's compiled code and QEMU's software display set the budget, and the whole frame redraws on
  every pointer move. The live blur's cost is a guess until it's timed.
- **Contrast on light glass.** The light palette's secondary text reaches 3 to 1 on white only just, which is why
  toasts are opaque white today. Light glass may end up nearly opaque in practice, and that's an acceptable result.
- **Roundhouse's Run** draws through the same code, so it shows glass too; its frame differs from the kernel's only
  in who keeps it, which `FrameBuffer` already makes the same.

## Open questions

- **A default button for apps.** A `default="true"` on `<Button>` would get gel, and could answer Return, which no button does yet, alerts' included.
  Hudini would ignore it and show a plain button, which is safe, but it's a UIScript change and needs its own
  decision.
- **Cards and segmented controls,** after Cutefish's Settings and System Monitor, as a later UIScript design.
