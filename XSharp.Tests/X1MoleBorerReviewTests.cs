using System.Security.Cryptography;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1MoleBorerReviewTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned local X1 source.";
        }
    }

    [SourceRomFact]
    public void BodyTerrainResistanceAndBurstsUseTheReviewedX1Revision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(MoleBorer.Data.Art.RomSha1, rom.Sha1);
        void Check(int address, int count, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.Read(address, count))));
        Check(0x83BF44, 403, "0AF8E15F91BD6E2F01764E737E6935A5C0297FD7267DCC78F76BEE15EA0326C9");
        Check(0x86CE79, 10, "7105D10E56386C3698882437FDFA83AD673A5672878A64A16F8BE1894ABE4CC5");
        Check(0x86F06D, 30, "7CF48F11150891B5C3A356F62224947347FB5776597C1ACE2D5BB8CFCEF2A1E1");
        Check(0x84A4C6, 83, "BBC5C817688BE17E9DB5314A964B97D08396886B442183D6C4CC32EC08CA2AFC");
    }
}

public partial class CommonEnemyIntegrationTests
{
    private void StepMoleBorer(MoleBorer actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void MoleBorerWakesAtThirtyOnePixelsThenWalksOnlyOnTheFollowingUpdate(int side)
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var player = Target();
        player.Origin = new Vector(10, 172 + 32 * side);
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, 172);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;

        StepMoleBorer(actor);
        Assert.Equal(MoleBorerPhase.Waiting, actor.Phase);
        Assert.Equal(60, actor.Health.Floor());
        Assert.Equal(2, actor.ContactDamage.Floor());
        Assert.Equal(new Vector(100, 172), actor.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(320), 0), actor.Velocity);
        player.Origin = new Vector(10, 172 + 31 * side);
        StepMoleBorer(actor);
        Assert.Equal(MoleBorerPhase.Walking, actor.Phase);
        Assert.Equal(new Vector(100, 172), actor.Origin);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);

        for (int tick = 1; tick <= 45; tick++)
        {
            StepMoleBorer(actor);
            Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(320 * tick), 172), actor.Origin);
            Assert.Equal(MoleBorerPhase.Walking, actor.Phase);
            Assert.Equal(tick < 15 ? 0 : tick < 45 ? 1 : 2, requests.Count);
            if (tick >= 15 && tick < 20)
                Assert.Equal(3, actor.CurrentAnimation.CurrentFrame);
        }
        Assert.All(requests, request => Assert.Equal(0x42, request.Command));
    }

    [Fact]
    public void MoleBorerStopsOnTheFirstUnsupportedWalkThenResumesAfterLanding()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var player = Target();
        player.Origin = new Vector(10, (FixedSingle) 166.5);
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, (FixedSingle) 166.5);
        StepMoleBorer(actor);
        StepMoleBorer(actor);
        Assert.Equal(MoleBorerPhase.Falling, actor.Phase);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        var x = (FixedSingle) 100 + FixedSingle.FromSubpixels(320);
        Assert.Equal(new Vector(x, (FixedSingle) 166.5), actor.Origin);
        for (int tick = 1; tick <= 6; tick++)
        {
            StepMoleBorer(actor);
            Assert.Equal(MoleBorerPhase.Falling, actor.Phase);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64 * tick)), actor.Velocity);
            Assert.Equal(new Vector(x, (FixedSingle) 166.5 + FixedSingle.FromSubpixels(32 * tick * (tick + 1))), actor.Origin);
            Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        }
        StepMoleBorer(actor);
        Assert.Equal(MoleBorerPhase.Walking, actor.Phase);
        Assert.Equal(new Vector(x, 172 + FixedSingle.FromSubpixels(128)), actor.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(320), FixedSingle.FromSubpixels(448)), actor.Velocity);
        StepMoleBorer(actor);
        Assert.Equal(new Vector(x + FixedSingle.FromSubpixels(320), 172 + FixedSingle.FromSubpixels(128)), actor.Origin);
    }

    private sealed class MoleBorerAttack(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => column;
    }

    [Fact]
    public void MoleBorerRearHitUsesRowNineAndWakesBeforeThePlayerEntersRange()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, 172);
        var attack = new MoleBorerAttack(2) { Origin = new Vector(101, 172), Alive = true };
        attack.Hurt(actor, 10);
        Assert.Equal(60, actor.Health.Floor());
        Assert.Equal(MoleBorerPhase.Waiting, actor.Phase);

        attack.Origin = new Vector(99, 172);
        attack.Hurt(actor, 10);
        Assert.Equal(57, actor.Health.Floor());
        Assert.Equal(MoleBorerPhase.Walking, actor.Phase);
        for (int i = 0; i < 5; i++)
            StepMoleBorer(actor);
        attack.Hurt(actor, 10);
        Assert.Equal(57, actor.Health.Floor());
        StepMoleBorer(actor);
        attack.Hurt(actor, 10);
        Assert.Equal(54, actor.Health.Floor());
    }

    [Fact]
    public void MoleBorerAirborneBreakupKeepsFallingAndCountsTheLandingTick()
    {
        Prepare(typeof(MoleBorer));
        PrepareEnemyExplosion();
        Floor();
        Target().Origin = new Vector(10, (FixedSingle) 166.5);
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, (FixedSingle) 166.5);
        StepMoleBorer(actor);
        StepMoleBorer(actor);
        actor.Health = 0;
        Assert.Equal(MoleBorerPhase.BreakingInAir, actor.Phase);
        for (int tick = 1; tick <= 6; tick++)
            StepMoleBorer(actor);
        Assert.Equal(174, actor.BreakupTicks);
        Assert.Equal(MoleBorerPhase.BreakingInAir, actor.Phase);
        StepMoleBorer(actor);
        Assert.Equal(MoleBorerPhase.Breaking, actor.Phase);
        Assert.Equal(173, actor.BreakupTicks);
        Assert.Equal(172 + FixedSingle.FromSubpixels(128), actor.Origin.Y);
    }

    [Fact]
    public void MoleBorerBreaksOnceAndRetiresOnUpdateOneHundredEighty()
    {
        Prepare(typeof(MoleBorer));
        PrepareEnemyExplosion();
        Floor();
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, 172);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        actor.Health = 0;
        Assert.Equal(MoleBorerPhase.Breaking, actor.Phase);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(0, actor.ContactDamage.Floor());
        Assert.Equal(180, actor.BreakupTicks);
        Assert.Equal(0x21, Assert.Single(requests).Command);
        StepMoleBorer(actor);
        actor.Break();
        Assert.Equal(179, actor.BreakupTicks);
        Assert.Single(requests);
        for (int tick = 2; tick < 180; tick++)
            StepMoleBorer(actor);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(1, actor.BreakupTicks);
        Assert.Equal(44, requests.Count(request => request.Command is >= 0x93 and <= 0x96));
        Assert.Equal(45, engine.Entities.OfType<ExplosionEffect>().Count());
        StepMoleBorer(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(0, actor.BreakupTicks);
        Assert.Equal(45, requests.Count);
    }
}
