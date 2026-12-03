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

    /// <summary>How light pixels are, as WCAG's relative luminance, from 0 for black to 1 for white.</summary>
    /// <exception cref="ArgumentException">There are no pixels.</exception>
    public static Backdrop Measure(ReadOnlySpan<int> pixels)
    {
        if (pixels.IsEmpty)
            throw new ArgumentException("There are no pixels to measure.", nameof(pixels));

        var (darkest, lightest, total) = (int.MaxValue, 0, 0L);
        foreach (var pixel in pixels)
        {
            var luminance = Luminance65535((pixel >> 16) & 0xFF, (pixel >> 8) & 0xFF, pixel & 0xFF);
            darkest = Math.Min(darkest, luminance);
            lightest = Math.Max(lightest, luminance);
            total += luminance;
        }

        return new Backdrop(darkest / 65535f, lightest / 65535f, total / (float)pixels.Length / 65535f);
    }

    /// <summary>A color's relative luminance, as WCAG defines it, from 0 for black to 1 for white; its alpha is ignored.</summary>
    public static float Luminance(UIColor color) => Luminance65535(color.Red, color.Green, color.Blue) / 65535f;

    /// <summary>The contrast between two relative luminances, as WCAG defines it: from 1, none, to 21, black on white.</summary>
    public static float Contrast(float luminance, float other) =>
        (Math.Max(luminance, other) + 0.05f) / (Math.Min(luminance, other) + 0.05f);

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

/// <summary>How light what's behind a glass is, as relative luminances from 0 for black to 1 for white.</summary>
/// <param name="Darkest">Its darkest pixel's.</param>
/// <param name="Lightest">Its lightest pixel's.</param>
/// <param name="Mean">The average over all its pixels.</param>
public readonly record struct Backdrop(float Darkest, float Lightest, float Mean);
