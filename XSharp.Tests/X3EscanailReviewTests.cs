using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Escanail PrepareCombatEscanail(bool reversed = false)
    {
        var body = CreateEscanail(reversed ? (ushort)0x40 : (ushort)0);
        EnableX3ProjectileSlots();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareVictoroidEffects();
        return body;
    }

    private X3ContactTarget EscanailRider(Escanail body)
    {
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = body.Hitbox.Center + (0.25, -4.25 - (player.Hitbox.Bottom - player.Origin.Y));
        return player;
    }

    [Theory]
    [InlineData(false, 40)]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void EscanailCombatBusterHitsConsecutiveTicksAfterPlayerAndLeavesAnInhibitedPlatform(bool reversed, int free)
    {
        var body = PrepareCombatEscanail(reversed);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = free; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        var player = CreateX3ContactTarget();
        player.Origin = body.Hitbox.Center;
        var last = ArmNotorProbe(player.Origin, 1);
        var first = ArmNotorProbe(player.Origin);
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(first.Index, 0, out _));
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(last.Index, 8, out _));
        StepEscanail(body, 1);
        Assert.Equal(60, body.Health.Floor());
        Assert.Equal(1, first.Hits);
        Assert.Equal(0, last.Hits);
        first.Kill();
        StepEscanail(body, 1);
        Assert.Equal(55, body.Health.Floor());
        Assert.Equal(1, last.Hits);
        Assert.Equal(new[] { 1, 1 }, player.Contacts);
        Assert.Equal(CollisionData.SOLID, body.CollisionData);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
        CompleteSpawns();
        var fragments = engine.Entities.OfType<EscanailShellPiece>().OrderBy(e => e.Index).ToArray();
        Assert.Equal(System.Math.Min(free, 2), fragments.Length);
        for (int i = 0; i < fragments.Length; i++)
        {
            Assert.Equal(16 + i, fragments[i].CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Direction, fragments[i].Direction);
        }
        StepEscanail(body, 118);
        Assert.Equal(new Vector(0, 1), body.Velocity);
        Assert.Equal(1, last.Hits);
        Assert.Equal(2, player.Contacts.Count);
        Assert.False(Assert.IsAssignableFrom<IX3WeaponTarget>(body).ActiveForTargeting);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EscanailCombatCarriesRidersByWholePixelsOnBothTurns(bool reversed)
    {
        var body = PrepareCombatEscanail(reversed);
        body.Hurt(body, 8);
        var player = EscanailRider(body);
        var start = player.Origin;
        var platform = Assert.IsAssignableFrom<IPlayerSolidContactSource>(body);
        StepEscanail(body, 120);
        Assert.Equal(Direction.DOWN, platform.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(start, player.Origin);
        StepEscanail(body, 1);
        Assert.Equal(new Vector(100, 101), body.Origin);
        Assert.Equal(start + (0, 1), player.Origin);
        StepEscanail(body, 120);
        Assert.Equal(start + (0, 1), player.Origin);
        StepEscanail(body, 1);
        Assert.Equal(new Vector(100, 100.75), body.Origin);
        Assert.Equal(start, player.Origin);
        Assert.Empty(player.Contacts);
        player.Origin = (0, 0);
        StepEscanail(body, 1);
        Assert.Equal(Direction.NONE, platform.GetPlayerSolidContact(player).BlockingSides);
    }

    [Theory]
    [InlineData(14, 63, false, 17)]
    [InlineData(23, 63, true, 16)]
    [InlineData(14, 57, false, 2)]
    [InlineData(14, 57, true, 1)]
    [InlineData(4, 63, false, 2)]
    public void EscanailCombatOnlySpecialHitsEnterTheSharedStun(byte column, int hp, bool selected, int ticks)
    {
        var body = PrepareCombatEscanail();
        var player = CreateX3ContactTarget();
        player.Origin = (20, 40);
        if (selected)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
                new DemoGameManager("escanail", new LevelDefinition("test", () => new MemoryStream())));
            engine.RegisterSpecialWeapon(new(BaseEngine.TornadoFangWeaponId, "Tornado Fang", 7168, 256)
                { SourceGame = OriginalGame.X3 }, _ => false);
            Assert.True(engine.TryUnlockWeapon(BaseEngine.TornadoFangWeaponId));
            Assert.True(engine.TrySelectWeapon(BaseEngine.TornadoFangWeaponId));
        }
        body.Health = hp;
        StepEscanail(body, 119);
        var attack = ArmNotorProbe(body.Hitbox.Center, column);
        StepEscanail(body, 1);
        Assert.Equal(1, attack.Hits);
        attack.Kill();
        var position = body.Origin;
        var target = Assert.IsAssignableFrom<IX3WeaponTarget>(body);
        Assert.False(target.ActiveForTargeting);
        StepEscanail(body, ticks);
        Assert.Equal(position, body.Origin);
        Assert.True(target.ActiveForTargeting);
        var blocked = ArmNotorProbe(body.Hitbox.Center);
        StepEscanail(body, 1);
        Assert.Equal(position + (0, 1), body.Origin);
        Assert.Equal(1, blocked.Hits);
        Assert.Equal(hp - (column == 4 ? 18 : column == 14 ? 2 : 6) - (hp == 63 && column != 4 ? 3 : 0), body.Health.Floor());
    }

    [Fact]
    public void EscanailCombatDrillTransitionPreservesSupportAndReopensReflection()
    {
        var body = PrepareCombatEscanail();
        body.Health = 57;
        var player = EscanailRider(body);
        var drill = ArmNotorProbe(body.Hitbox.Center, 14);
        StepEscanail(body, 1);
        Assert.Equal(55, body.Health.Floor());
        drill.Kill();
        player.Origin = body.Hitbox.Center + (0.25, -4.25 - (player.Hitbox.Bottom - player.Origin.Y));
        var start = player.Origin;
        var reflections = new List<TrackProbe>();
        var wave = ArmTrackProbe(reflections, body.Hitbox.Center, 4);
        var platform = Assert.IsAssignableFrom<IPlayerSolidContactSource>(body);
        for (int i = 0; i < 2; i++)
        {
            StepEscanail(body, 1);
            Assert.Equal(Direction.DOWN, platform.GetPlayerSolidContact(player).BlockingSides);
            Assert.Equal(start, player.Origin);
            Assert.Empty(reflections);
        }
        StepEscanail(body, 1);
        Assert.Same(wave, Assert.Single(reflections));
        Assert.Equal(OriginalGame.X3, wave.ReflectionSoundGame);
        Assert.Equal(55, body.Health.Floor());
    }

    [Fact]
    public void EscanailCombatColumnEightUsesReceiverTwoRatherThanTheLinkedResponseOfReceiverThree()
    {
        var body = PrepareCombatEscanail();
        CreateX3ContactTarget().Origin = (20, 20);
        var linked = ArmNotorProbe(body.Hitbox.Center, 8);
        StepEscanail(body, 1);
        Assert.Equal(1, linked.Hits);
        // $06:E4A5 + $00B8 = $06:E55D. The next row has 82 at this column.
        Assert.Equal(61, body.Health.Floor());
        Assert.Equal(CollisionData.NONE, body.CollisionData);
    }

    [Theory]
    [InlineData(-65, false, false)]
    [InlineData(-64, true, false)]
    [InlineData(-32, true, true)]
    [InlineData(287, true, true)]
    [InlineData(288, true, false)]
    [InlineData(319, true, false)]
    [InlineData(320, false, false)]
    public void EscanailCombatUsesDistinctSubmissionAndLifetimeWindows(int x, bool active, bool drawn)
    {
        var body = PrepareCombatEscanail();
        body.Origin = engine.WorldCameraLeftTop + (x, 100);
        body.KillOnOffscreen = true;
        var player = CreateX3ContactTarget();
        player.Origin = body.Hitbox.Center;
        var attack = ArmNotorProbe(body.Hitbox.Center, 37);
        int calls = 0;
        engine.RNG.Advanced += (_, _) => calls++;
        StepEscanail(body, 1);
        Assert.Equal(drawn, body.Visible);
        Assert.Equal(drawn ? 1 : 0, attack.Hits);
        Assert.Equal(drawn ? 1 : 0, player.Contacts.Count);
        Assert.False(body.MarkedToRemove);
        StepEscanail(body, 1);
        Assert.Equal(!active || drawn, body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<EscanailShellPiece>());
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(0, calls);
    }

    private Escanail CreateEscanail(ushort variant = 0)
    {
        var data = Prepare(typeof(Escanail));
        var piece = typeof(EscanailShellPiece);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[piece.AssemblyQualifiedName!] = new(piece) { Called = true };
        var body = (Escanail) ContentEnemyRegistration.Create(engine, data, variant, (100, 100));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        // $05:B7BE returns after initialization, before the first of the 120 patrol ticks.
        StepEscanail(body, 1);
        Assert.False(body.Visible);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        return body;
    }

    private static void StepEscanail(Escanail body, int count)
    {
        for (int i = 0; i < count; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
    }

    [Theory]
    [InlineData(0x00, Direction.LEFT, -1)]
    [InlineData(0x0F, Direction.LEFT, -1)]
    [InlineData(0x40, Direction.RIGHT, 1)]
    public void EscanailMirrorsTheWallAndPlatformOnlyOnce(ushort variant, Direction direction, int side)
    {
        var body = CreateEscanail(variant);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(direction, body.Direction);
        Assert.Equal(body.Origin + (12 * side, -1), body.Hitbox.Center);
        Assert.Equal(body.Hitbox, body.CollisionBox);

        body.Hurt(body, 8);
        Assert.Equal(body.Origin + (16 * side, 0), body.Hitbox.Center);
        Assert.Equal(body.Hitbox, body.CollisionBox);
        Assert.Equal(CollisionData.SOLID, body.CollisionData);
        Assert.Equal(0, body.ContactDamage.Floor());
        StepEscanail(body, 1);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(1, 62, false)]
    [InlineData(7, 56, false)]
    [InlineData(8, 55, true)]
    [InlineData(9, 54, true)]
    public void EscanailUsesTheTaggedHpBoundaryAndEmitsBothShellPiecesOnce(int damage, int remaining, bool detached)
    {
        var body = CreateEscanail(0x40);
        body.Hurt(body, damage);
        Assert.Equal(remaining, body.Health.Floor());
        Assert.Equal(detached ? CollisionData.SOLID : CollisionData.NONE, body.CollisionData);
        Assert.Equal(detached ? 0 : 1, body.ContactDamage.Floor());
        var pieces = engine.Entities.OfType<EscanailShellPiece>().ToArray();
        if (!detached)
        {
            Assert.Empty(pieces);
            return;
        }

        Assert.Equal(2, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.CreateResources();
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(body.Origin, piece.Origin);
            Assert.Equal(Direction.RIGHT, piece.Direction);
            Assert.Equal(new Vector(-2, -3), piece.Velocity); // Seed 1 selects entry zero in both tables.
            Assert.False(piece.Visible);
        }
        Assert.Equal(new[] { 16, 17 }, pieces.Select(piece => piece.CurrentAnimation.CurrentFrame).Order().ToArray());
        body.Hurt(body, 1);
        Assert.Equal(2, engine.Entities.OfType<EscanailShellPiece>().Count());
    }

    public sealed class EscanailAttack : Sprite, INativeWeaponAttack
    {
        public byte NativeWeaponIndex { get; set; }
        public OriginalGame WeaponGame => OriginalGame.X3;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void EscanailUsesReceiverTwoBeforeShellLossAndReceiverOneAfterwards()
    {
        var body = CreateEscanail();
        var attack = engine.Entities.Create<EscanailAttack>().Target;
        attack.Spawn();
        attack.NotifySpawn();
        attack.PostSpawn();
        attack.Hurt(body, 1);
        Assert.Equal(60, body.Health.Floor());
        Assert.Equal(CollisionData.NONE, body.CollisionData);
        attack.NativeWeaponIndex = 1;
        // $04:CF77 branches directly to $CF9F for the ordinary buster.
        StepEscanail(body, 1);
        attack.Hurt(body, 1);
        Assert.Equal(55, body.Health.Floor());
        Assert.Equal(CollisionData.SOLID, body.CollisionData);
        StepEscanail(body, 2);
        attack.Hurt(body, 1);
        Assert.Equal(55, body.Health.Floor());
        Assert.Equal(2, engine.Entities.OfType<EscanailShellPiece>().Count());
    }

    [Fact]
    public void EscanailStoresNewVelocityOnTheTurnAndMovesOnTheFollowingUpdate()
    {
        var body = CreateEscanail();
        var start = body.Origin;
        StepEscanail(body, 119);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepEscanail(body, 1);
        Assert.Equal(start, body.Origin);
        Assert.Equal(new Vector(0, 1), body.Velocity);
        StepEscanail(body, 1); // The missing support terminates descent.
        Assert.Equal(start + (0, 1), body.Origin);
        StepEscanail(body, 119);
        Assert.Equal(start + (0, 1), body.Origin);
        Assert.Equal(new Vector(0, 1), body.Velocity);
        StepEscanail(body, 1);
        Assert.Equal(new Vector(0, -0.25), body.Velocity);
        Assert.Equal(start + (0, 1), body.Origin);
        StepEscanail(body, 1);
        Assert.Equal(start + (0, 0.75), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }
}
