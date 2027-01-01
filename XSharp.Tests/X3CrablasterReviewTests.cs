using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    public void CrablasterReservesSparksFromLeftToRightAndOnlySoundsAllocatedShots(bool ceiling, int free)
    {
        Prepare(typeof(Crablaster));
        var body = (Crablaster)Spawn(typeof(Crablaster));
        body.Origin = (100.75, 96.25);
        body.UpsideDown = ceiling;
        var pool = EnableX3ProjectileSlots(free);
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceCrablaster(body, 48);
        Assert.Equal(free, cues.Count);
        Assert.All(cues, cue => Assert.Equal(0x38, cue.Command));
        Assert.False(pool.HasFree);
        var sparks = engine.Entities.OfType<CrablasterShot>().OrderBy(s => s.Side).ToArray();
        Assert.Equal(free, sparks.Length);
        for (int i = 0; i < free; i++)
        {
            int sign = i == 0 ? -1 : 1;
            Assert.Equal(sign, sparks[i].Side);
            Assert.Equal(new Vector(100.25 + sign * 16, 96.75 + (ceiling ? 10 : -10)), sparks[i].Origin);
        }
    }

    [Fact]
    public void CrablasterDischargeUsesTheWindowWithoutRetiringOrRestartingTheRing()
    {
        Prepare(typeof(Crablaster));
        Target();
        var body = (Crablaster)Spawn(typeof(Crablaster));
        body.Origin = (100, 96);
        EnableX3ProjectileSlots(1);
        PrepareVictoroidEffects();
        body.Health = 6;
        ArmNotorProbe(body.Origin).Hurt(body, 3);
        AdvanceCrablaster(body, 34);
        var ring = Assert.Single(engine.Entities.OfType<CrablasterShot>());
        Assert.Equal(0, ring.Side);
        ring.CreateResources();
        ring.NotifySpawn();
        ring.PostSpawn();
        AdvanceCrablaster(ring, 1);

        engine.Camera.NoConstraints = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((128, 112), false);
        foreach (var (x, visible) in new[] { (-33, false), (-32, true), (287, true), (288, false), (287, true) })
        {
            body.Origin = (x, 96);
            AdvanceCrablaster(ring, 1);
            Assert.Equal(visible, ring.Visible);
            Assert.True(ring.Alive && !ring.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void CrablasterDisablesBodyContactsEvenWhenTheDischargePoolIsFull(int free)
    {
        Prepare(typeof(Crablaster));
        Target();
        var body = (Crablaster)Spawn(typeof(Crablaster));
        body.Origin = (100.75, 96.25);
        var pool = EnableX3ProjectileSlots(free);
        PrepareVictoroidEffects();
        body.Health = 6;
        ArmNotorProbe(body.Origin).Hurt(body, 3);
        Assert.Equal(3, body.Health.Floor());
        AdvanceCrablaster(body, 33);
        Assert.True(body.ShellBroken);
        Assert.True(body.AcceptShots);
        Assert.Equal(2, body.ContactDamage.Floor());
        AdvanceCrablaster(body, 1);
        Assert.True(body.IgnoreShots);
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.False(pool.HasFree);
        if (free == 0)
        {
            pool.Release(2000, (0, 0));
            AdvanceCrablaster(body, 45);
            Assert.Empty(engine.Entities.OfType<CrablasterShot>());
            Assert.True(body.IgnoreShots);
            Assert.True(pool.HasFree);
            return;
        }
        var ring = Assert.Single(engine.Entities.OfType<CrablasterShot>());
        Assert.Equal(0, ring.Side);
        ring.CreateResources();
        ring.NotifySpawn();
        ring.PostSpawn();
        Assert.Equal(new Vector(100.25, 96.75), ring.Origin);
        body.Origin += (3, 2);
        AdvanceCrablaster(ring, 2);
        Assert.Equal(new Vector(103.25, 98.75), ring.Origin);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, Direction.LEFT)]
    [InlineData(false, Direction.RIGHT)]
    [InlineData(true, Direction.LEFT)]
    [InlineData(true, Direction.RIGHT)]
    public void CrablasterSparksRetainTheOrientationAtAllocation(bool ceiling, Direction facing)
    {
        PrepareCrablasterHost();
        var body = SpawnCrablaster((160, 112), ceiling);
        body.Direction = facing;
        for (int tick = 0; tick < 48; tick++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        // $07:B951 writes the orientation before the first spark visit.
        // The muzzle selector gives independent velocity signs to the pair.
        var shots = engine.Entities.OfType<CrablasterShot>().OrderBy(s => s.Side).ToArray();
        Assert.Equal(2, shots.Length);
        body.Direction = facing.Oposite();
        body.UpsideDown = !ceiling;
        for (int i = 0; i < shots.Length; i++)
        {
            int side = i == 0 ? -1 : 1;
            var shot = shots[i];
            Assert.Equal(side, shot.Side);
            Assert.Equal(facing, shot.Direction);
            Assert.Equal(ceiling, shot.UpsideDown);
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.Equal(facing, shot.Direction);
            Assert.Equal(ceiling, shot.UpsideDown);
            Assert.Equal(body.Origin + (side * 16, ceiling ? 10 : -10), shot.Origin);
            Assert.Equal(side * 361, shot.Velocity.X.RawValue >> 8);
            Assert.Equal(ceiling ? 361 : -361, shot.Velocity.Y.RawValue >> 8);
        }
    }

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
            Assert.Equal(Direction.LEFT, ring.Direction);
            Assert.Equal(ceiling, ring.UpsideDown);
            Assert.Equal(tick < turn ? Direction.LEFT : Direction.RIGHT, body.Direction);
            if (tick < turn) continue;
            Assert.Equal(supported ? 232 : 208, body.Origin.X.Floor());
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
