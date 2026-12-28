using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.MegaTortoise;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Objects.X1;
using Xunit;
using static XSharp.Tests.X1PortReplay;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1KuwangerPortTests
{
    [Fact]
    public void WallStopsWithTheThreeRetiredPlacementsFromTheSave()
    {
        string path = Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity",
            "x1-collision-regression", "native-scene.bin.gz");
        var capture = new byte[1150 * Size];
        using var source = new GZipStream(File.OpenRead(path), CompressionMode.Decompress);
        source.ReadExactly(capture);
        Assert.Equal(-1, source.ReadByte());

        Replay("walls", capture, (t, engine) =>
        {
            Assert.DoesNotContain(engine.Entities.OfType<MegaTortoise>(), a => a.Spawning || a.Alive);
            var elevator = Assert.Single(engine.Entities.OfType<BoomerKuwangerElevator>(), a => a.Alive);
            var row = capture.AsSpan(t * Size, Size);
            Assert.Equal((t, Coordinate(row, 0xE6C), Coordinate(row, 0xE6F)),
                (t, elevator.Origin.X.RawValue >> 8, elevator.Origin.Y.RawValue >> 8));
        }, configure: (engine, start) =>
        {
            // The low capture ends before $7E:F800. Model only the consumed
            // entries independently checked by X1SavedPlacementTests against
            // the full save. No actor or event flags change after startup.
            byte[] table = CommonEnemyIntegrationTests.X1EventTable(engine.CurrentLevelPackage);
            foreach (int index in new[] { 22, 25, 28 })
                table[514 + index * 5] = 1;
            Assert.Equal(3, X1PlacementState.ConsumedEnemies(engine.CurrentLevelPackage, start.LowRam.Span, table).Count);
            typeof(BizHawkStart).GetProperty(nameof(BizHawkStart.X1EventTable),
                BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(start, new ReadOnlyMemory<byte>(table));
        });
    }

    [Fact]
    public void KeepInventoryAndAllSixPoolsAcrossTheKuwangerHeartPickup()
    {
        byte[] capture = Join(("iceless", 418));
        int occupied = 0, holding = 0;
        Replay("iceless", capture, (t, engine) =>
        {
            var row = capture.AsSpan(t * Size, Size);
            var inventory = engine.GameManager.Context.WeaponEnergy;
            Assert.True(inventory.TryGetValue(BaseEngine.ShotgunIceWeaponId, out int energy));
            Assert.Equal((t, Word(row, 0x1F95) & 0x3FFF), (t, energy));
            bool frozen = row[0xBAA] == 0x18;
            Assert.Equal((t, frozen), (t, engine.Player.State == PlayerState.HEART_HOLD));
            if (frozen) holding++;
            occupied += Actors(t, row, engine);
        });
        Assert.Equal((1404, 89), (occupied, holding));
    }

    private static int Actors(int t, ReadOnlySpan<byte> row, BaseEngine engine)
    {
        int next = 0xE68, occupied = 0;
        foreach (var bank in engine.Entities.OfType<SnesObjectPoolController>().OrderBy(b => b.StartAddress))
        {
            Assert.Equal(next, bank.StartAddress);
            var owners = new Dictionary<int, Entity>();
            foreach (var actor in engine.Entities.OfType<Entity>())
                if ((actor.Alive || actor.Spawning || actor.MarkedToRemove) &&
                    bank.Pool.TryGetOwnedSlot(actor.Index, out var slot))
                    owners.Add(slot.Address, actor);

            next += bank.Capacity * bank.SlotSize;
            for (int k = bank.StartAddress; k < next; k += bank.SlotSize)
            {
                Assert.Equal((t, k, row[k] != 0), (t, k, owners.Remove(k, out var actor)));
                if (actor == null) continue;
                occupied++;
                int id = actor switch
                {
                    BoomerKuwangerElevator => 0x3D,
                    HoverPlatform => 0x16,
                    TurnCannon => 0x17,
                    TurnCannonShot => 0x27,
                    HeartTank => 0x0B,
                    X1DashDust => 0x31,
                    TurnCannonSmoke => 9,
                    X1MovementFlash flash => flash.WallKick ? 0x10 : 0x0B,
                    ChangeDynamicPropertyTrigger => 0x15,
                    _ => throw new InvalidDataException($"Unexpected actor {actor} at ${k:X}")
                };
                Assert.Equal((t, k, (int)row[k + 10]), (t, k, id));
                if (actor is ChangeDynamicPropertyTrigger line)
                {
                    // Camera events own the integer position, not +4 or +7.
                    Assert.Equal((t, k, Word(row, k + 5), Word(row, k + 8), row[k + 11] & 15, row[k + 11] >> 4),
                        (t, k, line.Origin.X.Floor(), line.Origin.Y.Floor(), line.Forward, line.Backward));
                    continue;
                }
                Assert.Equal((t, k, Coordinate(row, k + 4), Coordinate(row, k + 7)),
                    (t, k, actor.Origin.X.RawValue >> 8, actor.Origin.Y.RawValue >> 8));
                if (actor is HeartTank heart && !heart.Spawning)
                    Assert.Equal((t, row[k + 2] == 6, (row[k + 14] & 128) != 0), (t, heart.Collected, heart.Visible));
                if (actor is X1ExpandingSmoke smoke)
                    CheckEffect(t, k, row, smoke.Image, smoke.Remaining, smoke.Cursor, smoke.Flags);
                if (actor is X1MovementFlash spark)
                    CheckEffect(t, k, row, spark.Image, spark.Remaining, spark.Cursor, spark.Flags);
            }
            Assert.Empty(owners);
        }
        Assert.Equal(0x1E08, next);
        return occupied;
    }

    private static void CheckEffect(int t, int k, ReadOnlySpan<byte> row, int image, int left, int cursor, int flags) =>
        Assert.Equal((t, k, row[k + 23] & 127, (int)row[k + 19], Word(row, k + 20), (int)row[k + 15]),
            (t, k, image, left, cursor, flags));
}
