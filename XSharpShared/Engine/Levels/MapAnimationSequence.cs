using System;
using System.Collections.Generic;
using System.IO;

namespace XSharp.Engine.Levels;

/// <summary>
/// A looping list of source map IDs and millisecond holds. The editor can seek
/// directly to a simulation tick. The runtime retains only a frame and its
/// remaining time across updates, including any fractional tick at a boundary.
/// </summary>
public sealed class MapAnimationSequence
{
    private const int UnitsPerTick = 1000;
    private readonly ushort[] mapIds;
    private readonly long[] ends;

    public MapAnimationSequence(ReadOnlySpan<ushort> frames)
    {
        if (frames.Length is 0 or > 4096 || frames.Length % 2 != 0)
            throw new InvalidDataException("Frames must contain 1 to 2048 map ID and duration pairs.");

        mapIds = new ushort[frames.Length / 2];
        ends = new long[mapIds.Length];
        long elapsed = 0;
        for (int i = 0; i < mapIds.Length; i++)
        {
            ushort map = frames[2 * i], duration = frames[2 * i + 1];
            if (map >= 1024 || duration == 0)
                throw new InvalidDataException("Each map animation frame requires a map ID in 0..1023 and a positive duration in milliseconds.");
            mapIds[i] = map;
            elapsed += duration * Consts.TICKRATE;
            ends[i] = elapsed;
        }
    }

    /// <summary>Returns the source tilemap ID displayed after the given number of unpaused updates.</summary>
    public int MapAtTick(long tick)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(tick);
        // Reduce before multiplying so a seek is safe even near long.MaxValue.
        long period = ends[^1];
        long time = tick % period * UnitsPerTick % period;
        int i = Array.BinarySearch(ends, time);
        return mapIds[i < 0 ? ~i : i + 1];
    }

    internal int Count => mapIds.Length;
    internal int MapAtFrame(int frame) => mapIds[frame];
    internal int Duration(int frame) => (int)(ends[frame] - (frame == 0 ? 0 : ends[frame - 1]));

    internal void Advance(ref int frame, ref int remaining)
    {
        remaining -= UnitsPerTick;
        // A 1 ms hold can cross several frames and even loops in one update.
        while (remaining <= 0)
        {
            if (++frame == Count) frame = 0;
            remaining += Duration(frame);
        }
    }

    /// <summary>Checks the bounded list of unique pixel offsets from the controller's origin.</summary>
    public static void ValidateCells(ReadOnlySpan<ushort> cells)
    {
        if (cells.Length is 0 or > 4096 || cells.Length % 2 != 0)
            throw new InvalidDataException("Cells must contain 1 to 2048 pairs of X and Y pixel offsets.");

        var unique = new HashSet<(ushort X, ushort Y)>();
        for (int i = 0; i < cells.Length; i += 2)
        {
            ushort x = cells[i], y = cells[i + 1];
            if (x % Consts.MAP_SIZE != 0 || y % Consts.MAP_SIZE != 0 || !unique.Add((x, y)))
                throw new InvalidDataException("Map animation cells must be distinct and aligned to the 16-pixel grid.");
        }
    }
}
