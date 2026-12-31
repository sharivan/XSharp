using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using Xunit;
using static XSharp.Tests.X3EventClockTests;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    // The sample at $00:9C54 precedes the entering-band scan. XSharp's
    // observer runs after that scan, so a new camera placement belongs to
    // the next observation. Defeated actors have already released theirs.
    private sealed class FrostEventSlots
    {
        private static readonly (ushort Start, int Stride, int Count)[] Pools =
            [(0x1518, 48, 16), (0x1818, 32, 40), (0x1D18, 16, 16), (0x0D18, 64, 15)];
        private readonly byte[] retained;
        private Dictionary<ushort, int>? previous;
        public int Checks { get; private set; }

        public FrostEventSlots(ReadOnlySpan<byte> links)
        {
            Assert.Equal(Catfish.Length, links.Length);
            retained = links.ToArray();
            // The initial two palette programs and the consumed pickup
            // remain linked for this prefix. Rebuild the two moving pools.
            for (int i = 0; i < retained.Length; i++)
                if (Catfish[i].Family is 2 or 3 && retained[i] != 0x87)
                    retained[i] = 0;
        }

        public byte[] Project(BaseEngine game, TaskInput row, byte[] ram)
        {
            var links = (byte[])retained.Clone();
            var now = new Dictionary<ushort, int>();
            var active = game.Entities.OfType<SnesObjectPoolController>()
                .Where(p => p.BelongsToGame(OriginalGame.X3)).ToDictionary(p => p.StartAddress);
            for (int family = 0; family < Pools.Length; family++)
            {
                var (start, stride, count) = Pools[family];
                var pool = active.GetValueOrDefault(start)?.Pool;
                for (int k = 0; k < count; k++)
                {
                    ushort address = (ushort)(start + k * stride);
                    bool occupied = false;
                    if (pool != null && pool.TryGetOwner(address, out int owner))
                    {
                        now.Add(address, owner);
                        occupied = family < 2 || previous == null ||
                            previous.TryGetValue(address, out int last) && last == owner;
                        if (occupied && family >= 2)
                        {
                            var origin = game.Entities[owner].ProximitySpawnOrigin;
                            int index = Enumerable.Range(0, Catfish.Length).Single(i => Catfish[i].Family == family &&
                                Catfish[i].X == origin.X.Floor() && Catfish[i].Y == origin.Y.Floor());
                            if (links[index] == 0) links[index] = 1;
                        }
                    }
                    var observed = BinaryPrimitives.ReadUInt16LittleEndian(row.Memory.AsSpan(address));
                    Assert.True(occupied == (observed != 0),
                        $"Task {row.Sample} / ${address:X4}. Observed ${observed:X4}, occupied {occupied}.");
                    // $02:D832 cares only whether the two-byte word is nonzero.
                    BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)(occupied ? 1 : 0));
                    Checks++;
                }
            }
            previous = now;
            Assert.Equal(row.Links, links);
            return links;
        }
    }
}
