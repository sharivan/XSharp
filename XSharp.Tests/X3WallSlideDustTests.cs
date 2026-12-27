using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareX3DustEffects(bool display, OriginalGame stage)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)stage);
        Set("mmx", core);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x2A3E));
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UseOriginalObjectSlots = true;
        engine.Camera.SetOrigin((256, 256), false);
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(X3WallSlideDust), typeof(X3DashDust),
            typeof(X3WallKickFlash), typeof(X3GroundDashSpark) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        if (display)
        {
            var sheet = Field<List<SpriteSheet>>("spriteSheets")[1];
            var sequence = sheet.AddFrameSquence("WallSlideEffect");
            foreach (int count in new[] { 4, 5, 5, 3, 3, 3 })
                sequence.AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, count);
        }
    }

    private Probe PrepareX3DustSlide(bool left, bool display, OriginalGame stage = OriginalGame.X3)
    {
        PrepareX3DustEffects(display, stage);
        for (int y = 176; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 256, y), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        player.ClearFloorContact();
        player.Origin = (left ? 214 : 249, 246);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Slide(player.Direction);
        player.ResolvedWallContact = player.Direction;
        player.PushKeys(left ? Keys.LEFT : Keys.RIGHT);
        return player;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3WallDustUsesTheIntegratedPositionAndAllocatesBeforeTakingOneDraw(bool display)
    {
        // Catfish Stage (heart tank) 64..98. The ordinary tick at 73 has
        // already advanced $0E14 to $2A3E before dispatching the player.
        var player = PrepareX3DustSlide(false, display);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        ram[0x185C] = 0xF8;
        ram[0x185F] = 0x80;
        pool.RestoreVacantRecords(ram);
        Assert.True(pool.TryAllocate(3000, out _));
        Assert.True(pool.TryAllocate(3001, out _));
        for (int age = 1; age <= 9; age++)
        {
            player.AlignX3LogicClock((byte)(0xD7 + age));
            player.Tick(Keys.RIGHT);
            Assert.True(player.WallSliding);
            if (age < 9)
            {
                Assert.Equal(0x2A3E, engine.RNG.Value);
                Assert.Empty(engine.Entities.OfType<X3WallSlideDust>());
            }
        }
        var dust = Assert.Single(engine.Entities.OfType<X3WallSlideDust>());
        Assert.Equal(0x7EBC, engine.RNG.Value);
        Assert.False(pool.IsVacant(2));
        Assert.Equal(new Vector(249, 248), player.Origin);
        var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(262, 0xF8),
            FixedSingle.FromPixelsAndSubPixels(260, 0x80));
        Assert.Equal(origin, dust.Origin);
        dust.NotifySpawn();
        Assert.False(dust.Visible);
        for (int age = 1; age <= 24; age++)
        {
            dust.AdvanceDust();
            Assert.False(dust.MarkedToRemove);
            Assert.Equal(display, dust.Visible);
            Assert.Equal(origin, dust.Origin);
            if (display)
                Assert.Equal(age switch { < 6 => 0, < 11 => 4, < 16 => 9, < 19 => 14, < 22 => 17, _ => 20 },
                    dust.CurrentAnimation.CurrentFrame);
        }
        dust.AdvanceDust();
        Assert.True(dust.MarkedToRemove);
        Assert.True(pool.IsVacant(2));
        Assert.Equal(0x7EBC, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false, OriginalGame.X3, true)]
    [InlineData(true, OriginalGame.X3, false)]
    [InlineData(false, OriginalGame.X2, false)]
    public void X3WallDustCanStartOnTheEighthVisitButNeverDrawsOnRejection(
        bool full, OriginalGame stage, bool emitted)
    {
        var player = PrepareX3DustSlide(true, false, stage);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        engine.RNG.UpdateSeed(0x0E14);
        for (int age = 1; age <= 8; age++)
        {
            player.AlignX3LogicClock((byte)age);
            player.Tick(Keys.LEFT);
            Assert.True(player.WallSliding);
        }
        Assert.Equal(emitted ? 0x2A3E : 0x0E14, engine.RNG.Value);
        var actors = engine.Entities.OfType<X3WallSlideDust>();
        if (emitted)
            Assert.Equal(new Vector(203, 258), Assert.Single(actors).Origin);
        else
            Assert.Empty(actors);
    }
}
