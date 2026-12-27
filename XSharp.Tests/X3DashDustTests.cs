using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X3DashDustEmitsBeforeWalkingDashAndBeforeTheJumpOut(bool left, bool jump)
    {
        // The Neons route includes both dispatch orders. The next dash
        // at 94 shares the same four-tick phase as the jump out at 26.
        PrepareX3DustEffects(true, OriginalGame.X3);
        // The slide fixture centers its camera at Y=256. Restore the
        // standing fixture's viewport so Y=303 stays above the abyss cutoff.
        engine.Camera.SetOrigin((256, 384), false);
        Direction side = left ? Direction.LEFT : Direction.RIGHT;
        Keys held = left ? Keys.LEFT : Keys.RIGHT;
        // Use StandingPlayer's supported floor and prime both input samples
        // before entering the outgoing controller. Do not relocate the player
        // after confirming contact. Pool fractions have a separate test below.
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, jump ? held | Keys.DASH : held);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        if (jump) player.Dash(side, 1);
        else player.Walk(side);
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        Assert.False(player.BlockedUp);
        player.AlignX3LogicClock(0xFC);
        player.Tick(held | Keys.DASH | (jump ? Keys.JUMP : Keys.NONE));
        var dust = Assert.Single(engine.Entities.OfType<X3DashDust>());
        Assert.Equal(new Vector(72, 318), dust.Origin);
        Assert.Equal(side, dust.Direction);
        Assert.Equal(jump, player.Jumping);
        Assert.Equal(!jump, player.Dashing);
        Assert.Empty(engine.Entities.OfType<DashSmokeEffect>());
        Assert.Equal(0x2A3E, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DashDustRetainsFractionsAndRisesForTwentyFourVisits(bool display)
    {
        PrepareX3DustEffects(display, OriginalGame.X3);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x181C] = 0x18;
        ram[0x181F] = 0x80;
        pool.RestoreVacantRecords(ram);
        player.AlignX3LogicClock(0);
        byte count = 0;
        X3DashDust.Emit(player, ref count);
        var dust = Assert.Single(engine.Entities.OfType<X3DashDust>());
        var start = new Vector(FixedSingle.FromPixelsAndSubPixels(72, 0x18), 318.5);
        Assert.Equal(start, dust.Origin);
        dust.NotifySpawn();
        Assert.False(dust.Visible);
        Assert.Equal(1, count);
        for (int age = 1; age <= 24; age++)
        {
            dust.AdvanceDust();
            Assert.False(dust.MarkedToRemove);
            Assert.Equal(display, dust.Visible);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-16 * age)), dust.Velocity);
            Assert.Equal(start - (0, FixedSingle.FromSubpixels(8 * age * (age + 1))), dust.Origin);
            if (display)
                Assert.Equal(age switch { < 6 => 0, < 11 => 4, < 16 => 9, < 19 => 14, < 22 => 17, _ => 20 },
                    dust.CurrentAnimation.CurrentFrame);
        }
        dust.AdvanceDust();
        Assert.True(dust.MarkedToRemove);
        Assert.True(pool.IsVacant(0));
        Assert.Equal(0x2A3E, engine.RNG.Value);
    }

    [Theory]
    [InlineData(OriginalGame.X3, 4, 5, 0, false, true)]
    [InlineData(OriginalGame.X3, 4, 6, 0, false, false)]
    [InlineData(OriginalGame.X3, 3, 0, 0, false, false)]
    [InlineData(OriginalGame.X3, 4, 0, 16, false, false)]
    [InlineData(OriginalGame.X3, 4, 0, 34, false, false)]
    [InlineData(OriginalGame.X3, 4, 0, 0, true, false)]
    [InlineData(OriginalGame.X2, 4, 0, 0, false, false)]
    public void X3DashDustOnlyCountsSuccessfulReservations(OriginalGame stage, byte phase, byte initial,
        int mudOffset, bool full, bool emit)
    {
        PrepareX3DustEffects(false, stage);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (72, 243);
        player.AlignX3LogicClock(phase);
        if (mudOffset != 0)
            engine.World.ForegroundLayout.AddMap((64, (243 + mudOffset) & ~15), CollisionData.MUD);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        byte count = initial;
        X3DashDust.Emit(player, ref count);
        Assert.Equal(initial + (emit ? 1 : 0), count);
        Assert.Equal(emit, engine.Entities.OfType<X3DashDust>().Any());
        Assert.Equal(0x2A3E, engine.RNG.Value);
    }
}
