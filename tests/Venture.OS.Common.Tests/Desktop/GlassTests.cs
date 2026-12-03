using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>Glass's blur and its measure of how light a backdrop is.</summary>
public sealed class GlassTests
{
    private const int Black = unchecked((int)0xFF000000u);
    private const int White = unchecked((int)0xFFFFFFFFu);

    [Fact]
    public void APlainColorStaysPlainToItsEdges()
    {
        var pixels = Filled(9, 5, unchecked((int)0xFF3584E4u));

        Blur(pixels, 9, 5, radius: 3);

        Assert.All(pixels, pixel => Assert.Equal(unchecked((int)0xFF3584E4u), pixel));
    }

    [Fact]
    public void ABrightPointSpreadsEvenlyEachWay()
    {
        var pixels = Filled(21, 21, Black);
        pixels[(10 * 21) + 10] = White;

        Blur(pixels, 21, 21, radius: 2);

        var center = Red(pixels[(10 * 21) + 10]);
        Assert.InRange(center, 1, 254);
        Assert.Equal(Red(pixels[(10 * 21) + 7]), Red(pixels[(10 * 21) + 13]));
        Assert.Equal(Red(pixels[(7 * 21) + 10]), Red(pixels[(13 * 21) + 10]));
        Assert.Equal(Red(pixels[(10 * 21) + 7]), Red(pixels[(7 * 21) + 10]));
        Assert.True(Red(pixels[(10 * 21) + 8]) < center);
        Assert.Equal(0, Red(pixels[0]));
    }

    [Fact]
    public void AnEdgeBetweenTwoColorsSoftens()
    {
        // Black on the left half, white on the right.
        var pixels = new int[20 * 4];
        for (var index = 0; index < pixels.Length; index++)
            pixels[index] = index % 20 < 10 ? Black : White;

        Blur(pixels, 20, 4, radius: 2);

        int[] row = [.. Enumerable.Range(0, 20).Select(x => Red(pixels[x]))];
        Assert.Equal(0, row[0]);
        Assert.Equal(255, row[19]);
        Assert.InRange(row[9], 1, 254);
        Assert.InRange(row[10], 1, 254);
        Assert.Equal(row.Order(), row);
    }

    [Fact]
    public void ARadiusOfNothingLeavesThePixelsAlone()
    {
        int[] pixels = [Black, White, unchecked((int)0x80123456), White];

        Blur(pixels, 2, 2, radius: 0);

        Assert.Equal([Black, White, unchecked((int)0x80123456), White], pixels);
    }

    [Fact]
    public void TheBlurIsOpaque()
    {
        int[] pixels = [0x00FF0000, 0x00FF0000, 0x00FF0000];

        Blur(pixels, 3, 1, radius: 1);

        Assert.All(pixels, pixel => Assert.Equal(unchecked((int)0xFFFF0000u), pixel));
    }

    [Fact]
    public void ALineOnePixelWideBlursAlongItsLength()
    {
        int[] pixels = [Black, Black, White, Black, Black];

        Blur(pixels, 1, 5, radius: 1);

        Assert.True(Red(pixels[1]) > 0);
        Assert.Equal(Red(pixels[1]), Red(pixels[3]));
    }

    [Fact]
    public void TheBlurRefusesPixelsThatArentTheSizeGiven()
    {
        var pixels = new int[10];
        var scratch = new int[10];

        Assert.Throws<ArgumentException>(() => Glass.Blur(pixels, 3, 3, 1, scratch));
        Assert.Throws<ArgumentException>(() => Glass.Blur(pixels, 5, 2, 1, new int[9]));
        Assert.Throws<ArgumentOutOfRangeException>(() => Glass.Blur(pixels, 5, 2, -1, scratch));
        Assert.Throws<ArgumentOutOfRangeException>(() => Glass.Blur(pixels, 5, 2, 1025, scratch));
        Assert.Throws<ArgumentOutOfRangeException>(() => Glass.Blur(pixels, -5, -2, 1, scratch));
    }

