using Venture.OS.Interface;

namespace Venture.OS.Desktop;

/// <summary>
/// The desktop's look: GNOME's colors and header bars, with Mac OS X Tiger's glossy menu bar and window buttons.
/// </summary>
/// <remarks>
/// <para>The colors come from the <see cref="Palette"/> in use, so switching it, such as to dark, reaches every
/// window and app on the next frame with no change to them. Everything that draws reads its colors here each time
/// it draws, rather than keeping them.</para>
/// <para>A document's <c>&lt;Style&gt;</c> wins over these for the controls that name it.</para>
/// </remarks>
public static class DesktopTheme
{
    /// <summary>The palette the desktop draws with: the standard light one until something switches it.</summary>
    public static DesktopPalette Palette { get; private set; } = DesktopPalette.Light;

    /// <summary>
    /// Switches the palette. The desktop notices on its next frame and draws everything again, its sky included.
    /// </summary>
    public static void Use(DesktopPalette palette)
    {
        ArgumentNullException.ThrowIfNull(palette);
        Palette = palette;
    }

    /// <summary>The accent, a clear sky blue, for focus and selection.</summary>
    public static UIColor Accent => Palette.Accent;

    /// <summary>Text on light backgrounds.</summary>
    public static UIColor Text => Palette.Text;

    /// <summary>Placeholders and other quieter text.</summary>
    public static UIColor SecondaryText => Palette.SecondaryText;

    /// <summary>Text on a control that's turned off.</summary>
    public static UIColor DisabledText => Palette.DisabledText;

    /// <summary>A window's content background.</summary>
    public static UIColor Panel => Palette.Panel;

    /// <summary>Lines around windows and controls.</summary>
    public static UIColor Border => Palette.Border;

    /// <summary>The inside of text fields and lists.</summary>
    public static UIColor InputBackground => Palette.InputBackground;

    /// <summary>A selected list item.</summary>
    public static UIColor Selection => Palette.Selection;

    /// <summary>A window's sidebar, a shade cooler than its content, from the top of the window to the bottom.</summary>
    public static UIColor SidebarBackground => Palette.SidebarBackground;

    /// <summary>The selected place in a sidebar, softer than a list's selection.</summary>
    public static UIColor SidebarSelection => Palette.SidebarSelection;

    /// <summary>The place in a sidebar under the pointer, fainter than the selected one.</summary>
    public static UIColor SidebarHover => Palette.SidebarHover;

    /// <summary>The bottom of a button or toolbar item under the pointer, lighter than its usual gradient.</summary>
    public static UIColor ButtonHover => Palette.ButtonHover;

    /// <summary>The top and bottom of a title bar, and of a button.</summary>
    public static UIColor TitleBarTop => Palette.TitleBarTop;

    /// <inheritdoc cref="TitleBarTop"/>
    public static UIColor TitleBarBottom => Palette.TitleBarBottom;

    /// <summary>The close button, and the mark on it.</summary>
    public static UIColor CloseButton => Palette.CloseButton;

    /// <inheritdoc cref="CloseButton"/>
    public static UIColor CloseMark => Palette.CloseMark;

    /// <summary>The minimize button's fill.</summary>
    public static UIColor MinimizeButton => Palette.MinimizeButton;

    /// <summary>The minimize button's rim.</summary>
    public static UIColor MinimizeMark => Palette.MinimizeMark;

    public static UIColor ZoomButton => Palette.ZoomButton;

    public static UIColor ZoomMark => Palette.ZoomMark;

    /// <summary>A button while the pointer is down on it.</summary>
    public static UIColor ButtonPressed => Palette.ButtonPressed;

    /// <inheritdoc cref="DesktopPalette.ButtonGel"/>
    public static UIColor ButtonGel => Palette.ButtonGel;

    /// <inheritdoc cref="DesktopPalette.ButtonGelAlternate"/>
    public static UIColor ButtonGelAlternate => Palette.ButtonGelAlternate;

    /// <inheritdoc cref="DesktopPalette.ButtonGelChecked"/>
    public static UIColor ButtonGelChecked => Palette.ButtonGelChecked;

    /// <summary>A checked text button's label, white on <see cref="ButtonGelChecked"/> in both palettes.</summary>
    public static UIColor ButtonCheckedText { get; } = new(255, 255, 255);

    /// <summary>The red outline where an image couldn't be drawn, as Hudini draws it.</summary>
    public static UIColor MissingImage => Palette.MissingImage;

    /// <summary>The drop shadow under windows.</summary>
    public static UIColor Shadow => Palette.Shadow;

