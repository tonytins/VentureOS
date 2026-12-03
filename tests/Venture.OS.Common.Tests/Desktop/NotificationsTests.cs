using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>The notification list: posting, its limits, a flood, and the history, on a clock the test turns.</summary>
[Collection(nameof(AppearanceCollection))]
public sealed class NotificationsTests
{
    private TimeSpan now;
    private readonly Notifications notifications;

    public NotificationsTests() => notifications = new Notifications(() => now);

    private Notification Post(string text, bool show = true, string title = "Notes")
    {
        Assert.True(notifications.TryPost(title, text, title, null, show, out var posted, out var problem), problem);
        return posted;
    }

    [Fact]
    public void APostGoesIntoTheHistoryAndWaitsToShow()
    {
        now = TimeSpan.FromSeconds(7);
        var posted = Post("Saved 3 notes.");

        Assert.Equal(new Notification("Notes", "Saved 3 notes.", "Notes", null, TimeSpan.FromSeconds(7)), posted);
        Assert.Equal([posted], notifications.History);
        Assert.Equal([posted], notifications.Waiting);
        Assert.True(notifications.HasUnseen);
    }

    [Fact]
    public void OneNotShownIsOnlyKept()
    {
        Post("Kept.", show: false);

        Assert.Single(notifications.History);
        Assert.Empty(notifications.Waiting);
        Assert.True(notifications.HasUnseen);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \n ")]
    public void EmptyTextIsRefused(string text)
    {
        var version = notifications.Version;

        Assert.False(notifications.TryPost("Notes", text, null, null, true, out _, out var problem));
        Assert.Equal("a notification needs some text", problem);
        Assert.Empty(notifications.History);
        Assert.Equal(version, notifications.Version);
    }

    [Fact]
    public void LongTextIsCutWithAnEllipsisWithinTheLimit()
    {
        var posted = Post(new string('a', Notifications.MaximumTextLength - 2) + "😀😀");

        Assert.Equal(Notifications.MaximumTextLength - 1, posted.Text.Length);
        Assert.EndsWith("a…", posted.Text);
    }

    [Fact]
    public void AFloodKeepsOnlyTheNewestWaitingAndTheNewestInTheHistory()
    {
        for (var number = 1; number <= 60; number++)
            Post($"Note {number}");

        Assert.Equal(Notifications.MaximumWaiting, notifications.Waiting.Count);
        Assert.Equal("Note 51", notifications.Waiting[0].Text);
        Assert.Equal(Notifications.MaximumKept, notifications.History.Count);
        Assert.Equal(("Note 60", "Note 11"), (notifications.History[0].Text, notifications.History[^1].Text));
    }

    [Fact]
    public void ToastsAreTakenOldestFirst()
    {
        Post("First");
        Post("Second");

        Assert.Equal("First", notifications.TakeWaiting()!.Text);
        Assert.Equal("Second", notifications.TakeWaiting()!.Text);
        Assert.Null(notifications.TakeWaiting());
        Assert.Equal(2, notifications.History.Count);
    }

    [Fact]
    public void SeeingTheHistoryClearsTheDotAndWhatWaits()
    {
        Post("Saved.");

        notifications.MarkSeen();

        Assert.False(notifications.HasUnseen);
        Assert.Empty(notifications.Waiting);
        Assert.Single(notifications.History);
    }

    [Fact]
    public void ClearAllEmptiesEverything()
    {
        Post("Saved.");
        var version = notifications.Version;

        notifications.Clear();

        Assert.Empty(notifications.History);
        Assert.Empty(notifications.Waiting);
        Assert.False(notifications.HasUnseen);
        Assert.True(notifications.Version > version);
    }

    [Fact]
    public void TheHistoryLivesWithTheWindowsSoItOutlastsAVisitToTheDesktop()
    {
        WindowManager windows = new(800, 600);
        Assert.True(windows.Notifications.TryPost("Notes", "Saved.", "Notes", null, true, out _, out _));

        DesktopSession first = new(800, 600, windows: windows);
        first.Leave();
        DesktopSession second = new(800, 600, windows: windows);

        Assert.Same(windows.Notifications, second.Windows.Notifications);
        Assert.Single(second.Windows.Notifications.History);
    }

    public static TheoryData<bool, string> Palettes()
    {
        TheoryData<bool, string> palettes = [];
        foreach (var dark in new[] { false, true })
        {
            foreach (var accent in DesktopPalette.Swatches)
                palettes.Add(dark, accent.ToString());
        }

        return palettes;
    }

    /// <summary>
    /// A toast's text reads on its glass over any wallpaper: over pure white and pure black, with the tint it's given
    /// there and the gloss over it, the text reaches 4.5 to 1 and the secondary text 3 to 1, the WCAG minimums for
    /// text and interface parts.
    /// </summary>
    [Theory]
    [MemberData(nameof(Palettes))]
    public void ToastTextIsReadableOverAnyWallpaper(bool dark, string accent)
    {
        DesktopTheme.Use(DesktopPalette.Create(DesktopPalette.Swatches.First(swatch => swatch.ToString() == accent), dark));
        try
        {
            var palette = DesktopTheme.Palette;
            foreach (var wallpaper in new[] { new UIColor(255, 255, 255), new UIColor(0, 0, 0) })
            {
                var tint = NotificationCard.Tint(new Backdrop(wallpaper, wallpaper, Glass.Luminance(wallpaper)));
                foreach (var behind in new[] { Over(tint, wallpaper) })
                {
                    Assert.True(Contrast(palette.Text, behind) >= 4.5, $"text on {behind} over {wallpaper}");
                    Assert.True(Contrast(palette.SecondaryText, behind) >= 3, $"secondary text on {behind} over {wallpaper}");
                }
            }
        }
        finally
        {
            DesktopTheme.Use(DesktopPalette.Light);
        }
    }

    /// <summary>
    /// Glass shows what's behind it, frosted, unless Reduce Transparency is on; then a toast and the dock show none of
    /// it, and the window's surface stands in.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReduceTransparencyHidesWhatsBehindTheToastAndTheDock(bool reduce)
    {
        // The dark palette over a dark red, which its white text reads on through a thin tint.
        var before = DesktopAppearance.Current;
        DesktopAppearance.Use(before with { ReduceTransparency = reduce });
        DesktopTheme.Use(DesktopPalette.Create(DesktopPalette.StandardAccent, isDark: true));
        try
        {
            var painter = new RecordingPainter(400, 200);
            painter.FillRectangle(0, 0, 400, 200, new UIColor(140, 0, 0));
            NotificationCard.DrawBody(painter, 10, 10, NotificationCard.Width, 60);
            var shelf = new Shelf();
            shelf.SetItems([new ShelfItem("Files")]);
            shelf.Place(10, 100);
            shelf.Draw(painter, -1, -1, 400);

            // Inside the card's lower half, under no gloss, and at the shelf's corner, beside its icon.
            foreach (var (x, y) in new[] { (150, 60), (12, 120) })
            {
                var pixel = painter.At(x, y);
                var (red, green) = ((pixel >> 16) & 0xFF, (pixel >> 8) & 0xFF);
                Assert.True(reduce ? red - green < 10 : red - green > 20, $"at {x}, {y}: {pixel:X8}");
            }
        }
        finally
        {
            DesktopAppearance.Use(before);
            DesktopTheme.Use(DesktopPalette.Light);
        }
    }

    /// <summary>On the light surface Reduce Transparency puts under the dock, its edge takes the border's color, so it shows.</summary>
    [Fact]
    public void AToastHasNoGlossBand()
    {
        // The gloss band is the menu bar's alone: over an even backdrop, a card's top half matches its bottom half.
        DesktopTheme.Use(DesktopPalette.Light);
        var painter = new RecordingPainter(400, 100);
        painter.FillRectangle(0, 0, 400, 100, new UIColor(40, 90, 160));

        NotificationCard.DrawBody(painter, 10, 10, NotificationCard.Width, 60);

        Assert.Equal(painter.At(150, 20), painter.At(150, 60));
    }

    [Fact]
    public void AnOpaqueDocksEdgeIsTheBorder()
    {
        var before = DesktopAppearance.Current;
        DesktopAppearance.Use(before with { ReduceTransparency = true });
        DesktopTheme.Use(DesktopPalette.Light);
        try
        {
            var painter = new RecordingPainter(200, 100);
            var shelf = new Shelf();
            shelf.SetItems([new ShelfItem("Files")]);
            shelf.Place(10, 20);

            shelf.Draw(painter, -1, -1, 200);

            // Along the top's straight run; the corners are rounded, and outside them is nothing.
            var border = DesktopTheme.Border;
            var middle = 10 + (shelf.Width / 2);
            Assert.Equal(unchecked((int)(0xFF000000u | ((uint)border.Red << 16) | ((uint)border.Green << 8) | border.Blue)), painter.At(middle, 20));
            Assert.Equal(0, painter.At(10, 20));

            // No gloss band: the shelf's top half is the color of its bottom half.
            Assert.Equal(painter.At(middle - 30, 24), painter.At(middle - 30, 20 + Shelf.Height - 4));
        }
        finally
        {
            DesktopAppearance.Use(before);
            DesktopTheme.Use(DesktopPalette.Light);
        }
    }

    /// <summary>The tint stays as thin as the palette asks where what's behind already lets the text read.</summary>
    [Fact]
    public void AToastOverAFittingBackdropKeepsItsThinTint()
    {
        DesktopTheme.Use(DesktopPalette.Create(DesktopPalette.StandardAccent, isDark: true));
        try
        {
            var black = new UIColor(0, 0, 0);

            var tint = NotificationCard.Tint(new Backdrop(black, black, 0));

            Assert.Equal(DesktopTheme.NotificationBackground, tint);
            Assert.True(tint.Alpha < 255);
        }
        finally
        {
            DesktopTheme.Use(DesktopPalette.Light);
        }
    }

    private static UIColor Over(UIColor top, UIColor under)
    {
        int Mix(int a, int b) => ((a * top.Alpha) + (b * (255 - top.Alpha))) / 255;
        return new UIColor((byte)Mix(top.Red, under.Red), (byte)Mix(top.Green, under.Green), (byte)Mix(top.Blue, under.Blue));
    }

    private static double Contrast(UIColor a, UIColor b)
    {
        var (x, y) = (Luminance(a), Luminance(b));
        return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
    }

    private static double Luminance(UIColor color) =>
        (0.2126 * Linear(color.Red)) + (0.7152 * Linear(color.Green)) + (0.0722 * Linear(color.Blue));

    private static double Linear(byte channel)
    {
        var value = channel / 255.0;
        return value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}
