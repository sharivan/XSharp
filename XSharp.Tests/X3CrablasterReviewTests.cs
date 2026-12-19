using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, 74)]
    [InlineData(true, false, 74)]
    [InlineData(false, true, 368)]
    [InlineData(true, true, 368)]
    public void CrablasterKeepsOneDischargeThroughPatrolTurns(bool ceiling, bool supported, int turn)
    {
        var (body, drill) = PrepareCrablasterContact(false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        if (supported)
            for (int x = 128; x <= 256; x += 16)
                engine.World.ForegroundLayout.AddMap((x, ceiling ? 80 : 112), CollisionData.SOLID);

        body.KillOnOffscreen = false;
        body.Origin = (208, ceiling ? 111 : 96);
        body.UpsideDown = ceiling;
        body.Direction = Direction.LEFT;
        body.Health = 6;
        drill.Hurt(body, 2);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        CrablasterShot ring = null;
        int hold = turn + 1;
        for (int tick = 1; tick <= hold + 174; tick++)
        {
            // Align the beginning and end of the extended interval with a script reset.
            clock.SetValue(engine, 3L + tick + (4 - hold % 4) % 4);
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            if (tick < 35)
            {
                Assert.Empty(engine.Entities.OfType<CrablasterShot>());
                continue;
            }

            var current = Assert.Single(engine.Entities.OfType<CrablasterShot>());
            if (tick == 35)
            {
                ring = current;
                Assert.Equal(0, ring.Side);
                ring.KillOnOffscreen = false;
                ring.CreateResources();
                ring.NotifySpawn();
                ring.PostSpawn();
            }
            else
            {
                Assert.Same(ring, current);
                ring.PreThink();
                ring.DoFrame();
                ring.PostThink();
            }

            Assert.True(body.IgnoreShots);
            Assert.True(ring.Alive);
            Assert.Equal(body.Origin, ring.Origin);
            Assert.Equal(Vector.NULL_VECTOR, ring.Velocity);
            Assert.Equal(tick < turn ? Direction.LEFT : Direction.RIGHT, body.Direction);
            if (tick < turn) continue;
            Assert.Equal(supported ? 184 : 208, body.Origin.X.Floor());
            Assert.Equal(ceiling ? 111 : 96, body.Origin.Y.Floor());
            int elapsed = tick - hold;
            Assert.Equal(elapsed < 173 ? 6 : elapsed == 173 ? 0 : 2, body.ActionCode);
            Assert.Equal(elapsed < 0 ? 1 : elapsed < 144 ? 144 - elapsed :
                elapsed < 173 ? 173 - elapsed : 0, body.AttackTicks);
            if (elapsed is 0 or 144)
            {
                Assert.False(ring.Visible);
                Assert.Equal(31, ring.CurrentAnimation.CurrentFrame);
                Assert.Equal(2, ring.AnimationTicks);
            }
            if (elapsed is 2 or 146)
            {
                Assert.True(ring.Visible);
                Assert.Equal(elapsed == 2 ? 32 : 30, ring.CurrentAnimation.CurrentFrame);
                Assert.Equal(2, ring.AnimationTicks);
            }
        }
    }
}
