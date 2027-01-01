using System;
using System.Collections.Generic;
using System.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>The boarding controller survives the gate sweep. Contact
/// disables any still-waiting gate, including on the lower route.</summary>
public interface IX1AirportBoarding
{
    bool BoardingStarted { get; }
}

/// <summary>Stage 05 foreground commands and actor animation programs. Map
/// coordinates are relative to the caller's anchor, in world pixels.</summary>
public sealed class X1AirportPrograms
{
    public const string CircuitSheet = "X1 Airport circuit";
    public const string LiftSheet = "X1 Airport lift";
    public const string GateSheet = "X1 Airport gate";
    public const string GlassSheet = "X1 Airport glass";
    public const string BoardingSheet = "X1 Airport boarding";
    public const string Resource = "Objects/X1/Airport.Programs.bin";
    public enum Sequence { Open, Close, Unfold, Depart, Fold, Circuit, Ascend, Wait, Descend }

    private readonly (int X, int Y, int Map)[][] maps = new (int, int, int)[21][];
    private readonly int[] gate = new int[9];
    private readonly byte[][] scripts = new byte[9][];

    internal X1AirportPrograms(Stream source)
    {
        using var reader = new BinaryReader(source, System.Text.Encoding.UTF8, true);
        for (int i = 0; i < maps.Length; i++)
        {
            var cells = new List<(int X, int Y, int Map)>();
            while (reader.ReadUInt16() is var x && x != ushort.MaxValue)
                cells.Add((x, reader.ReadUInt16(), reader.ReadUInt16()));
            if (cells.Count == 0)
                throw new InvalidDataException("Empty X1 airport map program.");
            maps[i] = cells.ToArray();
        }
        for (int i = 0; i < gate.Length; i++)
            gate[i] = reader.ReadUInt16();
        for (int i = 0; i < scripts.Length; i++)
        {
            int count = reader.ReadByte();
            byte[] script = reader.ReadBytes(count * 2);
            if (count == 0 || script.Length != count * 2 || (script[^1] & 128) == 0)
                throw new InvalidDataException("Incomplete X1 airport sequence.");
            scripts[i] = script;
        }
        if (source.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after the X1 airport sequences.");
    }

    public (int Pose, int Command) Frame(Sequence sequence, int elapsed)
    {
        var script = scripts[(int)sequence];
        int index = 2 * (elapsed % (script.Length / 2));
        return (script[index], script[index + 1]);
    }

    public void ApplyMap(BaseEngine engine, int program, Vector anchor)
    {
        foreach (var cell in maps[program])
            Write(engine, anchor + (cell.X, cell.Y), cell.Map);
    }

    public void SetGate(BaseEngine engine, Vector anchor, bool open)
    {
        for (int i = 0; i < (open ? 6 : 3); i++)
            Write(engine, anchor + (i / 3 * 16, (i % 3 - 1) * 16), gate[(open ? 0 : 6) + i]);
    }

    private static void Write(BaseEngine engine, Vector position, int id)
    {
        var map = engine.ResolveLevelMap("ForegroundTilemap", id);
        engine.World.ForegroundLayout.SetMapLocal(position + Consts.WORLD_OFFSET, map);
    }
}

public abstract partial class BaseEngine
{
    public X1AirportPrograms AirportPrograms { get; private set; }

    public void PrecacheX1Airport(int group = 0)
    {
        if (AirportPrograms == null)
        {
            using var source = OpenAssetForPrecache(X1AirportPrograms.Resource);
            AirportPrograms = new X1AirportPrograms(source);
        }
        if (group == 0) return;
        string sheet = group switch
        {
            0x1B => X1AirportPrograms.GateSheet,
            0x29 => X1AirportPrograms.BoardingSheet,
            0x5B => X1AirportPrograms.CircuitSheet,
            0x5C => X1AirportPrograms.LiftSheet,
            0x7E => X1AirportPrograms.GlassSheet,
            _ => throw new ArgumentOutOfRangeException(nameof(group))
        };
        if (GetSpriteSheetByName(sheet) != null)
            return;
        using var stream = OpenAssetForPrecache($"Objects/X1/Airport.{group:X2}.bin");
        var art = group == 0x7E ? ReadObjectGroup(stream, maxHeight: 96) : ReadX1OceanGroup(stream);
        UploadObjectGroup(CreateSpriteSheet(sheet, true, true), art);
    }
}
