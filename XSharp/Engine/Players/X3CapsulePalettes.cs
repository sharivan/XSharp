using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Scene-local projection of the native palette banks. In the original,
///4D/39 use OBJ7,5C/4E use OBJ0 and X uses OBJ1. No shared engine palette is
/// mutated; other scenes and mixed profiles retain their own prepared resources.</summary>
[Serializable]
public sealed class X3CapsulePaletteControl
{
    public readonly record struct State(ushort SceneResource, ushort? PlayerResource, ushort? BeamResource);
    public State Snapshot => new(SceneResource, PlayerResource, BeamResource);
    public ushort SceneResource { get; private set; } = 0xE4;
    public ushort? PlayerResource { get; private set; }
    public ushort? BeamResource { get; private set; }
    /// <summary>13:C394 calls04:B6D0 after the final beam write. The beam keeps
    /// its bank, while the player's ordinary/golden weapon palette is restored.</summary>
    public void RestorePlayerPalette() => PlayerResource = null;

    public void Apply(ushort resource)
    {
        switch (resource)
        {
            case 0xE4: case 0xA0: SceneResource = resource; break;
            case 0x100: PlayerResource = resource; break;
            case 0xD6: case 0xD8: case 0xDA: case 0xDC:
            case 0x162: case 0x164: case 0x166: case 0x168:
                BeamResource = PlayerResource = resource; break;
            default: throw new ArgumentOutOfRangeException(nameof(resource), "Unreviewed capsule palette program.");
        }
    }
}

internal static class X3CapsulePalettes
{
    internal sealed class Packet
    {
        public int Schema { get; set; }
        public string Game { get; set; }
        public string RomSha1 { get; set; }
        public Program[] Programs { get; set; }
    }
    internal sealed class Program
    {
        public int Resource { get; set; }
        public int DestinationOffset { get; set; }
        public int DescriptorAddress { get; set; }
        public Write[] Writes { get; set; }
    }
    internal sealed class Write
    {
        public int DescriptorAddress { get; set; }
        public int SourceAddress { get; set; }
        public int Destination { get; set; }
        public ushort[] Colors { get; set; }
    }
    internal static string Key(int bank, int resource) => $"X3/Capsule/Palette/{bank:X2}/{resource:X3}";
    internal static string PlayerKey(int resource) => $"X3/Capsule/Palette/Player/{resource:X3}";

    internal static Packet Read(Stream source)
    {
        var packet = JsonSerializer.Deserialize<Packet>(source) ?? throw new InvalidDataException("Missing X3 capsule palettes.");
        int[] ids = [0x40, 0xA0, 0xD4, 0xD6, 0xD8, 0xDA, 0xDC, 0xE4, 0x100, 0x162, 0x164, 0x166, 0x168, 0x1B8];
        if (packet.Schema != 1 || packet.Game != "X3" || packet.RomSha1 != "B226F7EC59283B05C1E276E2F433893F45027CAC" ||
            packet.Programs == null || !packet.Programs.Select(p => p?.Resource).SequenceEqual(ids.Select(id => (int?)id)))
            throw new InvalidDataException("Invalid X3 capsule palette identity.");
        foreach (var program in packet.Programs)
        {
            int[] destinations = program.Resource switch
            {
                0x40 => [0xB0], 0x100 or 0x1B8 => [0x90],
                0xD6 or 0xD8 or 0xDA or 0xDC or 0x162 or 0x164 or 0x166 or 0x168 => [0xF0, 0x90],
                _ => [0x80]
            };
            if (program.DestinationOffset != (program.Resource == 0x40 ? 0x30 : 0) || program.Writes == null ||
                !program.Writes.Select(w => w?.Destination).SequenceEqual(destinations.Select(d => (int?)d)))
                throw new InvalidDataException("Unexpected X3 capsule palette destinations.");
            for (int i = 0; i < program.Writes.Length; i++)
            {
                var row = program.Writes[i];
                if (program.DescriptorAddress is < 0x868000 or > 0x86FFFF ||
                    row.DescriptorAddress != program.DescriptorAddress + i * 4 ||
                    row.SourceAddress is < 0x0C8000 or > 0x0CFFE0 || row.Colors?.Length != 16 ||
                    Array.Exists(row.Colors, color => color > 0x7FFF))
                    throw new InvalidDataException("Invalid X3 capsule palette write.");
            }
        }
        return packet;
    }

    internal static Color[] Colors(Write row, bool player = false)
    {
        var colors = player ? (Color[])Player.PALETTE.Clone() : new Color[16];
        for (int index = 1; index < 16; index++)
        {
            int raw = row.Colors[index];
            // Prepared capsule PNGs use bit replication; the authored player
            // atlas uses five-bit <<3 and swaps native white indices1/13.
            int Expand(int v) => player ? v << 3 : (v << 3) | (v >> 2);
            int target = player ? index switch { 1 => 13, 13 => 1, _ => index } : index;
            colors[target] = new(Expand(raw & 31), Expand(raw >> 5 & 31), Expand(raw >> 10 & 31), 255);
        }
        colors[0] = Color.Transparent;
        return colors;
    }

    internal static void Precache(BaseEngine engine)
    {
        if (engine.GetPaletteByName(Key(0xF0, 0x162)) != null) return;
        using var stream = engine.OpenAssetForPrecache("Capsules/X3/ArmorCapsulePalettesX3.json");
        var packet = Read(stream); // Validate the entire packet before preparing any resource.
        foreach (var program in packet.Programs)
            foreach (var row in program.Writes)
            {
                engine.PrecachePalette(Key(row.Destination, program.Resource), Colors(row));
                if (row.Destination == 0x90)
                    engine.PrecachePalette(PlayerKey(program.Resource), Colors(row, true));
            }
    }
}
