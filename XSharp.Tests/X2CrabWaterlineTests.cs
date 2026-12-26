using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class CrabDrainReference : EntityReference<X2WaterDescent>
    {
        internal CrabDrainReference(X2WaterDescent source) => target = source;
    }

    private static readonly FieldInfo CrabWriter =
        typeof(BubbleCrab).GetField("water", BindingFlags.Instance | BindingFlags.NonPublic)!;

    private (BubbleCrab Boss, BubbleCrabWater Writer) StartCrabWriter(int seed, ushort stage = 3)
    {
        var player = SolidPlayer("x2");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var loader = new JsonLevelLoader(ReadWaterPackage("X2", stage));
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((384, 1152), false);
        player.Origin = (304, 1176);
        player.WaterReference = 626; // The BG3 latch must never seed the moving line.
        if (seed != 0)
        {
            // Supply a published $1F40 through the real approach source.
            // These are controlled CPU inputs, not claims about a stage route.
            var drain = new X2WaterDescent();
            typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(drain, true);
            typeof(X2WaterDescent).GetField("line", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(drain, seed);
            player.WaterDescent = new CrabDrainReference(drain);
        }

        var boss = new BubbleCrab();
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(boss, true);
        Set("boss", new WaterBossReference(boss));
        ((BubbleCrabControl.IHost)boss).Notify(BubbleCrabControl.Event.EntryEffect);
        return (boss, Assert.IsType<BubbleCrabWater>(CrabWriter.GetValue(boss)));
    }

    // X2 USA native-crab-waterline/native.csv, visits 0..3. $04:D9E6
    // compares a byte. $07:C2AC and the player see the full shared word.
    [Theory]
    [InlineData(0, false)]
    [InlineData(1135, false)]
    [InlineData(1136, true)]
    [InlineData(1137, false)]
    [InlineData(1392, true)]
    public void X2WaterCrabFirstVisitsKeepThePrivateAndSharedHeightsSeparate(int seed, bool hold)
    {
        var (boss, water) = StartCrabWriter(seed);
        int initial = boss.Waterline;
        int? initialSurface = boss.GetSurfaceY(engine.Player.Origin);
        Assert.Equal(1264 << 8, water.YRaw);
        Assert.Equal(256, water.Upward);
        Assert.Equal(0, water.Index);
        Assert.Equal(0, water.Wait);
        for (int visit = 1; visit <= 3; visit++)
        {
            water.Advance(1024);
            int shared = hold ? seed : 1264 - visit;
            Assert.Equal(hold ? 181 - visit : 0, water.Wait);
            Assert.Equal(hold ? 1 : 0, water.Index);
            Assert.Equal((hold ? 1264 : 1264 - visit) << 8, water.YRaw);
            Assert.Equal(shared, boss.Waterline);
            Assert.Equal(shared, boss.GetSurfaceY(engine.Player.Origin));
            Assert.Equal(1176 > shared, boss.IsSubmerged(engine.Player.Origin));
        }
        Assert.Equal(seed, initial);
        Assert.Equal(seed == 0 ? (int?)null : seed, initialSurface);
        if (!hold) return;

        // A save inside the first hold must keep the two words distinct.
        water = BossSnapshot.Restore(water);
        CrabWriter.SetValue(boss, water);
        for (int i = 0; i < 178; i++) water.Advance(1024);
        Assert.Equal(0, water.Wait);
        Assert.Equal(-64, water.Upward);
        Assert.Equal(seed, boss.Waterline);
        water.Advance(1024);
        Assert.Equal((1264 << 8) + 64, water.YRaw);
        Assert.Equal(1264, boss.Waterline); // $04:DA2D writes even on fractional motion.
    }

    [Theory]
    [InlineData(3, 1504)]
    [InlineData(12, 0)]
    public void X2WaterCrabOnlyInheritsTheApproachDrainInItsOwnStage(ushort stage, int expected)
    {
        var (boss, water) = StartCrabWriter(1504, stage);
        Assert.Equal(expected, boss.Waterline);
        water.Advance(1024);
        Assert.Equal(1263, boss.Waterline);
        Assert.Equal(1263, engine.DynamicWaterSource.GetSurfaceY(engine.Player.Origin));
    }

    [Fact]
    public void X2WaterCrabUnseededRunKeepsTheNativeHoldVisitsThroughTheWrap()
    {
        var (boss, water) = StartCrabWriter(0);
        // native-crab-waterline/native.csv, waterline--1. Count active
        // waits only (phase 2) and mask the CPU row counter to four bits.
        int[] holds = [129, 438, 637, 800, 942, 1049, 1234, 1463, 1904, 2137, 2345, 2670,
            2931, 3444, 3626, 3939, 4228, 4534];
        int next = 0;
        for (int visit = 1; visit <= 4600; visit++)
        {
            int previousWait = water.Wait;
            water.Advance(1024);
            if (previousWait == 0 && water.Wait > 0)
                Assert.Equal(holds[next++], visit);
            Assert.Equal(next & 15, water.Index);
            Assert.Equal(water.YRaw >> 8, boss.Waterline);
            if (visit == 942) Assert.Equal(278720, water.YRaw);
            if (visit == 4179) Assert.Equal(303296, water.YRaw);
            if (visit == 4180) Assert.Equal(303040, water.YRaw);
        }
        Assert.Equal(holds.Length, next);
        Assert.Equal(299008, water.YRaw);
        Assert.Equal(84, water.Wait);
    }
}
