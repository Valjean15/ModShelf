using System.Buffers.Binary;

using ModShelf.Presentation.ViewModels.Pictures;

namespace ModShelf.Presentation.Tests.ViewModels.Pictures;

public sealed class PictureSizeTests
{
    [Fact]
    public void ReadsAPngsSize() => Assert.Equal(new PictureSize(320, 180), Read(Png(320, 180)));

    [Fact]
    public void ReadsAGifsSize()
    {
        byte[] gif = [.. "GIF89a"u8, 0x40, 0x01, 0xB4, 0x00, 0, 0, 0];

        Assert.Equal(new PictureSize(320, 180), Read(gif));
    }

    [Theory]
    [InlineData(180)]
    [InlineData(-180)]
    public void ReadsABmpsSizeStoredEitherWayUp(int height)
    {
        byte[] bmp = new byte[30];
        "BM"u8.CopyTo(bmp);
        BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(18), 320);
        BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(22), height);

        Assert.Equal(new PictureSize(320, 180), Read(bmp));
    }

    [Fact]
    public void ReadsALossyWebPsSize()
    {
        byte[] webP = WebP("VP8 "u8);
        webP[23] = 0x9D;
        webP[24] = 0x01;
        webP[25] = 0x2A;
        BinaryPrimitives.WriteUInt16LittleEndian(webP.AsSpan(26), 320);
        BinaryPrimitives.WriteUInt16LittleEndian(webP.AsSpan(28), 180);

        Assert.Equal(new PictureSize(320, 180), Read(webP));
    }

    [Fact]
    public void ReadsALosslessWebPsSize()
    {
        byte[] webP = WebP("VP8L"u8);
        webP[20] = 0x2F;
        BinaryPrimitives.WriteUInt32LittleEndian(webP.AsSpan(21), (uint)((320 - 1) | ((180 - 1) << 14)));

        Assert.Equal(new PictureSize(320, 180), Read(webP));
    }

    [Fact]
    public void ReadsAnExtendedWebPsSize()
    {
        byte[] webP = WebP("VP8X"u8);
        // Each less one, in three bytes, low first.
        webP[24] = (320 - 1) & 0xFF;
        webP[25] = (320 - 1) >> 8;
        webP[27] = 180 - 1;

        Assert.Equal(new PictureSize(320, 180), Read(webP));
    }

    [Theory]
    [InlineData(0xC0)]
    [InlineData(0xC2)]
    public void ReadsAJpegsSizePastItsMetadata(byte frame)
    {
        // A camera's metadata, larger than one read, before the frame header.
        byte[] metadata = new byte[40_000];
        byte[] jpeg = [0xFF, 0xD8, .. Segment(0xE0, new byte[14]), .. Segment(0xE1, metadata), .. Segment(0xC4, new byte[20]), .. Frame(frame, 320, 180), 0xFF, 0xDA];

        Assert.Equal(new PictureSize(320, 180), Read(jpeg));
    }

    [Fact]
    public void ReadsAJpegsSizeAfterFillBytes()
    {
        byte[] jpeg = [0xFF, 0xD8, 0xFF, .. Frame(0xC0, 320, 180)];

        Assert.Equal(new PictureSize(320, 180), Read(jpeg));
    }

    [Theory]
    [MemberData(nameof(NotPictures))]
    public void ReadsNoSizeFromAFileThatIsntAPictureItKnows(byte[] file) => Assert.Null(Read(file));

    public static TheoryData<byte[]> NotPictures()
    {
        byte[] cutShortJpeg = [0xFF, 0xD8, .. Segment(0xE0, new byte[14])];
        byte[] brokenJpeg = [0xFF, 0xD8, 0x12, 0x34, 0x56, 0x78];
        TheoryData<byte[]> files = [];
        files.Add([]);
        files.Add("Not a picture at all, just words."u8.ToArray());
        files.Add(Png(320, 180)[..20]);
        files.Add(Png(0, 180));
        files.Add(cutShortJpeg);
        files.Add(brokenJpeg);
        return files;
    }

    [Fact]
    public void LeavesTheStreamWhereItBegan()
    {
        using MemoryStream stream = new([0, 0, .. Png(320, 180)]);
        stream.Position = 2;

        PictureSize? size = PictureSize.Read(stream);

        Assert.Equal(new PictureSize(320, 180), size);
        Assert.Equal(2, stream.Position);
    }

    [Theory]
    [InlineData(320, 180, 320, 180, false)]
    [InlineData(320, 180, 420, 236, false)]
    [InlineData(320, 180, 480, 270, true)]
    [InlineData(320, 180, 240, 240, false)]
    [InlineData(320, 180, 260, 260, true)]
    [InlineData(1280, 720, 480, 480, false)]
    [InlineData(1280, 720, 0, 0, false)]
    [InlineData(0, 0, 480, 270, false)]
    public void IsLowWhenFillingThePlaceWouldDrawItLargerThanItLooksSharp(int width, int height, double placeWidth, double placeHeight, bool low)
        => Assert.Equal(low, new PictureSize(width, height).IsLowFor(placeWidth, placeHeight));

    private static PictureSize? Read(byte[] file)
    {
        using MemoryStream stream = new(file);
        return PictureSize.Read(stream);
    }

    private static byte[] Png(int width, int height)
    {
        byte[] png = new byte[33];
        ((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52]).CopyTo(png);
        BinaryPrimitives.WriteInt32BigEndian(png.AsSpan(16), width);
        BinaryPrimitives.WriteInt32BigEndian(png.AsSpan(20), height);
        return png;
    }

    private static byte[] WebP(ReadOnlySpan<byte> chunk)
    {
        byte[] webP = new byte[40];
        "RIFF"u8.CopyTo(webP);
        "WEBP"u8.CopyTo(webP.AsSpan(8));
        chunk.CopyTo(webP.AsSpan(12));
        return webP;
    }

    private static byte[] Segment(byte marker, byte[] data)
    {
        byte[] segment = new byte[4 + data.Length];
        segment[0] = 0xFF;
        segment[1] = marker;
        BinaryPrimitives.WriteUInt16BigEndian(segment.AsSpan(2), (ushort)(data.Length + 2));
        data.CopyTo(segment, 4);
        return segment;
    }

    private static byte[] Frame(byte marker, int width, int height)
    {
        byte[] data = new byte[15];
        data[0] = 8;
        BinaryPrimitives.WriteUInt16BigEndian(data.AsSpan(1), (ushort)height);
        BinaryPrimitives.WriteUInt16BigEndian(data.AsSpan(3), (ushort)width);
        return Segment(marker, data);
    }
}
