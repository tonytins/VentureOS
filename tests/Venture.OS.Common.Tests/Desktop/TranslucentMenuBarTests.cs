using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>
/// The menu bar as glass, when the look asks for it: the wallpaper behind it shows through, its text is dark or light
/// to read on it, and Reduce Transparency, or the classic style, draws the opaque bar.
/// </summary>
[Collection(nameof(AppearanceCollection))]
public sealed class TranslucentMenuBarTests : IDisposable
{
    private readonly DesktopLook before = DesktopAppearance.Current;
    private readonly MenuBar bar = new() { Status = "Thu 3:44 AM" };

    public void Dispose()
    {
        DesktopAppearance.Use(before);
        DesktopTheme.Use(DesktopPalette.Light);
    }

    [Fact]
    public void ClassicIsTheOpaqueBarWithThePalettesText()
    {
        var red = Draw(new UIColor(255, 0, 0), MenuBarStyle.Classic, dark: false);

        Assert.Equal(DesktopTheme.Text, ClockColor(red));
        Assert.Equal(red.At(200, 15), Draw(new UIColor(0, 0, 255), MenuBarStyle.Classic, dark: false).At(200, 15));
    }

    [Fact]
    public void GlassShowsTheWallpaperBehindIt()
    {
        var red = Draw(new UIColor(180, 0, 0), MenuBarStyle.Translucent, dark: true);
        var blue = Draw(new UIColor(0, 0, 180), MenuBarStyle.Translucent, dark: true);

        var (onRed, onBlue) = (red.At(200, 15), blue.At(200, 15));
        Assert.True(Red(onRed) > Blue(onRed), $"over red: {onRed:X8}");
        Assert.True(Blue(onBlue) > Red(onBlue), $"over blue: {onBlue:X8}");
    }

    [Fact]
    public void GlassOverALightWallpaperTakesDarkText()
    {
        var painter = Draw(new UIColor(250, 250, 250), MenuBarStyle.Translucent, dark: true);

        var text = ClockColor(painter);
        Assert.True(Glass.Luminance(text) < 0.1f, $"{text}");
        Assert.True(Glass.Contrast(Glass.Luminance(text), Glass.Luminance(Color(painter.At(300, 15)))) >= 4.5f);
    }

    [Fact]
    public void GlassOverADarkWallpaperTakesLightText()
    {
        var painter = Draw(new UIColor(10, 10, 12), MenuBarStyle.Translucent, dark: false);

        var text = ClockColor(painter);
        Assert.True(Glass.Luminance(text) > 0.9f, $"{text}");
        Assert.True(Glass.Contrast(Glass.Luminance(text), Glass.Luminance(Color(painter.At(300, 15)))) >= 4.5f);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TextOnGlassReadsOverBlackAndWhiteAlike(bool dark)
    {
        DesktopTheme.Use(DesktopPalette.Create(DesktopPalette.StandardAccent, dark));
        var (black, white) = (new UIColor(0, 0, 0), new UIColor(255, 255, 255));

        var (glass, alpha) = MenuBar.GlassFor(new Backdrop(black, white, 0.5f));
        var (tint, gloss, text) = (glass.MenuBarGlass with { Alpha = alpha }, glass.MenuBarGloss, glass.Text);

        foreach (var under in new[] { black, white })
        {
            var behind = Over(tint, under);
            foreach (var shown in new[] { behind, Over(gloss, behind) })
                Assert.True(Glass.Contrast(Glass.Luminance(text), Glass.Luminance(shown)) >= 4.5f, $"{text} on {shown}");
        }
    }

    [Fact]
    public void GlassThatTurnsTakesTheOtherPalettesSheenWithItsText()
    {
        var painter = Draw(new UIColor(10, 10, 12), MenuBarStyle.Translucent, dark: false);

        var dark = DesktopTheme.Palette.Opposite;
        Assert.Equal(dark.Text, ClockColor(painter));
        Assert.True(Red(painter.At(300, 0)) < 128, $"the sheen is the dark palette's faint one: {painter.At(300, 0):X8}");
    }

    [Fact]
    public void ReduceTransparencyDrawsTheClassicBar()
    {
        var reduced = Draw(new UIColor(255, 0, 0), MenuBarStyle.Translucent, dark: false, reduce: true);
        var classic = Draw(new UIColor(255, 0, 0), MenuBarStyle.Classic, dark: false);

        Assert.Equal(classic.Pixels, reduced.Pixels);
    }

    private RecordingPainter Draw(UIColor wallpaper, MenuBarStyle style, bool dark, bool reduce = false)
    {
        DesktopAppearance.Use(before with { MenuBar = style, ReduceTransparency = reduce });
        DesktopTheme.Use(DesktopPalette.Create(DesktopPalette.StandardAccent, dark));
        var painter = new RecordingPainter(400, 60);
        painter.FillRectangle(0, 0, 400, 60, wallpaper);
        bar.Draw(painter);
        return painter;
    }

    private static UIColor ClockColor(RecordingPainter painter) => painter.Texts.Single(text => text.Text == "Thu 3:44 AM").Color;

    private static UIColor Color(int pixel) => new((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel);

    private static int Red(int pixel) => (pixel >> 16) & 0xFF;

    private static int Blue(int pixel) => pixel & 0xFF;

    private static UIColor Over(UIColor top, UIColor under)
    {
        int Mix(int over, int below) => ((below * (255 - top.Alpha)) + (over * top.Alpha)) / 255;
        return new UIColor((byte)Mix(top.Red, under.Red), (byte)Mix(top.Green, under.Green), (byte)Mix(top.Blue, under.Blue));
    }
}
