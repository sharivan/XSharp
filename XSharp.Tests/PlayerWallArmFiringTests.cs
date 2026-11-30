using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2WallGunRequestsAndPoseProjectionMatchTheCapturedOriginalSequence()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-wall-arm-fire.csv");
        Assert.Equal("E32555334D2DC3331413F7E9AB8A91C357733D92FD911B7B928B9EF82118230D",
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))));
        string[] lines = File.ReadAllLines(path);
        var columns = lines[0].Split(',').Select((name, index) => (name, index)).ToDictionary(item => item.name, item => item.index);
        int N(string[] row, string name) => int.Parse(row[columns[name]], System.Globalization.CultureInfo.InvariantCulture);
        var player = PrepareEquippedX3Arms("x2");
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.Slide(Direction.RIGHT);
        player.Direction = Direction.RIGHT;
        player.RestoreNativeBusterCharge(new(200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(Keys.SHOT);
        for (int tick = 0; tick < 33; tick++)
        {
            var row = lines[tick + 1].Split(',');
            Assert.Equal(0x12, N(row, "state"));
            typeof(Player).GetField("wallSlideFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(player, tick);
            // Native wall collision corrects X after the movement request. Y is
            // unobstructed here. This test isolates the gun/pose projection;
            // it does not claim complete world-collision or slot-reuse parity.
            typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player,
                new XSharp.Math.Fixed.Geometry.Vector(FixedSingle.FromSubpixels(N(row, "x") + N(row, "vx")), FixedSingle.FromSubpixels(N(row, "y"))));
            var keys = Keys.RIGHT | ((N(row, "held") & 0x40) != 0 ? Keys.SHOT : Keys.NONE);
            TickOnlyWeaponInput(player, keys);
            Assert.True(player.WallSliding);
            Assert.Equal((byte) N(row, "first"), player.NativeBusterChargeState.FirstStored);
            Assert.Equal((byte) N(row, "second"), player.NativeBusterChargeState.SecondStored);
            if (tick < 32)
                Assert.Equal((byte) (N(row, "image") & 127), player.NativeArmGunImage);
            else
                Assert.False(player.Shooting);
            if (tick is 0 or 16)
            {
                int id = tick == 0 ? 3 : 29;
                int[] native = row[columns["weapons"]].Split('|').Select(entry => entry.Split(':').Select(int.Parse).ToArray())
                    .Single(entry => entry[1] == id && entry[5] != 0);
                BusterWeapon shot = tick == 0 ? Assert.Single(engine.Entities.OfType<X2StoredBuster>())
                    : Assert.Single(engine.Entities.OfType<X2PurpleBuster>(), part => part.Variant == 0);
                Assert.Equal((native[4] & 64) != 0 ? Direction.RIGHT : Direction.LEFT, shot.InitialDirection);
                Assert.Equal(native[6] / 256, shot.Origin.X.Floor());
                Assert.Equal(native[7] / 256, shot.Origin.Y.Floor());
            }
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X2, true, false)]
    [InlineData(OriginalGame.X3, false, false)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X2, false, true)]
    [InlineData(OriginalGame.X2, true, true)]
    [InlineData(OriginalGame.X3, false, true)]
    [InlineData(OriginalGame.X3, true, true)]
    public void StoredArmWallShotKeepsWallStateUsesTheWallGunAndConsumesOnlyItsStock(OriginalGame game, bool right, bool second)
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(ArmorParts.Arms, new(game));
        player.Slide(right ? Direction.RIGHT : Direction.LEFT);
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        player.Velocity = (0, FixedSingle.FromSubpixels(128));
        typeof(Player).GetField("wallSlideFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(player, 12);
        player.RestoreNativeBusterCharge(second ? new(200, 0, 1, 2, 4, 0, 2) : new(200, 10, 1, 2, 4, 2, 2));
        TickOnlyWeaponInput(player, second ? Keys.SHOT : Keys.NONE);
        Assert.True(player.WallSliding);
        Assert.True(player.Shooting);
        Assert.Equal("ShootWallSliding", player.CurrentAnimation.Name);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal((byte) 46, player.NativeArmGunImage);
        Assert.Equal((byte) 0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(second ? (byte) 0 : (byte) 2, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(FixedSingle.FromSubpixels(128), player.Velocity.Y);
        var shot = Assert.Single(engine.Entities.OfType<BusterWeapon>(), weapon => weapon is not X2PurpleBuster purple || purple.Variant == 0);
        if (game == OriginalGame.X2)
        {
            if (second)
                Assert.IsType<X2PurpleBuster>(shot);
            else
                Assert.Equal((byte) 52, Assert.IsType<X2StoredBuster>(shot).PoseIndex);
            Assert.Equal(X2ArmBusterControl.GunOrigin(player.RequestedPhysicsOrigin, 52, !right), shot.Origin);
        }
        else
        {
            if (second)
                Assert.IsType<NativeX3Buster>(shot);
            else
                Assert.IsType<X3ArmOrbWeapon>(shot);
            Assert.True(X3BusterControl.TryGunOrigin(player.RequestedPhysicsOrigin, 46, !right, out var expected));
            Assert.Equal(expected, shot.Origin);
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2StoredWallProjectilesInitializeAwayFromTheWall(bool right, bool second)
    {
        PrepareBusterSheet();
        var owner = Target();
        typeof(Player).GetMethod("SetState", BindingFlags.NonPublic | BindingFlags.Instance, null,
            [typeof(PlayerState), typeof(Direction), typeof(int)], null)!.Invoke(owner,
                [PlayerState.WALL_SLIDE, right ? Direction.RIGHT : Direction.LEFT, 0]);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        typeof(Player).GetField("wallSlideFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(owner, 12);
        Assert.True(engine.FireX2StoredArmShot(owner, second, 2, 52));
        var parts = engine.Entities.OfType<BusterWeapon>().ToArray();
        foreach (var part in parts)
            StartArmWeapon(part);
        Assert.All(parts, part => Assert.Equal(right ? Direction.LEFT : Direction.RIGHT, part.Direction));
    }

    [Theory]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void EarlyWallShotRetainsItsNativeDirectionEvenIfThePlayerTurnsBeforeSpawn(OriginalGame game, bool second)
    {
        PrepareBusterSheet();
        var owner = Target();
        typeof(Player).GetMethod("SetState", BindingFlags.NonPublic | BindingFlags.Instance, null,
            [typeof(PlayerState), typeof(Direction), typeof(int)], null)!.Invoke(owner,
                [PlayerState.WALL_SLIDE, Direction.RIGHT, 0]);
        owner.Direction = Direction.RIGHT;
        Assert.Equal(Direction.RIGHT, owner.NativeArmShotDirection);
        Assert.True(game == OriginalGame.X2 ? engine.FireX2StoredArmShot(owner, second, 2, 48)
            : engine.FireX3StoredArmShot(owner, second, 2, 44));
        typeof(Player).GetField("wallSlideFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(owner, 12);
        Assert.Equal(Direction.LEFT, owner.NativeArmShotDirection);
        var roots = engine.Entities.OfType<BusterWeapon>().ToArray();
        foreach (var part in roots)
            StartArmWeapon(part);
        foreach (var child in engine.Entities.OfType<BusterWeapon>().Except(roots).ToArray())
            StartArmWeapon(child);
        Assert.All(engine.Entities.OfType<BusterWeapon>(), part => Assert.Equal(Direction.RIGHT, part.Direction));
    }
}
