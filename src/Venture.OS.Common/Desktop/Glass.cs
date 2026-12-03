using Venture.OS.Interface;

namespace Venture.OS.Desktop;

/// <summary>
/// What glass is made of: a blur of what's behind it, and a measure of how light that is, so its text can be chosen
/// to read on it.
/// </summary>
/// <remarks>
/// Both work on 0xAARRGGBB pixels, row by row, as <see cref="IPainter.ReadPixels"/> gives them, in integer
/// arithmetic, so the kernel and Roundhouse land on the same values. Neither allocates: the caller owns the buffers,
/// so drawing a frame doesn't.
/// </remarks>
public static class Glass
{
    /// <summary>How many times <see cref="Blur"/> runs its box over the pixels; three comes close to a Gaussian.</summary>
    public const int Passes = 3;

    /// <summary>How far the system's glass blurs what's behind it, each way.</summary>
    public const int BlurRadius = 8;

    // The most panes kept at once: the dock, three toasts, and a few history cards; past it, they start over.
    private const int KeptPanes = 12;

    private static readonly Dictionary<Pane, Frosting> Kept = [];
    private static int[] under = [];
    private static int[] scratch = [];

    // Each channel's value, 0 to 255, in linear light, scaled to 0 to 65535, as WCAG's relative luminance needs it.
    // Worked out ahead of time so the kernel needs no Math.Pow.
    private static readonly int[] LinearChannel =
    [
        0, 20, 40, 60, 80, 99, 119, 139, 159, 179, 199, 219, 241, 264, 288, 313,
        340, 367, 396, 427, 458, 491, 526, 562, 599, 637, 677, 718, 761, 805, 851, 898,
        947, 997, 1048, 1101, 1156, 1212, 1270, 1330, 1391, 1453, 1517, 1583, 1651, 1720, 1790, 1863,
        1937, 2013, 2090, 2170, 2250, 2333, 2418, 2504, 2592, 2681, 2773, 2866, 2961, 3058, 3157, 3258,
        3360, 3464, 3570, 3678, 3788, 3900, 4014, 4129, 4247, 4366, 4488, 4611, 4736, 4864, 4993, 5124,
        5257, 5392, 5530, 5669, 5810, 5953, 6099, 6246, 6395, 6547, 6700, 6856, 7014, 7174, 7335, 7500,
        7666, 7834, 8004, 8177, 8352, 8528, 8708, 8889, 9072, 9258, 9445, 9635, 9828, 10022, 10219, 10417,
        10619, 10822, 11028, 11235, 11446, 11658, 11873, 12090, 12309, 12530, 12754, 12980, 13209, 13440, 13673, 13909,
        14146, 14387, 14629, 14874, 15122, 15371, 15623, 15878, 16135, 16394, 16656, 16920, 17187, 17456, 17727, 18001,
        18277, 18556, 18837, 19121, 19407, 19696, 19987, 20281, 20577, 20876, 21177, 21481, 21787, 22096, 22407, 22721,
        23038, 23357, 23678, 24002, 24329, 24658, 24990, 25325, 25662, 26001, 26344, 26688, 27036, 27386, 27739, 28094,
        28452, 28813, 29176, 29542, 29911, 30282, 30656, 31033, 31412, 31794, 32179, 32567, 32957, 33350, 33745, 34143,
        34544, 34948, 35355, 35764, 36176, 36591, 37008, 37429, 37852, 38278, 38706, 39138, 39572, 40009, 40449, 40891,
        41337, 41785, 42236, 42690, 43147, 43606, 44069, 44534, 45002, 45473, 45947, 46423, 46903, 47385, 47871, 48359,
        48850, 49344, 49841, 50341, 50844, 51349, 51858, 52369, 52884, 53401, 53921, 54445, 54971, 55500, 56032, 56567,
        57105, 57646, 58190, 58737, 59287, 59840, 60396, 60955, 61517, 62082, 62650, 63221, 63795, 64372, 64952, 65535,
    ];

