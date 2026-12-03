using System.Text;
using Venture.OS.Scripting;

namespace Venture.OS.Tests.Scripting;

/// <summary>Built-in files, packed two bytes to a character by the kernel's build, come back byte for byte.</summary>
public sealed class EmbeddedFileTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    [InlineData(4096)]
    public void EveryByteComesBack(int length)
    {
        var bytes = new byte[length];
        new Random(length).NextBytes(bytes);

        Assert.Equal(bytes, EmbeddedFile.Unpack(Pack(bytes), length));
    }

    [Fact]
    public void EveryPairOfBytesComesBackIncludingSurrogateHalves()
    {
        // Every value a character can hold, lone surrogates among them, as the build writes them.
        var bytes = new byte[65536 * 2];
        for (var value = 0; value < 65536; value++)
            (bytes[2 * value], bytes[(2 * value) + 1]) = ((byte)value, (byte)(value >> 8));

        Assert.Equal(bytes, EmbeddedFile.Unpack(Pack(bytes), bytes.Length));
    }

    [Fact]
    public void ALiteralWithLoneSurrogatesCompilesAndUnpacks()
    {
        // As the generated source has it: the compiler keeps lone surrogates in a literal as they are.
        Assert.Equal(new byte[] { 0x00, 0xD8, 0xFF, 0xDF, 0x41 }, EmbeddedFile.Unpack("𐏿A", 5));
    }

    [Fact]
    public void APngsSignatureComesBack()
    {
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        Assert.Equal(png, EmbeddedFile.Unpack(Pack(png), png.Length));
    }

    [Theory]
    [InlineData("ab", 5)]
    [InlineData("ab", 2)]
    [InlineData("ab", -1)]
    [InlineData("", 1)]
    public void ALengthThatDoesntFitIsRefused(string packed, int length) =>
        Assert.Throws<ArgumentException>(() => EmbeddedFile.Unpack(packed, length));

    [Fact]
    public void AnOddLastCharacterHoldingTwoBytesIsRefused() =>
        Assert.Throws<ArgumentException>(() => EmbeddedFile.Unpack("Ł", 1));

    [Fact]
    public void NoStringIsRefused() => Assert.Throws<ArgumentNullException>(() => EmbeddedFile.Unpack(null!, 0));

    // The build's packing (GenerateSystemFiles in Venture.OS.Kernel.csproj): the first byte low, an odd last byte alone.
    private static string Pack(byte[] bytes)
    {
        StringBuilder packed = new();
        for (var index = 0; index < bytes.Length; index += 2)
            packed.Append((char)(bytes[index] | (index + 1 < bytes.Length ? bytes[index + 1] << 8 : 0)));
        return packed.ToString();
    }
}
