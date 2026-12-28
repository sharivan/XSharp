using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Rider, X3GravityWellPlatform Platform) PrepareStationaryGravitySupport()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var rider = PrepareGravityHost();
        rider.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        rider.EnableVehicleCollisions();
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)5);
        var platform = Assert.IsType<X3GravityWellPlatform>(engine.AddObjectEvent(0x37, 0, (120, 128)));
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(platform));
        Assert.Equal(0x0D18, platform.CameraEventSlotAddress);
        platform.Spawn();
        platform.NotifySpawn();
        platform.PostSpawn();
        return (rider, platform);
    }

    [Fact]
    public void X3GravityWellPlatformShowsTheIdleLightWithoutTheOptionalPool()
    {
        var (_, platform) = PrepareStationaryGravitySupport();
        engine.UseOriginalObjectSlots = false;
        for (int i = 0; i <= 242; i++)
        {
            StepGravityPlatform(platform);
            Assert.True(platform.Visible);
            int tick = i % 180;
            int expected = tick < 60 ? 0 : tick < 116 ? 1 + (tick - 60) / 4 % 2 : 3 + (tick - 116) / 4 % 2;
            Assert.Equal(expected, platform.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(120, 128), platform.Origin);
        }
    }

    private static void StepGravityPlatform(X3GravityWellPlatform platform)
    {
        platform.PreThink();
        platform.DoFrame();
        platform.PostThink();
    }

    private Direction GravityPlatformContact(Player player) =>
        engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()).BlockingSides;

    [Fact]
    public void X3GravityWellPlatformSupportAcquiresTheSharedEdgeUntilTheJump()
    {
        // Catfish climb, X3 USA. Translate by (960,768).
        var (player, platform) = PrepareStationaryGravitySupport();
        player.Origin = (134.64453125, 99.44921875);
        StepGravityPlatform(platform); // Mode 00 does not run $01:CC73.
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
        player.Origin = (138.1015625, 98.19921875);
        player.Velocity = (-3.45703125, 1);
        StepGravityPlatform(platform); // 768, one integer pixel above.
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));

        player.Velocity = (-3.45703125, 1.25);
        player.Origin += player.Velocity;
        Assert.Equal(new Vector(134.64453125, 99.44921875), player.Origin);
        StepGravityPlatform(platform); // 769, +2C becomes actor $81 and player $04.
        Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
        Assert.Equal(new Vector(134.64453125, 99.44921875), player.Origin);
        Assert.Equal(new Vector(-3.45703125, 1.25), player.Velocity);
        player.RefreshSolidContacts(); // The next player pass consumes the contact.
        Assert.True(player.Landed);

        // Recorded horizontal input result through 779, with no Y correction.
        foreach (int step in new[] { -376, -376, -376, 0, 0, 0, 376, 376, 376, 376 })
        {
            player.Velocity = (FixedSingle.FromSubpixels(step), 0);
            player.Origin += player.Velocity;
            StepGravityPlatform(platform);
            player.RefreshSolidContacts();
            Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
            Assert.True(player.Landed);
        }
        Assert.Equal(new Vector(136.11328125, 99.44921875), player.Origin);
        player.Velocity = (1.46875, -5.07421875);
        player.Origin += player.Velocity;
        StepGravityPlatform(platform); // 780, jump exits the top face.
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
        player.RefreshSolidContacts();
        Assert.False(player.Landed);
        Assert.Equal(new Vector(137.58203125, 94.375), player.Origin);
        Assert.Equal(new Vector(120, 128), platform.Origin);
    }

    [Theory]
    [InlineData(38, 0, true, 0)]   // Shared X and Y edges.
    [InlineData(39, 0, false, 0)]
    [InlineData(0, -1, false, 0)]
    [InlineData(0, 1, true, -1)]
    [InlineData(0, 6, true, -2)]   // $04:C034 caps depth at three before decrement.
    [InlineData(0, 7, false, 0)]   // Depth eight leaves the support path.
    [InlineData(0, 58, false, 0)]  // Underside.
    public void X3GravityWellPlatformSupportUsesOnlyTheTopFace(int dx, int dy, bool supported, int correction)
    {
        var (player, platform) = PrepareStationaryGravitySupport();
        StepGravityPlatform(platform);
        var origin = new Vector(120.875 + dx, 99.25 + dy);
        player.Origin = origin;
        StepGravityPlatform(platform);
        Assert.Equal(supported ? Direction.DOWN : Direction.NONE, GravityPlatformContact(player));
        Assert.Equal(origin + new Vector(0, correction), player.Origin);
    }

    [Fact]
    public void X3GravityWellPlatformSupportClearsForNoClipOrMotion()
    {
        var (player, platform) = PrepareStationaryGravitySupport();
        player.Origin = (120, 99);
        StepGravityPlatform(platform);
        StepGravityPlatform(platform);
        Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
        player.NoClip = true;
        StepGravityPlatform(platform);
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
        player.NoClip = false;
        StepGravityPlatform(platform);
        Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
        platform.Velocity = (0, -0.75);
        StepGravityPlatform(platform);
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
        platform.Velocity = Vector.NULL_VECTOR;
        StepGravityPlatform(platform);
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
    }

    [Fact]
    public void X3GravityWellPlatformSupportTracksBothSidesOfTheChargeRelease()
    {
        var (player, platform) = PrepareStationaryGravitySupport();
        player.Origin = (120, 99);
        StepGravityPlatform(platform);
        StepGravityPlatform(platform);
        Assert.Equal(Direction.DOWN, GravityPlatformContact(player));

        const string id = BaseEngine.GravityWellWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Gravity Well", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 256,
              EnergyUnitsPerPoint = 256, NativeEnergyCosts = true },
            new(p => engine.FireGravityWell(p, false)) { ChargedFire = p => engine.FireGravityWell(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var field = Assert.Single(engine.Entities.OfType<X3GravityWellWeapon>());
        field.NotifySpawn();
        field.PostSpawn();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int i = 0; i < 100 && !field.FieldActive; i++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            field.PreThink();
            field.DoFrame();
            field.PostThink();
        }
        Assert.True(field.FieldActive);
        // The scan at $01:B9DF starts one visit after the projectile leaves the screen.
        clock.SetValue(engine, engine.FrameCounter + 1);
        field.PreThink();
        field.DoFrame();
        field.PostThink();
        StepGravityPlatform(platform);
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
        Assert.Equal(new Vector(120, 128), platform.Origin);
        for (int i = 1; i <= 12; i++)
        {
            StepGravityPlatform(platform);
            Assert.Equal(new Vector(120, 128 - i * 0.75), platform.Origin);
            Assert.Equal(5 + (i / 2) % 2, platform.CurrentAnimation.CurrentFrame);
            Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
            // Contact is evaluated before motion on the way up.
            Assert.Equal(99 + (int)System.Math.Floor(-(i - 1) * 0.75), player.Origin.Y.Floor());
        }
        field.Kill();
        StepGravityPlatform(platform); // $02:DD54 changes mode, but returns to $01:CBF3.
        Assert.Equal(new Vector(120, 118.25), platform.Origin);
        for (int i = 1; i <= 60; i++)
        {
            StepGravityPlatform(platform);
            Assert.Equal(new Vector(120, 118.25), platform.Origin);
            Assert.Equal(89, player.Origin.Y.Floor());
            Assert.Equal(i == 60 ? 0 : 5 + ((13 + i) / 2) % 2, platform.CurrentAnimation.CurrentFrame);
        }
        for (int i = 1; i <= 8; i++)
        {
            StepGravityPlatform(platform);
            Assert.Equal(new Vector(120, 118.25 + i * 0.875), platform.Origin);
            Assert.Equal(platform.Origin.Y.Floor() - 29, player.Origin.Y.Floor());
            Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
        }
    }
}
