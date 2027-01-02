using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using XSharp.Tools.Enemies;
using Xunit;
using Blade = XSharp.Bosses.X2.OverdriveBladeControl;
using Boss = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Tests;

public sealed class X2OverdriveBladeControlTests
{
    private static Blade Create(Vector origin, bool right = true, int index = -1)
    {
        var blade = new Blade();
        blade.Initialize(new Boss.Output
        {
            Spawn = index < 0 ? Boss.Emission.SingleBlade : Boss.Emission.FiveBlades,
            SpawnOrigin = origin,
            SpawnRight = right
        }, index < 0 ? 0 : index);
        return blade;
    }

    private static void Advance(Blade blade, int count)
    {
        for (int i = 0; i < count; i++)
            blade.Advance(128, 100, 0, 0);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to verify the projectile dispatch and tables.";
        }
    }

    [SourceFact]
    public void BothEmissionsReachTheReviewedProjectileAndAnimationPrograms()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        Assert.Equal(0x17, rom.Number(0x08F564));
        Assert.Equal(0x17, rom.Number(0x08F5A1));
        Assert.Equal(0xFB0B, rom.Number(0x00FA37 + 0x17 * 2, 2));
        Assert.Equal(0x08FB06, rom.Number(0x00FB0C, 3));
        Assert.Equal(0x2FCE1E, rom.Number(0x2FA000 + Blade.Group * 3, 3));
        string Hash(int start, int count) => Convert.ToHexString(SHA256.HashData(rom.Read(start, count)));
        Assert.Equal("D7204CFC35C29CC041D9D19C08F062C13716207F0A3D2AB0ECF9549047D31D80", Hash(0x08F55A, 137));
        Assert.Equal("3E6F13FB823FA8E167AC8C47CFF7BAEB255682E4225493F22CDE6BA02335DCCF", Hash(0x08FB06, 582));
        Assert.Equal("F75754E6085F1468435B2C4B60DFAE38EE4EBC89BF7C67DC8005B71D0576CFD7", Hash(0x06E0B8, 20));
        Assert.Equal("B02531AB2205F02B014C357208ED6264B9B73F901353DEFAE9C35CF568EDE758", Hash(0x2FCE1E, 82));
    }

    [Fact]
    public void RejectsUnrelatedRequestsAndInvalidAllocationAttempts()
    {
        var blade = new Blade();
        Assert.False(blade.Active);
        Assert.Throws<ArgumentException>(() => blade.Initialize(default));
        Assert.Throws<ArgumentOutOfRangeException>(() => blade.Initialize(new Boss.Output { Spawn = Boss.Emission.SingleBlade }, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => blade.Initialize(new Boss.Output { Spawn = Boss.Emission.FiveBlades }, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => blade.Initialize(new Boss.Output { Spawn = Boss.Emission.FiveBlades }, 5));
    }

    [Theory]
    [InlineData(true, 48, 527, 355, 130)]
    [InlineData(false, 208, -533, 349, 125)]
    public void SingleMovesOnEighthUpdateAndSurvivesAcceptedContact(bool right, int angle, int dx, int dy, int boxX)
    {
        var blade = Create((128, 100), right);
        foreach (int frame in new[] { 6, 6, 7, 7, 7, 8, 0 })
        {
            blade.Advance(128, 100, 0, 0, _ => throw new InvalidOperationException());
            Assert.Equal(frame, blade.Frame);
            Assert.Equal(new Vector(128, 100), blade.Origin);
        }
        Assert.Equal(angle, blade.Angle);
        Blade.Contact? contact = null;
        blade.Advance(128, 100, 0, 0, hit => { contact = hit; return true; });
        Assert.Equal(Blade.State.Flight, blade.Mode);
        Assert.Equal(Blade.Steering.Level, blade.Turn);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy)), blade.Velocity);
        Assert.Equal(new Vector(128, 100) + blade.Velocity, blade.Origin);
        Assert.Equal(new Blade.Contact(new Vector(boxX, 102), 14, 6, 2), contact);
        Assert.Equal(1, blade.Frame);
        Assert.False(blade.FlipY);
    }

    [Theory]
    [InlineData(true, 0, 0xFFE0, Blade.Steering.Climb)]
    [InlineData(false, 256, 0x120, Blade.Steering.Hold)]
    public void LevelUsesLowByteButFinalTurnComparesTheWholeWord(bool right, int flat, int afterTurn, Blade.Steering result)
    {
        var blade = Create((128, 100), right);
        Advance(blade, 8 + 23);
        Assert.Equal(Blade.Steering.Level, blade.Turn);
        Advance(blade, 1);
        Assert.Equal(Blade.Steering.SeekColumn, blade.Turn);
        Assert.Equal(flat, blade.Angle);
        blade.Advance(blade.Origin.X.Floor() + 32, 0, 0, 0);
        Assert.Equal(Blade.Steering.SeekColumn, blade.Turn);
        blade.Advance(blade.Origin.X.Floor() - 31, 0, 0, 0);
        Assert.Equal(Blade.Steering.Climb, blade.Turn);
        // Follow the shot, as in the steering probe. At full speed a
        // fixed camera retires it before the last angle comparison.
        void Track() => blade.Advance(128, 100, blade.Origin.X.Floor() - 128, 0);
        for (int i = 0; i < 16; i++) Track();
        Assert.True(blade.Active);
        Assert.Equal(afterTurn, blade.Angle);
        Assert.Equal(result, blade.Turn);
        Track();
        Assert.Equal(right ? 0xFFDE : 0x120, blade.Angle);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MotionUsesPreIncrementMagnitudeAndInvertsTheExistingUpwardProjection(bool right)
    {
        var blade = Create((128, 100), right);
        Advance(blade, 7);
        for (int i = 0; i < 132; i++)
        {
            int speed = i == 0 ? 640 : 1280 + i - 1;
            Assert.Equal(speed, blade.Magnitude);
            var expected = X2Cx4Geometry.Velocity(right ? 48 : 208, speed);
            blade.Advance(0, 3000, blade.Origin.X.Floor() - 100, blade.Origin.Y.Floor() - 100);
            Assert.Equal(new Vector(expected.X, -expected.Y), blade.Velocity);
            Assert.Equal(Blade.Steering.SeekHeight, blade.Turn);
        }
    }

    [Fact]
    public void NeutralCheckpointSingleMatchesTheOriginalThroughRetirement()
    {
        // test_x2_ostrich_blades.py, CP3 t974..1011. The camera remains stationary.
        var blade = Create((5940, 875), false);
        for (int t = 975; t <= 1011; t++)
        {
            blade.Advance(5944, 939, 5880, 792);
            Assert.Equal(t < 1011, blade.Active);
            if (t < 982) continue;
            Assert.Equal(1280 + t - 982, blade.Magnitude);
            Assert.Equal(208 + 2 * System.Math.Max(t - 1006, 0), blade.Angle);
            if (t is 982 or 983 or 1011)
            {
                var expected = t switch { 982 => (1520107, 224349), 983 => (1519042, 225047), _ => (1488642, 244385) };
                Assert.Equal(expected, (blade.Origin.X.RawValue >> 8, blade.Origin.Y.RawValue >> 8));
            }
        }
    }

    [Fact]
    public void VisibilityForContactIsOneUpdateBehindTheLargerRetirementBounds()
    {
        var blade = Create((287, 100));
        Advance(blade, 7);
        Assert.True(blade.Visible);
        int probes = 0;
        blade.Advance(0, 0, 0, 0, _ => { probes++; return false; });
        Assert.Equal(1, probes);
        Assert.False(blade.Visible);
        Assert.True(blade.Active);
        blade.Advance(0, 0, 0, 0, _ => throw new InvalidOperationException());

        foreach (int fraction in new[] { 240, 241 })
        {
            blade = Create(new Vector(FixedSingle.FromSubpixels(317 * 256 + fraction), 100));
            Advance(blade, 8);
            Assert.Equal(fraction == 240 ? 319 : 320, blade.Origin.X.Floor());
            Assert.Equal(fraction == 240, blade.Active);
        }
    }

    [Theory]
    [InlineData(0, 0x02, -112)]
    [InlineData(1, 0x12, -60)]
    [InlineData(2, 0x22, -8)]
    [InlineData(3, 0x32, 44)]
    [InlineData(4, 0x42, 96)]
    public void VolleySamplesThePlayerOnlyAtTheTopWithoutMirroringOrResettingTheClock(int index, int subtype, int offset)
    {
        foreach (bool right in new[] { false, true })
        {
            var blade = Create((200.25, 104), right, index);
            blade.Advance(180, 30, 100, 100);
            Assert.Equal((9, 4), (blade.Frame, blade.Remaining));
            Assert.Equal(subtype, blade.Subtype);
            for (int i = 0; i < 10; i++)
                blade.Advance(180, 30, 100, 100);
            Assert.Equal(Blade.State.Rising, blade.Mode);
            Assert.Equal(new Vector(200.25, 39), blade.Origin);
            blade.Advance(500, 30, 352, 100);
            Assert.True(blade.FlipY);
            Assert.Equal(Blade.State.Falling, blade.Mode);
            Assert.Equal(new Vector(500.25 + offset, 32.5), blade.Origin);
            Assert.Equal(new Vector(0, 6.5), blade.Velocity);
            Assert.Equal((11, 1), (blade.Frame, blade.Remaining));
            blade.Advance(900, 30, 352, 100);
            Assert.Equal(new Vector(500.25 + offset, 39), blade.Origin);
            Assert.Equal(12, blade.Frame);
        }
    }

    [Fact]
    public void RisingContactUsesTheSmallerBoxAndImpactRetiresAfterTheEndMarker()
    {
        var blade = Create((80, 90), index: 3);
        Advance(blade, 1);
        blade.Advance(100, 100, 0, 0, hit =>
        {
            Assert.Equal(new Blade.Contact(new Vector(80, 83), 6, 6, 2), hit);
            return true;
        });
        Assert.Equal(Blade.State.Impact, blade.Mode);
        Assert.Equal((15, 1), (blade.Frame, blade.Remaining));
        for (int i = 0; i < 9; i++)
            blade.Advance(0, 0, 0, 0, _ => throw new InvalidOperationException());
        Assert.True(blade.Active);
        Assert.Equal(20, blade.Frame);
        Assert.Equal(new Vector(80, 83.5), blade.Origin);
        Advance(blade, 1);
        Assert.False(blade.Active);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FallingContactPrecedesBottomCullAndRestoresFromNamedSnapshot(bool accepted)
    {
        var blade = Create((80, 0), index: 2);
        Advance(blade, 11);
        Assert.Equal(new Vector(120, -65), blade.Origin);
        Advance(blade, 46);
        Assert.Equal(new Vector(120, 234), blade.Origin);
        Assert.True(blade.Visible);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(blade);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var copy = Assert.IsType<Blade>(serializer.ReadObject());
        foreach (var shot in new[] { blade, copy })
        {
            int probes = 0;
            shot.Advance(0, 0, 0, 0, hit => { probes++; return accepted; });
            Assert.Equal(1, probes);
            Assert.Equal(accepted ? Blade.State.Impact : Blade.State.Inactive, shot.Mode);
            Assert.Equal(new Vector(120, 240.5), shot.Origin);
            Assert.False(shot.Visible);
            Assert.True(shot.FlipY);
        }
    }
}
