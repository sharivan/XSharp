using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using Xunit;
using static XSharp.Bosses.X3.GravityBeetleControl;

namespace XSharp.Tests;

public class X3GravityBeetleHostTests
{
    private static readonly Input Left = new(new Vector(16, 152));

    private static void Advance(GravityBeetleControl boss, int count)
    {
        for (int i = 0; i < count; i++)
            boss.Tick(Left);
    }

    private static GravityBeetleControl Fight()
    {
        var boss = new GravityBeetleControl(new Vector(192, 152)) { RandomSeed = 1 };
        boss.Tick(Left with { PlayerGrounded = true });
        Advance(boss, 8 + 61);
        boss.Tick(Left with { Grounded = true, ResolvedOrigin = new Vector(208, 152) });
        Advance(boss, 20 + 88 + 1 + 66);
        Assert.Equal(Phase.Ready, boss.State);
        return boss;
    }

    [Fact]
    public void EntryProbesOnlyBelowTheCameraGateAndDefersContactsUntilAfterRelease()
    {
        var boss = new GravityBeetleControl(new Vector(6816, 384));
        int probes = 0, draws = 0, contacts = 0;
        var input = new Input(new Vector(6700, 423), new Vector(6656, 256), PlayerGrounded: true,
            Draw: () => { draws++; return 3; },
            Terrain: (proposed, velocity, dash, jumping) =>
            {
                Assert.Equal(new Vector(6864, 410 + 3 * probes++), proposed);
                Assert.Equal(new Vector(0, 3), velocity);
                Assert.False(dash);
                Assert.False(jumping);
                return proposed.Y >= 422 ? new(new Vector(6864, 423), 4) : new(proposed);
            });
        Output Tick() => boss.Tick(input, () => contacts++);

        Tick();
        Assert.Equal(new Vector(6864, 224), boss.Origin);
        for (int n = 0; n < 8 + 61; n++)
            Tick();
        Assert.Equal(0, probes);
        for (int n = 0; n < 5; n++)
        {
            var step = Tick();
            Assert.False(step.Shake);
            Assert.Equal(0, step.Cue);
        }
        Assert.Equal(5, probes);
        Assert.Equal(Phase.EntryLanding, boss.State);
        Assert.Equal(new Vector(6864, 423), boss.Origin);
        for (int n = 0; n < 20 + 88 + 1; n++)
            Tick();
        Assert.Equal(Phase.Filling, boss.State);

        for (int hp = 1; hp <= 32; hp++)
        {
            Assert.Equal(0, Tick().Cue);
            var pulse = Tick();
            Assert.True(pulse.HealthPulse);
            Assert.Equal(0x15, pulse.Cue);
            Assert.Equal(hp, boss.Health);
        }
        Assert.False(Tick().ReleasePlayer);
        Assert.Equal(0, draws);
        var release = Tick();
        Assert.True(release.ReleasePlayer);
        Assert.False(release.CheckPlayerContact);
        Assert.Equal(1, draws);
        Assert.Equal(3, boss.LandingChecks);
        Assert.Equal(0, contacts);
        Assert.True(Tick().CheckPlayerContact);
        Assert.Equal(1, contacts);
        Assert.Equal(1, draws);
    }

