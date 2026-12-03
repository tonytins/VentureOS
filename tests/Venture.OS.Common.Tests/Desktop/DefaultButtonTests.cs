using Venture.OS.Desktop;
using Venture.OS.Interface;

namespace Venture.OS.Tests.Desktop;

/// <summary>
/// The default button: <c>default="true"</c> makes it the accent's gel, and Return presses it, unless the control with
/// the keyboard uses Enter itself or the button can't be pressed.
/// </summary>
[Collection(nameof(AppearanceCollection))]
public sealed class DefaultButtonTests : IDisposable
{
    private static readonly KeyPress Return = new(DesktopKey.Enter);

    public void Dispose() => DesktopTheme.Use(DesktopPalette.Light);

    private static UIView View(string extra = "") => new(UIScript.Parse($"""
        <UIScript version="1">
          <Window width="300" height="200"/>
          <Button name="cancel" x="10" y="10" width="80" height="24" text="Cancel"/>
          <Button name="ok" x="100" y="10" width="80" height="24" text="OK" default="true"/>
          <TextField name="field" x="10" y="50" width="200" height="24"/>
          <TextArea name="area" x="10" y="90" width="200" height="60"/>
          <Slider name="slider" x="10" y="160" width="200" height="20"/>
          {extra}
        </UIScript>
        """));

    private static IReadOnlyList<UIEvent> Press(UIView view, KeyPress key) =>
        view.Update(new UIViewInput(0, 0, false, false, false, 0, [key]), 0, 0);

    [Fact]
    public void TheDocumentNamesIt() => Assert.Equal("ok", View().DefaultButton);

    [Fact]
    public void ReturnPressesIt() =>
        Assert.Equal([new UIEvent(UIEventKind.Pressed, "ok")], Press(View(), Return));

    [Fact]
    public void ReturnPressesItWhileASliderHasTheKeyboard()
    {
        var view = View();
        view.Focus("slider");

        Assert.Contains(new UIEvent(UIEventKind.Pressed, "ok"), Press(view, Return));
    }

    [Fact]
    public void ATextFieldKeepsReturnToSubmit()
    {
        var view = View();
        view.Focus("field");

        var events = Press(view, Return);

        Assert.DoesNotContain(events, each => each.Kind == UIEventKind.Pressed);
        Assert.Contains(events, each => each is { Kind: UIEventKind.Submitted, Control: "field" });
    }

    [Fact]
    public void ATextAreaKeepsReturnForANewLine()
    {
        var view = View();
        view.Focus("area");

        Assert.DoesNotContain(Press(view, Return), each => each.Kind == UIEventKind.Pressed);
        Assert.Equal("\n", view.Text("area"));
    }

    [Fact]
    public void ReturnDoesNothingWhenItsDisabledOrHidden()
    {
        var view = View();
        view.SetDisabled(true, "ok");
        Assert.Empty(Press(view, Return));

        view.SetDisabled(false, "ok");
        view.SetHidden(true, "ok");
        Assert.Empty(Press(view, Return));
    }

    [Fact]
    public void ReturnWithCtrlOrAltIsntReturn() =>
        Assert.Empty(Press(View(), new KeyPress(DesktopKey.Enter, Control: true)));

    [Fact]
    public void WithoutOneReturnDoesNothing()
    {
        UIView view = new(UIScript.Parse("""
            <UIScript version="1"><Window width="200" height="60"/>
              <Button name="go" x="10" y="10" width="80" height="24" text="Go"/>
            </UIScript>
            """));

        Assert.Null(view.DefaultButton);
        Assert.Empty(Press(view, Return));
    }

    [Fact]
    public void AnAlertAnswersReturn()
    {
        var answer = (bool?)null;
        var question = DesktopAlert.Ask("Trust?", "?", "Trust", "Deny", yes => answer = yes);

        Assert.Equal([new UIEvent(UIEventKind.Pressed, "yes")], Press(question.View, Return));
        Assert.Equal("ok", DesktopAlert.Create("Note", "Saved.", "OK").View.DefaultButton);
    }

    [Fact]
    public void AnAlternateButtonIsTheOtherNeutral()
    {
        UIView view = new(UIScript.Parse("""
            <UIScript version="1"><Window width="200" height="60"/>
              <Button name="plus" x="10" y="10" width="80" height="24" text="+" tone="alternate"/>
            </UIScript>
            """));
        RecordingPainter painter = new(200, 60);

        view.Draw(painter, 0, 0);

        Assert.Equal(DesktopTheme.ButtonGelAlternate, Color(painter.At(50, 22)));
    }

    [Fact]
    public void TheDefaultIsTheAccentsGel()
    {
        RecordingPainter painter = new(300, 200);

        View().Draw(painter, 0, 0);

        Assert.Equal(DesktopTheme.Accent, Color(painter.At(140, 22)));
        Assert.Equal(DesktopTheme.ButtonGel, Color(painter.At(50, 22)));
    }

    private static UIColor Color(int pixel) => new((byte)(pixel >> 16), (byte)(pixel >> 8), (byte)pixel);
}
