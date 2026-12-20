using System.Buffers.Binary;

using XSharp.Enemies.Common.Native;

namespace XSharp.Bosses.X1;

internal static class KuwangerAnimation
{
    private const int Table = 0xAFD367;
    private sealed record Cycle(byte[] Frames, int Start);
    private static readonly Cycle[] Scripts = Enumerable.Range(0, 29).Select(Decode).ToArray();

    internal static int Pose(int selector, int age)
    {
        var (frames, start) = Scripts[selector];
        if (age >= frames.Length)
            age = start + (age - start) % (frames.Length - start);
        return frames[age];
    }

    // A selector can start midway through a loop. Normalize by the first
    // recurring script address, preserving the non-repeating lead-in.
    private static Cycle Decode(int selector)
    {
        static int Read(int address, bool single)
        {
            var data = KuwangerArt.Scripts[(address - Table)..];
            return single ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
        }

        var cursor = new NativeSpriteAnimation();
        cursor.Set(Table, selector, Read);
        var positions = new Dictionary<ushort, int>();
        var frames = new List<byte>();
        while (positions.TryAdd(cursor.ScriptAddress, frames.Count))
        {
            int duration = cursor.Remaining;
            for (int tick = 0; tick < duration; tick++)
            {
                frames.Add(cursor.Frame);
                cursor.Advance(Table & 0xFF0000, Read);
            }
        }
        return new(frames.ToArray(), positions[cursor.ScriptAddress]);
    }
}
