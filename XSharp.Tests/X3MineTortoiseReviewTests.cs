using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceMineTortoise(MineTortoise actor, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(96, 0, true)]
    [InlineData(0, -96, true)]
    [InlineData(-96, 96, true)]
    [InlineData(97, 0, false)]
    [InlineData(0, -97, false)]
    public void X3MineTortoiseUsesAnInclusiveSquareForThePlayer(int dx, int dy, bool chase)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        player.Origin = actor.Origin + (dx, dy);
        actor.Direction = dx < 0 ? Direction.LEFT : Direction.RIGHT;
        Vector start = actor.Origin;
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.UsesGenericController);
        Assert.Equal(chase ? MineTortoiseMode.Chase : MineTortoiseMode.Drift, actor.Mode);
        Assert.Equal(chase ? start : start + (0, FixedSingle.FromSubpixels(32)), actor.Origin);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3MineTortoiseTurnsOnceAndIntegratesDragOnlyDuringTheSwimFrames()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.Direction = Direction.LEFT;
        player.Origin = actor.Origin + (80, 0);
        Vector start = actor.Origin;
        AdvanceMineTortoise(actor, 24);
        Assert.Equal(MineTortoiseMode.Turn, actor.Mode);
        Assert.Equal(Direction.LEFT, actor.Direction);
        Assert.Equal(9, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(start + (0, 3), actor.Origin);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(Direction.RIGHT, actor.Direction);
        Assert.Equal(MineTortoiseMode.Chase, actor.Mode);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        AdvanceMineTortoise(actor, 5);
        Assert.Equal(start + (0, 3), actor.Origin);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(500), FixedSingle.FromSubpixels(12)), actor.Velocity);
        Assert.Equal(start + (0, 3) + actor.Velocity, actor.Origin);
        AdvanceMineTortoise(actor, 23);
        Vector end = start + (0, 3) + new Vector(FixedSingle.FromSubpixels(8688), FixedSingle.FromSubpixels(3600));
        Assert.Equal(end, actor.Origin);
        Assert.Equal(4, actor.CurrentAnimation.CurrentFrame);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(end, actor.Origin);
        Assert.Equal(5, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(MineTortoiseMode.Decide, actor.Mode);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3MineTortoiseFinishesTheFullDriftBeforeReacquiring()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        Vector start = actor.Origin;
        AdvanceMineTortoise(actor, 1);
        var player = Target();
        player.Origin = start + (48, 0);
        actor.Direction = Direction.RIGHT;
        AdvanceMineTortoise(actor, 88);
        Assert.Equal(MineTortoiseMode.Drift, actor.Mode);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(start + (0, FixedSingle.FromSubpixels(90 * 32)), actor.Origin);
        Assert.Equal(MineTortoiseMode.Decide, actor.Mode);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(MineTortoiseMode.Chase, actor.Mode);
    }

    [Theory]
    [InlineData(96, MineTortoiseMode.Turn)]
    [InlineData(97, MineTortoiseMode.Return)]
    public void X3MineTortoiseGivesItsHomeWindowPriorityOverThePlayer(int offset, MineTortoiseMode expected)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.Direction = Direction.LEFT;
        actor.Origin += (offset, 0);
        player.Origin = actor.Origin + (16, 0);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(expected, actor.Mode);
    }

    [Fact]
    public void X3MineTortoiseReleasesThreeNonDamagingBubblesAtDriftTicksEightThirtyAndSixty()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        var type = typeof(MineTortoiseBubble);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Original").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X3 Frost Bubble"] = sheets.Count;
        sheets.Add(sheet);
        for (int y = 48; y < 192; y += 16)
            for (int x = 48; x < 192; x += 16)
                engine.World.ForegroundLayout.AddMap((x, y), CollisionData.WATER);
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        AdvanceMineTortoise(actor, 7);
        Assert.Empty(engine.Entities.OfType<MineTortoiseBubble>());
        AdvanceMineTortoise(actor, 1);
        var first = Assert.Single(engine.Entities.OfType<MineTortoiseBubble>());
        Assert.Equal(new Vector(110, 114), first.Origin);
        first.NotifySpawn();
        first.PostSpawn();
        Assert.Equal(new Vector(0, -2), first.Velocity);
        Assert.Equal(new Vector(110, 112), first.Origin);
        AdvanceMineTortoise(actor, 21);
        Assert.Single(engine.Entities.OfType<MineTortoiseBubble>());
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(2, engine.Entities.OfType<MineTortoiseBubble>().Count());
        AdvanceMineTortoise(actor, 29);
        Assert.Equal(2, engine.Entities.OfType<MineTortoiseBubble>().Count());
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(3, engine.Entities.OfType<MineTortoiseBubble>().Count());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3MineTortoiseLethalDamageReleasesOneProtectedMineBeforeFinalDestruction()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var player = Target();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        player.Hurt(actor, actor.Health);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(MineTortoiseMode.Release, actor.Mode);
        Assert.Equal(16, actor.Health.Floor());
        Assert.Equal(11, actor.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(MineTortoiseMode.Rise, actor.Mode);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(2, sounds.Count(s => s.Command == 0x23));
        Vector beforeRise = actor.Origin;
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(beforeRise + (0, FixedSingle.FromSubpixels(-16)), actor.Origin);
        Assert.Equal(MineTortoiseMode.Float, actor.Mode);
        Assert.Equal(17, actor.CurrentAnimation.CurrentFrame);
        AdvanceMineTortoise(actor, 28);
        Assert.True(actor.Invincible);
        Assert.Equal(0, actor.ContactDamage.Floor());
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.Invincible);
        Assert.Equal(2, actor.ContactDamage.Floor());
        AdvanceMineTortoise(actor, 2);
        Assert.Equal(beforeRise + (0, FixedSingle.FromSubpixels(-16)), actor.Origin);
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(beforeRise + (0, FixedSingle.FromSubpixels(16)), actor.Origin);
        player.Hurt(actor, actor.Health);
        Assert.False(actor.MarkedToRemove);
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.MarkedToRemove);
        Assert.False(actor.Visible);
        CompleteSpawns();
        Assert.Equal(new[] { 23, 23, 24, 24 }, engine.Entities.OfType<X3ShatterPiece>().Select(p => p.CurrentAnimation.CurrentFrame));
        AdvanceMineTortoise(actor, 1);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(2, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        Assert.Equal(4, sounds.Count(s => s.Command == 0x23));
    }

    [Theory]
    [InlineData(-17)]
    [InlineData(17)]
    public void X3MineTortoiseCannotReleaseAMineThroughABlockedUpperCorner(int dx)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 100;
        var corner = actor.Origin + (dx, -17) + Consts.WORLD_OFFSET;
        engine.World.ForegroundLayout.AddMap((corner.X.Floor() & ~15, corner.Y.Floor() & ~15), CollisionData.SOLID);
        actor.Health = 0;
        Assert.False(actor.MarkedToRemove);
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.MarkedToRemove);
        Assert.False(actor.Visible);
        CompleteSpawns();
        Assert.Equal(new[] { 23, 23, 24, 24 }, engine.Entities.OfType<X3ShatterPiece>().Select(p => p.CurrentAnimation.CurrentFrame));
        AdvanceMineTortoise(actor, 1);
        Assert.True(actor.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
    }

    [Fact]
    public void X3MineTortoiseOnlyRetiresTheSwimmerBeyondTheWiderMargin()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.KillOnOffscreen = true;
        actor.Origin = engine.WorldCameraLeftTop + (256 + 63, 100);
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.Visible);
        Assert.True(actor.CheckTouchingEntities);
        actor.Origin += (1, 0);
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.CheckTouchingEntities);
        AdvanceMineTortoise(actor, 1);
        Assert.True(actor.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        var mine = (MineTortoise) Spawn(typeof(MineTortoise));
        mine.KillOnOffscreen = true;
        mine.Health = 0;
        mine.Origin = actor.Origin;
        AdvanceMineTortoise(mine, 3);
        Assert.False(mine.Visible);
        Assert.False(mine.MarkedToRemove);
        Assert.Equal(MineTortoiseMode.Float, mine.Mode);
    }

    [Fact]
    public void X3MineTortoiseSwitchesReceiverOnReleaseAndReflectsOnlyAfterProtectionEnds()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        int[] body = [3, 5, 30, 9, 18, 4, 5, 9, 0, 15, 9, 5, 2, 15, 2, 9, 9, 5, 15, 30, 9, 4, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
        for (byte i = 0; i < body.Length; i++)
            Assert.Equal((FixedSingle) body[i], actor.ResolvePersistentWeaponDamage(new DrimoleAttack(i), 1));
        new Receiver02Shot(OriginalGame.X3, 3, true) { Alive = true }.Hurt(actor, 1);
        Assert.Equal(MineTortoiseMode.Release, actor.Mode);
        AdvanceMineTortoise(actor, 30);
        var early = new DrimoleAttack(0) { Alive = true };
        early.Hurt(actor, 1);
        Assert.False(early.Reflected);
        Assert.Equal(16, actor.Health.Floor());
        AdvanceMineTortoise(actor, 1);
        for (byte i = 0; i < body.Length; i++)
        {
            int damage = i switch { 14 => 2, 23 => 4, 25 => 16, 26 => 32, 34 => 48, _ => 0 };
            var shot = new DrimoleAttack(i) { Alive = true };
            Assert.Equal((FixedSingle) damage, actor.ResolvePersistentWeaponDamage(shot, 1));
            actor.Health = 64;
            if (damage == 0) shot.Hurt(actor, 1);
            else new Receiver02Shot(OriginalGame.X3, i, true) { Alive = true }.Hurt(actor, 1);
            Assert.Equal(i is not (7 or 8 or 12 or 13 or 21) && damage == 0, shot.Reflected);
            Assert.Equal(64 - damage, actor.Health.Floor());
        }
    }

    [Theory]
    [InlineData(189, null)]
    [InlineData(190, typeof(SmallHealthRecover))]
    [InlineData(231, typeof(SmallHealthRecover))]
    [InlineData(232, typeof(BigHealthRecover))]
    public void X3MineTortoiseCeilingImpactRollsHealthBeforeLimitedEffects(int roll, Type? expected)
    {
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        actor.Health = 0;
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(MineTortoiseMode.Rise, actor.Mode);
        EnableX3ProjectileSlots();
        if (expected != null) PrepareDropSheet(expected);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 39; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        var ceiling = actor.Origin + (0, -16) + Consts.WORLD_OFFSET;
        engine.World.ForegroundLayout.AddMap((ceiling.X.Floor() & ~15, ceiling.Y.Floor() & ~15), CollisionData.SOLID);
        AdvanceMineTortoise(actor, 1);
        Assert.False(actor.CheckTouchingEntities);
        engine.RNG.UpdateSeed((ushort)(roll - 2));
        AdvanceMineTortoise(actor, 1);
        Assert.Equal(roll, engine.RNG.Value & 255);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Equal(2, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        var drops = engine.Entities.OfType<Item>();
        if (expected == null) Assert.Empty(drops);
        else Assert.IsType(expected, Assert.Single(drops));
    }

    [Fact]
    public void X3MineTortoiseChecksPlayerBeforeLethalWeaponAndDisablesContactsDuringRelease()
    {
        Prepare(typeof(MineTortoise));
        Floor();
        PrepareVictoroidEffects();
        var player = CreateX3ContactTarget();
        var actor = (MineTortoise) Spawn(typeof(MineTortoise));
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.Origin = actor.Origin;
        var shot = ArmNotorProbe(actor.Origin, 3);
        AdvanceMineTortoise(actor, 1);
        Assert.Single(player.Contacts);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(MineTortoiseMode.Release, actor.Mode);
        AdvanceMineTortoise(actor, 30);
        Assert.Single(player.Contacts);
        Assert.Equal(1, shot.Hits);
    }
}
