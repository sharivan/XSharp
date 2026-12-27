using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Caller-supplied X2 USA progression at $1FAD..1FD9 after the external
/// entry service. The snapshot stays fixed while its selector advances.
/// </summary>
public sealed partial class X2StageProgress
{
    public const int Address = 0x1FAD;
    public const int ByteCount = 0x1FD9 - Address + 1;
    private readonly byte[] bytes;

    public ReadOnlySpan<byte> Bytes => bytes;
    public byte Lives => bytes[0x1FB3 - Address];
    public byte Armor => bytes[0x1FD0 - Address];
    public byte MaxHealth => bytes[0x1FD1 - Address];
    public ReadOnlySpan<byte> SubTanks => bytes.AsSpan(0x1FB6 - Address, 4);
    public X2StageSelectRoute Route { get; }
    public X2StageSelectControl Selector { get; }

    /// <summary>Read just the 45-byte progression block in native memory order.</summary>
    public static X2StageProgress Read(ReadOnlySpan<byte> bytes) => new(bytes);

    private X2StageProgress(ReadOnlySpan<byte> source)
    {
        if (source.Length != ByteCount)
            throw new ArgumentException("Expected the X2 progression block at $1FAD..1FD9.", nameof(source));
        bytes = source.ToArray();

        // $00:A110 tests ownership in just the first eight weapon words.
        Span<ushort> weapons = stackalloc ushort[8];
        for (int i = 0; i < weapons.Length; i++)
            weapons[i] = Weapon(i);
        Route = new(bytes[0x1FD2 - Address], bytes[0x1FD5 - Address], X2StageSelectRoute.PackWeapons(weapons),
            bytes[0x1FAE - Address], bytes[0x1FB2 - Address],
            new(bytes[0x1FD6 - Address], bytes[0x1FD7 - Address], bytes[0x1FD8 - Address]), bytes[0]);
        Selector = new(Route);
    }

    /// <summary>One of the eleven original words, including flags and stored energy.</summary>
    public ushort Weapon(int index)
    {
        if ((uint) index >= 11)
            throw new ArgumentOutOfRangeException(nameof(index));
        return BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(0x1FBA - Address + 2 * index));
    }
}
