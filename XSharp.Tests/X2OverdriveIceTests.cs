using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private OverdriveOstrich PrepareFrozenOstrich()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<OverdriveOstrich>("X2.OverdriveOstrich", "Body", 52);
        Get<List<SpriteSheet>>("spriteSheets").Last().AddFrameSquence("Runner")
            .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX);
        PrepareFacingSprite<OverdriveIce>("X2.OverdriveOstrich.Sparkle", "Original", 5);
        foreach (string name in new[] { "X2.OverdriveOstrich", "X2.OverdriveOstrich.Sparkle", "X2.OverdriveOstrich.Frozen" })
            Get<Dictionary<string, int>>("precachedPalettesByName")[name] = 0;
        var boss = engine.Entities.Create<OverdriveOstrich>().Target;
        boss.Origin = (128, 136);
        boss.Spawn();
        engine.CompleteGameplaySpawns();
        boss.Health = 21;
        boss.Direction = Direction.RIGHT;
        return boss;
    }

    private void EmitOverdriveIce(OverdriveOstrich boss, bool shatter)
    {
        typeof(OverdriveIce).GetMethod("Emit", BindingFlags.NonPublic | BindingFlags.Static)!
            .CreateDelegate<Action<OverdriveOstrich, Vector, bool>>()(boss, boss.Origin, shatter);
        engine.CompleteGameplaySpawns();
    }

    [Fact]
    public void X2OverdriveIceFollowerTicksIndependentlyOfShatterAndUsesTheSlotFractions()
    {
        var boss = PrepareFrozenOstrich();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.TryAllocate(boss.Index, out var slot));
        Assert.Equal(0x1818, slot.Address);
        var fractions = new Vector(FixedSingle.FromSubpixels(49), FixedSingle.FromSubpixels(127));
        pool.Release(boss.Index, fractions);
        var seed = engine.RNG.Value;
        EmitOverdriveIce(boss, false);
        var ice = Assert.Single(engine.Entities.OfType<OverdriveIce>());
        Assert.Equal(4, ice.Subtype);
        Assert.Equal(0x1818, ice.NativeSlot);
        Assert.Equal(Direction.LEFT, ice.Direction);
        Assert.False(ice.Visible);
        Assert.Equal(2, ice.CurrentAnimation.CurrentFrame);
        Assert.Equal(seed, engine.RNG.Value);
        for (int age = 1; age <= 96; age++)
        {
            boss.Origin += (FixedSingle.FromSubpixels(-128), FixedSingle.FromSubpixels(32));
            if (age == 82) EmitOverdriveIce(boss, true);
            ice.PreThink();
            ice.DoFrame();
            ice.PostThink();
            if (age == 96)
            {
                Assert.True(!ice.Alive || ice.MarkedToRemove);
                break;
            }
            Assert.Equal(boss.Origin.RoundToFloor() + fractions, ice.Origin);
            Assert.True(ice.Alive && ice.Visible);
            Assert.Equal((age & 7) switch { < 2 => 2, < 6 => 1, _ => 0 }, ice.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void X2OverdriveIceReservesBeforeDrawingTwoNumbersPerAdmittedShard(int free)
    {
        var boss = PrepareFrozenOstrich();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        var expected = new RNG(0x1234);
        engine.RNG.UpdateSeed(0x1234);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        EmitOverdriveIce(boss, true);
        var shards = engine.Entities.OfType<OverdriveIce>().OrderBy(s => s.NativeSlot).ToArray();
        Assert.Equal(System.Math.Min(5, free), shards.Length);
        Assert.Equal(2 * shards.Length, draws);
        for (int i = 0; i < shards.Length; i++)
        {
            var shard = shards[i];
            Assert.Equal(i < 2 ? 0x8E : 0x8F, shard.Subtype);
            Assert.Equal(0x1818 + (40 - free + i) * 32, shard.NativeSlot);
            Assert.Equal(Direction.RIGHT, shard.Direction);
            Assert.Equal(i < 2 ? 3 : 4, shard.CurrentAnimation.CurrentFrame);
            var velocity = X2FortressSlots.FragmentKick(expected.NextValue(), expected.NextValue());
            Assert.Equal(velocity, shard.Velocity);
            Assert.False(shard.Visible);
            shard.PreThink();
            shard.DoFrame();
            shard.PostThink();
            Assert.Equal(velocity + (0, FixedSingle.FromSubpixels(48)), shard.Velocity);
            Assert.Equal(boss.Origin + shard.Velocity, shard.Origin);
            Assert.Equal((shard.NativeSlot & 32) == 0, shard.Visible);
        }
        Assert.Equal(expected.Value, engine.RNG.Value);
    }
}
