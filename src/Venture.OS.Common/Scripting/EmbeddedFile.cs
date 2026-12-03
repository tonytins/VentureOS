namespace Venture.OS.Scripting;

/// <summary>
/// A file built into the kernel image, to be written out to the disk at boot.
/// </summary>
/// <param name="Path">
/// Where the file goes, relative to the directory it's installed in, with <c>/</c> between folders, such as
/// <c>commands/echo.lua</c>.
/// </param>
/// <param name="Contents">The file's bytes, written as they are.</param>
public sealed record EmbeddedFile(string Path, byte[] Contents)
{
    /// <summary>
    /// The bytes the kernel's build packed into a string, two to a character, the first in the low half, with an odd
    /// last byte alone in its character. A file is one string token, rather than a list of numbers the compiler
    /// takes minutes over. A string, unlike <c>"…"u8</c>, can hold any byte, since a <c>u8</c> string is UTF-8 text.
    /// </summary>
    /// <param name="packed">The characters, which may include lone surrogates; they're only halves of bytes.</param>
    /// <param name="length">How many bytes the file has: twice the characters, or one less.</param>
    /// <exception cref="ArgumentException">The length doesn't fit the characters, or an odd last character holds more than a byte.</exception>
    public static byte[] Unpack(string packed, int length)
    {
        ArgumentNullException.ThrowIfNull(packed);
        if (length < 0 || (length + 1) / 2 != packed.Length)
            throw new ArgumentException($"{packed.Length} packed characters can't hold {length} bytes.", nameof(length));
        if (length % 2 == 1 && packed[^1] > 0xFF)
            throw new ArgumentException("The odd last byte's character holds more than a byte.", nameof(packed));

        var bytes = new byte[length];
        for (var index = 0; index < length; index++)
        {
            var pair = packed[index / 2];
            bytes[index] = (byte)(index % 2 == 0 ? pair & 0xFF : pair >> 8);
        }

        return bytes;
    }
}
