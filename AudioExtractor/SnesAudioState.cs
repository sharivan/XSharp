using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace XSharp.Tools.Audio;

/// <summary>
/// Applies static SPC resource uploads to one quiet, canonical Snes9x baseline.
/// Keeping CPU/SPC timers, DSP noise, interpolation and capture phase unchanged
/// prevents bank-upload duration from creating artificial variants of one effect.
/// </summary>
public static class SnesAudioState
{
    public const string CaptureProfile = "canonical-apu-v1";

    public static byte[] WithResources(byte[] baseline, IEnumerable<AudioBankBlock> expectedCommon,
        IEnumerable<AudioBankBlock> overlays, int resourceStart)
    {
        int ram = FindSoundBlock(baseline);
        if (resourceStart is < 0x100 or >= 65536)
            throw new ArgumentOutOfRangeException(nameof(resourceStart));
        // Fail closed on another serializer layout or an uninitialized baseline.
        // Snes9x serializes the 64 KiB SMP RAM first in the tagged SND block.
        foreach (var block in expectedCommon)
        {
            CheckRange(block, resourceStart);
            if (!baseline.AsSpan(ram + block.Target, block.Data.Length).SequenceEqual(block.Data))
                throw new InvalidDataException("Canonical SPC resources do not match the ROM; unsupported core state layout or active baseline.");
        }
        byte[] state = (byte[]) baseline.Clone();
        foreach (var block in overlays)
        {
            CheckRange(block, resourceStart);
            block.Data.CopyTo(state, ram + block.Target);
        }
        return state;
    }

    static void CheckRange(AudioBankBlock block, int resourceStart)
    {
        if (block.Target < resourceStart || block.Data.Length == 0 || (long) block.Target + block.Data.Length > 65536)
            throw new InvalidDataException("Only static SPC resource banks may overlay the canonical capture state.");
    }

    public static int FindSoundBlock(ReadOnlySpan<byte> state)
    {
        int lineEnd = state.IndexOf((byte) '\n');
        if (!state.StartsWith("#!s9xsnp:"u8) || lineEnd != 13 ||
            !int.TryParse(Encoding.ASCII.GetString(state[9..13]), NumberStyles.None, CultureInfo.InvariantCulture, out int version) || version < 1)
            throw new InvalidDataException("Unsupported Snes9x snapshot header.");
        int cursor = lineEnd + 1, sound = -1;
        while (cursor < state.Length)
        {
            if (state[cursor..].IndexOfAnyExcept((byte) 0) < 0)
                break; // Some cores pad their advertised serialization buffer.
            if (state.Length - cursor < 11 || state[cursor + 3] != ':' || state[cursor + 10] != ':')
                throw new InvalidDataException("Malformed Snes9x snapshot block.");
            int length;
            if (state[cursor + 4] == '-')
                length = BinaryPrimitives.ReadInt32BigEndian(state.Slice(cursor + 6, 4));
            else if (!int.TryParse(Encoding.ASCII.GetString(state.Slice(cursor + 4, 6)), NumberStyles.None,
                CultureInfo.InvariantCulture, out length))
                throw new InvalidDataException("Invalid Snes9x snapshot block length.");
            cursor += 11;
            if (length <= 0 || length > state.Length - cursor)
                throw new InvalidDataException("Truncated Snes9x snapshot block.");
            if (state.Slice(cursor - 11, 3).SequenceEqual("SND"u8))
            {
                if (sound >= 0 || length < 65536 + 128)
                    throw new InvalidDataException("Ambiguous or incomplete Snes9x sound state.");
                sound = cursor;
            }
            cursor += length;
        }
        return sound >= 0 ? sound : throw new InvalidDataException("Snes9x sound state absent.");
    }
}
