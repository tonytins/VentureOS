using System.Globalization;
using System.Text.RegularExpressions;
using Venture.OS.Interface;
using Venture.OS.Interface.Strings;

namespace Venture.OS.Tests.Strings;

/// <summary>
/// Finding a <c>&lt;String&gt;</c>'s text in the tables beside a document, named <c>_&lt;id&gt;_&lt;name&gt;.cst</c>,
/// as Hudini's hosts do: the table is the number at the end of its name, and the index is the key.
/// </summary>
public sealed class StringTablesTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), $"venture-cst-{Guid.NewGuid():N}");

    public StringTablesTests() => Directory.CreateDirectory(root);

    public void Dispose() => Directory.Delete(root, recursive: true);

    [Fact]
    public void FindsTextByTableNumberAndIndex()
    {
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "1 ^Sky Blue^\n2 ^Blueberry^\n");
        StringTables tables = new(root);

        Assert.Equal("Sky Blue", tables.Find(new UIStringResource("sky", "1", 1)));
        Assert.Equal("Blueberry", tables.Find(new UIStringResource("berry", "UIText:1", 2)));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void SharedTablesAloneFindTheSystemsTextByName()
    {
        File.WriteAllText(Path.Combine(root, "_101_desktop.cst"), "closeWindow ^Close Window^\nquit ^Quit %s^\n");
        var tables = StringTables.Shared(root);

        Assert.True(tables.HasTable(101));
        Assert.Equal("Close Window", tables.Find(101, "closeWindow"));
        Assert.Equal("Quit %s", tables.Find(101, "quit"));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void SharedTablesAloneSkipAnAppsTableAndSaySo()
    {
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "1 ^Sky Blue^\n");
        var tables = StringTables.Shared(root);

        Assert.False(tables.HasTable(1));
        Assert.Contains(tables.Problems, problem => problem.StartsWith("_1_settings.cst", StringComparison.Ordinal));
    }

    [Fact]
    public void HasTableIsFalseForATableThatIsntThere()
    {
        var tables = StringTables.Shared(Path.Combine(root, "missing"));

        Assert.False(tables.HasTable(101));
        Assert.Null(tables.Find(101, "closeWindow"));
    }

    [Fact]
    public void MissingTextIsMissing()
    {
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "1 ^Sky Blue^\n");
        StringTables tables = new(root);

        Assert.Null(tables.Find(new UIStringResource("gone", "1", 9)));
        Assert.Null(tables.Find(new UIStringResource("none", "7", 1)));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void ReportsATablesProblemsWithItsFileName()
    {
        File.WriteAllText(Path.Combine(root, "_1_settings.CST"), "1 ^one^\n1 ^again^\n");
        StringTables tables = new(root);

        Assert.Equal("one", tables.Find(new UIStringResource("one", "1", 1)));
        var problem = Assert.Single(tables.Problems);
        Assert.StartsWith("_1_settings.CST, line 2:", problem, StringComparison.Ordinal);
        Assert.Contains("\"1\"", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void ReadsKeysTheTransitionalReaderSkipped()
    {
        // A key above its value, and a numbered key with a name, as The Sims Online's and SSC's tables have them.
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "3\n^A key above its value^\n4.label ^A numbered key^\n");
        StringTables tables = new(root);

        Assert.Equal("A key above its value", tables.Find(new UIStringResource("three", "1", 3)));
        Assert.Equal("A numbered key", tables.Find(new UIStringResource("four", "1", 4)));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void ReadsValuesAcrossLinesAndSkipsComments()
    {
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), """
            // A comment, as is a line starting with # and a /* */ block.
            /* 1 ^not a value^ */
            2 ^A value that runs
              across lines^
            3 ^Sell %s for $%d^
            """);
        StringTables tables = new(root);

        Assert.Null(tables.Find(new UIStringResource("one", "1", 1)));
        Assert.Equal("A value that runs\n  across lines", tables.Find(new UIStringResource("two", "1", 2)));
        Assert.Equal("Sell %s for $%d", tables.Find(new UIStringResource("three", "1", 3)));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void ReportsAndSkipsAValueNeverClosed()
    {
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "1 ^unfinished\n2 ^two^\n");
        StringTables tables = new(root);

        Assert.Null(tables.Find(new UIStringResource("one", "1", 1)));
        Assert.Equal("two", tables.Find(new UIStringResource("two", "1", 2)));
        Assert.Equal("_1_settings.cst, line 1: a value is never closed, so it's skipped.", Assert.Single(tables.Problems));
    }

    [Fact]
    public void ReportsASecondTableWithTheSameNumberAndUsesTheFirst()
    {
        File.WriteAllText(Path.Combine(root, "_1_a.cst"), "1 ^from a^\n");
        File.WriteAllText(Path.Combine(root, "_1_b.cst"), "1 ^from b^\n");
        StringTables tables = new(root);

        Assert.Equal("from a", tables.Find(new UIStringResource("one", "1", 1)));
        Assert.Contains("_1_b.cst", Assert.Single(tables.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsATableNameWithoutANumber()
    {
        StringTables tables = new(root);

        Assert.Null(tables.Find(new UIStringResource("bad", "settings", 1)));
        Assert.Contains("\"settings\"", Assert.Single(tables.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void FindsSharedTablesAfterTheDocumentsOwn()
    {
        var shared = Shared();
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "1 ^Mine^\n");
        File.WriteAllText(Path.Combine(shared, "_100_common.cst"), "1 ^OK^\n2 ^^\n");
        StringTables tables = new(root, shared);

        Assert.Equal("Mine", tables.Find(new UIStringResource("mine", "1", 1)));
        Assert.Equal("OK", tables.Find(new UIStringResource("ok", "100", 1)));
        Assert.Null(tables.Find(new UIStringResource("none", "100", 9)));
        Assert.Null(new StringTables(root).Find(new UIStringResource("ok", "100", 1)));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void AnEmptySharedValueIsText()
    {
        // As in The Sims Online: empty is what the table says, not a reason to look in another layer.
        var shared = Shared();
        File.WriteAllText(Path.Combine(shared, "_100_common.cst"), "2 ^^\n");

        Assert.Equal("", new StringTables(root, shared).Find(new UIStringResource("blank", "100", 2)));
    }

    [Fact]
    public void ReportsAndSkipsAnAppTableInTheSharedRange()
    {
        // Otherwise an app's table 100 would hide the system's.
        var shared = Shared();
        File.WriteAllText(Path.Combine(root, "_100_mine.cst"), "1 ^Mine^\n");
        File.WriteAllText(Path.Combine(shared, "_100_common.cst"), "1 ^OK^\n");
        StringTables tables = new(root, shared);

        Assert.Equal("OK", tables.Find(new UIStringResource("ok", "100", 1)));
        Assert.Contains("_100_mine.cst is numbered 100 or more", Assert.Single(tables.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsAndSkipsASharedTableInTheAppsRange()
    {
        // Otherwise a key an app's table lacks would turn up text from a shared table it never named.
        var shared = Shared();
        File.WriteAllText(Path.Combine(root, "_1_settings.cst"), "1 ^Mine^\n");
        File.WriteAllText(Path.Combine(shared, "_1_common.cst"), "1 ^Theirs^\n2 ^Theirs too^\n");
        StringTables tables = new(root, shared);

        Assert.Null(tables.Find(new UIStringResource("two", "1", 2)));
        Assert.Contains("_1_common.cst is a shared table numbered below 100", Assert.Single(tables.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void TheShippedSharedTablesReadCleanly()
    {
        // A rule over what ships, not its wording: every entry in table 100 reads, and none is empty.
        var shipped = Path.Combine(AppContext.BaseDirectory, "system", "strings");
        var keys = Regex.Matches(File.ReadAllText(Path.Combine(shipped, "_100_common.cst")), @"^(\d+) \^", RegexOptions.Multiline)
            .Select(match => int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture))
            .ToList();
        StringTables tables = new(root, shipped);

        Assert.NotEmpty(keys);
        foreach (var key in keys)
            Assert.False(string.IsNullOrWhiteSpace(tables.Find(new UIStringResource($"entry{key}", "100", key))), $"100:{key} is empty");
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void FollowsAReferenceToAnotherTable()
    {
        // As New & Improved's table 208 does, into table 276.
        File.WriteAllText(Path.Combine(root, "_8_messages.cst"),
            "16 ^\u0002<cst><cst_id>9</cst_id><string_id>1</string_id></cst>^\n");
        File.WriteAllText(Path.Combine(root, "_9_words.cst"), "1 ^Lot closed^\n");
        StringTables tables = new(root);

        Assert.Equal("Lot closed", tables.Find(new UIStringResource("closed", "8", 16)));
        Assert.Empty(tables.Problems);
    }

    [Fact]
    public void AReferencesArgumentsFillItsTextsPlaceholdersInOrder()
    {
        File.WriteAllText(Path.Combine(root, "_8_messages.cst"),
            "1 ^\u0002<cst><cst_id>9</cst_id><string_id>2</string_id><string arg=\"1\">Bob</string><string arg=\"2\">3</string></cst>^\n"
            + "2 ^\u0002<cst><cst_id>9</cst_id><string_id>2</string_id><string arg=\"1\">%s</string></cst>^\n");
        File.WriteAllText(Path.Combine(root, "_9_words.cst"), "2 ^%s has %d lots^\n");
        StringTables tables = new(root);

        Assert.Equal("Bob has 3 lots", tables.Find(new UIStringResource("one", "8", 1)));
        // TSO's own: %s passed through, so the text still has a placeholder for the code to fill, and a placeholder
        // with no argument left stays as written.
        Assert.Equal("%s has %d lots", tables.Find(new UIStringResource("two", "8", 2)));
    }

    [Fact]
    public void AReferenceReachesTheSharedTables()
    {
        var shared = Shared();
        File.WriteAllText(Path.Combine(root, "_1_pad.cst"), "1 ^\u0002<cst><cst_id>100</cst_id><string_id>1</string_id></cst>^\n");
        File.WriteAllText(Path.Combine(shared, "_100_common.cst"), "1 ^OK^\n");

        Assert.Equal("OK", new StringTables(root, shared).Find(new UIStringResource("ok", "1", 1)));
    }

    [Theory]
    [InlineData("1 ^\u0002<cst><cst_id>9</cst_id><string_id>7</string_id></cst>^", "refers to table 9, key 7, which isn't there")]
    [InlineData("1 ^\u0002<cst><cst_id>9</cst_id><string_id>1</string_id></cst>^", "which is a reference itself")]
    [InlineData("1 ^\u0002<cst><cst_id>8</cst_id><string_id>1</string_id></cst>^", "which is a reference itself")]
    [InlineData("1 ^\u0002<cst><cst_id>nine</cst_id><string_id>1</string_id></cst>^", "malformed")]
    [InlineData("1 ^\u0002<cst><string_id>1</string_id></cst>^", "malformed")]
    [InlineData("1 ^\u0002<cst><cst_id>9</cst_id><string_id>1</string_id><string arg=\"1\">x</cst>^", "malformed")]
    public void AReferenceItCantFollowIsMissingAndReported(string entry, string problem)
    {
        // Table 9's key 1 is itself a reference, so following one leads to another; table 8's points at itself.
        File.WriteAllText(Path.Combine(root, "_8_messages.cst"), entry + "\n");
        File.WriteAllText(Path.Combine(root, "_9_words.cst"), "1 ^\u0002<cst><cst_id>8</cst_id><string_id>1</string_id></cst>^\n");
        StringTables tables = new(root);

        Assert.Null(tables.Find(new UIStringResource("one", "8", 1)));
        Assert.Null(tables.Find(new UIStringResource("again", "8", 1)));
        Assert.Contains(problem, Assert.Single(tables.Problems), StringComparison.Ordinal);
        Assert.StartsWith("Table 8, key 1", tables.Problems[0], StringComparison.Ordinal);
    }

    [Fact]
    public void ReadsThroughTheReaderItsGiven()
    {
        // As an editor's unsaved text stands in for what's saved.
        File.WriteAllText(Path.Combine(root, "_1_pad.cst"), "1 ^Saved^\n");
        StringTables tables = new(root, read: path => path.EndsWith("_1_pad.cst", StringComparison.Ordinal) ? "1 ^Edited^\n" : File.ReadAllText(path));

        Assert.Equal("Edited", tables.Find(new UIStringResource("one", "1", 1)));
    }

    [Fact]
    public void ATableThatCantBeReadIsReported()
    {
        File.WriteAllText(Path.Combine(root, "_1_pad.cst"), "1 ^Saved^\n");
        StringTables tables = new(root, read: _ => throw new InvalidDataException("It isn't text."));

        Assert.Null(tables.Find(new UIStringResource("one", "1", 1)));
        Assert.Equal("Couldn't read _1_pad.cst: It isn't text.", Assert.Single(tables.Problems));
    }

    [Theory]
    [InlineData("_1_settings.cst", 1)]
    [InlineData("_100_common.CST", 100)]
    [InlineData("settings.cst", null)]
    [InlineData("_x_settings.cst", null)]
    [InlineData("_1_settings.txt", null)]
    public void NumbersATableByItsName(string name, int? number) => Assert.Equal(number, StringTables.TableNumber(name));

    [Fact]
    public void CheckingATableFindsEverythingWrongWithIt()
    {
        var shared = Shared();
        File.WriteAllText(Path.Combine(shared, "_100_common.cst"), "1 ^OK^\n");
        File.WriteAllText(Path.Combine(root, "_1_pad.cst"),
            "1 ^one^\n1 ^again^\n"
            + "2 ^\u0002<cst><cst_id>100</cst_id><string_id>1</string_id></cst>^\n"
            + "3 ^\u0002<cst><cst_id>100</cst_id><string_id>9</string_id></cst>^\n"
            + "4 ^never closed\n");

        var problems = new StringTables(root, shared).Check(1);

        Assert.Equal(3, problems.Count);
        Assert.Contains("the key \"1\" is used again", problems[0], StringComparison.Ordinal);
        Assert.Contains("never closed", problems[1], StringComparison.Ordinal);
        Assert.StartsWith("Table 1, key 3 refers to table 100, key 9, which isn't there", problems[2], StringComparison.Ordinal);
    }

    [Fact]
    public void CheckingATableInTheSharedRangeSaysSo()
    {
        File.WriteAllText(Path.Combine(root, "_100_mine.cst"), "1 ^Mine^\n");

        Assert.Contains("kept for the shared tables", Assert.Single(new StringTables(root, Shared()).Check(100)), StringComparison.Ordinal);
    }

    private string Shared()
    {
        var shared = Path.Combine(root, "shared");
        Directory.CreateDirectory(shared);
        return shared;
    }

    [Fact]
    public void IgnoresOtherFilesAndAMissingFolder()
    {
        File.WriteAllText(Path.Combine(root, "notes.cst"), "1 ^not a table^\n");
        File.WriteAllText(Path.Combine(root, "_x_bad.cst"), "1 ^not a table^\n");

        Assert.Null(new StringTables(root).Find(new UIStringResource("one", "1", 1)));
        Assert.Null(new StringTables(Path.Combine(root, "nowhere")).Find(new UIStringResource("one", "1", 1)));
    }
}
