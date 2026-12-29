using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void ChaserKeepsTheRiderClockIndependentThroughBothGrades()
    {
        var (player, vehicle) = ChaserArena();
        using var pilot = InstallMountedPilot((ArmorParts)15);
        int Grade() => (int)vehicle.GetType().GetField("grade", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(vehicle)!;
        engine.Camera.NoConstraints = true;
        for (int t = 0; t <= 153; t++)
        {
            engine.Camera.SetOrigin(vehicle.Origin, false);
            VisitChaser(vehicle, player, t, t >= 2 ? Keys.RIGHT : Keys.NONE);
            if (t < 2) continue;
            int grade = t switch { >= 45 and < 62 => 1, >= 113 and < 132 => 0, _ => 4 };
            Assert.True(Grade() == grade, $"Visit {t}, grade {Grade()} at {vehicle.Origin}, expected {grade}.");
            if (t == 60) Assert.Equal(FixedSingle.FromSubpixels(1184), vehicle.Velocity.X);
            if (t == 61) Assert.Equal(new Vector(FixedSingle.FromSubpixels(256832), FixedSingle.FromSubpixels(1422080)), vehicle.Origin);
            if (t == 132) Assert.Equal(FixedSingle.FromSubpixels(864), vehicle.Velocity.X);
            if (t == 133) Assert.Equal(FixedSingle.FromSubpixels(-937), vehicle.Velocity.Y);
            int hull = t switch
            {
                >= 53 and < 61 or >= 71 and < 79 or >= 121 and < 129 or >= 140 and < 148 => 1,
                >= 61 and < 71 or >= 129 and < 140 => 2,
                _ => 0
            };
            int image = t switch
            {
                >= 53 and < 61 or >= 70 and < 78 or >= 121 and < 129 or >= 140 and < 148 => 106,
                >= 61 and < 70 or >= 129 and < 140 => 105,
                _ => 104
            };
            Assert.True(vehicle.CurrentAnimation.CurrentFrame == hull,
                $"Visit {t}, hull {vehicle.CurrentAnimation.CurrentFrame}, expected {hull}.");
            Assert.True(player.X2ScenePresentation?.Image == image,
                $"Visit {t}, rider {player.X2ScenePresentation?.Image}, expected {image}.");
            int n = image - 104;
            var expected = new PlayerPoseOverlay("X2.RideChaserPilot", 5 + n, 10 + n, 15 + n, 20 + n);
            Assert.Equal(expected, engine.SelectPlayerPoseEffect(player)!.Value.Frames);
            CheckMountedLayers(player, pilot, expected);
        }
    }

    [Fact]
    public void ChaserGradeRejectsTheShallowCenterAndRetriesTheTwoSideBases()
    {
        foreach (int offset in new[] { -12, 12 })
        {
            var probes = new List<Vector>();
            CollisionData Downhill(Vector point)
            {
                probes.Add(point);
                return (point.X.Floor() - 994, point.Y.Floor()) switch
                {
                    (0, 5570) => (CollisionData)0x3F,
                    (int x, 5570) when x == offset => (CollisionData)0x3A,
                    (int x, 5554) when x == offset => (CollisionData)3,
                    _ => CollisionData.NONE
                };
            }
            var resolved = RideChaserDrive.ResolveTerrain((994.5, 5554.25), (989, 5554), 0, false, Downhill,
                out bool side, out bool floor, out bool ceiling, out int grade);
            Assert.False(side || ceiling);
            Assert.True(floor);
            Assert.Equal(new Vector(994.5, 5555.25), resolved);
            Assert.Equal(1, grade);
            Assert.Contains(new Vector(994, 5570), probes);
            Assert.Equal(new Vector(994 + offset, 5554), probes[^1]);
        }
        RideChaserDrive.ResolveTerrain((1007, 5555), (1003, 5555), 0, false,
            p => p.Y.Floor() == 5571 ? (CollisionData)0x3F : CollisionData.NONE,
            out _, out bool supported, out _, out int level);
        Assert.False(supported);
        Assert.Equal(4, level);
    }

    [Fact]
    public void ChaserCrestScalesBeforeItsIntegerDivisionInBothDirections()
    {
        for (int grade = 0; grade < 4; grade++)
            foreach (int speed in new[] { -1536, -1024, -960, -896, -864, -32, -1, 0, 1, 32, 864, 896, 960, 1024, 1536 })
                Assert.Equal(256 * System.Math.Abs(speed) / (grade < 2 ? 236 : 251),
                    RideChaserDrive.CrestSpeed(grade, speed));
    }

    [Fact]
    public void ChaserReleaseStartsTheHullsRecoveryEvenOnLevelGround()
    {
        var (player, vehicle) = ChaserArena();
        using var pilot = InstallMountedPilot((ArmorParts)15);
        for (int tick = 0; tick <= 21; tick++) VisitChaser(vehicle, player, tick);
        VisitChaser(vehicle, player, 22, Keys.UP, Keys.JUMP);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
        Assert.Equal(2, vehicle.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(217024), FixedSingle.FromSubpixels(1412502)), vehicle.Origin);
        Assert.Null(engine.SelectPlayerPoseEffect(player));
    }

    [Fact]
    public void ChaserRecessedSurfacesRequireTwoPixelsBeforeTheExtension()
    {
        foreach (int material in new[] { 0x3E, 0x3F })
        foreach (bool air in new[] { false, true })
        for (int depth = 0; depth < 16; depth++)
        {
            int extension = air ? 0 : 4;
            var origin = new Vector(100.5, 5600.25 + depth - 12 - extension);
            bool support = depth > extension;
            var resolved = RideChaserDrive.ResolveTerrain(origin, origin, 0, air,
                _ => (CollisionData) material, out bool side, out bool floor, out bool ceiling, out int grade);
            Assert.False(side || ceiling);
            Assert.Equal(4, grade);
            Assert.Equal(support, floor);
            Assert.Equal(support ? new Vector(100.5, 5589.25) : origin, resolved);
        }
    }
}
