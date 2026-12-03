# Gel buttons and plainer glass

**Status:** built, in 0.9.3xx, Hikari. A checked button goes dark rather than ringed, and labels are heavier with their
capitals centered, by the owner's decisions while building. [The design language](../design-language/foundations.md#tone-and-color)
and [the architecture](../architecture.md) say how it works now. Calculator's project follows it; it ships when the
owner builds it into `rootfs/`. **Date:** 2026-12-03.

[Glass](./2026-12-03-glass-design.md) brought gel to the few things the accent marks: an alert's answering button,
a filled rail, and the traffic lights. This design brings it to every text button, as clear gel the way Aqua drew
them, with the accent kept for the one button that answers. It also changes how the gel itself is drawn, adds two
`<Button>` attributes, `default` and `tone`, and adds a rule for where color goes, worked out on Calculator. Last, it
takes the gloss off the dock and toasts and floats the dock, after Tiger's, Big Sur's, and macOS 27's.

## Why

- **Only one button in the system has gel.** Every other text button is the title bar's flat gradient with square
  corners, so the answering button looks like it comes from another system. Aqua's buttons were all gel; most were
  clear, and only the default button was blue, as the radio buttons in the owner's references show.
- **Gel today is a soft sheen.** `DesktopTheme.FillGel` fades white down from the top row. Aqua's gel has a highlight
  of its own shape, set in from the edges with rounded ends, and a glow that brightens the color toward the bottom
  edge. At 40 pixels tall, today's gel reads as nearly flat.
- **Color on calculators has never been balanced.** The owner's references show four of Mac OS X's calculators:
  - Cheetah, Tiger, and Lion put the only color in the display. Every key looks the same, and nothing draws the
    eye to `=`.
  - macOS 27 carries iOS's over: orange on every operator, a fixed color that ignores the accent, and round keys.
    The grouping is clear, but a third of the keys are loud.

  Both extremes use color for kinds of keys. Kinds can be shown by tone and spacing, which leaves color for what
  needs attention.
- **Gloss belongs to the menu bar.** Glass drew Tiger's bright band over the dock and toasts as well as the menu bar.
  None of the docks in the references has one: Tiger's is a flat translucent shelf against the screen's edge, Big
  Sur's floats, frosted, with a hairline rim, and macOS 27's floats with a bright rim. The glossy menu bar that glass
  took as its reference came from a third-party app, not from Apple, so the band was never Apple's on any of them.

## Goals

- **The rule: tone shows groups; color shows state and the one control that answers.** It goes in the design
  language, beside Materials, for every app.
- **One gel,** drawn by one helper, for buttons, filled rails, the traffic lights, and the answering button: a
  highlight shaped like its body, set in from its edges, and a glow that brightens toward the bottom.
- **Clear gel pills for text buttons.** A text button is a pill of neutral gel. Held, it's darker; under the pointer,
  a touch lighter; disabled, flat and faded.
- **`default="true"` on `<Button>`:** accent gel, and Return presses it. Alerts use the same path.
- **`tone="alternate"` on `<Button>`:** the other neutral gel, for a group of buttons set apart from the rest, such as
  a calculator's operators.
- **A checked text button** goes dark, a graphite gel with white text and no ring, so an app can mark a chosen option
  or a pending choice with `setChecked`. (Revised by the owner while building 0.9.3xx: the first draft ringed it in
  the accent.)
- **Plainer glass:** the dock and toasts lose the gloss band, and the menu bar keeps it. The dock floats above the
  screen's bottom edge, with rounded corners and a hairline rim.
- **Calculator follows the rule:** digits clear, operators alternate, `=` the default, and the operator waiting for
  its second number checked.
- **Old apps take it on unchanged,** as glass promised: every text button becomes gel without a change to its app.

## Non-goals

- **Toolbar items.** They're their own part of the title bar (`script.ToolbarItems`), not `<Button>`s, and stay as
  they are.
- **Image buttons.** A button that shows its image draws the image, as today.
- **A pulsing default button,** as Aqua's was. Glass's non-goals rule out motion.
- **A halo or drop shadow** around a button. Aqua's soft colored halo is a blur per button on every redraw.
- **Refraction,** as in glass's non-goals.
- **A display color for Calculator.** The pale green of Cheetah through Lion is a hard-coded color that breaks dark
  mode; the display stays `inputBackground`. A palette role could bring it back in a later design.
- **More `tone` values.** `alternate` is the only one; the attribute leaves room for others, if a real app needs one.

## Anti-goals

- **Color for kinds of things.** If a window has more than one accent-filled control while nothing's checked or
  pending, the rule is broken. A calculator with accent operators would be iOS's again.
- **A label gel makes harder to read.** The highlight sits above a label's rows, and the glow below them, so a label
  on gel keeps at least 95% of its contrast with the flat color, as `GelTests` already holds the answering button to.
  The new shape must pass that test on every size a button can be, or it isn't finished.
- **Return that does something unexpected.** Return never presses a button while the focused control uses Enter
  itself.
