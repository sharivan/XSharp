using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Blady CreateCombatBlady()
    {
        Prepare(typeof(Blady));
        Floor();
        engine.Camera.SetOrigin((128, 112), false);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        EnableX3ProjectileSlots();
        var body = (Blady)Spawn(typeof(Blady));
        PrepareVictoroidEffects();
        return body;
    }

    [Theory]
    [InlineData(0, 3, true)]
    [InlineData(1, 5, false)]
    [InlineData(3, 9, false)]
    [InlineData(6, 5, false)]
    public void BladyCombatBusterColumnControlsDamageAndDeployment(byte id, int damage, bool opens)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var owner = Target();
        owner.Origin = (174, 150);
        var body = CreateCombatBlady();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = owner, WeaponId = id, OverrideProfile = BusterProfile.X3,
            InitialDirection = Direction.RIGHT, Origin = body.Origin
        });
        shot.Spawn();
        StartArmWeapon(shot);
        for (int i = 0; i < 3 && shot.Damage == 0; i++)
        {
            shot.PreThink();
            shot.DoFrame();
        }
        Assert.Equal(id, shot.NativeWeaponIndex);
        shot.Hit(body);
        shot.Kill();
        Assert.Equal(16 - damage, body.Health.Floor());
        StepBladyEntity(body);
        Assert.False(body.NativeState.Deploying);
        Assert.True(body.IgnoresTriadThunderField);
        for (int tick = 0; tick < 60 && !body.Landed; tick++) StepBladyEntity(body);
        Assert.True(body.Landed);
        Assert.False(body.IgnoresTriadThunderField);
        Assert.Equal(opens, body.NativeState.Deploying);
    }

    [Fact]
    public void BladyCombatPriorSubmissionAndSlotOrderPrecedePlayerContact()
    {
        var player = CreateX3ContactTarget();
        player.Origin = (100, 100);
        var body = CreateCombatBlady();
        var later = ArmNotorProbe(body.Origin, 2);
        var first = ArmNotorProbe(body.Origin);
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(first.Index, 0, out _));
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(later.Index, 8, out _));
        StepBladyEntity(body);
        Assert.Equal(0, first.Hits + later.Hits);
        Assert.Empty(player.Contacts);
        StepBladyEntity(body);
        Assert.Equal(1, first.Hits);
        Assert.Equal(0, later.Hits);
        Assert.Equal(13, body.Health.Floor());
        Assert.Equal(2, Assert.Single(player.Contacts));
        first.Kill();
        player.Contacts.Clear();
        StepBladyEntity(body);
        Assert.Equal(1, later.Hits);
        Assert.Empty(player.Contacts);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        StepBladyEntity(body);
        Assert.Equal(6, engine.Entities.OfType<X3ShatterPiece>().Count());
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        StepBladyEntity(body);
        Assert.True(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, 188, typeof(SmallHealthRecover))]
    [InlineData(13, 127, typeof(BigHealthRecover))]
    [InlineData(7, 126, typeof(SmallAmmoRecover))]
    public void BladyCombatDefeatUsesWeaponDropAndMirrorsOnlyLastTwoFragments(byte column, ushort seed, Type item)
    {
        Target().Origin = (180, 100);
        var body = CreateCombatBlady();
        PrepareDropSheet(item);
        body.Health = 1;
        engine.RNG.UpdateSeed(seed);
        new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true }.Hurt(body, 1);
        Assert.Equal(seed, engine.RNG.Value);
        StepBladyEntity(body);
        Assert.IsType(item, Assert.Single(engine.Entities.OfType<Item>()));
        CompleteSpawns();
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(e => e.Index).ToArray();
        Assert.Equal(new[] { 12, 11, 12, 12 }, pieces.Select(p => p.CurrentAnimation.CurrentFrame));
        Assert.Equal(new[] { Direction.RIGHT, Direction.RIGHT, Direction.LEFT, Direction.LEFT },
            pieces.Select(p => p.Direction));
        StepBladyEntity(body);
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<Item>());
    }

    [Fact]
    public void BladyCombatDrillAndSpecialResponsesUseReceiver06()
    {
        Target().Origin = (180, 100);
        var body = CreateCombatBlady();
        FixedSingle Damage(OriginalGame game, byte column) =>
            body.ResolvePersistentWeaponDamage(new Receiver02Shot(game, column, true), 1);
        Assert.Equal((FixedSingle)0, Damage(OriginalGame.X3, 8));
        Assert.Equal((FixedSingle)1, Damage(OriginalGame.X3, 12));
        Assert.Equal((FixedSingle)1, Damage(OriginalGame.X2, 3));
        StepBladyEntity(body);
        var drill = ArmNotorProbe(body.Origin, 14);
        StepBladyEntity(body);
        Assert.Equal(1, drill.Hits);
        Assert.Equal(14, body.Health.Floor());
        var state = body.NativeState;
        var receiver = Assert.IsAssignableFrom<IX3WeaponTarget>(body);
        for (int tick = 0; tick < 17; tick++)
        {
            Assert.False(receiver.ActiveForTargeting);
            StepBladyEntity(body);
            Assert.Equal(state, body.NativeState);
        }
        Assert.True(receiver.ActiveForTargeting);
    }

    [Theory]
    [InlineData(-33, false)]
    [InlineData(-32, true)]
    [InlineData(287, true)]
    [InlineData(288, false)]
    public void BladyCombatChecksSubmissionAfterContactAndRetiresSilently(int x, bool submitted)
    {
        var player = CreateX3ContactTarget();
        player.Origin = (100, 100);
        var body = CreateCombatBlady();
        StepBladyEntity(body);
        var end = engine.WorldCameraLeftTop + (x, 100);
        body.Origin = end - (1, 0);
        var shot = ArmNotorProbe(end);
        StepBladyEntity(body);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(submitted, ((IX3WeaponTarget)body).ActiveForTargeting);
        StepBladyEntity(body);
        Assert.Equal(!submitted, body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void BladyCombatSeparatesTheExtendedWallProbeFromTheWeaponBox(int sign)
    {
        Target().Origin = (100 + sign * 70, 125);
        var body = CreateCombatBlady();
        body.Origin = (100.25, 178.75);
        new Receiver02Shot(OriginalGame.X3, 0, true) { Alive = true }.Hurt(body, 1);
        StepBladyEntity(body);
        Assert.True(body.NativeState.Deploying);
        Assert.Equal((FixedSingle)178.75, body.Origin.Y);
        for (int i = 0; i < 60 && !body.NativeState.Deployed; i++) StepBladyEntity(body);
        Assert.Equal((FixedSingle)42, body.Hitbox.Width);
        Assert.Equal((FixedSingle)44, body.CollisionBox.Width);
        Assert.Equal((FixedSingle)168.75, body.Origin.Y);
        engine.World.ForegroundLayout.AddMap((sign > 0 ? 224 : 16, 160), XSharp.Engine.Collision.CollisionData.SOLID);
        body.Origin = (sign > 0 ? 201.875 : 54, 169.75);
        StepBladyEntity(body);
        Assert.Equal(new Vector(sign > 0 ? 201 : 54.875, 169.75), body.Origin);
        Assert.False(body.MarkedToRemove);
        StepBladyEntity(body);
        Assert.Equal(6, engine.Entities.OfType<X3ShatterPiece>().Count());
        Assert.Empty(engine.Entities.OfType<Item>());
    }

    private static void StepBladyEntity(Sprite sprite)
    {
        sprite.PreThink();
        sprite.DoFrame();
        sprite.PostThink();
    }

    private IEnumerable<Sprite> BladyHelpers(Blady body) => engine.Entities.OfType<Sprite>()
        .Where(s => s != body && s.SpriteSheetName == Blady.Data.Key);

    private (Blady Body, Sprite Dust) OpenBladyBlades(int sign)
    {
        Prepare(typeof(Blady));
        Floor();
        Target().Origin = (100 + sign * 80, 100);
        var body = (Blady) Spawn(typeof(Blady));
        body.KillOnOffscreen = false;
        typeof(Blady).GetMethod("OnTakeDamagePost", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(body, [new BusterLemon(), (FixedSingle) 1]);

        for (int i = 0; i < 120 && !body.NativeState.Deployed; i++)
        {
            Assert.Empty(BladyHelpers(body));
            StepBladyEntity(body);
        }
        Assert.True(body.NativeState.Deployed);
        Assert.Equal((short) 0, body.NativeState.VelocityX);
        var dust = Assert.Single(BladyHelpers(body));
        dust.CreateResources();
        dust.NotifySpawn();
        dust.PostSpawn();
        Assert.False(dust.Visible);
        return (body, dust);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void BladyEmitsOneStationaryDustHelperOnlyWhenTheBladesFinishOpening(int sign)
    {
        var (body, dust) = OpenBladyBlades(sign);
        var first = new Vector(body.Origin.X.Floor(), body.Origin.Y.Floor() + 18);
        Assert.Equal(first, dust.Origin);
        Assert.Equal(body.Direction, dust.Direction);
        Assert.False(dust.CheckTouchingEntities);
        Assert.Equal(8, dust.CurrentAnimation.CurrentFrame);

        void Tick()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            StepBladyEntity(body);
            StepBladyEntity(dust);
        }

        // The moving owner does not carry the puff. End flag on frame 9
        // returns the same helper to its waiting state on the next update.
        foreach (int frame in new[] { 8, 8, 9 })
        {
            Tick();
            Assert.Equal(first, dust.Origin);
            Assert.True(dust.Visible);
            Assert.Equal(frame, dust.CurrentAnimation.CurrentFrame);
        }
        Tick();
        Assert.False(dust.Visible);
        Assert.False(dust.MarkedToRemove);
        Tick();
        Assert.False(dust.Visible);
        Assert.Equal(8, dust.CurrentAnimation.CurrentFrame);
        Assert.NotEqual(first, dust.Origin);
        Assert.Equal(new Vector(body.Origin.X.Floor(), body.Origin.Y.Floor() + 18), dust.Origin);

        // Let this puff finish above a gap. A fresh puff waits for landing.
        body.Origin -= (0, 16);
        for (int i = 0; i < 5; i++) Tick();
        Assert.False(dust.Visible);
        Assert.False(dust.MarkedToRemove);
        var previous = dust.Origin;
        for (int i = 0; i < 30 && previous == dust.Origin; i++) Tick();
        Assert.NotEqual(previous, dust.Origin);
        Assert.Equal(new Vector(body.Origin.X.Floor(), body.Origin.Y.Floor() + 18), dust.Origin);
        Tick();
        Assert.True(dust.Visible);
        Assert.Equal(8, dust.CurrentAnimation.CurrentFrame);
        Assert.Same(dust, Assert.Single(BladyHelpers(body)));
        Assert.Empty(engine.Entities.OfType<EnemyShot>());

        body.Kill();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        StepBladyEntity(dust);
        Assert.True(dust.MarkedToRemove);
    }

    [Theory]
    [InlineData(-65, 100, false, true)]
    [InlineData(-64, 100, false, false)]
    [InlineData(-33, 100, false, false)]
    [InlineData(-32, 100, true, false)]
    [InlineData(287, 255, true, false)]
    [InlineData(288, 255, false, false)]
    [InlineData(287, 256, false, false)]
    [InlineData(319, 287, false, false)]
    [InlineData(320, 287, false, true)]
    [InlineData(319, 288, false, true)]
    public void BladyDustDistinguishesDrawFromRetirementBounds(int x, int y, bool visible, bool retired)
    {
        var (_, dust) = OpenBladyBlades(1);
        dust.Origin = (engine.Camera.Left.Floor() + x, engine.Camera.Top.Floor() + y);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        StepBladyEntity(dust);
        Assert.Equal(retired, dust.MarkedToRemove);
        Assert.Equal(visible, dust.Visible);
    }
}
