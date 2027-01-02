using System.Collections.Generic;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Levels;

public interface ICameraEventBand
{
    bool Contains(ushort x, ushort y);
}

public readonly record struct CameraEventBand(ushort Column, ushort Top, ushort Height) : ICameraEventBand
{
    public bool Contains(ushort x, ushort y)
    {
        return (Column & 0xE000) == 0 &&
        (x & 0xFFE0) == Column && unchecked((ushort) (y - Top)) < Height;
    }
}

/// <summary>SNES trilogy event columns, independent of devices and actor controllers.
/// X1 $00:DC61, X2 $00:DC59 and X3 $00:DE43 use the same camera-band arithmetic.</summary>
[Serializable]
public sealed class CameraEventScanner
{
    private ushort previousX, previousY;
    private bool initialized;

    // Snapshot before spawning. A diagonal crossing can expose the same
    // marker twice. Only the first matching scan may request its slot.
    public static IEnumerable<T> InScanOrder<T, TBand>(TBand[] bands, IEnumerable<T> candidates,
        System.Func<T, (ushort X, ushort Y)> coordinates) where TBand : struct, ICameraEventBand
    {
        if (bands.Length == 0) yield break;
        var matches = new List<T>[bands.Length];
        foreach (var candidate in candidates)
        {
            var (x, y) = coordinates(candidate);
            for (int i = 0; i < bands.Length; i++)
            {
                if (!bands[i].Contains(x, y)) continue;
                (matches[i] ??= []).Add(candidate);
                break;
            }
        }
        foreach (var group in matches)
            if (group != null)
                foreach (var candidate in group)
                    yield return candidate;
    }

    public void Reset(ushort x, ushort y)
    {
        previousX = x;
        previousY = y;
        initialized = true;
    }

    public CameraEventBand[] Step(ushort x, ushort y) => Step(x, y, false);

    internal CameraEventBand[] Step(ushort x, ushort y, bool preloadX2)
    {
        // $00:8EB5 and $00:97F0 fill eight downward strips before READY.
        // Each call scans all ten columns before advancing to the next row.
        if (!initialized && preloadX2)
        {
            var rows = new CameraEventBand[80];
            for (int row = 0; row < 8; row++)
                for (int column = 0; column < 10; column++)
                    rows[10 * row + column] = new((ushort)((x - 32 + column * 32) & 0xFFE0),
                        unchecked((ushort)(y + 16 + row * 32)), 32);
            Reset(x, y);
            return rows;
        }
        var bands = new List<CameraEventBand>(11);
        if (!initialized)
        {
            // Initial level population; subsequent updates scan entering columns only.
            for (int i = 0; i < 10; i++)
                Add(x - 32 + i * 32, y - 32, 288);
            initialized = true;
        }
        else
        {
            if ((previousX & 0xFFE0) != (x & 0xFFE0))
                Add(unchecked((short) (previousX - x)) < 0 ? x + 256 : x, y - 32, 288);
            if (y != previousY)
                for (int i = 0; i < 10; i++)
                    Add(x - 32 + i * 32, unchecked((short) (y - previousY)) < 0 ? y - 32 : y + 240, 32);
        }
        previousX = x;
        previousY = y;
        return bands.ToArray();
        void Add(int column, int top, ushort height) => bands.Add(new((ushort) (column & 0xFFE0), unchecked((ushort) top), height));
    }
}