- **A document Hudini reads differently.** Both attributes are ignorable: without them, Hudini draws plain buttons and
  Return does nothing, which is plainer but correct. Neither adds a color role, since a role a reader doesn't know
  refuses the document ([UIScript ▸ Styles](../uiscript/README.md)).

## Approaches considered

### Giving a group of buttons its own tone

| | Approach | Trade-off |
|---|---|---|
| | **A new color role,** such as `buttonSecondary`, used in a `<Style>`'s `backgroundColor` | Reuses styles, but a reader that doesn't know a role refuses the whole document, so Hudini would refuse Calculator. |
| | **An existing role** in a style, such as `border` | Works today, but `border` is a line's color; using it as a fill ties the button's look to an unrelated role. |
| **Chosen** | **A `tone` attribute on `<Button>`**, by the owner's decision, named `alternate` by the owner | An older reader ignores it and lists it, giving a plain button. It names what the button is to the system, so the palette decides its color in light and dark. |

### Where color goes on a calculator

| | Approach | Trade-off |
|---|---|---|
| | **Color only in the display,** as Cheetah to Lion | Calm, but every key looks the same. |
| | **Accent on every operator,** as macOS 27, in the accent rather than orange | Clear groups, but five accent keys at rest, and the accent stops meaning "this answers". |
| **Chosen** | **Tone for the groups, the accent for `=`, and the pending operator gone dark,** by the owner's decision | One accent key at rest; the dark key shows a state that macOS 27 only hints at. |

### The dock's shape

| | Approach | Trade-off |
|---|---|---|
| | **Against the screen's edge,** as Tiger's and today's | Keeps the work area as it is. |
| **Chosen** | **Floating, with rounded corners and a hairline rim,** as Big Sur's and macOS 27's, by the owner's decision | Closer to where Aqua and Liquid Glass meet. The gap under it comes out of the work area while the dock is always shown. |

## How it works

### One gel

`DesktopTheme.FillGel` keeps its signature and gains the new shape, so every caller changes at once:

1. **The body:** the color, in the shape's rounded outline.
2. **The glow:** over the bottom rows, the color brightens toward the bottom edge, lighter and a little more
   saturated, rather than mixing toward white. A blue glows toward a lighter blue, a gray toward a lighter gray.
3. **The highlight:** a pill of white, set in from the body's sides and top, with its own rounded ends, fading from
   strong at its top to nothing at its bottom. It ends above the rows a centered label covers.
4. **The rows between** are the color itself, as today.

A shape too short for a highlight of its own, such as a thin rail, draws the highlight as one bright row inside its
top edge. The constants that set the highlight's inset, height, and strength, and the glow's reach, are the
builder's to tune against the references, held to the contrast rule above.

### Text buttons

A `<Button>` without an image is a pill: its radius is half its height. Its label fits between the rounded ends, so
a long label shortens sooner than on a square button; `Fit` gets the narrower width.

| Button | Body | Label |
|---|---|---|
| Plain | Clear gel: the palette's button color | `text`, or its style's |
| `tone="alternate"` | The palette's alternate button color | `text`, or its style's |
| `default="true"` | The accent's gel | `highlightedText` |
| With a style's `backgroundColor` | Gel of that color, so styled buttons share the material | Its style's |

In every row, a held button's body is 15% darker, and one under the pointer 8% lighter, as the answering button's are
today. A disabled button is flat, its body faded toward the window's surface, with `disabledText`. A checked text
button is `ButtonGelChecked` with `ButtonCheckedText` and its usual edge: graphite, about `#6E6E74`, with white text
on the light palette, and a light grey, `#C8C8CE`, with near-black text on the dark one, so it reads at 4.5 to 1 and
stands apart on both. (A first dark graphite, darker than a held button, didn't stand apart, so the owner chose the
light grey.) A checked button darkens again while
it's pressed, and doesn't lighten under the pointer.

The palette gains two colors in light and dark, `ButtonGel` and `ButtonGelAlternate`, and the outline darker than
each. In the light palette, clear gel is near white and alternate a mid gray; in the dark palette, clear gel is a dark
gray and alternate a lighter one, as macOS 27's function keys sit lighter than its digits. `ShippedContrastTests`
checks `text` and `disabledText` on both, and `highlightedText` on the accent's gel, in every palette and accent.

### `default` and `tone` in UIScript

```xml
<Button name="equals" x="174" y="256" width="46" height="40" text="=" default="true"/>
<Button name="add" x="174" y="208" width="46" height="40" text="+" tone="alternate"/>
```

| Attribute | Values | Rules |
|---|---|---|
| `default` | `true` or `false`, which defaults to `false` | A window has at most one; two refuse the document. It refuses the document on a button with an `image`, or on any other element. |
| `tone` | `alternate` | A value the reader doesn't know is ignored and listed, and the button draws with the standard tone, so a later value reads as a plain button. `tone` together with `default="true"` refuses the document, since the default is always the accent's. |

`UIScriptSchema` gains both, matching the reader, and the spec's revision history notes them. Hudini doesn't read
either; an older reader ignores both and lists them, as the spec's growth rules require of new attributes.