    /// <summary>White laid over a window that isn't in front, as early Aqua faded background windows.</summary>
    public static UIColor InactiveFade => Palette.InactiveFade;

    /// <summary>The bottom of the menu bar's gradient, which starts from <see cref="TitleBarTop"/>.</summary>
    public static UIColor MenuBarBottom => Palette.MenuBarBottom;

    public static UIColor MenuBarGloss => Palette.MenuBarGloss;

    public static UIColor HeaderBar => Palette.HeaderBar;

    public static UIColor MenuBarSheen => Palette.MenuBarSheen;

    /// <summary>A menu's background.</summary>
    public static UIColor MenuBackground => Palette.MenuBackground;

    /// <summary>Text on the accent color, such as a highlighted menu item.</summary>
    public static UIColor HighlightedText => Palette.HighlightedText;

    /// <summary>The line between groups of menu items.</summary>
    public static UIColor Separator => Palette.Separator;

    /// <summary>The dock's glassy shelf, laid over the sky.</summary>
    public static UIColor DockShelf => Palette.DockShelf;

    /// <summary>The dock shelf's bright edge.</summary>
    public static UIColor DockEdge => Palette.DockEdge;

    /// <summary>A toast's and a history card's body; see <see cref="DesktopPalette.NotificationBackground"/>.</summary>
    public static UIColor NotificationBackground => Palette.NotificationBackground;

    /// <summary>The bright edge around a toast or a card.</summary>
    public static UIColor NotificationEdge => Palette.NotificationEdge;


    /// <summary>The line along the translucent menu bar's bottom edge; see <see cref="DesktopPalette.MenuBarEdge"/>.</summary>
    public static UIColor MenuBarEdge => Palette.MenuBarEdge;

    /// <summary>The top of a slider's or progress bar's empty rail.</summary>
    public static UIColor RailTop => Palette.RailTop;

    /// <summary>The bottom of the empty rail.</summary>
    public static UIColor RailBottom => Palette.RailBottom;

    /// <summary>A slider's knob's edge.</summary>
    public static UIColor KnobEdge => Palette.KnobEdge;

    /// <summary>The dot under an open app's icon.</summary>
    public static UIColor OpenAppDot => Palette.OpenAppDot;

    /// <summary>The label that names the icon under the pointer.</summary>
    public static UIColor DockLabel => Palette.DockLabel;

    /// <summary>The shade over an icon while it's pressed.</summary>
    public static UIColor IconPressed => Palette.IconPressed;

    /// <summary>The height of a window's title bar, in pixels, with room to grab it beside the title.</summary>
    public const int TitleBarHeight = 30;

    /// <summary>The height of a title bar with a subtitle or toolbar icons.</summary>
    public const int TallTitleBarHeight = 42;

    /// <summary>The size of title and body text, in pixels.</summary>
    public const int TextSize = 13;

    /// <summary>The sizes of the <c>caption</c>, <c>title</c>, and <c>largeTitle</c> roles; <c>body</c> is <see cref="TextSize"/>.</summary>
    public const int CaptionSize = 11;

    /// <inheritdoc cref="CaptionSize"/>
    public const int TitleSize = 17;

    /// <inheritdoc cref="CaptionSize"/>
    public const int LargeTitleSize = 22;

    /// <summary>The color a style's role stands for in the palette in use.</summary>
    public static UIColor Resolve(UIColorRole role) => role switch
    {
        UIColorRole.Text => Text,
        UIColorRole.SecondaryText => SecondaryText,
        UIColorRole.DisabledText => DisabledText,
        UIColorRole.HighlightedText => HighlightedText,
        UIColorRole.Accent => Accent,
        UIColorRole.Panel => Panel,
        UIColorRole.InputBackground => InputBackground,
        UIColorRole.Border => Border,
        UIColorRole.Selection => Selection,
        _ => Text,
    };

    /// <summary>The points a style's size role stands for.</summary>
    public static int Resolve(UIFontSizeRole role) => role switch
    {
        UIFontSizeRole.Caption => CaptionSize,
        UIFontSizeRole.Title => TitleSize,
        UIFontSizeRole.LargeTitle => LargeTitleSize,
        _ => TextSize,
    };

    /// <summary>How far a drop shadow reaches.</summary>
    public const int ShadowSize = 4;

    /// <summary>
    /// Fills a rectangle with a top-to-bottom gradient, one row at a time.
    /// </summary>
    public static void FillGradient(IPainter painter, int x, int y, int width, int height, UIColor top, UIColor bottom)
    {
        ArgumentNullException.ThrowIfNull(painter);
        for (var row = 0; row < height; row++)
        {
            var along = height == 1 ? 0 : (float)row / (height - 1);
            painter.FillRectangle(x, y + row, width, 1, Mix(top, bottom, along));
        }
    }

