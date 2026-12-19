using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X2.WireSpongeControl;

namespace XSharp.Tests;

public sealed class X2WireSpongeControlTests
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
    public void BodyAndDecisionTablesMatchTheSuppliedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        Assert.Equal("F06927513964B48294E431623EE54A55DB37AD2308E5E39063BF1B87E3DD5AA0",
            Convert.ToHexString(SHA256.HashData(rom.Read(0x049A29, 4005))));
        Assert.Equal("D5001687658ED8CCC10C28703192FFD6EF7ABBF0EA6A04008022EF24EB0F04CD",
            Convert.ToHexString(SHA256.HashData(rom.Read(0x06C989, 93))));
        Phase[] dispatch = [Phase.Choose, Phase.Jump, Phase.Throw, Phase.Spin, Phase.Climb];
        foreach (int distance in new[] { 95, 96 })
            for (byte i = 0; i < 16; i++)
                Assert.Equal(dispatch[rom.Number(0x06C9A7 + (distance < 96 ? 0 : 17) + i) / 2],
                    SelectAttack(distance, i));
    }

    private static void Tick(WireSpongeControl body, Input input, int count)
    {
        for (int i = 0; i < count; i++)
            body.Advance(input);
    }

    private static WireSpongeControl Ready(bool rematch = false)
    {
        var body = new WireSpongeControl(rematch);
        var input = new Input(150);
        Tick(body, input, 2);
        Tick(body, input, 20);
        body.Advance(input with { Resolve = _ => new(Floor: true, CorrectedY: 160) });
        body.Advance(input with { Marker = true });
        body.Advance(input with { End = true });
        Tick(body, input, 80);
        body.Advance(input with { Marker = true });
        Tick(body, input, 66);
        Assert.Equal(Phase.Choose, body.State);
        return body;
    }

    [Theory]
    [InlineData(false, 0x12D0)]
    [InlineData(true, 0x12C0)]
    public void LoadingMasksTheCameraAndFallsOnlyAfterCreatingTheLinks(bool rematch, int x)
    {
        var body = new WireSpongeControl(rematch, cleared: rematch);
        var input = new Input(0, 0xF2B1, 0x83FE, Loading: true, SmallSlots: 4);
        Assert.True(body.Advance(input).RequestEntry);
        Assert.Empty(body.Advance(input).Children);
        Assert.Equal(Phase.Loading, body.State);
        var load = body.Advance(input with { Loading = false });
        Assert.Equal(x, body.X);
        Assert.Equal(0x300, body.Y);
        Assert.Equal(-512, body.VelocityY);
        Assert.Equal(12, body.Animation);
        Assert.Equal(new Spawn(Child.EntryHook, (ushort) (x + 6), 0x2E0), load.Children[0]);
        Assert.Equal(new Spawn(Child.EntryLinks, (ushort) (x + 7), 0x2E4, 4), load.Children[1]);
        Tick(body, input, 5);
        Assert.Equal(4, body.LinkCount);
        body.Advance(input);
        Assert.Equal(3, body.LinkCount);
        Assert.Equal(0x30C, body.Y);
    }

    [Fact]
    public void IntroRequiresFloorAfterTwentyTicksThenMarkersAndAnExtraFullHealthPulse()
    {
        var body = new WireSpongeControl();
        var input = new Input(150, Resolve: _ => new(Floor: true));
        Tick(body, input, 22);
        Assert.Equal(Phase.Dropping, body.State);
        Assert.Equal(0, body.Timer);
        Assert.True(body.Advance(input).ReleaseLinks);
        Assert.Equal(0, body.VelocityY);
        Assert.Equal(13, body.Animation);
        body.Advance(input with { End = true });
        Assert.Equal(Phase.LandingMarker, body.State);
        body.Advance(input with { Marker = true });
        Assert.False(body.Advance(input).AdvanceAnimation);
        Assert.Equal(Phase.LandingEnd, body.State);
        body.Advance(input with { End = true });
        Tick(body, input, 19);
        Assert.Equal(1, body.Timer);
        body.Advance(input);
        Assert.Equal(5, body.Animation);
        Tick(body, input, 59);
        Assert.Equal(Phase.Pose, body.State);
        body.Advance(input);
        Assert.Equal(17, body.Animation);
        body.Advance(input with { Marker = true });
        Tick(body, input, 63);
        Assert.Equal(31, body.Health);
        Assert.True(body.Advance(input).FillPulse);
        Assert.Equal(32, body.Health);
        Assert.False(body.Advance(input).ReleasePlayer);
        Assert.True(body.Advance(input).ReleasePlayer);
        Assert.Equal(Phase.Choose, body.State);
    }

    [Theory]
    [InlineData(95, 3, Phase.Jump)]
    [InlineData(96, 3, Phase.Throw)]
    [InlineData(95, 10, Phase.Throw)]
    [InlineData(96, 10, Phase.Spin)]
    [InlineData(95, 13, Phase.Spin)]
    [InlineData(96, 13, Phase.Climb)]
    [InlineData(95, 255, Phase.Climb)]
    [InlineData(96, 255, Phase.Choose)]
    public void PreservedCarryShiftsTheFarDecisionRow(int distance, byte draw, Phase expected)
    {
        Assert.Equal(expected, SelectAttack(distance, draw));
    }

    [Fact]
    public void FullSeedPoolRerollsAndJumpChecksApexBeforePollingTerrain()
    {
        var body = Ready();
        var draws = new Queue<byte>(new byte[] { 14, 0 });
        body.Advance(new(150, ActiveSeeds: 4, NextRandom: draws.Dequeue));
        Assert.Empty(draws);
        Assert.Equal(Phase.Jump, body.State);
        var input = new Input(150);
        body.Advance(input);
        Assert.False(body.FacingRight);
        Assert.Equal(0x55E, body.VelocityY);
        Assert.Equal(-0x199, body.VelocityX);
        body.Advance(input with { End = true });
        Assert.Equal(2, body.Animation);
        Tick(body, input, 21);
        Assert.Equal(30, body.VelocityY);
        Assert.Equal((208 << 8) - 21 * 0x199, body.XRaw);
        int y = body.YRaw;
        body.Advance(input with { Resolve = _ => throw new InvalidOperationException() });
        Assert.Equal(y + 34, body.YRaw);
        Assert.Equal(Phase.Falling, body.State);
        Assert.Equal(0, body.VelocityY);
        Assert.Equal(3, body.Animation);
        body.Advance(input with { Resolve = _ => new(Wall: true, Floor: true, CorrectedY: 160) });
        Assert.Equal(160, body.Y);
        Assert.Equal(0, body.VelocityX);
        Assert.Equal(4, body.Animation);
        body.Advance(input with { End = true });
        Assert.Equal(Phase.Choose, body.State);
    }

    [Fact]
    public void PullUsesExternalSignalAndHoldsTheMarkerOnImpact()
    {
        var body = Ready();
        body.Advance(new(400, NextRandom: () => 3));
        body.Advance(new(400, NextRandom: () => 0));
        Assert.Equal(Phase.Cast, body.State);
        var effects = body.Advance(new(400, Marker: true, SmallSlots: 2));
        Assert.Equal(new Spawn(Child.PullHook, 238, null), effects.Children[0]);
        Assert.Equal(new Spawn(Child.PullLinks, 234, null, 2), effects.Children[1]);
        Assert.False(effects.AdvanceAnimation);
        body.Advance(new(400));
        Assert.Equal(Phase.AwaitPull, body.State);
        body.Advance(new(400, LinkSignal: 1));
        var impact = body.Advance(new(400, Marker: true, Resolve: _ => new(Wall: true)));
        Assert.False(impact.AdvanceAnimation);
        Assert.Equal(Phase.Brake, body.State);
        Assert.Equal(520, body.VelocityX);
        Assert.Equal((208 << 8) + 520, body.XRaw);
        Tick(body, new(400, End: true), 2);
        Assert.Equal(-520, body.VelocityX);
        Assert.Equal(Phase.Rebound, body.State);
    }

    [Fact]
    public void GuardHonorsSlotFailureAndCountsSetupAsItsFirstTick()
    {
        var body = Ready();
        var input = new Input(150, NextRandom: () => 11);
        body.Advance(input);
        body.Advance(input with { MainSlot = false });
        Assert.Equal(Phase.Choose, body.State);
        Tick(body, input, 2);
        Assert.Equal(1, body.Timer);
        Tick(body, input, 118);
        Assert.Equal(Phase.Guard, body.State);
        body.Advance(input);
        Assert.Equal(Phase.GuardCast, body.State);
        Assert.Equal(10, Assert.Single(body.Advance(input with { Marker = true }).Children).Count);
        body.Advance(input with { LinkSignal = 2 });
        Assert.Equal(Phase.Choose, body.State);
    }

    [Fact]
    public void SeedMarkerEmitsOnceAndRestoresTheSavedClimbDirection()
    {
        var body = Ready();
        var input = new Input(150, NextRandom: () => 14);
        Tick(body, input, 2);
        var hook = body.Advance(input with { Marker = true });
        Assert.Equal(new Spawn(Child.CeilingHook, 214, 118), hook.Children[0]);
        body.Advance(input with { LinkSignal = 1 });
        Tick(body, input, 25);
        Assert.Equal(Phase.Ascend, body.State);
        body.Advance(input);
        Assert.Equal(Phase.Seed, body.State);
        Assert.Equal(53, body.Animation);
        var restored = BossSnapshot.Restore(body);
        foreach (var actor in new[] { body, restored })
        {
            var seed = actor.Advance(input with { Marker = true });
            Assert.Equal(new Spawn(Child.Seed, 208, 76), Assert.Single(seed.Children));
            Assert.False(actor.Advance(input with { End = true }).AdvanceAnimation);
            Assert.Equal(Phase.Ascend, actor.State);
            actor.Advance(input with { ActiveSeeds = 4 });
            Assert.Equal(Phase.Release, actor.State);
            actor.Advance(input with { Resolve = _ => new(Floor: true) });
            Assert.Equal(Phase.Retract, actor.State);
        }
    }

    [Fact]
    public void LightningSkipsOutOfRoomOffsetsAndBoostLastsSixHundredCombatUpdates()
    {
        var body = Ready();
        // The last far draw returns to Choose, so the hit is observed on the next decision.
        var input = new Input(400, NextRandom: () => 15);
        body.Advance(input with { RemainingHealth = 9 });
        body.Advance(input);
        Assert.Equal(Phase.Charge, body.State);
        body.Advance(input with { Clock = 1 });
        Assert.Equal(72, body.Timer);
        for (int tick = 0; tick <= 236; tick++)
            body.Advance(input with { Clock = (byte) tick });
        Assert.Equal(12, body.Timer);
        Assert.Equal(Phase.Charging, body.State);
        body.Advance(input);
        Assert.Equal(Phase.Flash, body.State);
        Assert.Equal(Child.Flash, Assert.Single(body.Advance(input with { Marker = true }).Children).Role);
        Tick(body, input with { End = true }, 2);
        Tick(body, input, 19);
        Assert.Equal(new Spawn(Child.Lightning, 152, 126), Assert.Single(body.Advance(input).Children));
        Tick(body, input, 19);
        var last = body.Advance(input);
        Assert.Equal(new Spawn(Child.Lightning, 96, 126), last.Children[0]);
        Assert.Equal(Child.Aura, last.Children[1].Role);
        Assert.Equal(7, body.ContactDamage);
        Assert.Equal(600, body.BoostTime);
        Tick(body, input, 600);
        Assert.Equal(0, body.BoostTime);
        Assert.Equal(7, body.ContactDamage);
        body.Advance(input with { End = true });
        Assert.Equal(5, body.ContactDamage);
        Assert.Equal(Phase.Choose, body.State);
    }

    [Theory]
    [InlineData(0x0B, true)]
    [InlineData(0x14, true)]
    [InlineData(0x0A, false)]
    public void RecoilIsWeaponSpecificAndIntegratesOnItsFirstUpdate(byte weapon, bool recoil)
    {
        var body = Ready();
        var hit = body.Advance(new(400, NextRandom: () => 15, RemainingHealth: 10, Weapon: weapon));
        Assert.Equal(recoil, hit.CancelChildren);
        Assert.Equal(59, body.HitTime);
        Assert.Equal(recoil ? Phase.Recoil : Phase.Choose, body.State);
        body.Advance(new(400, NextRandom: () => 15));
        Assert.Equal(recoil ? Phase.Knockback : Phase.Choose, body.State);
        Assert.Equal(recoil ? 207 : 208, body.X);
        Assert.Equal(recoil ? 0x1E1 : 0, body.VelocityY);
    }

    [Theory]
    [InlineData(0x0B, false, Phase.Split)]
    [InlineData(0x14, false, Phase.Explosion)]
    [InlineData(0x0B, true, Phase.Split)]
    [InlineData(0x01, true, Phase.Explosion)]
    public void DefeatHandsOffToTheSelectedServiceAndCompletesOnlyOnce(byte weapon, bool rematch, Phase service)
    {
        var body = Ready(rematch);
        body.Advance(new(400, NextRandom: () => 15, RemainingHealth: 0, Weapon: weapon));
        Assert.Equal(Phase.Defeat, body.State);
        Assert.True(body.Advance(new(400)).CancelChildren);
        Assert.Equal(service, body.State);
        var done = body.Advance(new(400, DefeatComplete: true));
        Assert.Equal(rematch, done.ClearRematch);
        Assert.Equal(!rematch, done.AwardWeapon);
        var repeated = body.Advance(new(400, DefeatComplete: true));
        Assert.False(repeated.AwardWeapon || repeated.ClearRematch);
    }

    [Fact]
    public void ClearedNormalEncounterBypassesTheLoader()
    {
        var body = new WireSpongeControl(cleared: true);
        var result = body.Advance(new(100));
        Assert.True(result.AwardWeapon);
        Assert.False(result.RequestEntry);
        Assert.Equal(Phase.Complete, body.State);
    }
}
