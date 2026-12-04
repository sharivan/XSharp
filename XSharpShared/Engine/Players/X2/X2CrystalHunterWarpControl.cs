using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Actor10's BG1 vertical scroll builder ($01:9D4F..9EA6).
/// These are native integer scanlines, independent of the viewport or GPU.
/// The two buffers model $7F:C640/C840, including their stale alternate contents.</summary>
[Serializable]
public sealed class X2CrystalHunterWarpControl
{
    public const int Scanlines = 224;
    private ushort[] first = new ushort[Scanlines], second = new ushort[Scanlines];
    public int Remaining { get; private set; }
    public int PulseClock { get; private set; }
    public int SpreadClock { get; private set; }
    public byte Parity { get; private set; }
    public ushort CameraY { get; private set; }
    public bool Active => Remaining > 0;
    public ReadOnlySpan<ushort> First => first;
    public ReadOnlySpan<ushort> Second => second;
    // Parity is toggled after publication, so it names the next buffer to build.
    public ReadOnlySpan<ushort> Current => Parity == 1 ? first : second;

    public void Begin(ushort cameraY)
    {
        if (Active) throw new InvalidOperationException("Crystal Hunter distortion is already active.");
        Array.Fill(first, cameraY); Array.Fill(second, cameraY);
        CameraY = cameraY; Remaining = 180; PulseClock = 16; SpreadClock = 32; Parity = 0;
    }

    public void Step(ushort cameraY)
    {
        if (!Active) return;
        CameraY = cameraY;
        ushort[] target = Parity == 0 ? first : second;
        ushort[] previous = Parity == 0 ? second : first;
        Array.Copy(previous, target, Scanlines);
        // MVN/MVP move 110 words in opposite directions, away from the center.
        Array.Copy(target, 2, target, 0, 110);
        Array.Copy(target, 112, target, 114, 110);
        Array.Fill(target, cameraY, 110, 4);
        if (--SpreadClock == 0)
        {
            SpreadClock = 16;
            Expand(target, cameraY, 111, -1);
            Expand(target, cameraY, 112, 1);
        }
        if (--PulseClock == 0)
        {
            PulseClock = 16;
            target[111] = unchecked((ushort)(cameraY + 1));
            target[112] = unchecked((ushort)(cameraY - 1));
        }
        Parity ^= 1;
        --Remaining; // Native clears the HDMA enable on this last update.
    }

    private static void Expand(ushort[] rows, ushort center, int row, int direction)
    {
        var table = X2CrystalHunterData.WarpExpansion;
        while ((uint)row < Scanlines)
        {
            int difference = unchecked((ushort)(direction < 0 ? rows[row] - center : center - rows[row]));
            if (difference != 0)
            {
                if (difference >= 4) --difference;
                int pointerIndex = difference + 1;
                // Native admission holds the camera during the transition. A
                // custom host that moves it must not index unrelated ROM data.
                if ((uint)pointerIndex >= 5)
                    throw new InvalidOperationException("Crystal Hunter warp requires the admitted native camera anchor.");
                int index = table[pointerIndex] / 2;
                while (table[index] != 0)
                {
                    rows[row] = unchecked((ushort)(center - direction * table[index++]));
                    row += direction;
                    if ((uint)row >= Scanlines) return;
                }
            }
            row += direction;
        }
    }

    public void CopyOffsets(Span<short> destination)
    {
        if (destination.Length < Scanlines) throw new ArgumentException("224 scanlines are required.", nameof(destination));
        var current = Current;
        for (int row = 0; row < Scanlines; row++) destination[row] = unchecked((short)(current[row] - CameraY));
    }
    public void Cancel() => Remaining = 0;
}
