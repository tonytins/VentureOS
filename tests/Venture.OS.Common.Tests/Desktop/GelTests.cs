using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>
/// Gel: a body that glows from below under a highlight of its own shape, on every text button, a filled rail, and the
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
        var middle = DesktopTheme.Gel(Blue, height / 2, height);
        var bottom = DesktopTheme.Gel(Blue, height - 1, height);

        Assert.Equal(Blue, middle);
        Assert.Equal(0, DesktopTheme.GelShine(height / 2, height));
        Assert.True(Glass.Luminance(bottom) > Glass.Luminance(middle), "the glow lifts the bottom edge");
        Assert.True(DesktopTheme.GelShine(2, height) > DesktopTheme.GelShine(5, height), "the highlight fades downward");
        Assert.Equal(0, DesktopTheme.GelShine(0, height));
    }

    [Fact]
    public void TheGlowBrightensTheColorRatherThanGreyingIt()
    {
        var bottom = DesktopTheme.Gel(Blue, 23, 24);
        var whitened = DesktopTheme.Blend(Blue, new UIColor(255, 255, 255), DesktopTheme.GelGlow);

        Assert.True(bottom.Blue - bottom.Red > whitened.Blue - whitened.Red, "the glow keeps more of the color");
    }

    [Fact]
    public void TheHighlightIsItsOwnShapeInsideTheBody()
    {
        RecordingPainter painter = new(60, 30);

        DesktopTheme.FillGel(painter, 0, 0, 60, 30, 15, Blue);

        // The top row of the highlight is lighter in the middle than the body beside it, and stops short of the sides.
        Assert.True(Glass.Luminance(Color(painter.At(30, 2))) > Glass.Luminance(Blue));
        Assert.Equal(Blue, Color(painter.At(30, 15)));
        Assert.Equal(Blue, Color(painter.At(1, 15)));
    }

    [Fact]
    public void AThinShapeStillGetsAHighlight() => Assert.True(DesktopTheme.GelShine(1, 6) > 0);

    [Fact]
    public void AShapeTooShortForItsLabelAndAHighlightHasNoHighlight()
    {
        for (var row = 0; row < 12; row++)
            Assert.Equal(0, DesktopTheme.GelShine(row, 12, DesktopTheme.TextSize));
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
        var (x, y, height) = ((int)(yes.X + (yes.Width!.Value / 2)), (int)yes.Y, (int)yes.Height!.Value);
        Assert.Equal("yes", question.View.DefaultButton);
        Assert.True(Glass.Luminance(Color(painter.At(x, y + 2))) > Glass.Luminance(DesktopTheme.Accent), "the highlight");
        Assert.Equal(DesktopTheme.Accent, Color(painter.At(x, y + (height / 2))));
        Assert.Contains(painter.Texts, text => text.Text == "Trust" && text.Color == DesktopTheme.HighlightedText);
        Assert.Contains(painter.Texts, text => text.Text == "Deny" && text.Color != DesktopTheme.HighlightedText);
        Assert.Equal(DesktopTheme.ButtonGel, Color(painter.At((int)(no.X + (no.Width!.Value / 2)), (int)no.Y + (height / 2))));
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
            var body = DesktopTheme.Gel(palette.Accent, row, height);
            var shone = DesktopTheme.Blend(body, new UIColor(255, 255, 255), DesktopTheme.GelShine(row, height, size));
            var gel = Glass.Contrast(text, Glass.Luminance(shone));
            Assert.True(gel >= flat * 0.95f, $"row {row}: {gel:0.00} against {flat:0.00} flat");
        }
    }

    /// <summary>Text reads on both neutral gels, at rest, held, and under the pointer, in every palette.</summary>
    [Theory]
    [MemberData(nameof(Palettes))]
    public void TextReadsOnTheNeutralGels(bool dark, string accent)
    {
        var palette = DesktopPalette.Create(DesktopPalette.Swatches.First(swatch => swatch.ToString() == accent), dark);
        var text = Glass.Luminance(palette.Text);
        foreach (var gel in new[] { palette.ButtonGel, palette.ButtonGelAlternate })
        {
            foreach (var shade in new[] { gel, DesktopTheme.Blend(gel, new UIColor(0, 0, 0), 0.15f), DesktopTheme.Blend(gel, new UIColor(255, 255, 255), 0.08f) })
                Assert.True(Glass.Contrast(text, Glass.Luminance(shade)) >= 4.5f, $"{DesktopPalette.Format(shade)}");
        }
    }

    [Fact]
    public void TheAlternateGelIsSetApartFromTheClearOne()
    {
        foreach (var palette in new[] { DesktopPalette.Light, DesktopPalette.Light.Opposite })
        {
            var apart = Glass.Contrast(Glass.Luminance(palette.ButtonGel), Glass.Luminance(palette.ButtonGelAlternate));
            Assert.True(apart >= 1.2f, $"{apart:0.00}");
        }
    }

    [Fact]
    public void ATextButtonIsAClearGelPill()
    {
        var (view, painter) = Button("");
        var (x, y, width, height) = (10, 10, 80, 24);

        Assert.Equal(DesktopTheme.ButtonGel, Color(painter.At(x + (width / 2), y + (height / 2))));
        Assert.Equal(0, painter.At(x, y));
        Assert.Equal(0, painter.At(x + width - 1, y + height - 1));
        Assert.Equal(DesktopTheme.Border, Color(painter.At(x + (width / 2), y)));
        Assert.NotNull(view);
    }

    [Fact]
    public void AButtonsLabelIsHeavierDrawnTwiceAPixelApart()
    {
        var (_, painter) = Button("");

        var go = painter.Texts.Where(text => text.Text == "Go").ToList();
        Assert.Equal(2, go.Count);
        Assert.Equal(go[0].X + 1, go[1].X);
        Assert.Equal(go[0].Y, go[1].Y);
    }

    [Fact]
    public void AButtonsLabelHasItsCapitalsInTheMiddle()
    {
        // The button runs from 10 to 34; capitals start about 3 pixels into a line at size 13, and stand about 7.
        var (_, painter) = Button("");

        var top = painter.Texts.First(text => text.Text == "Go").Y;
        var middle = top + 3 + 3.5f;
        Assert.InRange(middle, 21f, 23f);
    }

    [Fact]
    public void AStyledButtonIsGelOfItsColor()
    {
        var (_, painter) = Button("<Style name=\"warm\" backgroundColor=\"#C01C28\"/>", "style=\"warm\"");

        Assert.Equal(new UIColor(0xC0, 0x1C, 0x28), Color(painter.At(50, 22)));
        Assert.True(Glass.Luminance(Color(painter.At(50, 12))) > Glass.Luminance(new UIColor(0xC0, 0x1C, 0x28)), "the highlight");
    }

    [Fact]
    public void ACheckedButtonGoesDarkWithWhiteTextAndNoRing()
    {
        var (view, _) = Button("");
        RecordingPainter painter;
        view.SetSelected(true, "button");
        painter = Redraw(view);

        Assert.Equal(DesktopTheme.ButtonGelChecked, Color(painter.At(50, 22)));
        Assert.Equal(DesktopTheme.Border, Color(painter.At(50, 10)));
        Assert.Contains(painter.Texts, text => text.Text == "Go" && text.Color == DesktopTheme.ButtonCheckedText);
    }

    /// <summary>A checked button's label reads on its gel, held or not, in every palette.</summary>
    [Theory]
    [MemberData(nameof(Palettes))]
    public void TextReadsOnACheckedButton(bool dark, string accent)
    {
        var palette = DesktopPalette.Create(DesktopPalette.Swatches.First(swatch => swatch.ToString() == accent), dark);
        var text = Glass.Luminance(palette.ButtonCheckedText);
        foreach (var shade in new[] { palette.ButtonGelChecked, DesktopTheme.Blend(palette.ButtonGelChecked, new UIColor(0, 0, 0), 0.15f) })
            Assert.True(Glass.Contrast(text, Glass.Luminance(shade)) >= 4.5f, DesktopPalette.Format(shade));
    }

    /// <summary>
    /// A checked button stands apart from both neutral gels in every palette, as the opposite of the window: darker on
    /// light and lighter on dark.
    /// </summary>
    [Fact]
    public void ACheckedButtonStandsApartFromTheRest()
    {
        foreach (var palette in new[] { DesktopPalette.Light, DesktopPalette.Light.Opposite })
        {
            foreach (var gel in new[] { palette.ButtonGel, palette.ButtonGelAlternate })
            {
                var apart = Glass.Contrast(Glass.Luminance(palette.ButtonGelChecked), Glass.Luminance(gel));
                Assert.True(apart >= 2f, $"{(palette.IsDark ? "dark" : "light")} {DesktopPalette.Format(gel)}: {apart:0.00}");
            }
        }
    }

    [Fact]
    public void ADisabledButtonIsFlatAndFaded()
    {
        var (view, _) = Button("");
        RecordingPainter painter;
        view.SetDisabled(true, "button");
        painter = Redraw(view);

        var faded = DesktopTheme.Blend(DesktopTheme.ButtonGel, DesktopTheme.Panel, 0.5f);
        Assert.Equal(faded, Color(painter.At(50, 12)));
        Assert.Equal(faded, Color(painter.At(50, 32)));
    }

    // A window with one text button at (10, 10), 80 by 24, drawn on the light palette.
    private static (UIView View, RecordingPainter Painter) Button(string styles, string attributes = "")
    {
        DesktopTheme.Use(DesktopPalette.Light);
        var script = UIScript.Parse($"""
            <UIScript version="1">
              <Window width="200" height="60"/>
              {styles}
              <Button name="button" x="10" y="10" width="80" height="24" text="Go" {attributes}/>
            </UIScript>
            """);
        UIView view = new(script);
        return (view, Redraw(view));
    }

    private static RecordingPainter Redraw(UIView view)
    {
        RecordingPainter painter = new(200, 60);
        view.Draw(painter, 0, 0);
        return painter;
    }

    private static UIColor Color(int pixel) => new((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel);
}