    /// <summary>How strong gel's highlight is along its top row, as white laid over the body.</summary>
    public const float GelShineTop = 0.75f;

    /// <summary>How strong gel's highlight is along its bottom row, where it ends with an edge, as Aqua's does.</summary>
    public const float GelShineBottom = 0.15f;

    /// <summary>How far down gel's highlight may reach, as a share of the shape's height.</summary>
    public const float GelShineReach = 0.45f;

    /// <summary>How far up gel's glow reaches, as a share of its height; the rows above it are the plain color.</summary>
    public const float GelBand = 0.3f;

    /// <summary>How much white gel's glow lays over its bottom row, easing in across <see cref="GelBand"/>.</summary>
    public const float GelGlow = 0.3f;

    /// <summary>How much more saturated the glow makes the bottom row, so a color brightens rather than greys.</summary>
    public const float GelGlowSaturation = 0.35f;

    /// <summary>
    /// Fills a shape with gel, Aqua's lit-from-above and glowing-from-below color: the body, which brightens toward
    /// its bottom edge, and a highlight of its own shape, set in from the body's sides and top, fading from strong to
    /// an edge (<see cref="GelShine"/>). Every gel the system draws, buttons, rails, and the traffic lights, comes
    /// from here, so they're one material.
    /// </summary>
    /// <param name="radius">The corners' radius; half the smaller side makes a pill, or a circle when it's square.</param>
    /// <param name="labelSize">
    /// The size of a label centered on the shape, or 0 for none. The highlight ends above the label's capitals, so the
    /// label reads as it does on the flat color; a shape too short for both has no highlight.
    /// </param>
    public static void FillGel(IPainter painter, int x, int y, int width, int height, int radius, UIColor color, int labelSize = 0)
    {
        ArgumentNullException.ThrowIfNull(painter);
        if (width <= 0 || height <= 0)
            return;

        var side = Math.Max(1, height / 8);
        var (top, end) = ShineRows(height, labelSize);
        var white = new UIColor(255, 255, 255);
        for (var row = 0; row < height; row++)
        {
            var inset = RoundedInset(row, width, height, radius);
            if (width - (2 * inset) <= 0)
                continue;

            painter.FillRectangle(x + inset, y + row, width - (2 * inset), 1, Gel(color, row, height));

            // The highlight's own rounded ends, kept a pixel inside the body's outline.
            var shine = GelShine(row, height, labelSize);
            if (shine <= 0)
                continue;

            var shineInset = Math.Max(inset + 1, side + RoundedInset(row - top, width - (2 * side), end - top, (end - top) / 2));
            var shineWidth = width - (2 * shineInset);
            if (shineWidth > 0)
                painter.FillRectangle(x + shineInset, y + row, shineWidth, 1, white with { Alpha = (byte)MathF.Round(255 * shine * color.Alpha / 255f) });
        }
    }

    /// <summary>
    /// The body's color at a row of gel <paramref name="height"/> tall: <paramref name="color"/> itself, brightening
    /// and saturating across the bottom <see cref="GelBand"/>.
    /// </summary>
    public static UIColor Gel(UIColor color, int row, int height)
    {
        if (height <= 1)
            return color;

        var along = Math.Clamp((float)row / (height - 1), 0, 1);
        if (along <= 1 - GelBand)
            return color;

        var rise = (along - (1 - GelBand)) / GelBand;
        var lighter = Mix(color, new UIColor(255, 255, 255, color.Alpha), GelGlow * rise * rise);
        return Saturate(lighter, GelGlowSaturation * rise * rise);
    }

    /// <summary>
    /// How much white gel's highlight lays over a row, from <see cref="GelShineTop"/> at its first row to
    /// <see cref="GelShineBottom"/> at its last, or 0 outside it.
    /// </summary>
    /// <param name="labelSize">As <see cref="FillGel"/> takes it.</param>
    public static float GelShine(int row, int height, int labelSize = 0)
    {
        var (top, end) = ShineRows(height, labelSize);
        if (row < top || row >= end)
            return 0;

        var along = end - top == 1 ? 0 : (float)(row - top) / (end - top - 1);
        return GelShineTop + ((GelShineBottom - GelShineTop) * along);
    }

