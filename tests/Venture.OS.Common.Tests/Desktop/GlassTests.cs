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

        Assert.Equal(new Backdrop(luminance, luminance, luminance), backdrop);
    }

    [Fact]
    public void AMixedBackdropKnowsItsDarkestLightestAndAverage()
    {
        int[] pixels = [Black, White, Black, White];

        var backdrop = Glass.Measure(pixels);

        Assert.Equal(0f, backdrop.Darkest);
        Assert.Equal(1f, backdrop.Lightest);
        Assert.Equal(0.5f, backdrop.Mean, 0.0001f);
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
