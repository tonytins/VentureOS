using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>
/// Glass keeps the design language's promise, readable on every palette and every backdrop, checked pixel by pixel as
/// drawn rather than from the darkest and lightest <see cref="Glass.TintAlpha"/> works from: the translucent menu
/// bar's text at 4.5 to 1, and a card's text at 4.5 and secondary text at 3, over each shipped wallpaper and over
/// backdrops made to be hard.
/// </summary>
[Collection(nameof(AppearanceCollection))]
public sealed class GlassContrastTests : IDisposable
{
    private const int ScreenWidth = 1024;
    private const int ScreenHeight = 768;

    private readonly DesktopLook before = DesktopAppearance.Current;

    public GlassContrastTests() =>
        DesktopAppearance.Use(before with { MenuBar = MenuBarStyle.Translucent, ReduceTransparency = false });

    public void Dispose()
    {
        DesktopAppearance.Use(before);
        DesktopTheme.Use(DesktopPalette.Light);
    }

    public static TheoryData<string, bool> Backdrops()
    {
        TheoryData<string, bool> data = [];
        foreach (var backdrop in Wallpapers().Concat(["stripes", "noise", "gradient"]))
        {
            data.Add(backdrop, false);
            data.Add(backdrop, true);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Backdrops))]
    public void TheMenuBarsTextReads(string backdrop, bool dark)
    {
        foreach (var accent in DesktopPalette.Swatches)
        {
            DesktopTheme.Use(DesktopPalette.Create(accent, dark));
            var painter = Screen(backdrop);
            var bar = new MenuBar { Status = "Thu 3:44 AM" };

            bar.Draw(painter);

            // The sheen's row and the edge's are lines along the bar, which no text touches.
            var text = Glass.Luminance(painter.Texts.Single().Color);
            for (var y = 1; y < MenuBar.Height - 1; y++)
                AllRead(painter, text, 4.5f, 0, ScreenWidth, y, $"{backdrop}, {(dark ? "dark" : "light")}, {accent}");
        }
    }

    [Theory]
    [MemberData(nameof(Backdrops))]
    public void ACardsTextReads(string backdrop, bool dark)
    {
        DesktopTheme.Use(DesktopPalette.Create(DesktopPalette.StandardAccent, dark));
        var (text, secondary) = (Glass.Luminance(DesktopTheme.Text), Glass.Luminance(DesktopTheme.SecondaryText));
        const int Height = 60;

        // Cards across the screen, as toasts, the history, and status panels can be, each on a fresh screen.
        for (var y = MenuBar.Height; y + Height <= ScreenHeight; y += 140)
        {
            for (var x = 0; x + NotificationCard.Width <= ScreenWidth; x += 240)
            {
                var painter = Screen(backdrop);
                NotificationCard.DrawBody(painter, x, y, NotificationCard.Width, Height);

                // Inside the edge and clear of the rounded corners, where the words go.
                for (var row = y + 2; row < y + Height - 2; row++)
                {
                    var where = $"{backdrop}, {(dark ? "dark" : "light")}, card at {x}, {y}";
                    AllRead(painter, text, 4.5f, x + 10, x + NotificationCard.Width - 10, row, where);
                    AllRead(painter, secondary, 3f, x + 10, x + NotificationCard.Width - 10, row, where);
                }
            }
        }
    }

    private static string WallpaperFolder => Path.Combine(AppContext.BaseDirectory, "system", "wallpaper");

    private static IEnumerable<string> Wallpapers() =>
        Directory.GetFiles(WallpaperFolder, "*.png").Select(path => Path.GetFileName(path)).Order();

    private static void AllRead(RecordingPainter painter, float ink, float needed, int from, int to, int y, string where)
    {
        for (var x = from; x < to; x++)
        {
            var pixel = painter.At(x, y);
            var shown = Glass.Luminance(new UIColor((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel));
            var contrast = Glass.Contrast(ink, shown);
            Assert.True(contrast >= needed, $"{where}: {contrast:0.00} to 1 at {x}, {y} on {pixel:X8}");
        }
    }

    // A screen showing a backdrop: a shipped wallpaper by its file's name, or one made to be hard.
    private static RecordingPainter Screen(string backdrop)
    {
        var painter = new RecordingPainter(ScreenWidth, ScreenHeight);
        if (backdrop.EndsWith(".png", StringComparison.Ordinal))
        {
            var (pixels, width, height) = PngPixels.Read(Path.Combine(WallpaperFolder, backdrop));
            Assert.Equal((ScreenWidth, ScreenHeight), (width, height));
            painter.DrawPixels(pixels, 0, 0, width, height);
            return painter;
        }

        var made = new int[ScreenWidth * ScreenHeight];
        var random = new Random(2026);
        for (var y = 0; y < ScreenHeight; y++)
        {
            for (var x = 0; x < ScreenWidth; x++)
            {
                made[(y * ScreenWidth) + x] = backdrop switch
                {
                    // Black and white, three pixels each, which a blur only partly evens out.
                    "stripes" => x / 3 % 2 == 0 ? unchecked((int)0xFF000000u) : unchecked((int)0xFFFFFFFFu),
                    "noise" => unchecked((int)0xFF000000u) | random.Next(0x1000000),
                    _ => unchecked((int)0xFF000000u) | ((x * 255 / ScreenWidth) << 16) | (255 << 8) | (255 - (y * 255 / ScreenHeight)),
                };
            }
        }

        painter.DrawPixels(made, 0, 0, ScreenWidth, ScreenHeight);
        return painter;
    }
}
