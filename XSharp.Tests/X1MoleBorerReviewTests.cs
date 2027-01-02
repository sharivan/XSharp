using System.Security.Cryptography;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Engine.Graphics;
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
        Check(0x83C0D7, 688, "160AFFB317C49B4875E655C280520680E1D67C0CF983A6F5046C7DEA439AB2AB");
        Check(0x86CE83, 120, "557742F4BD9539D7FD84FFEBEFDAAB0EAB37E89567B2A0DB0FEB572535BC494F");
        Check(0x86EFB9, 30, "37A80B24EEDFFCAEB70E529AD7E7A975B11DC28051C6995F493BCC40E80F4427");
    }

    [Theory]
    [InlineData(0, 136, 120)]
    [InlineData(1, 136, 104)]
    [InlineData(2, 136, 72)]
    [InlineData(3, 104, 56)]
    public void DrillCutsSixCellsThenBuildsTheInnerEdgesInReverseOrder(int pose, int x, int y)
    {
        var removed = new List<Vector>();
        var writes = new List<(Vector Position, int Map)>();
        int count = MoleBorerTerrain.Cut(new Vector(100, 120), pose, _ => 0x34, removed.Add,
            (p, map) => writes.Add((p, map)));
        Assert.Equal(6, count);
        Assert.Equal(new[] { new Vector(x, y), new Vector(x + 16, y), new Vector(x + 32, y),
            new Vector(x, y + 16), new Vector(x + 16, y + 16), new Vector(x + 32, y + 16) }, removed);
        Assert.Equal(removed.AsEnumerable().Reverse(), writes.Select(w => w.Position));
        Assert.Equal(new[] { 0x343, 0x344, 0x347, 0x341, 0x340, 0x345 }, writes.Select(w => w.Map));
    }

    [Fact]
    public void DrillLeavesLavaAloneAndRebuildsOnlyTheCrossOfAnIsolatedCut()
    {
        var center = new Vector(136, 120);
        var writes = new Dictionary<Vector, int>();
        int Dig(byte code) => MoleBorerTerrain.Cut(new Vector(100, 120), 0,
            p => p == center ? code : (byte) 0, p => Assert.Equal(center, p), writes.Add);
        Assert.Equal(0, Dig(0x33));
        Assert.Empty(writes);
        Assert.Equal(1, Dig(0x34));
        Assert.Equal(5, writes.Count);
        foreach (var delta in new Vector[] { (0, 0), (16, 0), (-16, 0), (0, 16), (0, -16) })
            Assert.Equal(0, writes[center + delta]);
    }

    [Fact]
    public void DrillingDrawsOncePerBrokenCellAndStopsAtTheFirstFailedDebrisSlot()
    {
        var emitted = new List<byte>();
        int draws = 0;
        MoleBorerTerrain.Burst(() => { draws++; return 0x27; },
            variant => { emitted.Add(variant); return emitted.Count < 3; });
        Assert.Equal(1, draws);
        Assert.Equal(new byte[] { 0x89, 0x86, 0x85 }, emitted);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 21, 3, 46)]
    [InlineData(5, 27, -10, 46)]
    [InlineData(10, 26, -45, 32)]
    [InlineData(15, 24, -60, 32)]
    [InlineData(25, 27, -10, 46)]
    public void MoleBorerDrillTracksTheScriptFlagsAndRejectsTheGap(int steps, int left, int top, int width)
    {
        Prepare(typeof(MoleBorer));
        Floor();
        Target().Origin = new Vector(10, 172);
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, 172);
        StepMoleBorer(actor);
        for (int i = 0; i < steps; i++)
            StepMoleBorer(actor);
        Assert.Equal(2, actor.HitboxPartCount);
        Assert.Equal(actor.Origin + new Box(-27, -9, 54, 28), actor.GetHitboxPart(0));
        Assert.Equal(actor.Origin + new Box(left, top, width, 18), actor.GetHitboxPart(1));
        if (steps >= 10 && steps <= 15)
        {
            var gap = actor.Origin + new Box(33, -18, 2, 2);
            Assert.True(actor.Hitbox.IsOverlaping(gap));
            Assert.False(actor.IntersectsHitbox(gap));
        }
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(44, 127)]
    public void MoleBorerUsesDistinctBodyAndDrillContactDamage(int offset, int expected)
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        var type = typeof(PunchProbePlayer);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = engine.Entities.Create<PunchProbePlayer>().Target;
        player.Alive = true;
        player.Health = 255;
        player.CheckTouchingEntities = true;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Origin = actor.Origin + (offset, 10);
        player.UpdatePartition(true);
        StepMoleBorer(actor);
        Assert.Equal(expected, player.LastDamage);
    }

    private sealed class MoleBorerShot : XSharp.Engine.Entities.Weapons.Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => 0;
        public int Reflections { get; private set; }
        public int Hits { get; private set; }

        public void Arm()
        {
            Damage = 1;
            Alive = true;
        }

        public override void Reflect() => Reflections++;
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
        protected override void OnHit(XSharp.Engine.Entities.Enemies.Enemy enemy, FixedSingle damage) => Hits++;
    }

    [Fact]
    public void MoleBorerReflectsTheDrillButTheBodyWinsAtTheOverlap()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        var shot = new MoleBorerShot { Origin = actor.Origin + (44, 12) };
        shot.Arm();
        Assert.True(shot.CanHit(actor));
        shot.Hit(actor);
        Assert.Equal(1, shot.Reflections);
        Assert.Equal(0, shot.Hits);

        shot.Origin = actor.Origin + (24, 10);
        Assert.True(shot.CanHit(actor));
        shot.Hit(actor);
        Assert.Equal(1, shot.Reflections);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(59, actor.Health.Floor());
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(28, 16)]
    public void MoleBorerDrillUsesTheSeparateArmoredReceiver(byte column, int expected)
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        var attack = new MoleBorerAttack(column) { Origin = actor.Origin + (44, 12), Alive = true };
        attack.Hurt(actor, 10);
        Assert.Equal(60 - expected, actor.Health.Floor());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MoleBorerFirstWalkingDispatchCutsOnlyMatchingTerrainAndUsesItsOwnDebris(bool matches)
    {
        Prepare(typeof(MoleBorer));
        var layout = engine.World.ForegroundLayout;
        while (layout.GetMapByID(0x347) == null)
            layout.AddMap();
        Floor();
        var point = new Vector(136, 168);
        layout.AddMap(point, CollisionData.SOLID);
        var package = LevelPackageTests.Fixture();
        package["level.json"]["game"] = "X1";
        package["level.json"]["sourceSha1"] = matches ? MoleBorer.Data.Art.RomSha1 : new string('0', 40);
        using var input = LevelPackageTests.Archive(package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, LevelPackage.Read(input));
        var type = typeof(MoleBorerDebris);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Target().Origin = new Vector(10, 172);
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, 172);
        StepMoleBorer(actor);
        Assert.Equal(CollisionData.SOLID, layout.GetMapFrom(point).CollisionData);
        StepMoleBorer(actor);
        Assert.Equal(matches ? CollisionData.NONE : CollisionData.SOLID, layout.GetMapFrom(point).CollisionData);
        var parts = engine.Entities.OfType<MoleBorerDebris>().ToArray();
        Assert.Equal(matches ? 4 : 0, parts.Length);
        foreach (var piece in parts)
        {
            Assert.Equal(point, piece.Origin);
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(MoleBorer.Data.Key, piece.SpriteSheetName);
            Assert.InRange(piece.CurrentAnimation.CurrentFrame, 4, 6);
        }
        layout.AddMap(point, CollisionData.SOLID);
        StepMoleBorer(actor);
        Assert.Equal(CollisionData.SOLID, layout.GetMapFrom(point).CollisionData);
    }

    [Fact]
    public void ActivatedMoleBorerContinuesBehindTheCamera()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var player = Target();
        player.Origin = (10, 172);
        var actor = (MoleBorer)Spawn(typeof(MoleBorer));
        actor.Origin = (100, 172);
        actor.KillOnOffscreen = true;
        StepMoleBorer(actor);
        Assert.Equal(MoleBorerPhase.Walking, actor.Phase);
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (612, 0);
        player.Origin = (740, 172);
        Assert.False(actor.IsInLiveArea(VectorKind.ORIGIN));
        for (int i = 0; i < 32; i++) StepMoleBorer(actor);
        Assert.True(actor.Alive && !actor.MarkedToRemove);
        Assert.Equal(new Vector(140, 172), actor.Origin);
    }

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
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
    }

    [Fact]
    public void MoleBorerRearHitUsesRowNineAndWakesBeforeThePlayerEntersRange()
    {
        Prepare(typeof(MoleBorer));
        Floor();
        var actor = (MoleBorer) Spawn(typeof(MoleBorer));
        actor.Origin = new Vector(100, 172);
        var attack = new MoleBorerAttack(2) { Origin = new Vector(144, 184), Alive = true };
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
