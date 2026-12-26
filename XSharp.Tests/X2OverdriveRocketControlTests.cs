using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using RNG = XSharp.Engine.RNG;
using Rocket = XSharp.Bosses.X2.OverdriveRocketControl;
using State = XSharp.Bosses.X2.OverdriveRocketControl.State;

namespace XSharp.Tests;

public sealed class X2OverdriveRocketControlTests
{
    private static Rocket.Input Rider => new(7784, 4972, 7680, 1, OnLaunchPad: true);

    private static Rocket Create()
    {
        var rocket = new Rocket();
        rocket.Initialize((7424, 5040));
        return rocket;
    }

    private static Rocket Boarding()
    {
        var rocket = Create();
        rocket.Advance(Rider);
        for (int i = 0; i < 33; i++) rocket.Advance(Rider);
        Assert.Equal(State.WaitingForBoarding, rocket.Mode);
        return rocket;
    }

    private static Rocket Flying()
    {
        var rocket = Boarding();
        rocket.Advance(Rider);
        for (int i = 0; i < 120; i++) rocket.Advance(Rider);
        Assert.Equal(State.Accelerating, rocket.Mode);
        return rocket;
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to check the rocket event and routines.";
        }
    }

    [SourceFact]
    public void EventDispatchMovementAndPlayerCommandsMatchTheReviewedRevision()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 32768 == 512) rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        void Match(int address, int size, string expected)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.AsSpan(offset, size))));
        }
        Match(0x29F083, 7, "4FA48494A17C2D0333C4CFF5BC6BDDDF8D2C8AE304227A3DA339EDEBDC7285C2");
        Match(0x00FC0A, 2, "E16A4F7E07D54225D10E6931506F90E790CDB355241646D06B789627AADBD72C");
        Match(0x00FD90, 5, "64375B0243BDD0FDD033E655A98C834806E10E42193CD21FAE4EF2A85F563280");
        Match(0x01CA9A, 683, "556D39D81093026D0D00890D0CCD751D8BE6AAB549952D5DEC29E4435E9F4D73");
        Match(0x06D4F1, 8, "D837536DC2BD5777F3524996939E11154A79ABFCABB7B512F93CDED817AFAC8D");
        Match(0x00D919, 202, "27D6A5CF0D96C4BFBBB448852E74BC0452F2E56859CEE3E68CF6B37CAD1AA61F");
        Match(0x08CC7F, 203, "08E62B051B788268A127D9C8721355EF0CDF449AB57F8D6D607DAAD680383108");
        Match(0x00D228, 40, "07F0E925F31B85F1556364FF1783C68E705D4365388FC15F091CAB5F1DDB1F1C");
        Match(0x00E26D, 30, "B634E72DFF8A99262D4AD8EF8521568F1E8664C1DFE79A760F3D4AFF9E54844D");
        Match(0x08DFA9, 34, "B3277927E0B0697B704F26B8C4C3B8705A4E6385F353D84A44F8E760ABFD6AE6");
        Match(0x00DDE0, 29, "4A37BF166D9EEC5EE6D0FBE3E2FE662319688D67A31A30049EDB1FEDD1927F40");
        Match(0x00E135, 49, "7CEA6BCF6D8AE7878177CF869D4316C7CEC8702AD3155B8CB89708AC4149ED6C");
        Match(0x08E10B, 91, "6E37474F442FF223CA25A5A892E849F4D5A2C1D5F56F212ECEE427AEA371E678");
        Match(0x06B094, 2, "5CE408F70B08945D0B89F44FBDD848765D11C7462CDEFEDBD14D6EEE6B8B3370");
        Match(0x08B3B6, 132, "306AE8A894161DC094B491DE70B3D8662F10304B1C5C466F4049C34A4DA73627");
        Match(0x08A73E, 98, "CC631DF635CEE7BF17F87B7D9E46803E97BED95FF9B01DE5FEFC6CEB1CC142F3");
    }

    [Fact]
    public void ActivationAndBoardingUseDistinctGates()
    {
        var rocket = Create();
        Assert.Equal(default(Rocket.Output), rocket.Advance(Rider with { PlayerX = 7423 }));
        Assert.Equal(State.WaitingForPlayer, rocket.Mode);
        Assert.Equal(new Vector(7424, 5040), rocket.Origin);
        Assert.True(rocket.Advance(Rider with { PlayerX = 7424 }).Activate);
        Assert.Equal(new Vector(7808, 4992), rocket.Origin);
        Assert.Equal(State.Preparing, rocket.Mode);
        Assert.Equal(33, rocket.Timer);
        for (int i = 0; i < 33; i++)
        {
            Assert.False(rocket.Visible);
            Assert.Equal(default(Rocket.Output), rocket.Advance(Rider));
        }
        Assert.True(rocket.Visible);
        var nose = Rider with { PlayerX = 7680, OnLaunchPad = false, OnNose = true };
        Assert.Equal(default(Rocket.Output), rocket.Advance(nose));
        var waiting = rocket.Advance(nose with { PlayerX = 7681 });
        Assert.True(waiting.FixCameraLeft);
        Assert.False(waiting.BeginCountdown);
        Assert.Equal(State.WaitingForBoarding, rocket.Mode);
        var board = rocket.Advance(Rider);
        Assert.True(board.BeginCountdown);
        Assert.True(board.FixCameraLeft);
        Assert.True(board.FaceRight);
        Assert.True(board.Shake);
        Assert.Equal(120, board.ShakeFrames);
        Assert.Equal(120, rocket.Timer);
        Assert.False(Boarding().Advance(Rider with { PlayerX = 7808 }).FaceRight);
    }

    [Fact]
    public void BoardingLatchesAndOnlySevenWarningsPrecedeIgnition()
    {
        var rocket = Boarding();
        rocket.Advance(Rider);
        var off = Rider with { OnLaunchPad = false };
        var warnings = new List<int>();
        for (int i = 1; i < 120; i++)
        {
            var tick = rocket.Advance(off);
            Assert.Equal(120 - i, rocket.Timer);
            Assert.False(tick.BeginCountdown || tick.Launch || tick.Shake);
            if (tick.Sound == 0) continue;
            Assert.Equal(0x78, tick.Sound);
            warnings.Add(i);
        }
        Assert.Equal(new[] { 8, 24, 40, 56, 72, 88, 104 }, warnings);
        var launch = rocket.Advance(off);
        Assert.True(launch.Launch);
        Assert.Equal(0x79, launch.Sound);
        Assert.Equal(0, rocket.Upward);
        Assert.Equal(new Vector(7808, 4992), rocket.Origin);
        Assert.Equal(State.Accelerating, rocket.Mode);
    }

    [Fact]
    public void MotionIntegratesBeforeClampingAndCarriesOnlyCurrentTopContacts()
    {
        var rocket = Flying();
        var first = rocket.Advance(Rider with { LogicCounter = 32 });
        Assert.True(first.Shake);
        Assert.Equal(32, first.ShakeFrames);
        Assert.Equal(-8, first.BackgroundDeltaY);
        Assert.Equal(-1, first.CarryY);
        Assert.Equal(new Vector(0, -0.0625), rocket.Velocity);
        Assert.Equal(4991.9375, rocket.Origin.Y.DoubleValue);
        for (int i = 1; i < 144; i++) rocket.Advance(Rider);
        Assert.Equal(State.Accelerating, rocket.Mode);
        Assert.Equal(0x900, rocket.Upward);
        Assert.Equal(4339.5, rocket.Origin.Y.DoubleValue);
        var peak = rocket.Advance(Rider with { OnLaunchPad = false, LogicCounter = 16 });
        Assert.Equal(0, peak.CarryY);
        Assert.False(peak.Explosion || peak.Shake);
        Assert.Equal(State.Braking, rocket.Mode);
        Assert.Equal(0x900, rocket.Upward);
        Assert.Equal(4330.4375, rocket.Origin.Y.DoubleValue);
        var braking = rocket.Advance(Rider with { OnLaunchPad = false, OnNose = true, LogicCounter = 16 });
        Assert.Equal(-9, braking.CarryY);
        Assert.True(braking.Explosion && braking.ExplosionSound);
        Assert.False(braking.Shake);
        for (int i = 146; i < 225; i++) rocket.Advance(Rider);
        Assert.Equal(0x400, rocket.Upward);
        Assert.Equal(3812.9375, rocket.Origin.Y.DoubleValue);
        var slow = rocket.Advance(Rider with { LogicCounter = 4 });
        Assert.True(slow.Explosion);
        Assert.False(slow.ExplosionSound);
        Assert.Equal(3809, rocket.Origin.Y.Floor());
        for (int i = 226; i < 510; i++) rocket.Advance(Rider);
        Assert.Equal(State.Braking, rocket.Mode);
        Assert.Equal(2690.75, rocket.Origin.Y.DoubleValue);
        rocket.Advance(Rider);
        Assert.Equal(State.Whitening, rocket.Mode);
        Assert.Equal(2686.8125, rocket.Origin.Y.DoubleValue);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(254)]
    [InlineData(255)] // The second setup visit can also coincide with clock zero.
    public void WhiteEffectMasksUseTheLogicClockOnBothHalvesOfTheDivider(int firstTick)
    {
        var rocket = Flying();
        for (int i = 0; i < 511; i++) rocket.Advance(Rider);
        for (int visit = 1; visit <= 64; visit++)
        {
            int clock = (firstTick + visit - 1) & 255;
            var output = rocket.Advance(Rider with { LogicCounter = clock });
            // $01:CC42 and $01:CC5C return directly. Both branches at $01:CC61 reach $01:CCD7.
            Assert.Equal(visit >= 3 && clock % 4 == 0, output.Explosion);
            Assert.Equal(visit >= 3 && clock % 16 == 0, output.ExplosionSound);
            Assert.False(output.Shake);
            Assert.Equal(visit == 64, output.Transfer);
            Assert.Equal(visit != 64, rocket.Visible);
            Assert.Equal(visit < 3 ? 0 : (visit - 2) / 2, rocket.WhiteLevel);
            Assert.Equal(visit < 3 || visit % 2 == 0 ? 2 : 1, rocket.Timer);
            Assert.Equal(new Vector(7808, 2686.8125), rocket.Origin);
            Assert.Equal(new Vector(0, -4), rocket.Velocity);
        }
    }

    [Fact]
    public void TransferSamplesCurrentScreenXOnceAndWaitsForTheFallBeforeRestoringColor()
    {
        var rocket = Flying();
        for (int i = 0; i < 511; i++) rocket.Advance(Rider);
        for (int i = 1; i < 64; i++)
        {
            var tick = rocket.Advance(Rider);
            Assert.True(rocket.Visible);
            Assert.False(tick.Transfer || tick.ReleasePlayer);
            Assert.Equal(-8, tick.BackgroundDeltaY);
            Assert.Equal(i < 4 ? 0 : (i - 2) / 2, rocket.WhiteLevel);
        }
        var transfer = rocket.Advance(Rider with { PlayerX = 7822, CameraLeft = 7679, LogicCounter = 32 });
        Assert.True(transfer.Transfer && transfer.ReleasePlayer && transfer.Explosion);
        Assert.Equal(new Vector(6127, 96), transfer.PlayerDestination);
        Assert.Equal(new Vector(5984, 0), transfer.CameraDestination);
        Assert.Equal(new Vector(6048, 0), Rocket.CameraMinimum);
        Assert.Equal(new Vector(7680, 792), Rocket.CameraMaximum);
        Assert.False(rocket.Visible);
        Assert.Equal(State.Falling, rocket.Mode);
        for (int i = 0; i < 200; i++)
        {
            var fall = rocket.Advance(Rider with { PlayerY = 767, LogicCounter = 0 });
            Assert.False(fall.Explosion || fall.ExplosionSound || rocket.Visible);
            Assert.False(fall.Transfer || fall.ReleasePlayer || fall.RestoreScreen || fall.FaceRight);
            Assert.Equal(31, rocket.WhiteLevel);
        }
        var landed = rocket.Advance(Rider with { PlayerY = 768, LogicCounter = 0 });
        Assert.True(landed.FaceRight);
        Assert.False(landed.Explosion || landed.ExplosionSound || rocket.Visible);
        Assert.Equal(31, rocket.WhiteLevel);
        Assert.Equal(State.Clearing, rocket.Mode);
        for (int level = 30; level >= 0; level--)
        {
            var clear = rocket.Advance(Rider with { LogicCounter = 0 });
            Assert.False(clear.Explosion || clear.ExplosionSound || rocket.Visible);
            Assert.Equal(level, rocket.WhiteLevel);
            Assert.Equal(level == 0, clear.RestoreScreen);
            Assert.False(clear.Remove);
        }
        Assert.Equal(State.Removing, rocket.Mode);
        Assert.False(rocket.Finished);
        Assert.True(rocket.Advance(Rider).Remove);
        Assert.True(rocket.Finished);
        Assert.Equal(default(Rocket.Output), rocket.Advance(Rider));
        rocket.Initialize((7424, 5040));
        Assert.Equal(State.WaitingForPlayer, rocket.Mode);
        Assert.Equal((0, 0, 0), (rocket.Timer, rocket.Upward, rocket.WhiteLevel));
    }

    // Each pair of seeds brackets a single visit from the X2 white.csv probe.
    [Theory]
    [InlineData(254, 2, 0x1234, 0xE9F6)]
    [InlineData(1, 3, 0x1234, 0xA30D)]
    [InlineData(1, 15, 0xAD99, 0x4D07)]
    [InlineData(254, 62, 0x4EF9, 0xC6AB)]
    [InlineData(1, 63, 0xC4AB, 0xC6AB)]
    [InlineData(0, 63, 0xC4AB, 0xC4AB)]
    public void WhiteSnapshotResumesAtTheNextEffectGate(int firstTick, int elapsed, int before, int after)
    {
        var rocket = Flying();
        for (int i = 0; i < 511; i++) rocket.Advance(Rider);
        var rng = new RNG(0x1234);
        for (int i = 0; i < elapsed; i++) Visit(rocket, rng, i);
        Assert.Equal(before, rng.Value);

        foreach (bool named in new[] { false, true })
        {
            var restored = BossSnapshot.Restore(rocket, named);
            var random = BossSnapshot.Restore(rng, named);
            Assert.Equal(before, random.Value);
            var next = Visit(restored, random, elapsed);
            Assert.Equal(after, random.Value);
            Assert.Equal(elapsed == 63, next.Transfer);
            Assert.Equal(elapsed == 63, next.ReleasePlayer);
            Assert.Equal(elapsed != 63, restored.Visible);
            Assert.Equal((elapsed - 1) / 2, restored.WhiteLevel);
        }

        Rocket.Output Visit(Rocket actor, RNG random, int index)
        {
            var result = actor.Advance(Rider with { LogicCounter = (firstTick + index) & 255 });
            if (result.ExplosionSound) random.NextValue();
            if (result.Explosion)
            {
                random.NextValue();
                random.NextValue();
            }
            return result;
        }
    }

    [Theory]
    [InlineData(73)]
    [InlineData(512)]
    [InlineData(574)]
    [InlineData(575)]
    public void SaveRestoresFractionalFlightAndWhiteTransition(int elapsed)
    {
        var rocket = Flying();
        for (int i = 0; i < elapsed; i++) rocket.Advance(Rider);
        var restored = BossSnapshot.Restore(rocket);
        for (int i = elapsed; i < 620 && !rocket.Finished; i++)
        {
            var input = Rider with { PlayerY = i < 580 ? 96 : 768, LogicCounter = i };
            Assert.Equal(rocket.Advance(input), restored.Advance(input));
            Assert.Equal((rocket.Mode, rocket.Timer, rocket.WhiteLevel, rocket.Upward),
                (restored.Mode, restored.Timer, restored.WhiteLevel, restored.Upward));
            Assert.Equal(rocket.Origin, restored.Origin);
        }
        Assert.True(restored.Finished);
    }
}
