using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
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
    private sealed class ContactSourceFactAttribute : FactAttribute
    {
        public ContactSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the X3 USA image.";
        }
    }

    [ContactSourceFact]
    public void X3ContactFiringScriptsUseSeparateSlideAndKickImages()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        const int table = 0x3FCB64;
        void CheckRow(int selector, byte[] row)
        {
            var offset = rom.Read(table + 2 * selector, 2);
            Assert.Equal(row, rom.Read(table + offset[0] + 256 * offset[1], row.Length));
        }
        CheckRow(0x29, [8, 0, 74, 0xFF, 0x80, 74]);
        CheckRow(0x1F, [6, 0, 44, 6, 0x41, 45, 6, 0xC2, 46, 0xFD, 0xFF]);
        CheckRow(0x22, [4, 0, 47, 0xFF, 0x81, 48, 0xFD, 0xFF]);
    }

    private Probe PrepareX3WeaponLaunch(string id)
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
        return player;
    }

    [Theory]
    [InlineData("buster", Direction.LEFT)]
    [InlineData("buster", Direction.RIGHT)]
    [InlineData(BaseEngine.TornadoFangWeaponId, Direction.LEFT)]
    [InlineData(BaseEngine.FrostShieldWeaponId, Direction.RIGHT)]
    public void X3ContactLadderUsesTheFiringDirectionAndImage(string id, Direction direction)
    {
        var player = PrepareX3WeaponLaunch(id);
        for (int y = 64; y < 288; y += 16)
            engine.World.ForegroundLayout.AddMap((64, y), CollisionData.LADDER);
        player.Origin = (72, 160);
        player.ClearFloorContact();
        player.ClingToLadder();
        player.Direction = direction.Oposite();
        var toward = direction == Direction.RIGHT ? Keys.RIGHT : Keys.LEFT;
        player.PushKeys(toward);
        player.Tick(toward | Keys.SHOT);
        Assert.True(player.OnLadderOnly);
        Assert.Equal(direction, player.Direction);
        CheckContactShot(player, direction, 74, 14, -9);
    }

    [Theory]
    [InlineData("buster", true, 5, 0, 44, 23, -7)]
    [InlineData("buster", false, 5, 0, 44, 23, -7)]
    [InlineData("buster", true, 6, 0, 45, 20, -4)]
    [InlineData(BaseEngine.FrostShieldWeaponId, false, 6, 0, 45, 20, -4)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 11, 0, 45, 20, -4)]
    [InlineData(BaseEngine.TornadoFangWeaponId, false, 12, 0, 46, 18, -2)]
    // The kick still emits the outgoing slide image. Test both boundaries
    // on either wall before preparation restores the stored side.
    [InlineData("buster", true, 4, 1, 44, 23, -7)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 4, 1, 44, 23, -7)]
    [InlineData("buster", false, 4, 1, 44, 23, -7)]
    [InlineData(BaseEngine.TornadoFangWeaponId, false, 4, 1, 44, 23, -7)]
    [InlineData("buster", true, 5, 1, 45, 20, -4)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 5, 1, 45, 20, -4)]
    [InlineData("buster", false, 5, 1, 45, 20, -4)]
    [InlineData(BaseEngine.TornadoFangWeaponId, false, 5, 1, 45, 20, -4)]
    [InlineData("buster", true, 10, 1, 45, 20, -4)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 10, 1, 45, 20, -4)]
    [InlineData("buster", false, 10, 1, 45, 20, -4)]
    [InlineData(BaseEngine.TornadoFangWeaponId, false, 10, 1, 45, 20, -4)]
    [InlineData("buster", true, 11, 1, 46, 18, -2)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 11, 1, 46, 18, -2)]
    [InlineData("buster", false, 11, 1, 46, 18, -2)]
    [InlineData(BaseEngine.TornadoFangWeaponId, false, 11, 1, 46, 18, -2)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 12, 1, 46, 18, -2)]
    [InlineData("buster", false, 7, 2, 47, 20, -6)]
    [InlineData("buster", true, 7, 4, 47, 20, -6)]
    [InlineData("buster", false, 7, 5, 48, 23, -9)]
    [InlineData(BaseEngine.TornadoFangWeaponId, true, 7, 8, 48, 23, -9)]
    [InlineData(BaseEngine.TornadoFangWeaponId, false, 7, 13, 48, 23, -9)]
    public void X3ContactWallShotTracksSlideTurnAndKick(string id, bool left, int slide, int kick,
        byte image, int dx, int dy)
    {
        var player = PrepareX3WeaponLaunch(id);
        if (id == "buster")
        {
            var effects = engine.GetSpriteSheetByName("X Effects");
            effects.AddFrameSquence("WallSlideEffect").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
            effects.AddFrameSquence("WallKickEffect").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        }
        engine.Camera.LeftTop = (80, 128);
        for (int y = 128; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 240, y), CollisionData.SOLID);
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.Origin = (left ? 214 : 233, 250);
        player.Slide(wall);
        player.ClearFloorContact();
        player.ResolvedWallContact = wall;
        player.PushKeys(toward);
        player.PushKeys(toward);
        for (int i = 1; i <= slide + kick; i++)
            player.Tick(toward | (i > slide ? Keys.JUMP : Keys.NONE) | (i == slide + kick ? Keys.SHOT : Keys.NONE));
        Assert.Equal(kick, player.WallJumpAge);
        if (kick == 0) Assert.True(player.WallSliding);
        CheckContactShot(player, image is 45 or 46 ? wall.Oposite() : wall, image, dx, dy);
    }

    [Theory]
    [InlineData("buster", Direction.LEFT)]
    [InlineData(BaseEngine.TornadoFangWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.FrostShieldWeaponId, Direction.LEFT)]
    [InlineData(BaseEngine.GravityWellWeaponId, Direction.RIGHT)]
    public void X3WalkingLaunchReadsTheNewPhaseWhenTheCountdownExpires(string id, Direction direction)
    {
        PrepareX3WeaponLaunch(id);
        engine.Camera.LeftTop = (0, 128);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var toward = direction == Direction.RIGHT ? Keys.RIGHT : Keys.LEFT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Walk(direction);
        // One update remains on the plain walk row. Firing preserves
        // that countdown, then the weapon pass sees phase 1 (image 14).
        byte[] slot = new byte[0x80];
        slot[3] = 2;
        slot[0x13] = 1;
        slot[0x6F] = 0x50;
        slot[0x50] = 0xFF;
        player.RestoreWalkingPresentation(slot);
        Assert.False(player.Shooting);
        if (id == BaseEngine.GravityWellWeaponId)
        {
            Assert.True(engine.FireGravityWell(player, false));
            player.Tick(toward, true);
        }
        else player.Tick(toward | Keys.SHOT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(1, player.WalkingPresentationIndex);
        CheckContactShot(player, direction, 14, 26, -7);
    }

    private void CheckContactShot(Probe player, Direction direction, byte image, int dx, int dy)
    {
        var shot = Assert.Single(engine.Entities.OfType<Weapon>().Where(w => w.Spawning));
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(image, player.X3ArmGunPose);
        Assert.Equal(direction, shot.Direction);
        Assert.Equal(player.RequestedPhysicsOrigin.RoundToFloor()
            + new Vector(direction == Direction.RIGHT ? dx : -dx, dy) + new Vector(0.5, 0.25), shot.Origin);
    }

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
        var player = PrepareX3WeaponLaunch(id);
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