**Return.** When a window has a default button, Return presses it, reporting `pressed` as a click does, unless:

- the focused control uses Enter itself (a text field submits and a text area breaks the line, as today);
- the default button is disabled or hidden, or not in the pane shown.

Then Return does what it did before. Escape is unchanged. The press doesn't flash the button; a flash needs a timer
that nothing else here does.

Alerts set their answering button through the same path as `default="true"`, so `UIView.DefaultButton` stays the one
place it's kept, and alerts answer Return.

### The dock and toasts

- `Glass.Finish` takes the gloss band as optional. The menu bar passes it; the dock's shelf and toasts, the history,
  and status items' panels don't. A toast keeps its tint, which still thickens to keep its text readable.
- The dock floats a gap above the screen's bottom edge, with a corner radius after Big Sur's, and its edge becomes a
  hairline rim drawn all around. With Reduce Transparency, it's the window's surface, still floating and rounded, with
  the border's color as its rim.
- `WindowManager.WorkArea` keeps the gap as well as the shelf when the dock is always shown. A dock that hides takes
  no room, as today.
- Windows already inside the old work area are left where they are when the dock moves up; a zoomed window fills the
  new one when it's next zoomed.

### Calculator

In `projects/Calculator.rproj`:

- `C`, `±`, `%`, `÷`, `×`, `−`, and `+` take `tone="alternate"`, and `=` takes `default="true"`, so Return answers.
- `operator()` checks its key with `setChecked`, and a digit, `=`, or `C` unchecks it. The checked key goes dark;
  `=` stays the only accent.
- Its tests check that the pending operator is checked (`app:checked`), and unchecked after the next digit, `=`,
  and `C`.

It reaches `rootfs/` when the owner builds it there with `airo build --replace`.

### The design language

- **Foundations:** the rule, tone shows groups and color shows state and the one control that answers, with
  Calculator as its example.
- **Materials ▸ Gel:** the new shape, every text button, the alternate tone, the checked button, and the default
  button.
- **Materials ▸ Glass:** the band only on the menu bar.
- **The dock:** floating, rounded, with a rim.
- **Corners:** a button's radius is half its height; the dock's.

## Where the code goes

| What | Where |
|---|---|
| The new gel | `DesktopTheme.FillGel` and `Gel`, with `GelTests` |
| Gel buttons, tone, the checked button | `UIView.DrawButton` |
| Return for the default button | `UIView`'s key handling, with tests |
| The button colors | `DesktopPalette`, `DesktopTheme`, `ShippedContrastTests` |
| `default` and `tone` | `UIScript.cs`, `UIScriptSchema`, [the spec](../uiscript/README.md), and the reader's tests |
| Alerts' default | `DesktopAlert` |
| Gloss only on the menu bar | `Glass.Finish`, `Shelf`, `NotificationCard` |
| The floating dock | `Shelf`, the dock's placement, `WindowManager.WorkArea` |
| Calculator | `projects/Calculator.rproj`: its `.uix`, `main.lua`, and `Tests/` |
| The rule and the look | `docs/design-language/foundations.md` and `system.md` |

Nothing in the kernel changes, and nothing is architecture-specific.

## Risks

- **Every shipped app's buttons change at once.** That's what old apps adopting the new look means, but each app
  needs a look on a boot: Settings, Calculator, Files, and the rest, in light and dark.
- **Pills shorten labels.** A button sized for a square label may now cut its text. The boot check above finds these;
  an app that needs a wider button gets one in its project.
- **The highlight and the contrast rule pull against each other** on short buttons, where there's little room above
  a label. If a size can't have both, the highlight shrinks, not the contrast.
- **Speed.** Gel is drawn row by row, and every text button now draws it. It's the same work the answering button
  does today, times the buttons in a window; it's to be timed on a boot with Calculator open.
- **The work area shrinks** by the dock's gap, so a window zoomed before the change sits slightly over the dock until
  it's zoomed again.

## Calls made in writing it

- `tone` refuses the document alongside `default="true"`, rather than one winning silently.
- A style's `backgroundColor` makes gel of that color, rather than a flat fill, so styled buttons share the material.
  It wins over `tone` and the default's accent, as a style wins today, and the default still answers Return.
- A checked text button goes dark with white text, rather than taking the accent, so a pending operator and `=` never
  look alike. The owner chose dark over the first draft's accent ring; in the light palette, white on a button only
  15% darker read at 1.7 to 1, so the checked gel is its own darker color.
- Return doesn't flash the button it presses.
- A text button's label draws heavier, as Tiger's read, added by the owner while building 0.9.3xx. Tiger's were
  Lucida Grande, heavier than Open Sans at the same size; VentureOS has one weight of Open Sans, so the label is drawn
  twice a pixel apart, as the menu bar's app name already was.

## Left to whoever builds it

- The gel's constants, tuned against the references and held to the contrast rule.
- The gap under the dock and its corner radius, checked on a boot.
- The exact light and dark values of `ButtonGel` and `ButtonGelAlternate`, from the contrast tests.
- Whether any other shipped app has a group of buttons that should be `alternate`. That's the owner's to decide, app
  by app.
