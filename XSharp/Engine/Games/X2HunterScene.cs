using System;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Games;

/// <summary>Original camera limits and foreground writes for the temporary
/// Hunter rooms and the return visit to stage 05.</summary>
public static class X2HunterScene
{
    public readonly record struct Cell(Vector Position, ushort Map);
    private sealed record Scene(Box[] Released, Cell[][] Programs);
    private static readonly Lazy<Scene> tables = new(Read);
    public static bool Available => tables.Value != null;

    private static Scene Read()
    {
        using var source = typeof(X2HunterScene).Assembly.GetManifestResourceStream("Levels/X2/HunterScene.bin");
        if (source == null) return null;
        var bytes = new byte[919];
        source.ReadExactly(bytes);
        if (source.ReadByte() >= 0 || Convert.ToHexString(SHA256.HashData(bytes)) !=
            "3A3912A4A46A9AA06ACE38DE196622618719AB48E571A3A15818B825E5E4E151")
            throw new InvalidDataException("Invalid X2 Hunter exit tables.");

        int p = 0;
        int Word()
        {
            int value = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(p));
            p += 2;
            return value;
        }

        var bounds = new Box[8];
        for (int stage = 0; stage < bounds.Length; stage++)
        {
            int left = Word(), right = Word(), top = Word(), bottom = Word();
            // $1E70 and $1E7E are limits for the upper left camera pixel.
            bounds[stage] = new Box(left, top, right - left + 256, bottom - top + 224);
        }
        var programs = new Cell[15][];
        for (int i = 0; i < programs.Length; i++)
        {
            var program = new Cell[bytes[p++]];
            for (int j = 0; j < program.Length; j++)
                program[j] = new(new Vector(Word(), Word()), (ushort)Word());
            programs[i] = program;
        }
        return new(bounds, programs);
    }

    public static Box ReleasedBounds(int stage) => stage is >= 1 and <= 8 && Available
        ? tables.Value.Released[stage - 1] : Box.EMPTY_BOX;

    public static ReadOnlySpan<Cell> Exit(int stage) => stage is >= 1 and <= 8 && Available
        ? tables.Value.Programs[stage - 1] : [];

    public static ReadOnlySpan<Cell> CrabEntrance => Available ? tables.Value.Programs[8] : [];

    public static ReadOnlySpan<Cell> FinalStage(int selector) =>
        selector is >= 8 and <= 13 && Available ? tables.Value.Programs[9 + selector - 8] : [];

    // Validate the complete strip set before committing any changes.
    public static bool Apply(BaseEngine engine, ReadOnlySpan<Cell> cells, Vector anchor = default)
    {
        var layout = engine.World?.ForegroundLayout;
        if (cells.IsEmpty || layout == null || engine.CurrentGame != Content.OriginalGame.X2 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return false;
        var maps = new World.Map[cells.Length];
        try
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (!layout.BoundingBox.Contains(cells[i].Position + anchor)) return false;
                maps[i] = engine.ResolveLevelMap("ForegroundTilemap", cells[i].Map);
                if (maps[i] == null) return false;
            }
        }
        catch (ArgumentOutOfRangeException) { return false; }

        for (int i = 0; i < cells.Length; i++) layout.SetMapLocal(cells[i].Position + anchor, maps[i]);
        return true;
    }
}
