using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Player PrepareX1DashEffects(byte retainedFraction)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = true;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var player = Target();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (120.7265625, 95.9921875);
        PrepareFacingSprite<X1DashDust>("TombotDust", "Expand", 6);
        PrepareFacingSprite<DashSmokeEffect>("X Effects", "DashSmokeEffect", 17);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 7] = retainedFraction;
        pool.RestoreVacantRecords(ram);
        return player;
    }

    [Theory]
    [InlineData(0x40)]
    [InlineData(0x80)]
    [InlineData(0xC0)]
    public void X1DashDustAcceleratesFromItsOwnFractionAndReleasesBeforeTheNextMotion(int fraction)
    {
        var player = PrepareX1DashEffects((byte)fraction);
        SpriteEffect emitted = engine.StartDashSmokeEffect(player);
        var dust = Assert.IsAssignableFrom<X1ExpandingSmoke>(emitted);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        Assert.Equal(0, dust.NativeSlot);
        Assert.False(pool.IsVacant(0));
        var start = new Vector(120, FixedSingle.FromSubpixels(110 * 256 + fraction));
        engine.CompleteGameplaySpawns();
        Assert.False(dust.Visible);
        Assert.Equal(start, dust.Origin);
        Assert.Equal(6, dust.Remaining);
        Assert.Equal(0xAE40, dust.Cursor);
        for (int age = 1; age <= 24; age++)
        {
            StepScenery(dust);
            dust.PostThink();
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-16 * age)), dust.Velocity);
            Assert.Equal(start - (0, FixedSingle.FromSubpixels(8 * age * (age + 1))), dust.Origin);
            Assert.False(dust.MarkedToRemove);
        }
        Assert.Equal(31, dust.Image);
        Assert.Equal(0xAE52, dust.Cursor);
        Assert.Equal(2, dust.Remaining);
        var before = dust.Origin;
        StepScenery(dust);
        Assert.True(dust.MarkedToRemove);
        Assert.Equal(before, dust.Origin);
        Assert.True(pool.IsVacant(0));
        Assert.True(pool.TryAllocate(5000, out var slot));
        Assert.Equal((fraction + 0x40) & 255, (slot.ApplyFractions(Vector.NULL_VECTOR).Y.RawValue >> 8) & 255);
        Assert.Equal(0x180, pool.ReadRetainedWord(5000, 28));
        Assert.Equal(0x10, pool.ReadRetainedByte(5000, 30));
    }

    private Player PrepareDashFlash(Direction side)
    {
        Player player = PrepareX1DashEffects(0x80);
        var actions = Get<Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(DashSparkEffect), typeof(WallKickEffect), typeof(X1MovementFlash) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = Get<List<XSharp.Engine.Graphics.SpriteSheet>>("spriteSheets")[^1];
        foreach (string name in new[] { "PreDashSparkEffect", "DashSparkEffect", "WallKickEffect" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8), 14);
        player.Direction = side;
        SetMovementState(player, PlayerState.DASH);
        return player;
    }

    private static void SetMovementState(Player player, PlayerState state) =>
        typeof(Player).GetField("state", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(player, state);

    [Theory]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.RIGHT)]
    public void X1DashSparkCopiesOnlyTheFinalWholePositionAndEndsOnTheTerminalMarker(Direction side)
    {
        var player = PrepareDashFlash(side);
        SpriteEffect spark = engine.StartDashSparkEffect(player);
        Assert.Equal(0, Assert.IsAssignableFrom<IX1SmallPoolEffect>(spark).NativeSlot);
        player.Origin = (116.25, 96.75);
        player.Direction = side == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(116, 96.5), spark.Origin);
        Assert.Equal(side, spark.Direction);
        Assert.Equal(new Vector(side == Direction.LEFT ? 2 : -2, 17), spark.CurrentAnimation.Offset);
        Assert.Null(spark.Parent);
        Assert.False(spark.Visible);
        player.Origin += (32, 0);
        for (int age = 1; age <= 14; age++)
        {
            StepScenery(spark);
            spark.PostThink();
            Assert.Equal(new Vector(116, 96.5), spark.Origin);
            Assert.Equal(age - 1, spark.CurrentAnimation.CurrentFrame);
            Assert.True(spark.Visible);
            Assert.False(spark.MarkedToRemove);
        }
        StepScenery(spark);
        Assert.True(spark.MarkedToRemove);
        Assert.True(SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool.IsVacant(0));
    }

    [Fact]
    public void X1DashSparkEndsWhenOwnerLeavesDash()
    {
        var player = PrepareDashFlash(Direction.RIGHT);
        SpriteEffect spark = engine.StartDashSparkEffect(player);
        engine.CompleteGameplaySpawns();
        SetMovementState(player, PlayerState.JUMP);
        StepScenery(spark);
        Assert.True(spark.MarkedToRemove);
    }

    [Theory]
    [InlineData(Direction.LEFT, 96, 18)]
    [InlineData(Direction.RIGHT, 80, 0)]
    [InlineData(Direction.LEFT, 64, -16)]
    public void X1WallKickPopUsesTheFirstSupportingWallProbeThenStaysForThreeUpdates(Direction side, int wallY, int offset)
    {
        var player = PrepareDashFlash(side);
        player.Origin = (120.25, 95.75);
        int x = side == Direction.LEFT ? 106 : 134;
        engine.World.ForegroundLayout.AddMap((x & ~15, wallY), XSharp.Engine.Collision.CollisionData.SOLID);
        SpriteEffect flash = engine.StartWallKickEffect(player);
        Assert.Equal(0, Assert.IsAssignableFrom<IX1SmallPoolEffect>(flash).NativeSlot);
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(x, 95.5 + offset), flash.Origin);
        Assert.Equal(side, flash.Direction);
        Assert.Equal(new Vector(side == Direction.LEFT ? -6 : -5, -6), flash.CurrentAnimation.Offset);
        Assert.False(flash.Visible);
        for (int age = 1; age <= 2; age++)
        {
            StepScenery(flash);
            flash.PostThink();
            Assert.True(flash.Visible);
            Assert.Equal(0, flash.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(x, 95.5 + offset), flash.Origin);
        }
        StepScenery(flash);
        Assert.True(flash.MarkedToRemove);
    }

    [Fact]
    public void X1WallKickPopAndDashSparkSkipAFullBank()
    {
        var player = PrepareDashFlash(Direction.RIGHT);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; i++)
            Assert.True(pool.TryAllocate(5000 + i, out _));
        Assert.Null(engine.StartWallKickEffect(player));
        Assert.Null(engine.StartDashSparkEffect(player));
        Assert.Empty(engine.Entities.OfType<IX1SmallPoolEffect>());
    }

    [Theory]
    [InlineData(81, 48, -16)]
    [InlineData(87, 80, 18)]
    public void X1WallKickProbesReadNativeCellBoundariesBeforeWorldOffset(int y, int wallY, int offset)
    {
        var player = PrepareDashFlash(Direction.LEFT);
        player.Origin = (120.25, y + 0.75);
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((96, wallY), XSharp.Engine.Collision.CollisionData.SOLID);
        SpriteEffect flash = engine.StartWallKickEffect(player);
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(106, y + 0.5 + offset), flash.Origin);
    }

    [Theory]
    [InlineData(95, 96, false)]   // 95 + 16 = 111
    [InlineData(95, 112, true)]
    [InlineData(96, 112, false)]
    [InlineData(93, 112, false)]  // 93 + 34 = 127
    [InlineData(93, 128, true)]
    [InlineData(94, 128, false)]
    public void X1DashDustLooksForMudAtBothOriginalCellBoundaries(int y, int mudY, bool emits)
    {
        var player = PrepareX1DashEffects(0);
        player.Origin = (120.25, y + 0.75);
        engine.World.ForegroundLayout.AddMap((112, mudY), XSharp.Engine.Collision.CollisionData.MUD);
        Assert.True(player.X1FourTickBoundary);
        typeof(Player).GetMethod("EmitX1DashDust", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(player, null);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        Assert.Equal(emits, !pool.IsVacant(0));
    }

    [Fact]
    public void X1DashDustSkipsAFullBank()
    {
        var player = PrepareX1DashEffects(0);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; i++)
            Assert.True(pool.TryAllocate(5000 + i, out _));
        Assert.Null(engine.StartDashSmokeEffect(player));
        Assert.Empty(engine.Entities.OfType<IX1SmallPoolEffect>());
    }
}
