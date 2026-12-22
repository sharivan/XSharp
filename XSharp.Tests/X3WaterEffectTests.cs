using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private MineTortoise PrepareSurfacingMine()
    {
        PrepareEventSpawning();
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var effect = typeof(X3WaterSplash);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[effect.AssemblyQualifiedName!] = new(effect) { Called = true };
        var actor = (MineTortoise)Spawn(typeof(MineTortoise));
        engine.World.ForegroundLayout.AddMap((96, 112), CollisionData.WATER);
        actor.Origin = (100, 117);
        actor.Health = 0;
        AdvanceMineTortoise(actor, 1);
        return actor;
    }

    [Fact]
    public void X3MineTortoiseSplashWaitsForAFreeSlotThenRequestsOneCueBeforeFloat()
    {
        var actor = PrepareSurfacingMine();
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        AdvanceMineTortoise(actor, 6);
        Assert.Equal(115, actor.Origin.Y.Floor());
        Assert.Empty(sounds);
        pool.Release(3000, (0, 0));
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(0x14, Assert.Single(sounds).Command);
        Assert.False(pool.HasFree);
        var splash = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        FinishSpawn(splash);
        Assert.Equal(new Vector(100, 112), splash.Origin);
        Assert.False(splash.Visible);
        Assert.Equal(MineTortoiseMode.Rise, actor.Mode);
        AdvanceMineTortoise(actor, 20);
        Assert.Equal(MineTortoiseMode.Float, actor.Mode);
        Assert.Single(sounds);
    }

    [Fact]
    public void X3MineTortoiseSplashChecksTheUpperProbeStrictlyBeforeTheLowerOne()
    {
        var actor = PrepareSurfacingMine();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        AdvanceMineTortoise(actor, 5);
        Assert.Equal(116, actor.Origin.Y.Floor());
        Assert.Empty(sounds);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(115, actor.Origin.Y.Floor());
        Assert.Equal(0x14, Assert.Single(sounds).Command);
        Assert.Equal(MineTortoiseMode.Rise, actor.Mode);
    }

    [Fact]
    public void X3MineTortoiseBubbleClaimsItsRecordBeforeTheFirstDryProbe()
    {
        PrepareEventSpawning();
        Prepare(typeof(MineTortoise));
        Floor();
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.TryAllocate(3000, out _));
        pool.Release(3000, new Vector((FixedSingle)10.25, (FixedSingle)10.5));
        var actor = (MineTortoise)Spawn(typeof(MineTortoise));
        AdvanceMineTortoise(actor, 8);
        var bubble = Assert.Single(engine.Entities.OfType<MineTortoiseBubble>());
        Assert.False(pool.IsVacant(0));
        Assert.Equal(new Vector((FixedSingle)110.25, (FixedSingle)114.5), bubble.Origin);
        FinishSpawn(bubble);
        Assert.True(bubble.MarkedToRemove);
        Assert.Equal(new Vector((FixedSingle)110.25, (FixedSingle)112.5), bubble.Origin);
        FinishRemoval(bubble);
        Assert.True(pool.IsVacant(0));
    }

    [Fact]
    public void X3WaterSplashDecodesEveryLiveTickAndRejectsBubbleRecords()
    {
        var row = new byte[32];
        row[0] = row[1] = 1;
        row[10] = 0x0C;
        row[22] = 0x1A;
        int age = 0;
        int[] durations = [4, 4, 6, 6, 6, 8, 8];
        for (byte pose = 0; pose < durations.Length; pose++)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(row.AsSpan(20), (ushort)(0xAB1C + 3 * pose));
            row[23] = (byte)(pose | 128);
            for (int remaining = durations[pose]; remaining > 0; remaining--, age++)
            {
                row[19] = (byte)remaining;
                Assert.Equal(age != 0, X3WaterSplash.TryRead(row, out int actual));
                if (age == 0) continue;
                Assert.Equal(age, actual);
                Assert.Equal(pose, X3WaterSplash.Image(actual));
            }
        }
        Assert.Equal(42, age);
        Assert.Equal(-1, X3WaterSplash.Image(age));
        row[11] = 0x42;
        Assert.False(X3WaterSplash.TryRead(row, out _));
        row[11] = 0;
        row[20]++;
        Assert.False(X3WaterSplash.TryRead(row, out _));
        row[1] = 0;
        Assert.True(X3WaterSplash.TryRead(row, out int start));
        Assert.Equal(0, start);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3WaterSplashImportPreservesSlotFractionsAndFinalPoseWithoutRepeatingSound(bool bounded)
    {
        PrepareTerrainGroup(bounded, 0);
        PrepareFacingSprite<X3WaterSplash>(X3WaterSplash.Sheet, "Original", 7);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        var ram = new byte[8192];
        var row = ram.AsSpan(0x1818, 32);
        row[0] = row[1] = 1;
        row[4] = 64;
        row[5] = 108;
        row[7] = 128;
        row[8] = 112;
        row[10] = 12;
        row[14] = 0x81;
        row[19] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(row[20..], 0xAB2E);
        row[22] = 26;
        row[23] = 6;
        engine.RestoreX3SmallEffects(ram);
        engine.RestoreX3SmallEffects(ram);
        var splash = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        Assert.True(splash.Visible);
        Assert.Equal((FixedSingle)108.25, splash.Origin.X);
        Assert.Equal((FixedSingle)112.5, splash.Origin.Y);
        Assert.Equal(6, splash.CurrentAnimation.CurrentFrame);
        if (bounded) Assert.Equal(0x1818, splash.CameraEventSlotAddress);
        engine.AdvanceX3OpeningEffects();
        Assert.False(splash.MarkedToRemove);
        engine.AdvanceX3OpeningEffects();
        Assert.True(splash.MarkedToRemove);
        Assert.Empty(sounds);
    }

    [Fact]
    public void X3WaterSplashRetiresWhenTheIntegerOriginLeavesTheSubmissionWindow()
    {
        PrepareTerrainGroup(true, 0);
        PrepareFacingSprite<X3WaterSplash>(X3WaterSplash.Sheet, "Original", 7);
        Assert.True(engine.TryEmitX3WaterSplash(engine.WorldCameraLeftTop + (-32, 100), 0));
        var effect = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        FinishSpawn(effect);
        Assert.True(effect.Visible);
        Assert.Equal(0, effect.CurrentAnimation.CurrentFrame);
        effect.Origin -= (FixedSingle.FromSubpixels(1), 0);
        effect.AdvanceSplash();
        Assert.True(effect.MarkedToRemove);
    }
}