    [Fact]
    public void NoPixelsIsNothingToBlur()
    {
        Glass.Blur([], 0, 0, 4, []);
        Glass.Blur([], 0, 7, 4, []);
    }

    [Fact]
    public void AScratchLongerThanThePixelsIsFine()
    {
        var pixels = Filled(4, 4, White);

        Glass.Blur(pixels, 4, 4, 1, new int[100]);

        Assert.All(pixels, pixel => Assert.Equal(White, pixel));
    }

    [Theory]
    [InlineData(0xFF000000u, 0f)]
    [InlineData(0xFFFFFFFFu, 1f)]
    public void BlackAndWhiteMeasureAtTheEnds(uint pixel, float luminance)
    {
        var backdrop = Glass.Measure(Filled(3, 3, unchecked((int)pixel)));

        var color = new UIColor((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel);
        Assert.Equal(new Backdrop(color, color, luminance), backdrop);
    }

    [Fact]
    public void AMixedBackdropKnowsItsDarkestLightestAndAverage()
    {
        int[] pixels = [Black, White, unchecked((int)0xFF3584E4u), White];

        var backdrop = Glass.Measure(pixels);

        Assert.Equal(new UIColor(0, 0, 0), backdrop.Darkest);
        Assert.Equal(new UIColor(255, 255, 255), backdrop.Lightest);
        Assert.Equal((2f + Glass.Luminance(new UIColor(0x35, 0x84, 0xE4))) / 4, backdrop.Mean, 0.0001f);
    }

    [Fact]
    public void MeasuringNothingIsRefused()
    {
        Assert.Throws<ArgumentException>(() => Glass.Measure([]));
    }

    [Fact]
    public void LuminanceIsWcagsForEveryChannelValue()
    {
        for (var value = 0; value < 256; value++)
        {
            Assert.Equal(Wcag((byte)value, 0, 0), Glass.Luminance(new UIColor((byte)value, 0, 0)), 0.0002f);
            Assert.Equal(Wcag(0, (byte)value, 0), Glass.Luminance(new UIColor(0, (byte)value, 0)), 0.0002f);
            Assert.Equal(Wcag(0, 0, (byte)value), Glass.Luminance(new UIColor(0, 0, (byte)value)), 0.0002f);
        }

        Assert.Equal(Wcag(0x35, 0x84, 0xE4), Glass.Luminance(new UIColor(0x35, 0x84, 0xE4)), 0.0002f);
    }

    [Fact]
    public void ContrastIsWcags()
    {
        Assert.Equal(21f, Glass.Contrast(0f, 1f), 0.001f);
        Assert.Equal(21f, Glass.Contrast(1f, 0f), 0.001f);
        Assert.Equal(1f, Glass.Contrast(0.3f, 0.3f), 0.001f);
    }

    [Fact]
    public void ATintThatAlreadyReadsStaysAsThin()
    {
        var backdrop = new Backdrop(new UIColor(0, 0, 0), new UIColor(20, 20, 20), 0.005f);

        var alpha = Glass.TintAlpha(backdrop, new UIColor(34, 34, 38, 150), Clear, new UIColor(255, 255, 255), 4.5f);

        Assert.Equal(150, alpha);
    }

    [Fact]
    public void ATintThickensJustEnoughForInkToReadOverTheLightestPart()
    {
        var backdrop = new Backdrop(new UIColor(0, 0, 0), new UIColor(255, 255, 255), 0.5f);
        var (tint, ink) = (new UIColor(34, 34, 38, 150), new UIColor(255, 255, 255));

        var alpha = Glass.TintAlpha(backdrop, tint, Clear, ink, 4.5f);

        Assert.InRange(alpha, 151, 254);
        Assert.True(ContrastOver(tint with { Alpha = alpha }, backdrop.Lightest, ink) >= 4.5f);
        Assert.True(ContrastOver(tint with { Alpha = (byte)(alpha - 1) }, backdrop.Lightest, ink) < 4.5f);
    }

    [Fact]
    public void TheGlossCountsAgainstLightInk()
    {
        var backdrop = new Backdrop(new UIColor(160, 160, 160), new UIColor(160, 160, 160), 0.35f);
        var (tint, ink) = (new UIColor(34, 34, 38, 100), new UIColor(255, 255, 255));

        var plain = Glass.TintAlpha(backdrop, tint, Clear, ink, 4.5f);
        var glossed = Glass.TintAlpha(backdrop, tint, new UIColor(255, 255, 255, 60), ink, 4.5f);

        Assert.True(glossed > plain);
    }

    [Fact]
    public void InkThatCantReadOnAnyTintAsksForOpaque()
    {
        // Gray ink on a gray tint over gray never reaches 3 to 1, however thick the tint.
        var gray = new UIColor(128, 128, 128);
        var backdrop = new Backdrop(gray, gray, Glass.Luminance(gray));

        Assert.Equal(255, Glass.TintAlpha(backdrop, gray with { Alpha = 10 }, Clear, gray, 3f));
    }

    [Fact]
    public void FrostingBlursWhatsBehindInsideThePaneOnly()
    {
        // Black on the left, white on the right, with the pane across the line between them.
        var painter = new RecordingPainter(40, 20);
        painter.FillRectangle(0, 0, 20, 20, new UIColor(0, 0, 0));
        painter.FillRectangle(20, 0, 20, 20, new UIColor(255, 255, 255));

        var backdrop = Glass.Frost(painter, new UIRect(10, 5, 20, 10), 0, 3, opaque: false, new UIColor(9, 9, 9));

        Assert.InRange(Red(painter.At(19, 10)), 1, 254);
        Assert.InRange(Red(painter.At(20, 10)), 1, 254);
        Assert.Equal(0, Red(painter.At(19, 4)));
        Assert.Equal(255, Red(painter.At(20, 15)));
        Assert.Equal(new UIColor(0, 0, 0), backdrop.Darkest);
        Assert.Equal(new UIColor(255, 255, 255), backdrop.Lightest);
    }

    [Fact]
    public void FrostingLeavesWhatsOutsideItsRoundedCorners()
    {
        var painter = new RecordingPainter(40, 40);
        painter.FillRectangle(0, 0, 40, 40, new UIColor(0, 0, 0));
        painter.FillRectangle(10, 10, 1, 1, new UIColor(255, 255, 255));

        Glass.Frost(painter, new UIRect(10, 10, 20, 20), 8, 3, opaque: false, new UIColor(9, 9, 9));

        Assert.Equal(255, Red(painter.At(10, 10)));
        Assert.True(Red(painter.At(14, 14)) > 0);
    }

    [Fact]
    public void FrostingReadsOnlyWhatsOnTheScreen()
    {
        // A white screen, and a pane half off its right edge: nothing dark from beyond it is blurred in.
        var painter = new RecordingPainter(30, 20);
        painter.FillRectangle(0, 0, 30, 20, new UIColor(255, 255, 255));

        var backdrop = Glass.Frost(painter, new UIRect(20, 5, 20, 10), 0, 4, opaque: false, new UIColor(9, 9, 9));

        Assert.Equal(new UIColor(255, 255, 255), backdrop.Darkest);
        Assert.Equal(White, painter.At(29, 10));
    }

    [Fact]
    public void APaneOverTheSameBackdropDrawsTheSameAgain()
    {
        var first = HalfAndHalf();
        var second = HalfAndHalf();

        Glass.Frost(first, new UIRect(6, 3, 21, 11), 4, 3, opaque: false, new UIColor(9, 9, 9));
        Glass.Frost(second, new UIRect(6, 3, 21, 11), 4, 3, opaque: false, new UIColor(9, 9, 9));

        Assert.Equal(first.Pixels, second.Pixels);
    }

    [Fact]
    public void APaneWhoseBackdropChangedIsBlurredAgain()
    {
        var pane = new UIRect(7, 4, 19, 9);
        Glass.Frost(HalfAndHalf(), pane, 0, 3, opaque: false, new UIColor(9, 9, 9));
        var white = new RecordingPainter(40, 20);
        white.FillRectangle(0, 0, 40, 20, new UIColor(255, 255, 255));

        var backdrop = Glass.Frost(white, pane, 0, 3, opaque: false, new UIColor(9, 9, 9));

        Assert.Equal(White, white.At(10, 8));
        Assert.Equal(new UIColor(255, 255, 255), backdrop.Darkest);
    }

    [Fact]
    public void OpaqueGlassIsTheSurfaceAndReadsNothing()
    {
        var painter = new RecordingPainter(30, 20);
        painter.FillRectangle(0, 0, 30, 20, new UIColor(255, 0, 0));
        var surface = new UIColor(34, 34, 38);

        var backdrop = Glass.Frost(painter, new UIRect(5, 5, 20, 10), 0, 4, opaque: true, surface);

        Assert.Equal(new Backdrop(surface, surface, Glass.Luminance(surface)), backdrop);
        Assert.Equal(unchecked((int)0xFF222226u), painter.At(10, 10));
        Assert.Equal(unchecked((int)0xFFFF0000u), painter.At(4, 4));
    }

    [Fact]
    public void FinishingGlossesTheTopHalfAndEdgesTheOutline()
    {
        var painter = new RecordingPainter(30, 30);
        painter.FillRectangle(0, 0, 30, 30, new UIColor(0, 0, 0));

        Glass.Finish(painter, new UIRect(5, 5, 20, 20), 0, new UIColor(0, 0, 0, 0), new UIColor(255, 255, 255, 100),
            new UIColor(255, 0, 0));

        Assert.Equal(unchecked((int)0xFFFF0000u), painter.At(5, 5));
        Assert.Equal(unchecked((int)0xFFFF0000u), painter.At(24, 24));
        Assert.Equal(unchecked((int)0xFFFF0000u), painter.At(5, 20));
        Assert.True(Red(painter.At(12, 8)) > 0, "the top half is glossed");
        Assert.Equal(0, Red(painter.At(12, 20)));
        Assert.Equal(0, Red(painter.At(4, 4)));
    }

    private static readonly UIColor Clear = new(255, 255, 255, 0);

    private static RecordingPainter HalfAndHalf()
    {
        var painter = new RecordingPainter(40, 20);
        painter.FillRectangle(0, 0, 20, 20, new UIColor(0, 0, 0));
        painter.FillRectangle(20, 0, 20, 20, new UIColor(255, 255, 255));
        return painter;
    }

    private static float ContrastOver(UIColor tint, UIColor under, UIColor ink)
    {
        int Mix(int over, int below) => ((below * (255 - tint.Alpha)) + (over * tint.Alpha)) / 255;
        var blended = new UIColor((byte)Mix(tint.Red, under.Red), (byte)Mix(tint.Green, under.Green), (byte)Mix(tint.Blue, under.Blue));
        return Glass.Contrast(Glass.Luminance(ink), Glass.Luminance(blended));
    }

    private static void Blur(int[] pixels, int width, int height, int radius) =>
        Glass.Blur(pixels, width, height, radius, new int[pixels.Length]);

    private static int[] Filled(int width, int height, int pixel) => Enumerable.Repeat(pixel, width * height).ToArray();

    private static int Red(int pixel) => (pixel >> 16) & 0xFF;

    private static float Wcag(byte red, byte green, byte blue) =>
        (float)((0.2126 * Linear(red)) + (0.7152 * Linear(green)) + (0.0722 * Linear(blue)));

    private static double Linear(byte channel)
    {
        var value = channel / 255.0;
        return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}
