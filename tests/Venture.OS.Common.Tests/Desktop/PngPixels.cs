using System.Buffers.Binary;
using System.IO.Compression;

namespace Venture.OS.Tests.Desktop;

/// <summary>
/// Reads a PNG's pixels for tests, as 0xAARRGGBB row by row: 8-bit RGB or RGBA, not interlaced, which is how the
/// shipped wallpapers are saved. The kernel and Roundhouse each read pictures their own way; this is only so tests can
/// look at what ships.
/// </summary>
internal static class PngPixels
{
    public static (int[] Pixels, int Width, int Height) Read(string path)
    {
        var file = File.ReadAllBytes(path);
        var (width, height, channels) = (0, 0, 0);
        using var compressed = new MemoryStream();
        for (var at = 8; at + 8 <= file.Length;)
        {
            var length = (int)BinaryPrimitives.ReadUInt32BigEndian(file.AsSpan(at));
            var type = System.Text.Encoding.ASCII.GetString(file, at + 4, 4);
            var data = file.AsSpan(at + 8, length);
            if (type == "IHDR")
            {
                (width, height) = ((int)BinaryPrimitives.ReadUInt32BigEndian(data), (int)BinaryPrimitives.ReadUInt32BigEndian(data[4..]));
                if (data[8] != 8 || data[12] != 0 || data[9] is not (2 or 6))
                    throw new NotSupportedException($"{path} isn't 8-bit RGB or RGBA without interlacing.");
                channels = data[9] == 6 ? 4 : 3;
            }
            else if (type == "IDAT")
            {
                compressed.Write(data);
            }

            at += 12 + length;
        }

        compressed.Position = 0;
        using var inflate = new ZLibStream(compressed, CompressionMode.Decompress);
        using var raw = new MemoryStream();
        inflate.CopyTo(raw);
        var bytes = raw.ToArray();

        var stride = width * channels;
        var previous = new byte[stride];
        var row = new byte[stride];
        var pixels = new int[width * height];
        for (var y = 0; y < height; y++)
        {
            var start = y * (stride + 1);
            var filter = bytes[start];
            for (var x = 0; x < stride; x++)
            {
                var value = bytes[start + 1 + x];
                var left = x >= channels ? row[x - channels] : 0;
                var up = previous[x];
                var upLeft = x >= channels ? previous[x - channels] : 0;
                row[x] = (byte)(filter switch
                {
                    0 => value,
                    1 => value + left,
                    2 => value + up,
                    3 => value + ((left + up) / 2),
                    4 => value + Paeth(left, up, upLeft),
                    _ => throw new NotSupportedException($"{path} has a row filtered with {filter}."),
                });
            }

            for (var x = 0; x < width; x++)
                pixels[(y * width) + x] = unchecked((int)0xFF000000u) | (row[x * channels] << 16) | (row[(x * channels) + 1] << 8) | row[(x * channels) + 2];
            (previous, row) = (row, previous);
        }

        return (pixels, width, height);
    }

    private static int Paeth(int left, int up, int upLeft)
    {
        var estimate = left + up - upLeft;
        var (toLeft, toUp, toUpLeft) = (Math.Abs(estimate - left), Math.Abs(estimate - up), Math.Abs(estimate - upLeft));
        return toLeft <= toUp && toLeft <= toUpLeft ? left : toUp <= toUpLeft ? up : upLeft;
    }
}