    // The highlight's rows, from its first to one past its last: a row in from the top, down to GelShineReach, and
    // above a centered label's capitals, three rows below its line's top. Empty when there's no room.
    private static (int Top, int End) ShineRows(int height, int labelSize)
    {
        if (height < 3)
            return (0, 0);

        var top = Math.Max(1, height / 12);
        var end = Math.Max(top + 1, (int)MathF.Round(height * GelShineReach));
        if (labelSize > 0)
            end = Math.Min(end, ((height - (int)MathF.Ceiling(labelSize * 1.35f)) / 2) + 3);

        return end > top ? (top, end) : (0, 0);
    }

    // A color pushed away from the grey of its own brightness, so a little more saturated; a grey stays grey.
    private static UIColor Saturate(UIColor color, float amount)
    {
        var grey = (0.299f * color.Red) + (0.587f * color.Green) + (0.114f * color.Blue);
        byte Push(byte channel) => (byte)Math.Clamp(MathF.Round(grey + ((channel - grey) * (1 + amount))), 0, 255);
        return new UIColor(Push(color.Red), Push(color.Green), Push(color.Blue), color.Alpha);
    }

    /// <summary>
    /// Fills a pill of gel ringed by <paramref name="edge"/>, <paramref name="ring"/> pixels wide, as a text button
    /// is drawn: the edge fills the pill, and the gel fills it again, set in by the ring.
    /// </summary>
    public static void FillGelPill(IPainter painter, int x, int y, int width, int height, UIColor color, UIColor edge, int ring, int labelSize)
    {
        ArgumentNullException.ThrowIfNull(painter);
        var radius = Math.Min(width, height) / 2;
        FillRoundedGradient(painter, x, y, width, height, radius, edge, edge);
        FillGel(painter, x + ring, y + ring, width - (2 * ring), height - (2 * ring), radius - ring, color, labelSize);
    }

    /// <summary>
    /// Draws text heavier, for labels that should stand out, such as a button's or the app's menu: the system has one
    /// weight of its interface font, so the text is drawn twice, a pixel apart, and is a pixel wider than it measures.
    /// </summary>
    public static void DrawEmphasized(IPainter painter, string text, int x, int y, UIColor color, int size)
    {
        ArgumentNullException.ThrowIfNull(painter);
        painter.DrawText(text, x, y, color, size);
        painter.DrawText(text, x + 1, y, color, size);
    }

    /// <summary>Draws a one-pixel outline inside a rectangle.</summary>
    public static void Outline(IPainter painter, int x, int y, int width, int height, UIColor color)
    {
        ArgumentNullException.ThrowIfNull(painter);
        if (width <= 0 || height <= 0)
            return;

        painter.FillRectangle(x, y, width, 1, color);
        painter.FillRectangle(x, y + height - 1, width, 1, color);
        painter.FillRectangle(x, y, 1, height, color);
        painter.FillRectangle(x + width - 1, y, 1, height, color);
    }

    /// <summary>
    /// A gradient with rounded corners, row by row, since the canvas has no shapes of its own beyond rectangles.
    /// </summary>
    public static void FillRoundedGradient(IPainter painter, int x, int y, int width, int height, int radius, UIColor top, UIColor bottom)
    {
        ArgumentNullException.ThrowIfNull(painter);
        if (width <= 0 || height <= 0)
            return;

        for (var row = 0; row < height; row++)
        {
            var inset = RoundedInset(row, width, height, radius);
            var along = height == 1 ? 0 : (float)row / (height - 1);
            painter.FillRectangle(x + inset, y + row, width - (2 * inset), 1, Mix(top, bottom, along));
        }
    }

    /// <summary>
    /// How far a row of a rounded rectangle starts in from each side, so everything with rounded corners, such as
    /// a tile and the icon masked to it, has the same outline.
    /// </summary>
    public static int RoundedInset(int row, int width, int height, int radius)
    {
        radius = Math.Clamp(radius, 0, Math.Min(width, height) / 2);
        var fromEdge = Math.Min(row, height - 1 - row);
        if (fromEdge >= radius)
            return 0;

        var dy = radius - fromEdge - 0.5f;
        return (int)MathF.Round(radius - MathF.Sqrt(Math.Max(0, (radius * radius) - (dy * dy))));
    }

    /// <summary>A color part of the way from one color to another.</summary>
    public static UIColor Blend(UIColor from, UIColor to, float along) => Mix(from, to, Math.Clamp(along, 0, 1));

    private static UIColor Mix(UIColor from, UIColor to, float along) => new(
        (byte)MathF.Round(from.Red + ((to.Red - from.Red) * along)),
        (byte)MathF.Round(from.Green + ((to.Green - from.Green) * along)),
        (byte)MathF.Round(from.Blue + ((to.Blue - from.Blue) * along)),
        (byte)MathF.Round(from.Alpha + ((to.Alpha - from.Alpha) * along)));
}
