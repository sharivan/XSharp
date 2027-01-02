using System;
using System.Collections.Generic;
using System.IO;
using XSharp.Engine.Content;

namespace XSharp.Engine.Players;

/// <summary>Resident and per-image OBJ transfers with their original selector programs.
/// The combined sheet uses one image range for each native assembly.</summary>
internal sealed class NativeSpecialWeaponArt
{
    private readonly Dictionary<byte, X3BusterAnimationScript[]> sheets = new();
    internal byte[] PlayerPalette { get; }
    internal byte[] Parameters { get; }
    internal NativeObjectArt.Group Poses { get; }

    internal NativeSpecialWeaponArt(Stream stream, OriginalGame game, int selection)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, leaveOpen: true);
        if (game is not (OriginalGame.X1 or OriginalGame.X2) ||
            reader.ReadByte() != (game == OriginalGame.X1 ? 1 : 2) || reader.ReadByte() != selection)
            throw new InvalidDataException("Unexpected weapon program.");
        PlayerPalette = new byte[32];
        stream.ReadExactly(PlayerPalette);
        // Read family-specific movement and effect data before the OBJ groups.
        Parameters = (game, selection) switch
        {
            (OriginalGame.X1, 2) => new byte[32 * 6 + 4 * 32 + 32 + 4 * 5],
            (OriginalGame.X1, 12) => new byte[256 * 4],
            _ => []
        };
        stream.ReadExactly(Parameters);
        int groups = reader.ReadByte(), count = 0;
        Span<byte> tileOffsets = stackalloc byte[256];
        if (groups is < 1 or > 2)
            throw new InvalidDataException("Invalid weapon assembly count.");
        for (int group = 0; group < groups; group++)
        {
            byte sheet = reader.ReadByte();
            int images = reader.ReadByte(), selectors = reader.ReadByte();
            var scripts = new X3BusterAnimationScript[selectors];
            if (images == 0 || count + images > 256 || selectors == 0 || !sheets.TryAdd(sheet, scripts))
                throw new InvalidDataException("Invalid weapon animation directory.");
            // Fire Wave uses resident tiles. $83:9457 and $83:9DED set +$18 for the OBJ writer.
            // Dynamic transfers relocate both tile names and uploads together.
            byte tileOffset = (game, sheet) switch
            {
                (OriginalGame.X1, 0x46) => 2,
                (OriginalGame.X1, 0x8C) => 8,
                _ => 0
            };
            tileOffsets.Slice(count, images).Fill(tileOffset);
            for (int i = 0; i < selectors; i++)
            {
                ushort address = reader.ReadUInt16();
                int length = reader.ReadByte(), loop = reader.ReadByte();
                if (loop >= length || address < 0x8000)
                    throw new InvalidDataException("Invalid weapon animation loop.");
                var rows = new X3BusterAnimationEntry[length];
                for (int j = 0; j < length; j++)
                {
                    rows[j] = new(reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
                    if (rows[j].Duration == 0 || rows[j].Frame < count || rows[j].Frame >= count + images)
                        throw new InvalidDataException("Invalid weapon animation entry.");
                }
                scripts[i] = new(address, rows, loop);
            }
            count += images;
        }
        Poses = NativeObjectArt.ReadTransfers(stream, count, 128, tileOffsets: tileOffsets[..count]);
    }

    internal X3BusterAnimationScript Animation(byte sheet, int selector) => sheets[sheet][selector];
}

/// <summary>Only cursor state belongs to the active actor. The shared program
/// is reacquired after a restore. Repeated selectors need an explicit restart.</summary>
[XSharp.Serialization.Serializable]
internal struct NativeWeaponAnimation
{
    public byte Sheet { get; private set; }
    public byte Selector { get; private set; }
    public byte Row { get; private set; }
    public byte Remaining { get; private set; }
    public byte Image { get; private set; }
    public byte Flags { get; private set; }

    public void Set(NativeSpecialWeaponArt art, byte sheet, byte selector, bool restart = false)
    {
        if (!restart && Remaining != 0 && Sheet == sheet && Selector == selector)
            return;
        Sheet = sheet;
        Selector = selector;
        Load(art.Animation(sheet, selector), 0);
    }

    public bool Advance(NativeSpecialWeaponArt art)
    {
        if (Remaining > 1)
        {
            Remaining--;
            return false;
        }
        var script = art.Animation(Sheet, Selector);
        // The build flattens relative jumps in execution order, including
        // any nonterminal jumps. Only the final row revisits a known entry.
        bool loop = Row + 1 == script.Entries.Length;
        Load(script, loop ? script.Loop : Row + 1);
        return loop;
    }

    private void Load(X3BusterAnimationScript script, int index)
    {
        var row = script.Entries[index];
        Row = (byte)index;
        Remaining = row.Duration;
        Image = row.Frame;
        Flags = row.Flags;
    }
}