    /// <summary>
    /// Blurs pixels in place: a box <paramref name="radius"/> pixels each side, across and then down,
    /// <see cref="Passes"/> times. Pixels past an edge count as the edge's own, so a plain color stays plain to its
    /// edges. The result is opaque.
    /// </summary>
    /// <param name="pixels">The pixels, <paramref name="width"/> by <paramref name="height"/>, row by row.</param>
    /// <param name="width">How many pixels across.</param>
    /// <param name="height">How many rows.</param>
    /// <param name="radius">How far the blur reaches each side; 0 leaves the pixels as they are.</param>
    /// <param name="scratch">Room for the work between passes, at least as long as the pixels.</param>
    /// <exception cref="ArgumentOutOfRangeException">A size or the radius is negative, or the radius is too large.</exception>
    /// <exception cref="ArgumentException">The pixels aren't <paramref name="width"/> by <paramref name="height"/>, or the scratch is too short.</exception>
    public static void Blur(Span<int> pixels, int width, int height, int radius, Span<int> scratch)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(width);
        ArgumentOutOfRangeException.ThrowIfNegative(height);
        ArgumentOutOfRangeException.ThrowIfNegative(radius);

        // A box any wider than this could overflow a channel's sum.
        ArgumentOutOfRangeException.ThrowIfGreaterThan(radius, 1024);
        if ((long)width * height != pixels.Length)
            throw new ArgumentException($"The pixels are {pixels.Length} long, not {width} by {height}.", nameof(pixels));
        if (scratch.Length < pixels.Length)
            throw new ArgumentException($"The scratch is {scratch.Length} long, shorter than the {pixels.Length} pixels.", nameof(scratch));
        if (radius == 0 || pixels.IsEmpty)
            return;

