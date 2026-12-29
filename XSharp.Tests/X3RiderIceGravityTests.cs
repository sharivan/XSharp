using System.Reflection;
using Moq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X3 $08:BD51 -> $04:D1CA posts the wait after X's pass. The
    // player, then the pellet, run before $04:B58A corrects the floor.
    // Coordinates use the stage 2 camera (4992,800), positive VY up.
    [Theory]
    [InlineData(57, 65, 138, 224616, 851, 18, 233384, 914)]
    [InlineData(44, 65, 138, 219377, 19, 22, 233393, 913)]
    [InlineData(32, 65, 138, 223646, -704, 19, 233310, 915)]
    [InlineData(37, 80, 168, 233438, -1344, 0, 233438, 0)]
    [InlineData(0, 80, 168, 233216, 0, 0, 233216, 0)]
    public void SnowRiderIceWaitFallsBeforeThePlayerCanBreakFree(int jump, int hit, int x,
        int y, int vy, int supported, int settled, int iceOnLanding)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        var player = PrepareDrillReceiver(typeof(SnowRider), SnowRider.Data,
            typeof(SnowRiderPellet), typeof(SnowRiderFragment), typeof(SnesObjectPoolController));
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", runtime.Object);
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.ClearFloorContact();
        for (int i = 0; i < 256; i += 16)
            engine.World.ForegroundLayout.AddMap((i, 128), CollisionData.SOLID);
        engine.UseOriginalObjectSlots = true;
        player.Origin = (x, 110.5);
        var rider = engine.Entities.Create<SnowRider>(new { Origin = new Vector(176, 110) }).Target;
        rider.Spawn();
        rider.CreateResources();
        rider.NotifySpawn();
        rider.PostSpawn();
        rider.Origin = (63.5, 110);
        SnowRiderPellet? ice = null;
        static int Raw(FixedSingle v) => v.RawValue >> 8;
        for (int t = 16; t <= hit + 31; t++)
        {
            int age = t - hit;
            var keys = jump > 0 && t >= jump ? Keys.JUMP : Keys.NONE;
            if (age is >= 16 and <= 30 && age % 2 == 0) keys |= Keys.UP;
            player.Tick(keys, true);
            if (t == 49)
            {
                typeof(SnowRider).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .Invoke(rider, [player.Origin]);
                ice = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
                ice.CreateResources();
                ice.NotifySpawn();
                ice.PostSpawn();
            }
            if (t > 49)
            {
                ice!.PreThink();
                ice.DoFrame();
                ice.PostThink();
            }
            Assert.Equal(age is >= 0 and < 30, player.EncounterHeld);
            Assert.Equal(16, player.Health.Floor());
            if (age < 0) continue;
            Assert.Equal(age < 30, rider.ActiveIce?.Target == ice);
            int steps = int.Clamp(age - 1, 0, int.Max(0, supported - 1));
            int expectedY = age < supported ? y + 32 * steps * (steps + 1) : settled;
            int expectedVy = age == 31 ? 0 : age == 0 || supported == 0 ? vy : -64 * steps;
            Assert.Equal((x * 256, expectedY, expectedVy),
                (Raw(player.Origin.X), Raw(player.Origin.Y) + 800 * 256, -Raw(player.Velocity.Y)));
            if (age == 0) continue;
            Assert.Equal(age <= supported ? PlayerState.FALL : PlayerState.STAND, player.State);
            if (age <= 30)
            {
                int anchor = age == supported ? iceOnLanding : expectedY / 256 - 1;
                Assert.Equal((x, anchor), (ice!.Origin.X.Floor(), ice.Origin.Y.Floor() + 800));
            }
        }
    }
}
