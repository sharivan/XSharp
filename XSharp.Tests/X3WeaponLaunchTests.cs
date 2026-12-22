using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // $01:8BA0 reads the image after the movement script advances, including
    // the last active image on a release request. The weapon slot keeps +04/+07.
    [Theory]
    [InlineData("buster", false, Direction.RIGHT, 4, 59)]
    [InlineData("buster", false, Direction.LEFT, 7, 59)]
    [InlineData("buster", true, Direction.RIGHT, 1, 57)]
    [InlineData("buster", true, Direction.LEFT, 2, 58)]
    [InlineData("buster", true, Direction.RIGHT, 4, 59)]
    [InlineData("buster", true, Direction.LEFT, 7, 59)]
    [InlineData("buster", true, Direction.RIGHT, 8, 57)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, Direction.LEFT, 3, 58)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, Direction.RIGHT, 4, 59)]
    [InlineData(BaseEngine.FrostShieldWeaponId, true, Direction.RIGHT, 7, 59)]
    [InlineData(BaseEngine.FrostShieldWeaponId, true, Direction.LEFT, 8, 57)]
    [InlineData(BaseEngine.GravityWellWeaponId, true, Direction.LEFT, 4, 59)]
    [InlineData(BaseEngine.GravityWellWeaponId, false, Direction.RIGHT, 7, 59)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, Direction.LEFT, 2, 58, true)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, Direction.RIGHT, 4, 59, true)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, Direction.LEFT, 7, 59, true)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, Direction.RIGHT, 8, 57, true)]
    [InlineData(BaseEngine.FrostShieldWeaponId, true, Direction.LEFT, 4, 59, true)]
    [InlineData(BaseEngine.FrostShieldWeaponId, true, Direction.RIGHT, 8, 57, true)]
    [InlineData("buster", true, Direction.LEFT, 4, 59, true)]
    [InlineData("buster", true, Direction.RIGHT, 7, 59, true)]
    [InlineData("buster", true, Direction.LEFT, 8, 57, true)]
    public void X3DashMuzzleTracksTheFiringImageAtDispatch(string id, bool airborne, Direction direction,
        int tick, byte image, bool charged = false)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = id switch
        {
            BaseEngine.TornadoFangWeaponId => PrepareTornadoFang(),
            BaseEngine.FrostShieldWeaponId => PrepareFrostShield(),
            BaseEngine.GravityWellWeaponId => PrepareGravityHost(),
            _ => PrepareNativeChargeHost()
        };
        if (id == "buster")
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
            var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
            var weapons = new Sheet();
            Weapon.AddSequences(weapons);
            names["X Weapons"] = sheets.Count;
            sheets.Add(weapons);
        }
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, 128, 64]]);
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        if (airborne)
        {
            player.Origin = (128.875, 100.75);
            player.Fall();
            player.Direction = direction;
            player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, direction == Direction.RIGHT,
                false, 16, 0, Vector.NULL_VECTOR, Vector.NULL_VECTOR, OriginalGame.X3));
        }
        else
        {
            engine.Camera.LeftTop = (0, 128);
            player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
            Set("player", engine.Entities.GetReferenceTo<Player>(player));
            player.Tick(Keys.NONE, true);
            player.SetFiringPose(PlayerState.STAND, direction, 0);
        }

        for (int i = 1; i < tick; i++)
            player.Tick(i <= 6 ? Keys.DASH : Keys.NONE, true);
        var keys = tick <= 6 ? Keys.DASH : Keys.NONE;
        Assert.Equal(direction, player.Direction);
        if (id == BaseEngine.GravityWellWeaponId)
            Assert.True(engine.FireGravityWell(player, false));
        else if (charged && id == "buster")
            player.ShootCharged();
        else if (charged)
            Assert.True(engine.TryFireSelectedWeapon(player, true));
        else
            keys |= Keys.SHOT;
        player.Tick(keys, true);
        Assert.Equal(direction, player.Direction);
        Assert.Equal((byte)(image - (player.Shooting ? 0 : 3)), player.HorizontalDashPresentation?.Image);
        var shot = Assert.Single(engine.Entities.OfType<Weapon>().Where(w => w.Spawning));
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        // The held drill samples $39:90A0/$39:9104 instead of $39:9000/$39:9064.
        bool drill = charged && id == BaseEngine.TornadoFangWeaponId;
        var (dx, dy) = (drill, image == 59) switch
        {
            (true, true) => (34, 2),
            (true, false) => (28, -3),
            (false, true) => (33, 1),
            _ => (30, -4)
        };
        var expected = player.RequestedPhysicsOrigin.RoundToFloor()
            + new Vector(direction == Direction.RIGHT ? dx : -dx, dy) + new Vector(0.5, 0.25);
        Assert.Equal(expected, shot.Origin);
        Assert.Equal(direction, shot.Direction);
        Assert.Equal(image, player.X3ArmGunPose);
    }

    [Theory]
    [InlineData(BaseEngine.TornadoFangWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.TornadoFangWeaponId, Direction.LEFT)]
    [InlineData(BaseEngine.FrostShieldWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.FrostShieldWeaponId, Direction.LEFT)]
    [InlineData(BaseEngine.GravityWellWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.GravityWellWeaponId, Direction.LEFT)]
    public void X3LaunchUsesIntegratedCoordinatesAndRetainsSlotFractions(string id, Direction direction)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = id switch
        {
            BaseEngine.TornadoFangWeaponId => PrepareTornadoFang(),
            BaseEngine.FrostShieldWeaponId => PrepareFrostShield(),
            _ => PrepareGravityHost()
        };
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, 128, 64]]);
        // Extend the four-tick test sheet to include the second falling pose.
        player.SpriteSheet.GetFrameSequence("Falling").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4, false);
        player.Origin = (100.875, 100.75);
        player.SetFiringPose(PlayerState.FALL, direction, 0);
        player.Velocity = (0, 4);
        Assert.True(id == BaseEngine.GravityWellWeaponId
            ? engine.FireGravityWell(player, false)
            : engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<Weapon>().Where(w => w.Spawning));
        player.Tick(Keys.NONE);
        Assert.True(player.RequestedPhysicsOrigin.Y >= 104);
        // The input reserved a slot before the player reached the last
        // falling cell. $01:8BA0 reads the new image (36), not the old one.
        player.SetFiringPose(PlayerState.FALL, direction, 4);
        Assert.Equal(36, player.X3ArmGunPose);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector expected = player.RequestedPhysicsOrigin.RoundToFloor()
            + new Vector(direction == Direction.RIGHT ? 23 : -23, -7) + new Vector(0.5, 0.25);
        Assert.Equal(expected, shot.Origin);
        Assert.Equal(direction, shot.Direction);
    }
}
