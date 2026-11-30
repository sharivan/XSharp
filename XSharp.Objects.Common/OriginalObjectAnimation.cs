using System.Text.Json;

namespace XSharp.Objects.Common;

/// <summary>Immutable native animation metadata. No ROM, device, enemy module or host is retained.</summary>
public sealed class OriginalObjectAnimationData
{
    public string RomSha1
    {
        get; set;
    }
    public int Table
    {
        get; set;
    }
    public Segment[] Segments { get; set; } = [];
    private Dictionary<int, byte> bytes;
    public sealed class Segment
    {
        public int Address
        {
            get; set;
        }
        public byte[] Bytes { get; set; } = [];
    }
    public int Read(int address, bool byteWidth)
    {
        bytes ??= Segments.SelectMany(s => s.Bytes.Select((b, i) => new KeyValuePair<int, byte>(s.Address + i, b))).ToDictionary(p => p.Key, p => p.Value);
        return bytes[address] | (byteWidth ? 0 : bytes[address + 1] << 8);
    }
    public static OriginalObjectAnimationData Load(Type actor)
    {
        using var stream = actor.Assembly.GetManifestResourceStream($"{actor.Assembly.GetName().Name}.Assets.Objects.{actor.Name}.animations.json")
            ?? throw new InvalidDataException($"Missing original animation data for {actor.Name}.");
        return JsonSerializer.Deserialize<OriginalObjectAnimationData>(stream) ?? throw new InvalidDataException("Empty animation data.");
    }
}

// Kept separate from the historical Enemies.Common clock type so existing
// enemy save-state type names and field layouts remain readable.
[XSharp.Serialization.Serializable]
public sealed class OriginalObjectAnimation
{
    public ushort Pointer
    {
        get; private set;
    }
    public byte Remaining
    {
        get; private set;
    }
    public byte Flags
    {
        get; private set;
    }
    public byte Frame
    {
        get; private set;
    }
    public void Set(int selector, OriginalObjectAnimationData data)
    {
        Read((ushort) (data.Table + data.Read(data.Table + selector * 2, false)), data);
    }

    public void Advance(OriginalObjectAnimationData data)
    {
        if (--Remaining != 0)
            return;
        ushort next = (ushort) (Pointer + 3);
        if ((Flags & 128) != 0)
            next = (ushort) (next + (short) data.Read((data.Table & 0xFF0000) | next, false));
        Read(next, data);
    }
    private void Read(ushort pointer, OriginalObjectAnimationData data)
    {
        Pointer = pointer;
        int at = (data.Table & 0xFF0000) | pointer;
        Remaining = (byte) data.Read(at, true);
        Flags = (byte) data.Read(at + 1, true);
        Frame = (byte) (data.Read(at + 2, true) & 127);
    }
}
