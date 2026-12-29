using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2WeatherOrb PlaceWeatherOrb(int index, bool limited = true, bool packaged = false)
    {
        PrepareReinforcedBlocks(0x20, true);
        engine.UseOriginalObjectSlots = limited;
        if (!packaged) PrepareFacingSprite<X2WeatherOrb>(X2WeatherOrb.SheetName, "Original", 7);
        foreach (var type in new[] { typeof(X2WeatherHelper), typeof(X2StormTransfer) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var package = X2EncounterTerrain("02", new Box(576, 736, 296, 224));
        var placements = package.Entries["events/native.json"].EnumerateArray().Where(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x20).ToArray();
        Assert.Equal(4, placements.Length);
        var marker = placements[index];
        Vector point = (marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        Assert.Equal(0, marker.GetProperty("subtype").GetInt32());
        engine.Camera.SetOrigin(point, false);
        Target().Origin = point + (-25, 6);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x20, engine, 0, point, out var sprite));
        var body = Assert.IsType<X2WeatherOrb>(sprite);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        engine.CompleteGameplaySpawns();
        StepCrystalRoom(body);
        Assert.True(body.Visible);
        Assert.Equal(64, body.Health.Floor());
        Assert.Equal(15, body.Remaining);
        Assert.Equal(0, body.Pose);
        return body;
    }

    [Theory]
    [InlineData(0, 720, 848)]
    [InlineData(1, 1456, 864)]
    [InlineData(2, 3136, 336)]
    [InlineData(3, 4304, 336)]
    public void X2WeatherOrbSharesTheNativeCameraBankAndTheCrystalResponse(int index, int x, int y)
    {
        var orb = PlaceWeatherOrb(index);
        Assert.Equal(new Vector(x, y), orb.Origin);
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x20, engine, 1, orb.Origin, out _));
        Assert.True(orb.CanBeCrystallized);
        TestReinforcedAttack(7).Hit(orb);
        Assert.Equal(63, orb.Health.Floor());
        Assert.Equal(60, orb.Feedback);
        Assert.Equal(3, orb.Indication);
    }

    [Theory]
    [InlineData(0x07, 1, 10, 3)]
    [InlineData(0x10, 3, 10, 3)]
    [InlineData(0x08, 2, 8, 4)]
    [InlineData(0x11, 5, 8, 4)]
    [InlineData(0x0C, 20, 0, 2)]
    [InlineData(0x15, 5, 0, 2)]
    [InlineData(0x0E, 5, 2, 1)]
    [InlineData(0x17, 1, 2, 1)]
    [InlineData(0x04, 48, null, 0)]
    [InlineData(0x1A, 32, null, 0)]
    [InlineData(0x23, 1, null, 0)]
    public void X2WeatherOrbUsesDamageAndFeedbackIndependently(byte column, int damage, int? command, int indication)
    {
        var orb = PlaceWeatherOrb(0);
        Assert.Equal(command, (int?)X2WeatherOrb.Climate(column));
        Assert.Equal(damage, X2WeatherOrb.Responses[column]);
        TestReinforcedAttack(column).Hit(orb);
        TestReinforcedAttack(7).Hit(orb);
        Assert.Equal(64 - damage, orb.Health.Floor());
        Assert.Equal(damage > 32 ? 1 : 0, orb.Pose);
        Assert.Equal(indication, orb.Indication);
        Assert.Equal(command.HasValue ? 60 : 0, orb.Feedback);
        StepCrystalRoom(orb, 60);
        Assert.Equal(0, orb.Feedback);
        Assert.Equal(indication, orb.Indication);
        StepCrystalRoom(orb);
        Assert.Equal(0, orb.Indication);
    }

    [Fact]
    public void X2WeatherOrbIsSolidBeforeTheWeaponScanAndSpendsOneVisitBeforeBreaking()
    {
        var orb = PlaceWeatherOrb(0);
        var player = engine.Player;
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (720, 822);
        player.Origin = (720, 824);
        StepCrystalRoom(orb);
        Assert.Equal(new Vector(720, 822), player.Origin);
        Assert.Equal(Direction.DOWN, orb.GetPlayerSolidContact(player).BlockingSides);
        player.Origin = (720, 826);
        player.Origin = (720, 828);
        StepCrystalRoom(orb);
        Assert.Equal(new Vector(714, 828), player.Origin);
        Assert.Equal(Direction.RIGHT, orb.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(32, player.Health.Floor());
        TestReinforcedAttack(4).Hit(orb);
        StepCrystalRoom(orb);
        TestReinforcedAttack(12).Hit(orb);
        Assert.True(orb.Spent);
        Assert.Equal(1, orb.Pose);
        Assert.Equal(Direction.NONE, orb.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(60, orb.Feedback);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        StepCrystalRoom(orb);
        Assert.Equal(4, orb.Pose);
        Assert.Equal(16, orb.Remaining);
        var debris = engine.Entities.OfType<X2EnemyDebris>().OrderBy(e => e.NativeSlotAddress).ToArray();
        Assert.Equal(10, debris.Length);
        for (int i = 0; i < debris.Length; i++)
        {
            Assert.Equal(i < 5 ? 0xB6 : 0xB7, debris[i].FragmentSubtype);
            Assert.Equal(i < 5 ? 5 : 6, debris[i].CurrentAnimation.CurrentFrame);
        }
        StepCrystalRoom(orb, 2);
        Assert.Equal(10, engine.Entities.OfType<X2EnemyDebris>().Count());
        Assert.Equal(16, orb.Remaining);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WeatherOrbRestoresOnlyLiveMarkersAfterLeavingTheOuterWindow(bool lethal)
    {
        var orb = PlaceWeatherOrb(0);
        if (lethal) TestReinforcedAttack(0x25).Hit(orb);
        engine.Camera.LeftTop = (752, 736);
        StepCrystalRoom(orb);
        Assert.True(orb.Visible);
        engine.Camera.LeftTop = (753, 736);
        StepCrystalRoom(orb);
        Assert.False(orb.Visible || orb.MarkedToRemove);
        engine.Camera.LeftTop = (784, 736);
        StepCrystalRoom(orb);
        Assert.False(orb.MarkedToRemove);
        engine.Camera.LeftTop = (785, 736);
        StepCrystalRoom(orb);
        Assert.True(orb.MarkedToRemove);
        FinishRemoval(orb);
        engine.Camera.SetOrigin(orb.Origin, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.Equal(!lethal, orb.Alive);
        if (!lethal) Assert.Equal(64, orb.Health.Floor());
    }

    [Theory]
    [InlineData(false, 127, 3, -128)]
    [InlineData(false, 128, 6, -128)]
    [InlineData(true, 127, 6, 0)]
    public void X2WeatherOrbChangesMovementOnlyOnTheProjectileVisitAfterStormEntry(
        bool full, int fraction, int region, int displacement)
    {
        var orb = PlaceWeatherOrb(0);
        var type = typeof(WeatherSelectionController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var owner = engine.Entities.Create<WeatherSelectionController>().Target;
        owner.Spawn();
        engine.CompleteGameplaySpawns();
        var player = engine.Player;
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        if (full)
        {
            for (int slot = 0; slot < 8; slot++)
                Assert.True(((IX2ProjectileSlotSource)dispatcher).ReserveProjectile(TestReinforcedAttack(7), out _));
        }
        owner.AlignLogicClock(0);
        static void Visit(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        for (int t = 0; t <= 223; t++)
        {
            if (t != 0)
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            if (t == 2) TestReinforcedAttack(8).Hit(orb);
            if (t == 223)
            {
                player.Origin = (577 + FixedSingle.FromSubpixels(fraction), 854);
                player.Velocity = (0, FixedSingle.FromSubpixels(-1));
            }
            if (t > 0 && !full) Visit(Assert.Single(engine.Entities.OfType<X2WeatherHelper>()));
            Visit(owner);
            engine.CompleteGameplaySpawns();
            Assert.Equal((byte)(t < 21 ? 1 : t < 138 ? 0 : t < 222 ? 1 : 3), owner.AppliedWeather);
            Assert.Equal(t >= 222, owner.MovesAir);
        }
        Assert.Equal(577 + FixedSingle.FromSubpixels(fraction + displacement), player.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(-1), player.Velocity.Y);
        Assert.Equal(region, owner.Region);
        Assert.Single(engine.Entities.OfType<X2StormTransfer>());
        Assert.Equal(full ? 0 : 1, engine.Entities.OfType<X2WeatherHelper>().Count());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WeatherOrbBuildsTheOriginalReceiverAndIndicationSheets(bool mounted)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        var orb = PlaceWeatherOrb(0, packaged: true);
        Assert.NotNull(engine.GetSpriteSheetByName(X2WeatherOrb.SheetName));
        Assert.Equal(0, orb.CurrentAnimation.CurrentFrame);
        TestReinforcedAttack(8).Hit(orb);
        StepCrystalRoom(orb);
        Assert.Equal(X2WeatherOrb.SheetName + ".Storm", orb.PaletteName);
        TestReinforcedAttack(4).Hit(orb);
        StepCrystalRoom(orb);
        Assert.Equal(1, orb.CurrentAnimation.CurrentFrame);
        Assert.Equal(14, orb.Health.Floor());
    }
}