    [Fact]
    public void JumpCorrectsMovementBeforeContactsAndCanLandAndTakeDamageOnOneTick()
    {
        var boss = Fight();
        Advance(boss, 32);
        boss.Tick(Left with { Terrain = (_, _, _, _) => throw new InvalidOperationException("Takeoff probe") });
        Assert.True(boss.Airborne);
        int probes = 0, contacts = 0;
        var output = boss.Tick(Left with
        {
            Hit = new ResolvedHit(2, 32),
            Terrain = (position, velocity, dash, jumping) =>
            {
                probes++;
                Assert.Equal(new Vector(206, FixedSingle.FromSubpixels(144 * 256 + 192)), position);
                Assert.Equal(new Vector(-1, FixedSingle.FromSubpixels(-896)), velocity);
                Assert.False(dash);
                Assert.True(jumping);
                return new(new Vector(206, 152), 5);
            }
        }, () =>
        {
            contacts++;
            Assert.Equal(Phase.Landing, boss.State);
            Assert.Equal(new Vector(206, 152), boss.Origin);
            Assert.False(boss.Airborne);
            Assert.Equal(6, boss.FrameTicks);
            boss.TakeHit(new ResolvedHit(3, 2));
            Assert.False(boss.CheckPlayerContact);
        });
        Assert.Equal(1, probes);
        Assert.Equal(1, contacts);
        Assert.Equal(30, boss.Health);
        Assert.Equal(60, boss.RecoveryTicks);
        Assert.Equal(5, boss.FrameTicks);
        Assert.Equal(1, boss.Receiver);
        Assert.True(output.Landed);
        Assert.True(output.Shake);
        Assert.Equal(0x48, output.Cue);
        Assert.Equal(0x21, output.DamageCue);
        Assert.False(output.CheckPlayerContact);
        Advance(boss, 59);
        Assert.Equal(1, boss.Receiver);
        boss.Tick(Left, () => Assert.Equal(0x14, boss.Receiver));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ZeroDamagePassesToThePlayerOnlyWithoutAnAlternateResponse(bool alternate)
    {
        var boss = Fight();
        var tick = boss.Tick(Left, () => boss.TakeHit(new ResolvedHit(0x17, 0, alternate)));
        Assert.Equal(!alternate, tick.CheckPlayerContact);
        Assert.Equal(!alternate, boss.CheckPlayerContact);
        Assert.Equal(0, tick.DamageCue);
        Assert.Equal(32, boss.Health);
        Assert.True(boss.Tick(Left).CheckPlayerContact);
        tick = boss.Tick(Left, () => boss.TakeHit(new ResolvedHit(2, 32)));
        Assert.True(tick.Defeated);
        Assert.False(tick.CheckPlayerContact);
        Assert.Equal(0, tick.DamageCue);
        Assert.Equal(default(Output), boss.Tick(Left, () => throw new InvalidOperationException("Post-defeat contact")));
    }

    private static GravityBeetleControl Decision()
    {
        var boss = Fight();
        Advance(boss, 49);
        boss.Tick(Left with { Grounded = true, ResolvedOrigin = new Vector(128, 152) });
        Advance(boss, 17);
        Assert.True(boss.EndMarker);
        return boss;
    }

    [Theory]
    [InlineData(0, 0, 1, Phase.DashWindup)]
    [InlineData(1, 0, 2, Phase.SingleThrow)]
    [InlineData(1, 1, 2, Phase.DoubleThrow)]
    public void HostDrawsAreLazyAndLeaveStandaloneSeedUntouched(int first, int second, int count, Phase phase)
    {
        var boss = Decision();
        int calls = 0;
        boss.Tick(Left with { Draw = () => (byte)(calls++ == 0 ? first : second) });
        Assert.Equal(count, calls);
        Assert.Equal(phase, boss.State);
        Assert.Equal(1, (int)boss.RandomSeed);
    }

    [Theory]
    [InlineData(true, Phase.GravityField, 1)]
    [InlineData(false, Phase.SingleThrow, 2)]
    public void AlternateResponseLeavesTheSignedHealthComparisonUnmarked(bool alternate, Phase phase, int draws)
    {
        var boss = Fight();
        boss.Tick(Left, () => boss.TakeHit(new ResolvedHit(2, 16)));
        Advance(boss, 48);
        boss.Tick(Left with { Grounded = true, ResolvedOrigin = new Vector(128, 152) });
        Advance(boss, 15);
        boss.Tick(Left, () => boss.TakeHit(new ResolvedHit(1, 1)));
        Assert.Equal(15, boss.Health);
        boss.Tick(Left, () => boss.TakeHit(new ResolvedHit((byte)(alternate ? 4 : 1), 0, alternate)));
        Assert.True(boss.EndMarker);
        int calls = 0;
        boss.Tick(Left with { Draw = () => (byte)(calls++ == 0 ? 1 : 0) });
        Assert.Equal(phase, boss.State);
        Assert.Equal(draws, calls);
    }

    private static GravityBeetleControl Dash()
    {
        var boss = Decision();
        boss.Tick(Left with { Draw = () => 0 });
        Assert.Equal(0x0D, boss.Receiver);
        Assert.False(boss.DashShape);
        Advance(boss, 70);
        Assert.Equal(Phase.Dashing, boss.State);
        Assert.True(boss.DashShape);
        return boss;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DashEffectPrecedesTerrainAndOnlyAClearWallProbeAllowsCapture(bool wall)
    {
        var boss = Dash();
        string order = "";
        var step = boss.Tick(Left with
        {
            FrameCounter = 8,
            Draw = () => { order += "D"; return 3; },
            Terrain = (position, velocity, dash, jumping) =>
            {
                order += "T";
                Assert.Equal(new Vector(124, 152), position);
                Assert.Equal(new Vector(-4, 0), velocity);
                Assert.True(dash);
                Assert.False(jumping);
                return new(new Vector(122, 152), wall ? 1 : 0);
            },
            DashProbe = (position, right) =>
            {
                order += "P";
                Assert.Equal(new Vector(122, 152), position);
                Assert.False(right);
                return true;
            }
        }, () =>
        {
            order += "H";
            Assert.Equal(Phase.DashStop, boss.State);
            boss.TakeHit(new ResolvedHit(0x14, 0, true));
        });
        Assert.Equal(wall ? "DTH" : "DTPH", order);
        Assert.Equal(!wall, step.Shot.HasValue);
        Assert.Equal(new Vector(124, 152), step.DashOrigin);
        Assert.Equal(5, step.DashEffect);
        Assert.Equal(0x73, step.Cue);
        Assert.Equal(0, step.DamageCue);
        Assert.False(step.CheckPlayerContact);
        Assert.Equal(Phase.Interrupted, boss.State);
        Assert.True(boss.DashShape);
        boss.Tick(Left);
        Assert.Equal(Phase.Ready, boss.State);
        Assert.False(boss.DashShape);
        Assert.Equal(0x14, boss.Receiver);
        Assert.Equal(3, boss.ContactDamage);
    }

    [Fact]
    public void DustUsesMovementCountAcrossSnapshotsAndGlobalFramesControlTheSecondEffect()
    {
        var boss = Dash();
        int draws = 0;
        var input = Left with { FrameCounter = 4, Draw = () => { draws++; return 2; } };
        var first = boss.Tick(input);
        Assert.Equal(6, first.DashEffect);
        Assert.Equal(0, first.Cue);
        Assert.False(first.DashDust);
        var restored = BossSnapshot.Restore(boss);
        for (byte i = 5; i <= 7; i++)
        {
            var next = input with { FrameCounter = i };
            var step = boss.Tick(next);
            Assert.Equal(step, restored.Tick(next));
            Assert.Equal(i == 7, step.DashDust);
            Assert.Null(step.DashEffect);
            Assert.Equal(0, step.Cue);
        }
        Assert.Equal(1, draws);
    }
}
