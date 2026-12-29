using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(19, 15)]
    [InlineData(33, 15)]
    [InlineData(33, 2)]
    [InlineData(19, 1)]
    [InlineData(33, 0)]
    public void X1AnglergeAdvancesTheOriginBeforeEachRequestEvenWithAFullLane(int marker, int free)
    {
        var body = ChooseAnglergeAttack(marker, -88, 0);
        PrepareDropSheet(typeof(SmallHealthRecover));
        var start = body.Origin;
        body.Break();
        for (int t = 103; t < 222; t++)
            VisitAnglerge(body, t);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        // This body-only fixture leaves the antenna in the first
        // stage-object slot. Count that real owner before adding blockers.
        var antenna = Assert.Single(engine.Entities.OfType<X1AnglergePart>(), part => part.PartId == 0x0A);
        Assert.True(pool.TryGetOwnedSlot(antenna.Index, out var antennaSlot));
        Assert.Equal(0x1628, antennaSlot.Address);
        Assert.Equal(15, pool.FreeCount);
        for (int i = 0; i < 15 - free; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        Assert.Equal(free, pool.FreeCount);

        var draws = new List<ushort>();
        engine.RNG.UpdateSeed(0x34B0);
        engine.RNG.Advanced += (_, after) => draws.Add(after);
        VisitAnglerge(body, 222);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(start, body.Origin);
        Assert.Empty(draws);
        VisitAnglerge(body, 223);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(new ushort[] { 0x9E4E, 0xDA28, 0x8EB6 }, draws);
        Assert.Equal((ushort)0x8EB6, engine.RNG.Value);
        Assert.Equal(start + (66, -58), body.Origin);
        var items = engine.Entities.OfType<Item>().OrderBy(item => item.Origin.X.RawValue).ToArray();
        Assert.Equal(System.Math.Min(free, 2), items.Length);
        for (int i = 0; i < items.Length; i++)
        {
            Assert.IsType<SmallHealthRecover>(items[i]);
            Assert.True(items[i].Spawning);
            Assert.Equal(start + (46 + 20 * i, -58), items[i].Origin);
            Assert.True(pool.TryGetOwnedSlot(items[i].Index, out var address));
            Assert.Equal(0x1628 + 48 * (16 - free + i), address.Address);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(64)]
    public void X1FortressPatrolUsesTheSharedFifthDropRowAtItsLeadingEdge(ushort parameter)
    {
        PrepareEmitters();
        PrepareDropSheet(typeof(SmallHealthRecover));
        var source = CreateEmitter(parameter, (100, 110));
        TickFortress(source, 100);
        var child = Assert.Single(engine.Entities.OfType<FortressPatrol>());
        engine.CompleteGameplaySpawns();
        engine.RNG.UpdateSeed(0x9E4E);
        typeof(FortressPatrol).GetMethod("DropItems", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(child, null);
        var item = Assert.Single(engine.Entities.OfType<SmallHealthRecover>());
        Assert.Equal((ushort)0xDA28, engine.RNG.Value);
        Assert.Equal(child.Origin + (child.Motion.Right ? 10 : -10, 0), item.Origin);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(255)]
    public void X1DropBandsUseTheOriginalWrappedRowAndEverySubtractionEdge(byte argument)
    {
        var rom = RomImage.Load(Path.Combine(NativeLevelAnimationTests.Root, "XSharp", "Assets", "ROMs", "ShittyDash.mmx"));
        var weights = rom.Read(0x86BB9F + unchecked((byte)(argument * 8)), 8);
        Assert.Equal(weights, X1ItemDrops.GetWeights(argument).ToArray());
        for (int roll = 0; roll <= 255; roll++)
        {
            int choice = 0, sum = weights[0];
            while (sum <= roll) sum += weights[++choice];
            Assert.Equal((X1ItemDropKind)choice, X1ItemDrops.Select(argument, (byte)roll));
        }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    public void X1UnreviewedDropRowsCannotUseTheirNeighbor(byte argument)
    {
        var before = engine.RNG.Value;
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.DropOriginalX1Item(Vector.NULL_VECTOR, argument));
        Assert.Equal(before, engine.RNG.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void X1LifeDropConsumesItsDrawAndSharesItemCapacity(int free)
    {
        PrepareEventSpawning();
        PrepareDropSheet(typeof(LifeUp));
        engine.UpdatePlayerPhysicsBeforeActors = engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16).Pool;
        for (int i = 0; i < 16 - free; i++)
            Assert.True(pool.TryAllocate(900 + i, out _));
        if (free != 0)
        {
            Assert.True(pool.TryAllocate(999, out _));
            pool.Release(999, new Vector(13.25, 11.5));
        }
        engine.RNG.UpdateSeed(253);
        engine.DropOriginalX1Item((125.125, 68.375), 1);
        Assert.Equal((ushort)0x02FF, engine.RNG.Value);
        Assert.Equal(0, pool.FreeCount);
        if (free == 0)
        {
            Assert.Empty(engine.Entities.OfType<LifeUp>());
            return;
        }
        var life = Assert.Single(engine.Entities.OfType<LifeUp>());
        Assert.True(pool.TryGetOwnedSlot(life.Index, out var slot));
        Assert.Equal(0x18F8, slot.Address);
        Assert.Equal(new Vector(125.25, 68.5), life.Origin);
        Assert.False(life.UseX1RecoveryMotion);
        life.Kill();
        Assert.Equal(1, pool.FreeCount);
    }
}
