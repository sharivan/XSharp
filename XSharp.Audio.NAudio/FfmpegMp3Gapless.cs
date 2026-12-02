using NAudio.Wave;
using System.Buffers.Binary;

namespace XSharp.Engine.Sound;

/// <summary>FFmpeg writes LAME-layout delay/padding under its Lavc identifier,
/// which NLayer 3.0.0 does not recognize. Other tags remain NLayer's responsibility.</summary>
internal sealed record FfmpegMp3Gapless(long SkipFrames, long AudioFrames)
{
    public static FfmpegMp3Gapless Read(string path)
    {
        using var input = File.OpenRead(path);
        Id3v2Tag.ReadTag(input);
        var frame = Mp3Frame.LoadFromStream(input);
        if (frame == null)
            return null;
        ReadOnlySpan<byte> data = frame.RawData;
        bool version1 = ((data[1] >> 3) & 3) == 3;
        bool mono = (data[3] >> 6) == 3;
        int offset = 4 + ((data[1] & 1) == 0 ? 2 : 0) +
            (version1 ? (mono ? 17 : 32) : (mono ? 9 : 17));
        if (data.Length < offset + 12 ||
            !(data.Slice(offset, 4).SequenceEqual("Xing"u8) || data.Slice(offset, 4).SequenceEqual("Info"u8)))
            return null;
        uint flags = BinaryPrimitives.ReadUInt32BigEndian(data[(offset + 4)..]);
        if ((flags & 1) == 0)
            return null;
        uint frames = BinaryPrimitives.ReadUInt32BigEndian(data[(offset + 8)..]);
        offset += 12;
        if ((flags & 2) != 0)
            offset += 4;
        if ((flags & 4) != 0)
            offset += 100;
        if ((flags & 8) != 0)
            offset += 4;
        if (data.Length < offset + 24 || !data.Slice(offset, 4).SequenceEqual("Lavc"u8))
            return null;
        int delay = (data[offset + 21] << 4) | (data[offset + 22] >> 4);
        int padding = ((data[offset + 22] & 15) << 8) | data[offset + 23];
        long length = (long) frames * frame.SampleCount - delay - padding;
        if (length <= 0 || padding < 529)
            return null;
        // Layer III synthesis has 529 samples of latency (also used by NLayer's
        // LAME-tag path). The tail is limited by the encoded original length.
        return new(delay + 529, length);
    }
}
