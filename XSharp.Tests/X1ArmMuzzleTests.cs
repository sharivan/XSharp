using Moq;
using Moq.Protected;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ArmMuzzleTests
{
    private static string[][] Rows(string file)
    {
        return File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "GunVolt", file)).Skip(1).Select(line => line.Split(',')).ToArray();
    }

    private static int N(string[] row, int i)
    {
        return int.Parse(row[i], CultureInfo.InvariantCulture);
    }

    private static Vector Position(string[] row, int x, int y)
    {
        return new(FixedSingle.FromSubpixels(N(row, x)), FixedSingle.FromSubpixels(N(row, y)));
    }

    [Fact]
    public void NativeEvidenceFingerprintsAndStandingAirborneGunOffsetsArePreserved()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "GunVolt");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "manifest.json")));
        foreach (var file in manifest.RootElement.GetProperty("files").EnumerateObject())
            Assert.Equal(file.Value.GetString(), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root, file.Name)))));
        var frames = Rows("gunvolt-frames.csv").ToDictionary(r => (r[0], r[1]));
        var firstWaves = Rows("gunvolt-weapons.csv").Where(r => r[4] == "2" && r[5] == "0" && r[1] == "0").ToArray();
        Assert.Equal(5, firstWaves.Length);
        foreach (var row in firstWaves)
        {
            var frame = frames[(row[0], row[1])];
            byte pose = row[0] switch
            {
                "air-low" => X1ArmBusterControl.GunPose(1, 0),
                "air-high" => X1ArmBusterControl.GunPose(1, 1),
                _ => X1ArmBusterControl.GunPose(0, 0)
            };
            // Native initialization retains the recycled slot's fractional bytes.
            // Compare integer gun position independently of that pool policy.
            Assert.Equal(Position(row, 9, 10).RoundToFloor(), X1ArmBusterControl.GunOrigin(Position(frame, 5, 6), pose, true));
        }
        Assert.Equal(X1ArmBusterControl.GunPose(1, 2), X1ArmBusterControl.GunPose(1, 0x82));
        Assert.Throws<ArgumentOutOfRangeException>(() => X1ArmBusterControl.GunPose(0xFF, 0));
    }

    [Fact]
    public void EveryNativeMuzzleUpdateMatchesImagesCollidersPositionAndCloseContact()
    {
        var frames = Rows("gunvolt-frames.csv").ToDictionary(r => (r[0], r[1]));
        var hits = Rows("gunvolt-hits.csv").Where(r => N(r, 3) == 0x849E10 && N(r, 6) == 29).Select(r => (r[0], r[1])).ToHashSet();
        int compared = 0, contacts = 0;
        foreach (var group in Rows("gunvolt-weapons.csv").Where(row => row[4] == "29").GroupBy(row => row[0]))
        {
            var control = new X1ArmMuzzleControl();
            var first = frames[(group.Key, "0")];
            control.Initialize(Position(first, 5, 6), true);
            foreach (var row in group)
            {
                var frame = frames[(row[0], row[1])];
                control.Step(Position(frame, 5, 6));
                Assert.True(control.Alive);
                Assert.Equal(Position(row, 9, 10), control.Origin);
                Assert.Equal(N(row, 14), control.NativeCollider);
                Assert.Equal(N(row, 15), control.Flags);
                Assert.Equal(N(row, 16), control.Snapshot.Remaining);
                Assert.Equal(N(row, 17) & 127, control.Image);
                var enemyBox = GunVolt.HITBOX + Position(frame, 9, 10);
                bool contact = X2BusterControl.Intersects(control.Hitbox + control.Origin, enemyBox);
                Assert.Equal(hits.Contains((row[0], row[1])), contact);
                if (contact)
                    contacts++;
                var resumed = new X1ArmMuzzleControl();
                resumed.Restore(control.Snapshot);
                control = resumed;
                compared++;
            }
            control.Step(control.Origin);
            Assert.False(control.Alive);
        }
        Assert.Equal(55, compared);
        Assert.Equal(6, contacts);
    }

    [Fact]
    public void FacingIsCapturedWhilePositionFollowsXAndSnapshotsRejectImpossibleClocks()
    {
        var right = new X1ArmMuzzleControl();
        var left = new X1ArmMuzzleControl();
        right.Initialize((10, 20), true);
        left.Initialize((10, 20), false);
        right.Step((11.5, 21.75));
        left.Step((11.5, 21.75));
        Assert.Equal(new Vector(11, 21), right.Origin);
        Assert.Equal(right.Origin, left.Origin);
        Assert.Equal(-right.Hitbox.Origin.X, left.Hitbox.Origin.X);
        Assert.Equal(right.Hitbox.Origin.Y, left.Hitbox.Origin.Y);
        Assert.Throws<ArgumentException>(() => right.Restore(new(true, true, true, 7, 1, default)));
        Assert.Throws<ArgumentException>(() => right.Restore(new(true, true, true, 0, 0, default)));
        Assert.Equal(29, new X1ArmMuzzleWeapon().NativeWeaponIndex);
    }

    [Fact]
    public void NewbornRootUsesCompletedPlayerMotionWithoutResettingHistoryOrChildPlacement()
    {
        var control = new X1ArmBusterControl();
        control.Initialize(0, true, (116.75, 117.5), (6, 0));
        var clock = control.OriginalState;
        control.CompleteInitialPlayerMotion((100.25, 110.75), 2);
        Assert.Equal(new Vector(125.75, 104.5), control.Origin);
        Assert.Equal(clock, control.OriginalState);
        Assert.Equal(new Vector(6, 0), control.Velocity);
        control.Step((100, 110), 2, 0, 0);
        var moved = control.Origin;
        control.CompleteInitialPlayerMotion((200, 300), 2);
        Assert.Equal(moved, control.Origin);
        var child = new X1ArmBusterControl();
        child.Initialize(2, true, (110, 120));
        child.CompleteInitialPlayerMotion((200, 300), 2);
        Assert.Equal(new Vector(110, 120), child.Origin);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RealMuzzleDamagesGunVoltOnSixConsecutiveUpdatesWithoutChangingTheWaveDamage(bool right)
    {
        PrepareBusterSheet();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(GunVolt).AssemblyQualifiedName!] = new PrecacheAction(typeof(GunVolt)) { Called = true };
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "Small Hit", 0 } });
        var gun = engine.Entities.Create<GunVolt>().Target;
        gun.Health = 16;
        gun.Origin = (324, 898);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(gun, true);
        var owner = Target();
        owner.Origin = (right ? 300.6171875 : 348.6171875, 911);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var muzzle = engine.Entities.Create<X1ArmMuzzleWeapon>(new
        {
            PlayerOwner = owner
        }).Target;
        StartArmWeapon(muzzle);
        owner.Direction = right ? Direction.LEFT : Direction.RIGHT; // Native flash retains its initial facing.
        var history = new List<int>();
        var think = typeof(X1ArmMuzzleWeapon).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!;
        for (int step = 0; step < 11; step++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) step);
            think.Invoke(muzzle, null);
            muzzle.PostThink();
            history.Add(gun.Health.Floor());
            // Extra post-think/render presentation must not damage twice.
            muzzle.PostThink();
            Assert.Equal(history[^1], gun.Health.Floor());
        }
        Assert.Equal(new[] { 15, 14, 13, 12, 11, 10, 10, 10, 10, 10, 10 }, history);
        Assert.Equal(29, muzzle.NativeWeaponIndex);
        Assert.Equal((FixedSingle) 1, muzzle.BaseDamage);
        Assert.Equal((FixedSingle) 4, new X1ArmBusterWeapon().BaseDamage);
    }
}
