using System.Security.Cryptography;

namespace XSharp.Tools.Enemies;

public sealed record RomProfile(string Game, string Sha1, int Sprites, int Graphics, int Resources, int Palettes, int Logic, int Levels);

/// <summary>Revision-pinned LoROM reader. Bus addresses and file offsets are deliberately separate.</summary>
public sealed class RomImage
{
    public static IReadOnlyList<RomProfile> Profiles
    {
        get;
    } = Array.AsReadOnly(new[]
    {
        new RomProfile("x1", "449A00631208FBCC8D58209E66D0D488674B7FB1", 0x86A5E4, 0x86F6F7, 0x86ACEE, 0x868133, 0x80F8F3, 13),
        new RomProfile("x2", "637079014421563283CDED6AEAA0604597B2E33C", 0x86A34D, 0x86F9FF, 0xAAB2D4, 0x86817A, 0x80FB8E, 13),
        new RomProfile("x3", "B226F7EC59283B05C1E276E2F433893F45027CAC", 0x86E28E, 0x86F730, 0x888623, 0x868180, 0x80FA2F, 15)
    });
    public RomProfile Profile
    {
        get;
    }
    public string Sha1
    {
        get;
    }
    public int CopierHeaderBytes
    {
        get;
    }
    public ReadOnlyMemory<byte> Data => RawBytes;
    internal byte[] RawBytes
    {
        get;
    }

    public static RomImage Load(string path)
    {
        return new(File.ReadAllBytes(path));
    }

    public RomImage(byte[] input)
    {
        ArgumentNullException.ThrowIfNull(input);
        CopierHeaderBytes = input.Length % 0x8000 == 512 ? 512 : 0;
        RawBytes = input[CopierHeaderBytes..];
        Sha1 = Convert.ToHexString(SHA1.HashData(RawBytes));
        Profile = Profiles.SingleOrDefault(profile => profile.Sha1 == Sha1)
            ?? throw new InvalidDataException($"Unsupported ROM revision {Sha1}. No pointer guesses are applied.");
    }

    internal RomImage(byte[] data, RomProfile profile)
    {
        RawBytes = (byte[]) data.Clone();
        Profile = profile;
        Sha1 = Convert.ToHexString(SHA1.HashData(RawBytes));
    }

    public int Offset(int address, int size = 1)
    {
        if (address is < 0 or > 0xFFFFFF || (address >> 16) is 0x7E or 0x7F || (address & 0xFFFF) < 0x8000)
            throw new InvalidDataException($"Not a LoROM ROM address: ${address:X6}.");
        int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
        if (size < 0 || (long) offset + size > RawBytes.Length)
            throw new InvalidDataException($"ROM span out of bounds: ${address:X6}+{size}.");
        return offset;
    }

    public byte[] Read(int address, int size = 1)
    {
        return RawBytes.AsSpan(Offset(address, size), size).ToArray();
    }

    public int Number(int address, int size = 1)
    {
        if (size is < 1 or > 3)
            throw new ArgumentOutOfRangeException(nameof(size));
        int offset = Offset(address, size), result = 0;
        for (int index = 0; index < size; index++)
            result |= RawBytes[offset + index] << (8 * index);
        return result;
    }

    // These directories add a word to the table base without propagating
    // carry into the bank. A list may precede the table that reuses it.
    internal int RelativeWordTarget(int table, int index)
    {
        if (index < 0 || index >= (0x10000 - (table & 0xFFFF)) / 2)
            throw new InvalidDataException("Relative word left its table bank.");
        int displacement = Number(table + index * 2, 2);
        int target = (table & 0xFF0000) | ((table + displacement) & 0xFFFF);
        Offset(target);
        return target;
    }

    public (int Trampoline, int? Entry) LogicEntry(int eventId)
    {
        int trampoline = 0x800000 | Number(Profile.Logic + eventId * 2, 2);
        int opcode = Number(trampoline);
        if (opcode is 0x60 or 0x6B)
            return (trampoline, null);
        if (opcode != 0x22)
            throw new InvalidDataException($"Expected JSL trampoline at ${trampoline:X6}, got {opcode:X2}.");
        int target = Number(trampoline + 1, 3);
        Offset(target);
        return (trampoline, target);
    }
}
