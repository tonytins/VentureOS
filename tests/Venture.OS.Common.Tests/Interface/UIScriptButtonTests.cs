using Venture.OS.Interface;

namespace Venture.OS.Tests.Interface;

/// <summary>
/// <c>default</c> and <c>tone</c> on <c>&lt;Button&gt;</c>: the button Return presses, and a group of buttons set apart
/// by tone. Both are safe for a reader without them to ignore.
/// </summary>
public sealed class UIScriptButtonTests
{
    private const string Head = "<UIScript version=\"1\"><Window width=\"300\" height=\"200\"/>";

    private static UIScript Read(string body) => UIScript.Parse(Head + body + "</UIScript>");

    private static string Button(string name, string attributes) =>
        $"""<Button name="{name}" x="10" y="10" width="80" height="24" text="Go" {attributes}/>""";

    [Fact]
    public void ReadsTheDefaultButton()
    {
        var script = Read(Button("ok", "default=\"true\"") + Button("cancel", ""));

        Assert.True(script.Control("ok")!.IsDefault);
        Assert.False(script.Control("cancel")!.IsDefault);
        Assert.Empty(script.IgnoredAttributes);
    }

    [Fact]
    public void ReadsTheAlternateTone()
    {
        var script = Read(Button("plus", "tone=\"alternate\"") + Button("seven", ""));

        Assert.Equal(UIButtonTone.Alternate, script.Control("plus")!.Tone);
        Assert.Equal(UIButtonTone.Standard, script.Control("seven")!.Tone);
        Assert.Empty(script.IgnoredAttributes);
    }

    [Fact]
    public void SkipsAToneItDoesntKnow()
    {
        // A newer document may name a tone this reader lacks; the button still works, in the standard tone.
        var script = Read(Button("plus", "tone=\"sunset\""));

        Assert.Equal(UIButtonTone.Standard, script.Control("plus")!.Tone);
        Assert.Equal([new UIIgnoredAttribute("Button", "tone", 1)], script.IgnoredAttributes);
    }

    [Theory]
    [InlineData("default=\"maybe\"")]
    [InlineData("default=\"true\" tone=\"alternate\"")]
    public void RefusesAButtonThatCantBeRead(string attributes) =>
        Assert.Throws<UIScriptException>(() => Read(Button("ok", attributes)));

    [Fact]
    public void RefusesASecondDefault()
    {
        var problem = Assert.Throws<UIScriptException>(() => Read(Button("ok", "default=\"true\"") + Button("yes", "default=\"true\"")));

        Assert.Contains("\"yes\"", problem.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("default=\"true\"")]
    [InlineData("tone=\"alternate\"")]
    public void RefusesThemOnAnImageButton(string attribute) => Assert.Throws<UIScriptException>(() => Read(
        $"""<Image name="dot" path="dot.png"/><Button name="b" x="1" y="1" image="dot" {attribute}/>"""));

    [Theory]
    [InlineData("default=\"true\"")]
    [InlineData("tone=\"alternate\"")]
    public void RefusesThemOnAnythingButAButton(string attribute) => Assert.Throws<UIScriptException>(() => Read(
        $"""<TextField name="f" x="1" y="1" width="80" height="24" {attribute}/>"""));

    [Fact]
    public void AButtonWithoutThemIsTheStandardOne()
    {
        var button = Read(Button("ok", "")).Control("ok")!;

        Assert.False(button.IsDefault);
        Assert.Equal(UIButtonTone.Standard, button.Tone);
    }
}