        var work = scratch[..pixels.Length];
        for (var pass = 0; pass < Passes; pass++)
        {
            // Across, from the pixels into the scratch, then down, back into the pixels.
            for (var y = 0; y < height; y++)
                BoxLine(pixels, work, y * width, 1, width, radius);
            for (var x = 0; x < width; x++)
                BoxLine(work, pixels, x, width, height, radius);
        }
    }

    /// <summary>How light pixels are: the darkest and the lightest, by WCAG's relative luminance, and the average.</summary>
    /// <exception cref="ArgumentException">There are no pixels.</exception>
    public static Backdrop Measure(ReadOnlySpan<int> pixels)
    {
        if (pixels.IsEmpty)
            throw new ArgumentException("There are no pixels to measure.", nameof(pixels));

        var (darkest, lightest) = (pixels[0], pixels[0]);
        var (darkestLuminance, lightestLuminance, total) = (int.MaxValue, -1, 0L);
        foreach (var pixel in pixels)
        {
            var luminance = Luminance65535((pixel >> 16) & 0xFF, (pixel >> 8) & 0xFF, pixel & 0xFF);
            if (luminance < darkestLuminance)
                (darkest, darkestLuminance) = (pixel, luminance);
            if (luminance > lightestLuminance)
                (lightest, lightestLuminance) = (pixel, luminance);
            total += luminance;
        }

        return new Backdrop(Color(darkest), Color(lightest), total / (float)pixels.Length / 65535f);
    }

    /// <summary>
    /// How opaque <paramref name="tint"/> must be, at least its own alpha, for <paramref name="ink"/> to reach
    /// <paramref name="contrast"/> on it over every part of <paramref name="backdrop"/>, with and without
    /// <paramref name="gloss"/> over it; 255 when nothing less will do.
    /// </summary>
    /// <remarks>
    /// It tries the backdrop's darkest and lightest colors, the worst for light and dark ink, blended as
    /// <see cref="FrameBuffer.Fill"/> blends, so the answer is the one the screen shows.
    /// </remarks>
    public static byte TintAlpha(Backdrop backdrop, UIColor tint, UIColor gloss, UIColor ink, float contrast)
    {
        var inkLuminance = Luminance(ink);
        for (var alpha = (int)tint.Alpha; alpha < 255; alpha++)
        {
            var layer = tint with { Alpha = (byte)alpha };
            if (Reads(Over(layer, backdrop.Darkest)) && Reads(Over(layer, backdrop.Lightest)))
                return (byte)alpha;
        }

        return 255;

        bool Reads(UIColor under) =>
            Contrast(inkLuminance, Luminance(under)) >= contrast && Contrast(inkLuminance, Luminance(Over(gloss, under))) >= contrast;
    }

    /// <summary>A color's relative luminance, as WCAG defines it, from 0 for black to 1 for white; its alpha is ignored.</summary>
    public static float Luminance(UIColor color) => Luminance65535(color.Red, color.Green, color.Blue) / 65535f;

    /// <summary>The contrast between two relative luminances, as WCAG defines it: from 1, none, to 21, black on white.</summary>
    public static float Contrast(float luminance, float other) =>
        (Math.Max(luminance, other) + 0.05f) / (Math.Min(luminance, other) + 0.05f);

    /// <summary>
    /// Frosts a pane: reads what's under it, blurs it <paramref name="blurRadius"/> pixels each way, and draws that
    /// inside its rounded outline, leaving what's outside as it was. With <paramref name="opaque"/>, as Reduce
    /// Transparency asks, it fills the outline with <paramref name="surface"/> instead, and reads nothing.
    /// </summary>
    /// <returns>How light what it drew is, for <see cref="TintAlpha"/>.</returns>
    /// <remarks>
    /// Only the part on the screen is read, so a pane sliding in from an edge doesn't blur the black beyond it in.
    /// It keeps each pane's backdrop and blur between frames, and blurs again only when what's behind has changed;
    /// the desktop draws one frame at a time, on one thread.
    /// </remarks>
    public static Backdrop Frost(IPainter painter, UIRect pane, int cornerRadius, int blurRadius, bool opaque, UIColor surface)
    {
        ArgumentNullException.ThrowIfNull(painter);
        var (x, y, width, height) = ((int)pane.X, (int)pane.Y, (int)pane.Width, (int)pane.Height);
        if (opaque || width <= 0 || height <= 0)
        {
            DesktopTheme.FillRoundedGradient(painter, x, y, width, height, cornerRadius, surface with { Alpha = 255 }, surface with { Alpha = 255 });
            return new Backdrop(surface, surface, Luminance(surface));
        }

        // The part on the screen; the rounded outline is worked out against the whole pane.
        var (left, top) = (Math.Max(x, 0), Math.Max(y, 0));
        var (right, bottom) = (Math.Min(x + width, painter.Width), Math.Min(y + height, painter.Height));
        if (right <= left || bottom <= top)
            return new Backdrop(surface, surface, Luminance(surface));

        var (shownWidth, shownHeight) = (right - left, bottom - top);
        var count = shownWidth * shownHeight;
        if (under.Length < count)
            (under, scratch) = (new int[count], new int[count]);
        painter.ReadPixels(under, left, top, shownWidth, shownHeight);

        // Most frames change nothing behind a pane, such as when only the pointer moves, so a pane whose backdrop
        // reads as it did last time draws the blur it made then.
        var key = new Pane(left, top, shownWidth, shownHeight, x, y, width, height, cornerRadius, blurRadius);
        if (Kept.TryGetValue(key, out var kept) && Same(under, kept.Under))
        {
            painter.DrawPixels(kept.Frosted, left, top, shownWidth, shownHeight);
            return kept.Backdrop;
        }

        if (kept is null)
        {
            if (Kept.Count >= KeptPanes)
                Kept.Clear();
            kept = new Frosting(new int[count], new int[count]);
            Kept[key] = kept;
        }

        under.AsSpan(0, count).CopyTo(kept.Under);
        under.AsSpan(0, count).CopyTo(kept.Frosted);
        var frosted = kept.Frosted;
        Blur(frosted, shownWidth, shownHeight, blurRadius, scratch);

        // Outside the rounded corners, what was there stays.
        for (var row = 0; row < shownHeight; row++)
        {
            var inset = DesktopTheme.RoundedInset(top + row - y, width, height, cornerRadius);
            if (inset == 0)
                continue;
            for (var column = 0; column < shownWidth; column++)
            {
                var along = left + column - x;
                if (along < inset || along >= width - inset)
                    frosted[(row * shownWidth) + column] = under[(row * shownWidth) + column];
            }
        }

        kept.Backdrop = Measure(frosted);
        painter.DrawPixels(frosted, left, top, shownWidth, shownHeight);
        return kept.Backdrop;
    }

    // Whether what was read is what was kept; a plain loop, which any compiler takes.
    private static bool Same(int[] read, int[] kept)
    {
        for (var index = 0; index < kept.Length; index++)
        {
            if (read[index] != kept[index])
                return false;
        }

        return true;
    }

    /// <summary>
    /// Finishes a frosted pane: <paramref name="tint"/> over it, <paramref name="gloss"/> over its top half, as
    /// Tiger's bright band, and <paramref name="edge"/> around its rounded outline. Only the menu bar has a gloss;
    /// the dock and cards pass a clear one.
    /// </summary>
    public static void Finish(IPainter painter, UIRect pane, int cornerRadius, UIColor tint, UIColor gloss, UIColor edge)
    {
        ArgumentNullException.ThrowIfNull(painter);
        var (x, y, width, height) = ((int)pane.X, (int)pane.Y, (int)pane.Width, (int)pane.Height);
        if (width <= 0 || height <= 0)
            return;

        DesktopTheme.FillRoundedGradient(painter, x, y, width, height, cornerRadius, tint, tint);
        for (var row = 0; gloss.Alpha > 0 && row < height / 2; row++)
        {
            var inset = DesktopTheme.RoundedInset(row, width, height, cornerRadius);
            painter.FillRectangle(x + inset, y + row, width - (2 * inset), 1, gloss);
        }

        Outline(painter, x, y, width, height, cornerRadius, edge);
    }

    // A one-pixel line around a rounded rectangle, joined where the corners step in.
    private static void Outline(IPainter painter, int x, int y, int width, int height, int radius, UIColor color)
    {
        for (var row = 0; row < height; row++)
        {
            var inset = DesktopTheme.RoundedInset(row, width, height, radius);
            if (row == 0 || row == height - 1)
            {
                painter.FillRectangle(x + inset, y + row, width - (2 * inset), 1, color);
                continue;
            }

            // Toward the nearer edge, the next row's inset, so the line reaches across the corner's step.
            var nearer = DesktopTheme.RoundedInset(row < height / 2 ? row - 1 : row + 1, width, height, radius);
            var span = Math.Max(1, nearer - inset);
            painter.FillRectangle(x + inset, y + row, span, 1, color);
            painter.FillRectangle(x + width - inset - span, y + row, span, 1, color);
        }
    }

    // A color laid over another, as FrameBuffer.Fill lays it.
    private static UIColor Over(UIColor top, UIColor under)
    {
        int Mix(int over, int below) => ((below * (255 - top.Alpha)) + (over * top.Alpha)) / 255;
        return new UIColor((byte)Mix(top.Red, under.Red), (byte)Mix(top.Green, under.Green), (byte)Mix(top.Blue, under.Blue));
    }

    private static UIColor Color(int pixel) => new((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel);

    // The weights are WCAG's, 0.2126, 0.7152, and 0.0722, out of 65536, so they add up to it exactly.
    private static int Luminance65535(int red, int green, int blue) =>
        (int)(((13933L * LinearChannel[red]) + (46871L * LinearChannel[green]) + (4732L * LinearChannel[blue])) >> 16);

    // One box over one line, row or column: count pixels from start, step apart; the edges repeat.
    private static void BoxLine(ReadOnlySpan<int> from, Span<int> into, int start, int step, int count, int radius)
    {
        var size = (2 * radius) + 1;
        var (red, green, blue) = (0, 0, 0);
        for (var offset = -radius; offset <= radius; offset++)
        {
            var pixel = from[start + (Math.Clamp(offset, 0, count - 1) * step)];
            red += (pixel >> 16) & 0xFF;
            green += (pixel >> 8) & 0xFF;
            blue += pixel & 0xFF;
        }

        for (var index = 0; index < count; index++)
        {
            into[start + (index * step)] = unchecked((int)0xFF000000u) | ((red / size) << 16) | ((green / size) << 8) | (blue / size);

            // Slide the box one along: the pixel leaving at its back out, the one arriving at its front in.
            var leaving = from[start + (Math.Max(index - radius, 0) * step)];
            var arriving = from[start + (Math.Min(index + radius + 1, count - 1) * step)];
            red += ((arriving >> 16) & 0xFF) - ((leaving >> 16) & 0xFF);
            green += ((arriving >> 8) & 0xFF) - ((leaving >> 8) & 0xFF);
            blue += (arriving & 0xFF) - (leaving & 0xFF);
        }
    }
}

/// <summary>How light what's behind a glass is.</summary>
/// <param name="Darkest">Its darkest color, by relative luminance.</param>
/// <param name="Lightest">Its lightest color.</param>
/// <param name="Mean">Its average relative luminance, from 0 for black to 1 for white.</param>
public readonly record struct Backdrop(UIColor Darkest, UIColor Lightest, float Mean);

// Where a frosted pane is: the part on the screen, the whole pane its corners are rounded against, and the blur.
internal readonly record struct Pane(
    int Left, int Top, int ShownWidth, int ShownHeight, int X, int Y, int Width, int Height, int CornerRadius, int BlurRadius);

// A pane's last backdrop as read, its blur, and how light that was. DrawPixels takes a whole array, so each pane
// keeps its own, its size, rather than allocating one a frame.
internal sealed class Frosting(int[] under, int[] frosted)
{
    public int[] Under { get; } = under;

    public int[] Frosted { get; } = frosted;

    public Backdrop Backdrop { get; set; }
}
