using System.Buffers.Binary;

namespace ModShelf.Presentation.ViewModels.Pictures;

/// <summary>
/// A saved picture's size in pixels, as its file's header says, read without decoding it: so a view never draws it
/// larger than it can be drawn sharp, and can tell a picture too small for where it's shown.
/// </summary>
public readonly record struct PictureSize(int Width, int Height)
{
    /// <summary>
    /// How much larger than itself a picture may be drawn before it looks soft: a third.
    /// </summary>
    internal const double SharpScale = 4.0 / 3;

    /// <summary>
    /// The most bytes a JPEG's header is read for before giving up: past its metadata, where its size is.
    /// </summary>
    private const int JpegSearchLimit = 1024 * 1024;

    /// <summary>
    /// How large it may be drawn while it still looks sharp, in pixels.
    /// </summary>
    public double SharpWidth => Width * SharpScale;

    /// <inheritdoc cref="SharpWidth"/>
    public double SharpHeight => Height * SharpScale;

    /// <summary>
    /// Whether filling a place this large, in device pixels, would draw it larger than it looks sharp at.
    /// </summary>
    public bool IsLowFor(double width, double height)
        => Width > 0 && Height > 0 && width > 0 && height > 0 && Math.Max(width / Width, height / Height) > SharpScale;

    /// <summary>
    /// Reads a PNG's, JPEG's, GIF's, WebP's or BMP's size from the start of <paramref name="stream"/>, leaving the stream
    /// where it began when it can seek.
    /// </summary>
    /// <returns>Its size; null for another kind of file, or one whose header is cut short or makes no sense.</returns>
    public static PictureSize? Read(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        long start = stream.CanSeek ? stream.Position : 0;
        try
        {
            Span<byte> head = stackalloc byte[32];
            int read = ReadFully(stream, head);
            PictureSize? size = Of(head[..read]);
            if (size is null && read >= 4 && head[0] == 0xFF && head[1] == 0xD8)
            {
                size = Jpeg(stream, head[2..read]);
            }

            return size is { Width: > 0, Height: > 0 } ? size : null;
        }
        finally
        {
            if (stream.CanSeek)
            {
                stream.Position = start;
            }
        }
    }

    private static PictureSize? Of(ReadOnlySpan<byte> head)
    {
        if (head.Length >= 24 && head[..8].SequenceEqual((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return new PictureSize(
                (int)Math.Min(int.MaxValue, BinaryPrimitives.ReadUInt32BigEndian(head[16..])),
                (int)Math.Min(int.MaxValue, BinaryPrimitives.ReadUInt32BigEndian(head[20..])));
        }

        if (head.Length >= 10 && (head[..6].SequenceEqual("GIF87a"u8) || head[..6].SequenceEqual("GIF89a"u8)))
        {
            return new PictureSize(BinaryPrimitives.ReadUInt16LittleEndian(head[6..]), BinaryPrimitives.ReadUInt16LittleEndian(head[8..]));
        }

        if (head.Length >= 26 && head[..2].SequenceEqual("BM"u8))
        {
            int width = BinaryPrimitives.ReadInt32LittleEndian(head[18..]);
            int height = BinaryPrimitives.ReadInt32LittleEndian(head[22..]);

            // A BMP stored top-down says so with a negative height.
            return width > 0 && height != int.MinValue ? new PictureSize(width, Math.Abs(height)) : null;
        }

        if (head.Length >= 30 && head[..4].SequenceEqual("RIFF"u8) && head[8..12].SequenceEqual("WEBP"u8))
        {
            return WebP(head);
        }

        return null;
    }

    private static PictureSize? WebP(ReadOnlySpan<byte> head)
    {
        ReadOnlySpan<byte> chunk = head[12..16];
        if (chunk.SequenceEqual("VP8 "u8))
        {
            return new PictureSize(
                BinaryPrimitives.ReadUInt16LittleEndian(head[26..]) & 0x3FFF,
                BinaryPrimitives.ReadUInt16LittleEndian(head[28..]) & 0x3FFF);
        }

        if (chunk.SequenceEqual("VP8L"u8))
        {
            int b0 = head[21], b1 = head[22], b2 = head[23], b3 = head[24];
            return new PictureSize(1 + (((b1 & 0x3F) << 8) | b0), 1 + (((b3 & 0x0F) << 10) | (b2 << 2) | ((b1 & 0xC0) >> 6)));
        }

        if (chunk.SequenceEqual("VP8X"u8))
        {
            return new PictureSize(
                1 + (head[24] | (head[25] << 8) | (head[26] << 16)),
                1 + (head[27] | (head[28] << 8) | (head[29] << 16)));
        }

        return null;
    }

    /// <summary>
    /// Walks a JPEG's segments to its frame header, which holds its size.
    /// </summary>
    /// <param name="read">What was read already, after the JPEG's first two bytes.</param>
    private static PictureSize? Jpeg(Stream stream, ReadOnlySpan<byte> read)
    {
        using MemoryStream rest = new();
        rest.Write(read);
        long searched = read.Length;
        byte[] buffer = new byte[16 * 1024];
        while (searched < JpegSearchLimit)
        {
            int got = stream.Read(buffer, 0, buffer.Length);
            if (got == 0)
            {
                break;
            }

            rest.Write(buffer, 0, got);
            searched += got;
            if (FrameSize(rest.GetBuffer().AsSpan(0, (int)rest.Length)) is { } size)
            {
                return size;
            }
        }

        return FrameSize(rest.GetBuffer().AsSpan(0, (int)rest.Length));
    }

    /// <returns>The size in the first frame header among <paramref name="segments"/>; null when none is there yet.</returns>
    private static PictureSize? FrameSize(ReadOnlySpan<byte> segments)
    {
        int at = 0;
        while (at + 4 <= segments.Length)
        {
            if (segments[at] != 0xFF)
            {
                return null;
            }

            byte marker = segments[at + 1];
            if (marker == 0xFF)
            {
                // Fill bytes before a marker.
                at++;
                continue;
            }

            if (marker is 0x01 or (>= 0xD0 and <= 0xD8))
            {
                // Markers that stand alone, with no length.
                at += 2;
                continue;
            }

            int length = BinaryPrimitives.ReadUInt16BigEndian(segments[(at + 2)..]);
            if (length < 2)
            {
                return null;
            }

            // A start of frame, but not the markers that share its range: DHT (C4), JPG (C8) and DAC (CC).
            if (marker is >= 0xC0 and <= 0xCF and not 0xC4 and not 0xC8 and not 0xCC)
            {
                return at + 9 <= segments.Length
                    ? new PictureSize(BinaryPrimitives.ReadUInt16BigEndian(segments[(at + 7)..]), BinaryPrimitives.ReadUInt16BigEndian(segments[(at + 5)..]))
                    : null;
            }

            at += 2 + length;
        }

        return null;
    }

    private static int ReadFully(Stream stream, Span<byte> buffer)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int read = stream.Read(buffer[total..]);
            if (read == 0)
            {
                break;
            }

            total += read;
        }

        return total;
    }
}
