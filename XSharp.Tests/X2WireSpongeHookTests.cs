using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.WireSpongeControl;
using Hook = XSharp.Bosses.X2.WireSpongeHook;

namespace XSharp.Tests;

public sealed class X2WireSpongeHookTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the reviewed X2 source.";
        }
    }

    [SourceFact]
    public void SourcePinsSlotHandlersAndCollisionGeometry()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("6D1F92E98C6ED742212A4C2CCA185E74F444F4CAEF85F0CAED7A919257D8493A", Digest(0x03D5C9, 0x03DA27));
        Assert.Equal("9EAA7DF2023AB80430EE0D0EAEE05B3C25BB8BC13CBC789EDB52E96C60D9FEAD", Digest(0x03ECBE, 0x03EFFC));
        Assert.Equal("26874DF442DF4EA2462CE5617A6D4080450B020B21D7488B76B9714DD89B393B", Digest(0x06DF2E, 0x06DF4C));
        Assert.Equal(new byte[] { 0x45, 0x3E, 0x27, 2 }, rom.Read(0x06EC7C, 4));

        int table = 0x06F3A4;
        int guardRow = table + rom.Number(table + 2 * 0x0A, 2);
        Assert.Equal(0x06F586, guardRow);
        for (int column = 0; column < 38; column++)
            Assert.Equal(rom.Number(guardRow + column), (int) Hook.GuardResponse(column));

        string Digest(int address, int end) => Convert.ToHexString(SHA256.HashData(rom.Read(address, end - address)));
    }

    private static void Tick(WireSpongeControl body, Input input, int count)
    {
        for (int i = 0; i < count; i++)
            body.Advance(input);
    }

    private static WireSpongeControl Ready()
    {
        var body = new WireSpongeControl();
        var input = new Input(150);
        Tick(body, input, 22);
        body.Advance(input with { Resolve = _ => new(Floor: true, CorrectedY: 160) });
        body.Advance(input with { Marker = true });
        body.Advance(input with { End = true });
        Tick(body, input, 80);
        body.Advance(input with { Marker = true });
        Tick(body, input, 66);
        Assert.Equal(Phase.Choose, body.State);
        return body;
    }

    [Fact]
    public void EntryWaitsForLastLinkThenReleasesLandingOnlyBeyondFortyOnePixels()
    {
        var body = new WireSpongeControl();
        var input = new Input(150);
        body.Advance(input);
        var spawn = body.Advance(input).Children;
        var hook = new Hook(spawn[0]);
        var last = new Hook(spawn[1], false, 0);
        hook.Advance(body, 0, 0);
        last.Advance(body, 0, 0, hook: hook);
        Assert.Equal((214, -32, 45), (hook.X, hook.Y, hook.Pose));
        Assert.False(hook.Visible);
        for (int tick = 1; tick <= 66; tick++)
        {
            body.Advance(input);
            hook.Advance(body, 0, 0);
            last.Advance(body, 0, 0, hook: hook);
        }
        Assert.Equal(0, hook.Extension);
        Assert.Equal(Hook.Stage.Outbound, last.State);
        Assert.Equal(-28, last.Y);
        body.Advance(input with { Resolve = _ => new(Floor: true, CorrectedY: 159) });
        hook.Advance(body, 0, 0);
        last.Advance(body, 0, 0, hook: hook);
        Assert.Equal((-26, -22), (hook.Y, last.Y));
        body.Advance(input with { Marker = true });
        for (int i = 0; i < 24; i++)
            hook.Advance(body, 0, 0);
        Assert.Equal(body.Y - 41, hook.Y);
        hook.Advance(body, 0, 0);
        Assert.False(hook.LandingEnd);
        Assert.Equal(124, hook.Y);
        hook.Advance(body, 0, 0);
        Assert.True(hook.LandingEnd);
        Assert.Equal((208, 159, 19), (hook.X, hook.Y, hook.Timer));
        body.Advance(input with { End = hook.LandingEnd });
        Assert.Equal(Phase.Pause, body.State);
        for (int i = 0; i < 19; i++)
            hook.Advance(body, 0, 0);
        Assert.Equal((0x23, 60), (hook.Script, hook.Timer));
        Assert.False(hook.LandingEnd);
        for (int i = 0; i < 59; i++)
            hook.Advance(body, 0, 0);
        Assert.True(hook.Visible);
        hook.Advance(body, 0, 0);
        Assert.True(hook.Removed);
    }

    [Fact]
    public void PullExtendsAlternateLinksBeforeMovingAndAcknowledgesTheProbe()
    {
        var body = Ready();
        body.Advance(new(400, NextRandom: () => 3));
        body.Advance(new(400, NextRandom: () => 0));
        var spawn = body.Advance(new(400, Marker: true, SmallSlots: 2)).Children;
        var hook = new Hook(spawn[0], body.FacingRight);
        var link = new Hook(spawn[1], body.FacingRight, 1);
        hook.Advance(body, 0, 0);
        link.Advance(body, 0, 0, hook: hook);
        Assert.Equal((245, 153, 1, 46), (hook.X, hook.Y, hook.Extension, hook.Pose));
        Assert.True(hook.PlayLaunch);
        Assert.True(hook.Contact);
        Assert.False(link.Visible);
        hook.Advance(body, 0, 0);
        link.Advance(body, 0, 0, hook: hook);
        Assert.Equal(Hook.Stage.Outbound, link.State);
        Assert.Equal(1, hook.Extension);
        hook.Advance(body, 0, 0);
        link.Advance(body, 0, 0, hook: hook);
        Assert.Equal((241, 153, 62), (link.X, link.Y, link.Pose));
        hook.Advance(body, 0, 0, (x, y) => x == 259 && y == 153);
        link.Advance(body, 0, 0, hook: hook);
        Assert.Equal((259, 3), (hook.X, hook.ImpactCount));
        Assert.Equal(Hook.Stage.Anchored, link.State);
        body.Advance(new(400, LinkSignal: hook.LinkSignal));
        Assert.Equal(Phase.Pull, body.State);
        hook.Advance(body, 0, 0);
        Assert.False(hook.Contact);
        Assert.Equal(0, hook.ImpactCount);
        body.Advance(new(400, Resolve: _ => new(Wall: true)));
        hook.Advance(body, 0, 0);
        Assert.True(hook.Removed);
    }

    private static Hook Spin(WireSpongeControl body)
    {
        var input = new Input(150, NextRandom: () => 11);
        body.Advance(input);
        var hook = new Hook(Assert.Single(body.Advance(input).Children), body.FacingRight);
        hook.Advance(body, 0, 0);
        Assert.True(hook.CanGuard);
        Assert.Equal((0x23, 66, 2), (hook.Script, hook.Pose, hook.ContactDamage));
        return hook;
    }

    [Fact]
    public void GuardVulnerabilityDiffersFromBodyWeakness()
    {
        Assert.Equal(0x80, Hook.GuardResponse(0x14));
        Assert.Equal(2, Hook.GuardResponse(0x0B));
        Assert.Equal(2, Hook.GuardResponse(0x16));
        Assert.Equal(1, Hook.GuardResponse(0x23));
        Assert.Equal(7, Hook.GuardResponse(0x24));
        Assert.Equal(127, Hook.GuardResponse(0x25));
        Assert.Equal(0, Hook.GuardResponse(-1));
        Assert.Equal(0, Hook.GuardResponse(38));
    }

    [Fact]
    public void SpinInterruptionSetsTheFailureSignalAndJumps()
    {
        var body = Ready();
        var hook = Spin(body);
        hook.Interrupt();
        Assert.True(hook.Removed);
        Assert.Equal(255, hook.LinkSignal);
        body.Advance(new(150, LinkSignal: hook.LinkSignal));
        Assert.Equal(Phase.Jump, body.State);
    }

    [Fact]
    public void GuardReversesAtTimerExpiryAndSignalsReturnAtThirtyFourPixels()
    {
        var body = Ready();
        var hook = Spin(body);
        var input = new Input(150);
        Tick(body, input, 119);
        hook.Advance(body, 0, 0);
        Assert.Equal(Hook.Stage.Casting, hook.State);
        var links = Assert.Single(body.Advance(input with { Marker = true }).Children);
        var link = new Hook(links, body.FacingRight, 9);
        hook.Advance(body, 0, 0);
        link.Advance(body, 0, 0, hook: hook);
        Assert.Equal((174, 153, 20, 10), (hook.X, hook.Y, hook.Timer, hook.Extension));
        Assert.False(hook.CanGuard);
        for (int i = 0; i < 20; i++)
        {
            hook.Advance(body, 0, 0);
            link.Advance(body, 0, 0, hook: hook);
        }
        Assert.Equal((41, 0x700, 0), (hook.X, hook.VelocityX, hook.Extension));
        Assert.Equal(1, hook.LinkSignal);
        Assert.Equal(Hook.Stage.Returning, link.State);
        int turnX = link.X;
        var copy = BossSnapshot.Restore(hook);
        for (int i = 0; i < 19; i++)
        {
            copy.Advance(body, 0, 0);
            link.Advance(body, 0, 0, hook: copy);
            if (i == 0) Assert.Equal(turnX + 7, link.X);
        }
        Assert.Equal((174, 10), (copy.X, copy.Extension));
        Assert.Equal(1, copy.LinkSignal);
        copy.Advance(body, 0, 0);
        Assert.Equal(2, copy.LinkSignal);
        body.Advance(input with { LinkSignal = copy.LinkSignal });
        copy.Advance(body, 0, 0);
        Assert.True(copy.Removed);
    }

    [Theory]
    [InlineData(-64, false)]
    [InlineData(-65, true)]
    public void CeilingHookTestsTheCameraLimitBeforeReadingTerrain(int relativeY, bool outside)
    {
        var body = Ready();
        var input = new Input(150, NextRandom: () => 14);
        Tick(body, input, 2);
        var spawn = body.Advance(input with { Marker = true }).Children[0];
        var hook = new Hook(spawn, body.FacingRight);
        int before = hook.Y;
        bool sampled = false;
        hook.Advance(body, 0, before - relativeY, (x, y) =>
        {
            sampled = true;
            return false;
        });
        Assert.Equal(!outside, sampled);
        Assert.Equal(outside ? before : before - 7, hook.Y);
        Assert.Equal(outside ? 1 : 0, hook.LinkSignal);
    }

    [Fact]
    public void CeilingUsesTheLowerProbeThenFallsWithoutDamagingOnRetraction()
    {
        var body = Ready();
        var input = new Input(150, NextRandom: () => 14);
        Tick(body, input, 2);
        var spawn = body.Advance(input with { Marker = true }).Children;
        var hook = new Hook(spawn[0], body.FacingRight);
        var link = new Hook(spawn[1], body.FacingRight, 10);
        for (int i = 0; i < 4; i++)
        {
            hook.Advance(body, 0, 0, (x, y) => x == 214 && y == 113);
            link.Advance(body, 0, 0, hook: hook);
        }
        Assert.Equal((214, 97, 3), (hook.X, hook.Y, hook.ImpactCount));
        Assert.Equal(1, hook.LinkSignal);
        Assert.Equal(Hook.Stage.Anchored, link.State);
        body.Advance(input with { LinkSignal = hook.LinkSignal });
        body.Advance(input with { PlayerX = 300, Resolve = _ => new(Ceiling: true, CorrectedY: 115) });
        hook.Advance(body, 0, 0);
        link.Advance(body, 0, 0, hook: hook);
        Assert.False(link.Visible);
        Assert.False(hook.Contact);
        body.Advance(input with { End = true });
        body.Advance(input with { ActiveSeeds = 4 });
        Assert.Equal(Phase.Release, body.State);
        hook.Advance(body, 0, 0);
        Assert.Equal(Hook.Stage.Returning, hook.State);
        hook.Advance(body, 0, 0);
        Assert.Equal(-64, hook.VelocityY);
        Assert.Equal(2, hook.LinkSignal);
    }

    [Fact]
    public void ImpactAndSparkUseIndependentSmallAndProjectileLifetimes()
    {
        var hook = new Hook(new(Child.CeilingHook, 75, 100), true);
        var body = Ready();
        var debris = Hook.Debris(hook, 0x104, 1);
        Assert.Equal(-4, debris.VelocityX);
        debris.Advance(body, 0, 0);
        Assert.False(debris.Visible);
        debris.Advance(body, 0, 0);
        Assert.Equal(((75 << 8) - 4, (100 << 8) + 64, 95), (debris.XRaw, debris.YRaw, debris.Pose));
        Assert.False(debris.Visible);
        debris.Advance(body, 0, 0);
        Assert.True(debris.Visible);
        var firstSlot = Hook.Debris(hook, 0x104, 0);
        firstSlot.Advance(body, 0, 0);
        firstSlot.Advance(body, 0, 0);
        Assert.True(firstSlot.Visible);
        firstSlot.Advance(body, 0, 0);
        Assert.False(firstSlot.Visible);
        var spark = Hook.Spark(hook, true);
        Assert.Equal(96, spark.Y);
        Assert.True(spark.VerticalFlip);
        for (int i = 0; i < 6; i++)
        {
            spark.Advance(body, 0, 0);
            Assert.True(spark.Contact);
        }
        spark.Advance(body, 0, 0);
        Assert.True(spark.Removed);
    }
}
