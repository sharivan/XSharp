using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3HornetCrateEventsUseASolidDestructibleEnemy()
    {
        engine.Content.RegisterModule(new X3EnemiesModule());
        var crate = engine.Content.GetDefaultActorType(OriginalGame.X3, 0x4B);
        Assert.NotNull(crate);
        Assert.True(typeof(Enemy).IsAssignableFrom(crate));
        Assert.True(typeof(IPlayerSolidContactSource).IsAssignableFrom(crate));
    }

    private void SetUpHornetCrates(bool ground = false)
    {
        if (ground) Floor();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        PrepareFacingSprite<HornetCrate>(CarryArm.Deck, "Original", 7);
        PrepareVictoroidEffects();
    }

    private HornetCrate StartCrate(byte type, Vector position)
    {
        var actor = engine.Entities.Create<HornetCrate>(new { Origin = position, Subtype = type }).Target;
        actor.Spawn();
        CompleteSpawns();
        TickCrate(actor);
        CompleteSpawns();
        return actor;
    }

    private static void TickCrate(HornetCrate actor, int count = 1)
    {
        while (count-- > 0)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(1, 6)]
    [InlineData(2, 5)]
    [InlineData(4, 5)]
    public void HornetCrateChildrenHaveNoSeparateWeaponReceiver(int id, int count)
    {
        SetUpHornetCrates();
        var root = StartCrate((byte)id, (128, 216));
        var crates = engine.Entities.OfType<HornetCrate>().OrderByDescending(c => c.Origin.Y.Floor()).ToArray();
        Assert.Equal(count, crates.Length);
        Assert.Same(root, crates[0]);
        Assert.False(root.Visible);
        for (int i = 0; i < count; i++)
        {
            var box = crates[i];
            TickCrate(box);
            Assert.True(box.Visible);
            Assert.Equal(new Vector(128, 216 - 48 * i), box.Origin);
            Assert.Equal(Vector.NULL_VECTOR, box.Velocity);
            Assert.Equal("CarryArmDeck", box.SpriteSheetName);
            Assert.Equal(2, box.CurrentAnimation.CurrentFrame);
            Assert.Equal(0, box.Layer);
            Assert.Equal<byte?>(2, box.OriginalObjectPriority);
            Assert.Equal<byte?>(6, box.OriginalObjectPalette);
            Assert.Equal(8, box.Health.Floor());
            Assert.Equal((FixedSingle)(i == 0 ? 448 : 40), box.Hitbox.Height);
            Assert.Equal((FixedSingle)(i == 0 ? 48 : 36), box.Hitbox.Width);
            Assert.Equal(i == 0, box.AcceptShots);
        }
        var shot = engine.Entities.Create<EscanailAttack>().Target;
        shot.Spawn();
        CompleteSpawns();
        shot.Hurt(crates[1], 1);
        Assert.Equal((FixedSingle)8, crates[1].Health);
        foreach (var hp in new[] { 5, 2, 0 })
        {
            shot.Hurt(root, 1);
            Assert.Equal((FixedSingle)hp, root.Health);
        }
        Assert.False(root.MarkedToRemove);
        Assert.False(root.AcceptShots);
        for (int pass = 1; pass <= 6; pass++)
        {
            foreach (var box in crates) TickCrate(box);
            Assert.Equal(pass, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
            Assert.Equal((FixedSingle)448, root.Hitbox.Height);
        }
        foreach (var box in crates) TickCrate(box);
        Assert.Equal((FixedSingle)40, root.Hitbox.Height);
        TickCrate(root);
        Assert.Equal(8, root.Health.Floor());
        Assert.Equal(engine.WorldCameraLeftTop.Y - 24, root.Origin.Y);
        foreach (var child in crates.Skip(1))
        {
            TickCrate(child, 7);
            Assert.False(child.MarkedToRemove);
            TickCrate(child);
            Assert.True(child.MarkedToRemove);
        }
        Assert.False(root.MarkedToRemove);
    }

    [Fact]
    public void HornetCrateWallStopsThePlayerWithoutDealingContactDamage()
    {
        SetUpHornetCrates();
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        var root = StartCrate(2, (160, 168));
        player.Origin = (132.25, 173);
        TickCrate(root);
        Assert.Equal(new Vector(130.25, 173), player.Origin);
        Assert.Equal(new PlayerSolidContact(Direction.RIGHT, Direction.RIGHT), root.GetPlayerSolidContact(player));
        player.Origin = (188.25, 36);
        TickCrate(root);
        Assert.Equal(new Vector(190.25, 36), player.Origin);
        Assert.Equal(new PlayerSolidContact(Direction.LEFT, Direction.LEFT), root.GetPlayerSolidContact(player));
        Assert.Empty(player.Contacts);
    }

    [Fact]
    public void HornetCrateDropReusesItsSlotAndKeepsTheFractionBelowThePit()
    {
        SetUpHornetCrates();
        var root = StartCrate(1, (128, 216));
        int top = engine.WorldCameraLeftTop.Y.Floor();
        root.Break();
        TickCrate(root, 8);
        TickCrate(root, 30);
        Assert.Equal(new Vector(128, top - 24), root.Origin);
        Assert.Equal(Vector.NULL_VECTOR, root.Velocity);
        for (int n = 1; n <= 46; n++)
        {
            TickCrate(root);
            Assert.Equal(new Vector(128, top - 24 + n * (n + 1) / 8.0), root.Origin);
            Assert.Equal(new Vector(0, n / 4.0), root.Velocity);
        }
        TickCrate(root);
        Assert.Equal(new Vector(128, top - 27.75), root.Origin);
        Assert.Equal(Vector.NULL_VECTOR, root.Velocity);
        TickCrate(root, 60);
        Assert.Equal(new Vector(128, top - 27.75), root.Origin);
        TickCrate(root);
        Assert.Equal(new Vector(128, top - 27.5), root.Origin);
        Assert.Equal(new Vector(0, 0.25), root.Velocity);
        root.Break();
        TickCrate(root, 7);
        Assert.Equal(new Vector(128, top - 27.5), root.Origin);
        Assert.True(root.AcceptShots);
        Assert.Equal((FixedSingle)8, root.Health);
    }

    [Fact]
    public void HornetCrateReleaseSurvivesReentryUntilTheResetMarker()
    {
        SetUpHornetCrates();
        var initial = StartCrate(1, (128, 216));
        initial.Break();
        TickCrate(initial, 8);
        initial.Origin = (-33, engine.WorldCameraLeftTop.Y - 24);
        TickCrate(initial, 2);
        Assert.True(initial.MarkedToRemove);
        Assert.True(initial.KilledOnOffscreen);
        int previous = engine.Entities.OfType<HornetCrate>().Count();
        var second = StartCrate(2, (224, 168));
        Assert.Equal((FixedSingle)448, second.Hitbox.Height);
        var returning = StartCrate(1, (128, 216));
        Assert.Equal((FixedSingle)40, returning.Hitbox.Height);
        Assert.Equal((FixedSingle)8, returning.Health);
        Assert.Equal(previous + 6, engine.Entities.OfType<HornetCrate>().Count());
        var marker = StartCrate(128, (24, 168));
        Assert.True(marker.MarkedToRemove);
        Assert.False(marker.Visible);
        var reset = StartCrate(1, (128, 216));
        Assert.Equal((FixedSingle)448, reset.Hitbox.Height);
        Assert.Single(engine.Entities.OfType<HornetCrate.ReleasedColumns>());
    }

    [Fact]
    public void HornetCrateRespectsAvailableEnemySlotsAndTheirFractions()
    {
        SetUpHornetCrates();
        EnableX3ProjectileSlots();
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        for (int i = 0; i < 15; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        pool.Release(2007, (0.25, 0.75));
        pool.Release(2009, (0.75, 0.25));
        var root = StartCrate(1, (128, 216));
        var linked = engine.Entities.OfType<HornetCrate>().Where(c => c != root)
            .OrderBy(c => c.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, linked.Length);
        Assert.Equal(new Vector(128.25, 168.75), linked[0].Origin);
        Assert.Equal(new Vector(128.75, 120.25), linked[1].Origin);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(new Vector(128, 216), root.Origin);
    }

    [Fact]
    public void HornetCrateLandingUsesTheWiderTerrainBoxBeforeItsNextCycle()
    {
        SetUpHornetCrates(ground: true);
        var type = typeof(X3MovieShake);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var root = StartCrate(2, (128, 168));
        root.Break();
        TickCrate(root, 8 + 30);
        Assert.True(root.AcceptShots);
        for (int i = 0; i < 48 && root.AcceptShots; i++) TickCrate(root);
        Assert.False(root.AcceptShots);
        Assert.Equal(167, root.Origin.Y.Floor());
        Assert.Single(engine.Entities.OfType<X3MovieShake>());
        TickCrate(root, 6);
        Assert.False(root.AcceptShots);
        TickCrate(root);
        Assert.True(root.AcceptShots);
        Assert.Equal(engine.WorldCameraLeftTop.Y.Floor() - 28, root.Origin.Y.Floor());
    }

    [Fact]
    public void HornetCrateOrdersTheGunnersOnBothSidesInTheSameQueue()
    {
        PrepareTerrainGroup(true, 0);
        // $D18 and $D98 flank $D58. When one dies, a later creation
        // can own a smaller address than a crate already on screen.
        var early = new HeadGunner { CameraEventSlotAddress = 0x0D18 };
        var mid = new HornetCrate { CameraEventSlotAddress = 0x0D58 };
        var late = new HeadGunnerCustomer { CameraEventSlotAddress = 0x0D98 };
        var next = new HornetCrate { CameraEventSlotAddress = 0x0DD8 };
        foreach (var actor in new Sprite[] { early, mid, late, next })
        {
            Assert.Equal<byte?>(6, actor.ReleasedQueue);
            Assert.Equal<byte?>(2, actor.OriginalObjectPriority);
        }
        Assert.Equal(0, mid.GetSpawnPriority([early]));
        Assert.Equal(-1, mid.GetSpawnPriority([late]));
        Assert.Equal(1, mid.GetSpawnPriority([late, early]));
        Assert.Equal(0, next.GetSpawnPriority([late, mid, early]));
        Assert.Equal(-1, early.GetSpawnPriority([next, late, mid]));
    }

    [Fact]
    public void HornetCratePlacementActivatesOnceFromTheCameraBand()
    {
        PrepareTerrainGroup(true, 0);
        SetUpHornetCrates();
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x4B, engine, 1, (168, 216), out var entity));
        var crate = Assert.IsType<HornetCrate>(entity);
        Assert.Equal(1, crate.Subtype);
        Assert.True(crate.SpawnOnCameraColumn);
        Assert.False(crate.Alive);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(crate.Alive);
        TickCrate(crate);
        engine.CompleteGameplaySpawns();
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        var column = engine.Entities.OfType<HornetCrate>().ToArray();
        Assert.Equal(6, column.Length);
        Assert.Single(column, box => box.SpawnOnCameraColumn);
        Assert.All(column, box => Assert.True(box.Alive));
        Assert.Equal(Enumerable.Range(0, 6).Select(i => 0xD18 + 64 * i),
            column.Select(box => (int)box.CameraEventSlotAddress).Order());
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(-30, Keys.RIGHT)]
    [InlineData(30, Keys.LEFT)]
    public void HornetCrateSupportsSlidingAndKickingOffBothSides(int dx, Keys toward)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        var player = SolidPlayer();
        Set("player", (EntityReference<Player>)player);
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", hidden)!.GetValue(engine)!;
        actions[typeof(HornetCrate).AssemblyQualifiedName!] = new(typeof(HornetCrate)) { Called = true };
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", hidden)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", hidden)!.GetValue(engine)!;
        names[CarryArm.Deck] = sheets.Count;
        var sheet = new Sheet();
        var poses = sheet.AddFrameSquence("Original");
        for (int i = 0; i <= 2; i++) poses.AddFrame(new Box(0, 0, 48, 48), new Box(-24, -24, 48, 48));
        sheets.Add(sheet);
        var root = engine.Entities.Create<HornetCrate>(new { Origin = new Vector(256 - dx, 304), Subtype = (byte)4 }).Target;
        root.Spawn();
        root.NotifySpawn();
        root.PostSpawn();
        VisitClimbable(root);
        VisitClimbable(root);
        player.RefreshSolidContacts();
        for (int i = 0; i < 2; i++)
        {
            player.Tick(toward);
            Assert.True(player.WallSliding);
            VisitClimbable(root);
        }
        player.Tick(toward | Keys.JUMP);
        Assert.True(player.WallJumping);
        for (int i = 0; i < 8; i++) player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y < 0);
        Assert.True(dx < 0 ? player.Velocity.X < 0 : player.Velocity.X > 0);
    }
}
