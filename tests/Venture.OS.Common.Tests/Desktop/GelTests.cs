using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>
/// Gel: the accent lit from above and glowing from below, on an alert's answering button, a filled rail, and the
/// traffic lights, with the rows a label sits on left as the plain color.
/// </summary>
[Collection(nameof(AppearanceCollection))]
public sealed class GelTests : IDisposable
{
    private static readonly UIColor Blue = new(0x35, 0x84, 0xE4);

    public void Dispose() => DesktopTheme.Use(DesktopPalette.Light);

    [Fact]
    public void ItsLitFromAboveAndGlowsFromBelowAroundAPlainMiddle()
    {
        const int height = 24;
        var top = DesktopTheme.Gel(Blue, 0, height);
        var middle = DesktopTheme.Gel(Blue, height / 2, height);
        var bottom = DesktopTheme.Gel(Blue, height - 1, height);

        Assert.Equal(Blue, middle);
        Assert.True(Glass.Luminance(top) > Glass.Luminance(bottom), "the gloss is brighter than the glow");
        Assert.True(Glass.Luminance(bottom) > Glass.Luminance(middle), "the glow lifts the bottom edge");
    }

    [Fact]
    public void ItKeepsTheColorsOpacity()
    {
        var clear = Blue with { Alpha = 120 };

        Assert.Equal(120, DesktopTheme.Gel(clear, 0, 10).Alpha);
        Assert.Equal(120, DesktopTheme.Gel(clear, 9, 10).Alpha);
    }

    [Fact]
    public void AOneRowShapeIsThePlainColor() => Assert.Equal(Blue, DesktopTheme.Gel(Blue, 0, 1));

    [Fact]
    public void ARoundShapeLeavesItsCornersAlone()
    {
        RecordingPainter painter = new(20, 20);

        DesktopTheme.FillGel(painter, 0, 0, 14, 14, 7, Blue);

        Assert.Equal(0, painter.At(0, 0));
        Assert.Equal(0, painter.At(13, 13));
        Assert.Equal(Blue, Color(painter.At(7, 7)));
    }

    [Fact]
    public void AnAlertsAnsweringButtonIsTheAccentsGelWithHighlightedText()
    {
        var question = DesktopAlert.Ask("Trust This Computer?", "?", "Trust", "Deny", _ => { });
        RecordingPainter painter = new(400, 200);

        question.View.Draw(painter, 0, 0);

        var yes = question.View.Script.Controls.First(control => control.Name == "yes").Frame!;
        var no = question.View.Script.Controls.First(control => control.Name == "no").Frame!;
        var (x, y, height) = ((int)yes.X + 3, (int)yes.Y, (int)yes.Height!.Value);
        Assert.Equal("yes", question.View.DefaultButton);
        Assert.Equal(DesktopTheme.Gel(DesktopTheme.Accent, 1, height), Color(painter.At(x, y + 1)));
        Assert.Equal(DesktopTheme.Accent, Color(painter.At(x, y + (height / 2))));
        Assert.Contains(painter.Texts, text => text.Text == "Trust" && text.Color == DesktopTheme.HighlightedText);
        Assert.Contains(painter.Texts, text => text.Text == "Deny" && text.Color != DesktopTheme.HighlightedText);
        Assert.NotEqual(DesktopTheme.Accent, Color(painter.At((int)no.X + 3, (int)no.Y + (height / 2))));
    }

    [Fact]
    public void AnAlertsOnlyButtonAnswers() => Assert.Equal("ok", DesktopAlert.Create("Note", "Saved.", "OK").View.DefaultButton);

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
    /// The label on an alert's answering button reads on gel as it does on the flat accent: on the rows from its
    /// capitals' tops to its baseline, the highlighted text keeps at least 95% of its contrast with the accent.
    /// </summary>
    [Theory]
    [MemberData(nameof(Palettes))]
    public void AnAnsweringButtonsLabelReadsAsItDoesOnTheFlatAccent(bool dark, string accent)
    {
        var palette = DesktopPalette.Create(DesktopPalette.Swatches.First(swatch => swatch.ToString() == accent), dark);
        const int height = 24;
        const int size = DesktopTheme.TextSize;
        var lineTop = (height - (int)MathF.Ceiling(size * 1.35f)) / 2;
        var text = Glass.Luminance(palette.HighlightedText);
        var flat = Glass.Contrast(text, Glass.Luminance(palette.Accent));

        // The line's top is above the capitals by its leading; the baseline is about the size below that.
        for (var row = lineTop + 3; row <= lineTop + size; row++)
        {
            var gel = Glass.Contrast(text, Glass.Luminance(DesktopTheme.Gel(palette.Accent, row, height)));
            Assert.True(gel >= flat * 0.95f, $"row {row}: {gel:0.00} against {flat:0.00} flat");
        }
    }

    private static UIColor Color(int pixel) => new((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel);
}
