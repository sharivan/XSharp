using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Vector IceUpperMarker = new(2512, 896);
    private static readonly Vector IceLowerMarker = new(2416, 1152);

    private IceBlock SpawnIce(ushort selector, Vector anchor)
    {
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x40, engine, selector, anchor, out var placed));
        var block = Assert.IsType<IceBlock>(placed);
        block.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        Assert.True(block.Spawning);
        engine.CompleteGameplaySpawns();
        return block;
    }

    private IceBlock EnterIce(ushort selector = 10)
    {
        PrepareReinforcedBlocks(0x40);
        X2EncounterTerrain("06", new Box(2400, 880, 160, 352));
        Target().Origin = (2490, 951);
        return SpawnIce(selector, IceUpperMarker);
    }

    private RabbitRideArmor ReinforcedArmor(Vector point)
    {
        PrepareRabbitSprites();
        var result = engine.Entities.Create<RabbitRideArmor>(new { Origin = point }).Target;
        result.Spawn();
        engine.CompleteGameplaySpawns();
        return result;
    }

    [Fact]
    public void IceBlockUsesTheLogicalStackAndReflectsBothWheelsWithoutMovingThePlayer()
    {
        var ice = EnterIce();
        Assert.Equal(new Vector(2512, 960), ice.Origin);
        Assert.Equal(IceUpperMarker, ice.ProximitySpawnOrigin);
        var player = engine.Player;
        var start = player.Origin;
        var probe = TestReinforcedAttack(0x0A);
        foreach (var id in new byte[] { 0x0A, 0x13, 0x0E, 0x17, 0x03, 0x1D })
        {
            StepCrystalRoom(ice);
            Assert.True(ice.AcceptShots);
            Assert.False(ice.Visible);
            Assert.Equal(IcePhase.Supported, ice.Phase);
            probe.NativeWeaponIndex = id;
            probe.Origin = ice.PixelOrigin;
            probe.Hit(ice);
            Assert.Equal(8, ice.Health.Floor());
            Assert.Equal(start, player.Origin);
            Assert.Equal(32, player.Health.Floor());
            CrystalMap((2496, 928), 8);
            CrystalMap((2512, 976), 11);
        }
        Assert.Equal(6, probe.Reflections);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
    }

    [Fact]
    public void IceBlockRejectsTheActualPurpleCoreAtTheWallWithoutCreatingAnotherSolid()
    {
        var ice = EnterIce();
        StepCrystalRoom(ice);
        var player = engine.Player;
        var before = player.Origin;
        PrepareFacingSprite<X2PurpleBuster>("X Weapons", BusterProfile.X2.Sequence("ArmCore"), 4);
        var shot = engine.Entities.Create<X2PurpleBuster>(new
        {
            Origin = new Vector(2496, 951),
            PlayerOwner = player,
            InitialDirection = Direction.RIGHT
        }).Target;
        shot.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.True(shot.CanHit(ice));
        StepCrystalRoom(ice);
        Assert.Equal(1, shot.OriginalState.DamageFlags);
        Assert.Equal(0, shot.Damage.Floor());
        Assert.Equal(8, ice.Health.Floor());
        Assert.Equal(before, player.Origin);
        Assert.False(ice.IsWorldGeometry);
        Assert.False(ice.CheckCollisionWithSolidSprites);
        CrystalMap((2496, 944), 10);
    }

    [Fact]
    public void IceBlockChangesAllEightCellsAtEachDepletionAndRetainsTheSentinel()
    {
        var ice = EnterIce();
        var probe = TestReinforcedAttack(0x24);
        StepCrystalRoom(ice);
        probe.Hit(ice);
        Assert.Equal(1, ice.Health.Floor());
        probe.NativeWeaponIndex = 0x23;
        probe.Hit(ice);
        Assert.Equal(1, ice.Health.Floor());
        StepCrystalRoom(ice);
        probe.Hit(ice);
        Assert.Equal(8, ice.Health.Floor());
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.Equal(1, dispatcher.Ice.Damage[10]);
        for (int row = 0; row < 4; row++)
        for (int col = 0; col < 2; col++)
            CrystalMap((2496 + col * 16, 928 + row * 16), 12 + 2 * (row & 1) + col);
        CrystalMap((2496, 992), 8);
        engine.CompleteGameplaySpawns();
        var pieces = engine.Entities.OfType<X2EnemyDebris>().ToArray();
        Assert.Equal(new byte[] { 0xF1, 0xF0, 0xEF, 0xF1, 0xF0, 0xEF }, pieces.Select(p => p.FragmentSubtype));
        for (int i = 0; i < 6; i++)
        {
            Assert.Equal(ice.PixelOrigin + (0, i < 3 ? 16 : -16), pieces[i].Origin);
            Assert.Equal(4 - i % 3, pieces[i].CurrentAnimation.CurrentFrame);
        }
        StepCrystalRoom(ice);
        probe.NativeWeaponIndex = 4;
        probe.Hit(ice);
        Assert.Equal(255, dispatcher.Ice.Damage[10]);
        Assert.Equal(IcePhase.Destroy, ice.Phase);
        Assert.False(ice.MarkedToRemove);
        for (int row = 0; row < 4; row++)
        for (int col = 0; col < 2; col++)
            CrystalMap((2496 + col * 16, 928 + row * 16), 16);
        StepCrystalRoom(ice);
        Assert.True(ice.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        var alternate = SpawnIce(10, IceLowerMarker);
        Assert.True(alternate.MarkedToRemove);
        CrystalMap((2496, 928), 16);
    }

    [Fact]
    public void IceBlockReleasesAtTheMarkerBoundaryAndReloadsDamageThroughTheOtherMarker()
    {
        var ice = EnterIce();
        StepCrystalRoom(ice);
        TestReinforcedAttack(4).Hit(ice);
        var duplicate = SpawnIce(10, IceLowerMarker);
        Assert.True(duplicate.MarkedToRemove);
        engine.Player.Origin = (2512 - 255, 896 + 255);
        StepCrystalRoom(ice);
        Assert.Equal(IcePhase.Supported, ice.Phase);
        engine.Player.Origin += (0, 1);
        StepCrystalRoom(ice);
        Assert.Equal(IcePhase.Release, ice.Phase);
        StepCrystalRoom(ice);
        Assert.True(ice.MarkedToRemove);
        CrystalMap((2496, 928), 12);
        var replacement = SpawnIce(10, IceLowerMarker);
        Assert.False(replacement.MarkedToRemove);
        Assert.Equal(new Vector(2512, 960), replacement.PixelOrigin);
        Assert.Equal(8, replacement.Health.Floor());
        CrystalMap((2496, 928), 12);
    }

    private void RemoveIceSupport()
    {
        var empty = engine.ResolveLevelMap("ForegroundTilemap", 16);
        for (int y = 992; y < 1056; y += 16)
        for (int x = 2496; x <= 2512; x += 16)
            engine.World.ForegroundLayout.SetMapLocal(new Vector(x, y) + Consts.WORLD_OFFSET, empty);
    }

    [Fact]
    public void IceBlockLosesSupportFallsAndPersistsItsNewHeightOnlyOnLanding()
    {
        var ice = EnterIce();
        StepCrystalRoom(ice);
        RemoveIceSupport();
        StepCrystalRoom(ice);
        Assert.Equal(IcePhase.Falling, ice.Phase);
        Assert.True(ice.Visible);
        Assert.Equal(0, ice.CurrentAnimation.CurrentFrame);
        var memory = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).Ice;
        Assert.Equal(0, memory.Damage[10]);
        Assert.Equal(960, memory.Heights[10]);
        CrystalMap((2496, 928), 16);
        StepCrystalRoom(ice, 15);
        Assert.Equal(new Vector(0, 4), ice.Velocity);
        var prior = ice.Origin;
        StepCrystalRoom(ice);
        Assert.Equal(prior + (0, 4.25), ice.Origin);
        Assert.Equal(new Vector(0, 4), ice.Velocity);
        TestReinforcedAttack(4).Hit(ice);
        Assert.Equal(1, memory.Damage[10]);
        Assert.Equal(960, memory.Heights[10]);
        CrystalMap((2496, 992), 16);
        for (int i = 0; i < 30 && ice.Phase == IcePhase.Falling; i++) StepCrystalRoom(ice);
        Assert.Equal(IcePhase.Supported, ice.Phase);
        Assert.Equal(1023, memory.Heights[10]);
        Assert.Equal(1, ice.CurrentAnimation.CurrentFrame);
        CrystalMap((2496, 992), 12);
        CrystalMap((2512, 1040), 15);
        StepCrystalRoom(ice);
        Assert.False(ice.Visible);
        Assert.Equal(Vector.NULL_VECTOR, ice.Velocity);
        ice.Kill();
        Assert.Equal(new Vector(2512, 1023), SpawnIce(10, IceLowerMarker).PixelOrigin);
    }

    [Fact]
    public void IceBlockFallingIntoTheRabbitUsesBodyContactEvenWhenFragmentsCannotSpawn()
    {
        var ice = EnterIce();
        var armor = ReinforcedArmor(new Vector(2512, 960));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(i + 700, out _));
        StepCrystalRoom(ice);
        Assert.Equal(8, ice.Health.Floor());
        var state = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).Ice;
        Assert.Equal(0, state.Damage[10]);
        RemoveIceSupport();
        StepCrystalRoom(ice, 2);
        Assert.Equal(1, state.Damage[10]);
        Assert.Equal(1, ice.CurrentAnimation.CurrentFrame);
        StepCrystalRoom(ice);
        Assert.Equal(IcePhase.Destroy, ice.Phase);
        Assert.Equal(255, state.Damage[10]);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        Assert.Equal(32, armor.Health.Floor());
    }
}
