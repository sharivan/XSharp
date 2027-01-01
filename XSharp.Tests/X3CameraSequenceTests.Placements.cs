using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed class Placements
    {
        private readonly BaseEngine game;
        private readonly X3EventMarker[] directory = X3EventClockTests.Catfish.ToArray();
        private readonly Dictionary<int, (Entity Actor, int Slot, long Spawn)> owners = [];
        public int InitialOwners { get; }
        public int Added { get; private set; }
        public int Released { get; private set; }
        public int Retained { get; private set; }

        private static bool Active(Entity e) => (e.Alive || e.Spawning) && !e.MarkedToRemove;

        public Placements(BaseEngine game, BizHawkStart start)
        {
            this.game = game;
            var linked = start.InitialX3EventLinks.Span;
            Assert.Equal(directory.Length, linked.Length);
            var ram = start.LowRam.ToArray();
            for (int i = 0; i < linked.Length; i++)
            {
                if (linked[i] == 0) continue;
                var actor = game.Entities.SingleOrDefault(e => Active(e) && e.CameraEventSlotAddress is > 0 and <= 0x1FF2 &&
                    BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(e.CameraEventSlotAddress + 12)) == 0xFA02 + 5 * i);
                if (actor == null)
                {
                    var marker = directory[i];
                    Assert.Equal((0, 11), (marker.Family, marker.Selector));
                    var item = Assert.Single(game.Entities.OfType<HeartTank>().Where(h =>
                        h.ProximitySpawnOrigin.X == marker.X && h.ProximitySpawnOrigin.Y == marker.Y));
                    Assert.True(game.GameManager.WasCollected(item.PlacementCollectionId));
                    Retained++;
                }
                else
                    owners.Add(i, (actor, actor.CameraEventSlotAddress, actor.SpawnFrame));
                directory[i] = directory[i] with { Linked = true };
            }
            InitialOwners = owners.Count;
        }

        public X3EventMarker[] BeforeScan(ReadOnlySpan<byte> expected, int sample, ActorInputs inputs)
        {
            // A trigger can retire in the actor loop and claim the same
            // slot in the next camera scan of this very visit.
            foreach (var (key, entry) in owners)
            {
                if (Active(entry.Actor) && entry.Actor.CameraEventSlotAddress == entry.Slot &&
                    entry.Actor.SpawnFrame == entry.Spawn) continue;
                owners.Remove(key);
                if (entry.Actor is HeartTank { Collected: true })
                {
                    Retained++;
                    continue;
                }
                directory[key] = directory[key] with { Linked = false };
                Released++;
            }
            Assert.Equal(directory.Length, expected.Length);
            for (int i = 0; i < directory.Length; i++)
                if (expected[i] != (directory[i].Linked ? 1 : 0))
                    Assert.Fail($"Input {sample}, link {i}, expected {expected[i]}, observed {directory[i].Linked}.");
            Slots(inputs, sample);
            return directory;
        }

        private void Slots(ActorInputs inputs, int sample)
        {
            foreach (var pool in game.Entities.OfType<SnesObjectPoolController>())
            {
                if (pool.StartAddress is not (0x1518 or 0x1818 or 0x1D18 or 0x0D18) ||
                    !pool.BelongsToGame(OriginalGame.X3)) continue;
                for (int i = 0; i < pool.Capacity; i++)
                {
                    ushort slot = (ushort)(pool.StartAddress + i * pool.SlotSize);
                    if (!pool.Pool.TryGetOwner(slot, out int index)) continue;
                    var actor = game.Entities[index];
                    // Only pre-existing links belong to the input side of
                    // the scan. The packaged stage has already run the scan.
                    if (actor.SpawnOnCameraColumn && !owners.Values.Any(e => e.Slot == slot && e.Actor == actor))
                        continue;
                    inputs.Memory[slot] = 1;
                }
            }
            foreach (var (start, stride, count) in new[] { (0x1518, 48, 16), (0x1818, 32, 40),
                (0x1D18, 16, 16), (0x0D18, 64, 15) })
            {
                for (int i = 0; i < count; i++)
                {
                    int slot = start + stride * i;
                    bool used = inputs.Occupied(slot);
                    if (used != (inputs.Memory[slot] != 0))
                        Assert.Fail($"Input {sample}, expected occupied={used} at ${slot:X4}.");
                }
            }
        }

        public void AfterScan(X3EventWork work)
        {
            foreach (var hit in work.Allocations)
            {
                int index = (hit.Link - 0xFA02) / 5;
                Assert.Equal(hit.Link, 0xFA02 + 5 * index);
                var marker = directory[index];
                Assert.False(marker.Linked);
                Assert.Equal((marker.X, marker.Y, marker.Selector, marker.Parameter), (hit.X, hit.Y, hit.Selector, hit.Parameter));
                var actor = Assert.Single(game.Entities.Where(e => Active(e) && e.CameraEventSlotAddress == hit.Slot));
                owners.Add(index, (actor, hit.Slot, actor.SpawnFrame));
                directory[index] = marker with { Linked = true };
                Added++;
            }
        }
    }
}
