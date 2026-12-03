using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2's scene OBJ0, player OBJ1 and beam OBJ4 are independent banks.
/// A beam pulse writes OBJ4 and OBJ1 together; scene retirement only writes OBJ0.</summary>
[Serializable]
public sealed class X2CapsulePaletteControl
{
    [Serializable]
    public readonly record struct State(ushort SceneResource, ushort? PlayerResource, ushort? BeamResource);
    public State Snapshot => new(SceneResource, PlayerResource, BeamResource);
    public ushort SceneResource { get; private set; } = 0xE4;
    public ushort? PlayerResource { get; private set; }
    public ushort? BeamResource { get; private set; }

    public void Apply(ushort resource)
    {
        switch (resource)
        {
            case 0xE4: SceneResource = resource; break;
            case 0x100: PlayerResource = resource; break;
            case 0x162: case 0x164: case 0x166: case 0x168:
                BeamResource = PlayerResource = resource; break;
            default: throw new ArgumentOutOfRangeException(nameof(resource), "Unreviewed X2 capsule palette program.");
        }
    }

    /// <summary>29:95F2 first writes162, then100 + current weapon. Returning
    /// ownership to the player's profile preserves mixed armor/weapon palettes.</summary>
    public void RestorePlayerPalette() => PlayerResource = null;

    public void Restore(State state)
    {
        if (state.SceneResource is not (0xE4) ||
            state.PlayerResource is not (null or 0x100 or 0x162 or 0x164 or 0x166 or 0x168) ||
            state.BeamResource is not (null or 0x162 or 0x164 or 0x166 or 0x168))
            throw new ArgumentException("Invalid X2 capsule palette snapshot.", nameof(state));
        SceneResource = state.SceneResource; PlayerResource = state.PlayerResource; BeamResource = state.BeamResource;
    }
}

internal static class X2CapsulePalettes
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
    internal static string Key(int bank, int resource) => $"X2/Capsule/Palette/{bank:X2}/{resource:X3}";
    internal static string PlayerKey(int resource) => $"X2/Capsule/Palette/Player/{resource:X3}";

    internal static Packet Read(Stream source)
    {
        var packet = JsonSerializer.Deserialize<Packet>(source) ?? throw new InvalidDataException("Missing X2 capsule palettes.");
        int[] ids = [0xE4, 0x100, 0x162, 0x164, 0x166, 0x168];
        if (packet.Schema != 1 || packet.Game != "X2" || packet.RomSha1 != "637079014421563283CDED6AEAA0604597B2E33C" ||
            packet.Programs == null || !packet.Programs.Select(p => p?.Resource).SequenceEqual(ids.Select(id => (int?)id)))
            throw new InvalidDataException("Invalid X2 capsule palette identity.");
        foreach (var program in packet.Programs)
        {
            int[] destinations = program.Resource switch { 0xE4 => [0x80], 0x100 => [0x90], _ => [0xC0, 0x90] };
            if (program.DestinationOffset != 0 || program.Writes == null ||
                !program.Writes.Select(w => w?.Destination).SequenceEqual(destinations.Select(d => (int?)d)))
                throw new InvalidDataException("Unexpected X2 capsule palette destinations.");
            for (int index = 0; index < program.Writes.Length; index++)
            {
                var row = program.Writes[index];
                if (program.DescriptorAddress is < 0x868000 or > 0x86FFEF ||
                    row.DescriptorAddress != program.DescriptorAddress + index * 4 ||
                    row.SourceAddress is < 0x058000 or > 0x05FFE0 || row.Colors?.Length != 16 ||
                    Array.Exists(row.Colors, color => color > 0x7FFF))
                    throw new InvalidDataException("Invalid X2 capsule palette write.");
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
            int Expand(int v) => player ? v << 3 : (v << 3) | (v >> 2);
            int target = player ? index switch { 1 => 13, 13 => 1, _ => index } : index;
            colors[target] = new(Expand(raw & 31), Expand(raw >> 5 & 31), Expand(raw >> 10 & 31), 255);
        }
        colors[0] = Color.Transparent; return colors;
    }

    internal static void Precache(BaseEngine engine)
    {
        if (engine.GetPaletteByName(Key(0xC0, 0x162)) != null) return;
        using var stream = engine.OpenAssetForPrecache("Capsules/X2/ArmorCapsulePalettesX2.json");
        var packet = Read(stream);
        foreach (var program in packet.Programs)
            foreach (var row in program.Writes)
            {
                engine.PrecachePalette(Key(row.Destination, program.Resource), Colors(row));
                if (row.Destination == 0x90) engine.PrecachePalette(PlayerKey(program.Resource), Colors(row, true));
            }
    }
}
