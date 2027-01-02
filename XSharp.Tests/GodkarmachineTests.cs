using System;
using System.IO;
using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class GodkarmachineTests
{
    private static readonly byte[] Scripts = Load();

    private static byte[] Load()
    {
        using var source = typeof(GodkarmachineTests).Assembly.GetManifestResourceStream("Objects/X3/Godkarmachine.bin")!;
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        return buffer.ToArray()[^254..];
    }

    private static int Read(int address, bool single)
    {
        int i = address - GodkarmachineControl.Scripts;
        return single ? Scripts[i] : Scripts[i] + (Scripts[i + 1] << 8);
    }

    private static GodkarmachineControl Start()
    {
        var c = new GodkarmachineControl();
        for (int i = 0; i < 540; i++)
            if (c.Advance(default, () => throw new InvalidOperationException(), Read).Start) return c;
        throw new InvalidOperationException("Intro did not return control.");
    }

    [Theory]
    [InlineData(4, 5, "5D7A6BFD236A4B72F4279BA04A63317D8B62A8709C84B14A2B1D410760DD3B6F")]
    [InlineData(4, 2, "D34D63070E70AF639DDF9F36E4794439988C7EE9F0BF02D2231150436250D56E")]
    [InlineData(4, 1, "55525627B0A5471591920581BF08DB505DA56969E81BF81F2DC313B757CC4F00")]
    [InlineData(5, 4, "3A3E53773712329C380E67872928472AD42ABA1C8C7636E248ED9E9017FDB0A1")]
    [InlineData(5, 2, "76788ADF297F5178DF7121FBB4B8EFBE368DC808AD3BD91D9F844063D686EFB3")]
    [InlineData(5, 1, "1A57EA52A60A1E0118076E6A812944D29B0065E1975DB03F379FF9AFAA2403D4")]
    public void MovingTheFinalAdvanceMovesTheWindowAcrossTheIdleCycle(int entry, int remaining, string digest)
    {
        var control = new GodkarmachineControl();
        FusionStep Tick() => control.Advance(default, () => throw new InvalidOperationException(), Read);
        for (int i = 0; i < 100 && control.Phase != FusionPhase.Merge; i++) Tick();
        Assert.Equal(FusionPhase.Merge, control.Phase);
        for (int i = 0; i < 29; i++) Tick();

        var wait = new X3PlayerWaitControl();
        wait.Restore(new(X3PlayerWaitControl.Phase.Grounded, 0, entry, (byte)remaining));
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Span<byte> sample = stackalloc byte[5];
        for (int i = 0; i < 65; i++)
        {
            sample[0] = wait.Image;
            sample[1] = wait.Snapshot.Remaining;
            sample[4] = (byte)control.WindowWriteLine(wait);
            wait.Advance(new(true, 0, 0, 0));
            Tick();
            Assert.Equal(FusionPhase.Flash, control.Phase);
            sample[2] = (byte)System.Math.Max(0, 176 - control.FlashRadius);
            sample[3] = (byte)System.Math.Min(255, 176 + control.FlashRadius);
            hash.AppendData(sample);
        }
        Assert.Equal(digest, Convert.ToHexString(hash.GetHashAndReset()));
        Assert.Equal(0, control.WindowWriteLine(wait));
        Tick();
        Assert.Equal(0, control.WindowWriteLine(wait));
    }

    [Fact]
    public void ArrivalWaitsForDialogueBeforeFusionAndFillsInStepsOfTwo()
    {
        var c = new GodkarmachineControl();
        FusionStep Tick(bool talking = false) => c.Advance(default, () => 0, Read, talking);
        Tick();
        Assert.Equal(368, c.ArrivalY);
        Tick();
        Assert.Equal(-48, c.ArrivalY);
        for (int i = 2; i < 32; i++) Tick();
        Assert.Equal(160, c.ArrivalY);
        for (int i = 0; i < 100; i++) Tick(true);
        Assert.Equal(FusionPhase.Dialogue, c.Phase);
        Tick();
        // $07:8BF1 brightens both 16-color rows until the last component
        // reaches white. $8D1E and $8D97 stop moving after 24 visits.
        for (int i = 0; i < 30; i++)
        {
            Assert.Equal(FusionPhase.Merge, c.Phase);
            Assert.Equal(System.Math.Min(i, 24), c.Convergence);
            Tick();
        }
        Assert.Equal(FusionPhase.Flash, c.Phase);
        for (int i = 1; i <= 64; i++)
        {
            Tick();
            Assert.Equal(i < 16 ? i : i < 32 ? 15 + (i - 15) * 2 : 47 + (i - 31) * 4, c.FlashRadius);
        }
        Assert.Equal(FusionPhase.Flash, c.Phase);
        Tick(); // $07:8C5E checks the previous left edge.
        Assert.Equal(FusionPhase.Reveal, c.Phase);
        // Spawn, DMA wait and palette transition, two 30-counts and setup.
        for (int i = 0; i < 335; i++)
        {
            Assert.Equal(FusionPhase.Reveal, c.Phase);
            Assert.False(Tick().Start);
        }
        Assert.Equal(FusionPhase.Filling, c.Phase);
        for (int i = 1; i <= 65; i++)
        {
            Assert.False(Tick().Start);
            Assert.Equal(i / 2, c.Fill);
        }
        Assert.True(Tick().Start);
        Assert.Equal(10, c.Timer);
    }

    [Fact]
    public void SecondVolleyRechecksHeightWithoutAnotherDrawOrAimDelay()
    {
        var c = Start();
        int draws = 0;
        FusionStep Tick(int y) => c.Advance(new(256 + 60, y),
            () => (byte)(draws++ == 0 ? 0 : 1), Read);
        for (int i = 0; i < 31; i++) Assert.False(Tick(175).Charge);
        Assert.True(Tick(175).Charge);
        for (int i = 0; i < 100 && c.Phase != FusionPhase.Recover; i++) Tick(175);
        Assert.Equal(FusionPhase.Recover, c.Phase);
        for (int i = 0; i < 48; i++) Assert.False(Tick(175).Charge);
        Assert.Equal(FusionPhase.Aim, c.Phase);
        Tick(256 + 106);
        Assert.Equal(FusionPhase.Rise, c.Phase);
        Assert.True(Tick(106).Charge);
        Assert.Equal(2, draws);
    }

    [Fact]
    public void ProximityOverridesRandomAndWaitsForBothOrbs()
    {
        var c = Start();
        FusionStep Tick(bool tracking = false) => c.Advance(new(160, 170), () => throw new InvalidOperationException(), Read, tracking: tracking);
        for (int i = 0; i < 10; i++) Tick();
        Assert.Equal(0, c.Pose);
        Assert.False(Tick().Launch);
        Assert.Equal(1, c.Pose);
        Assert.Equal(30, c.Timer);
        for (int i = 1; i <= 30; i++) Assert.Equal(i == 30, Tick().Launch);
        for (int i = 0; i < 100; i++) Tick(true);
        Assert.Equal(FusionPhase.Tracking, c.Phase);
        Tick();
        Assert.Equal(60, c.Timer);
        Assert.Equal(0, c.Pose);
    }

    [Fact]
    public void HookAndPunchUseSeparateAnimationMarkersAndWaitForRetraction()
    {
        var c = Start();
        FusionStep Tick(bool ready = false, bool returned = false) =>
            c.Advance(new(159, 170), () => 1, Read, firstReady: ready, returned: returned);
        for (int i = 0; i < 10; i++) Tick();
        Assert.Equal(FusionPhase.Hook, c.Phase);
        Assert.Equal(0, c.Pose);
        Assert.False(Tick().Grab);
        Assert.Equal(6, c.Pose);
        for (int i = 1; i <= 12; i++) Assert.Equal(i == 12, Tick().Grab);
        Assert.Equal(8, c.Pose);
        Tick(true);
        Assert.Equal(9, c.Pose);
        for (int i = 1; i <= 6; i++) Assert.Equal(i == 6, Tick().Punch);
        Assert.Equal(10, c.Pose);
        Tick(returned: true);
        Assert.Equal(FusionPhase.Idle, c.Phase);
    }

    [Theory]
    [InlineData(-33, false)]
    [InlineData(-32, true)]
    [InlineData(-31, true)]
    [InlineData(31, true)]
    [InlineData(32, false)]
    public void CannonChoosesCountAfterIdleAndComparesHeightAfterAiming(int dy, bool charge)
    {
        var c = Start();
        int draws = 0;
        FusionStep Tick(int y) => c.Advance(new(159, y), () => { draws++; return 0; }, Read);
        for (int i = 0; i < 10; i++) Tick(175);
        Assert.Equal(1, draws);
        Assert.Equal(0, c.Pose);
        Tick(175);
        Assert.Equal(2, draws);
        Assert.Equal(20, c.Timer);
        for (int i = 19; i >= 0; i--)
        {
            Assert.False(Tick(175).Charge);
            Assert.Equal(i, c.Timer);
        }
        Tick(106);
        Assert.Equal(FusionPhase.Rise, c.Phase);
        Assert.Equal(80, c.Timer);
        Assert.Equal(charge, Tick(138 + dy).Charge);
        Assert.Equal(charge ? FusionPhase.Fire : FusionPhase.Rise, c.Phase);
        Assert.Equal(charge ? 138 : 137, c.Y.Floor());
        Assert.Equal(2, draws);
    }

    [Theory]
    [InlineData(138, 1, 0)]
    [InlineData(100, 1, 1)]
    [InlineData(12, 0, 1)]
    public void WaveLaunchDependsOnHeightAndUsesOneMarkerPerVolley(int y, int expected, int impacts)
    {
        var c = Start();
        int fired = 0, landed = 0;
        for (int i = 1; i <= 360; i++)
        {
            var step = c.Advance(new Vector(60, y), () => 0, Read);
            if (step.Wave)
            {
                fired++;
                Assert.Equal(5, c.Pose);
                // $05:8F96 reads the marker set by $04:B94A on visit 37.
                if (y == 138) Assert.Equal(38, i);
            }
            if (step.Impact) landed++;
            if (i > 10 && c.Phase == FusionPhase.Idle) break;
        }
        Assert.Equal(FusionPhase.Idle, c.Phase);
        Assert.Equal(expected, fired);
        Assert.Equal(impacts, landed);
        Assert.Equal(138, c.Y.Floor());
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 USA image.";
        }
    }

    [SourceFact]
    public void DispatchAndReceiverMatchTheSuppliedGame()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x078AA3, rom.LogicEntry(0x45).Entry);
        Assert.Equal(0x058E14, rom.LogicEntry(0x5D).Entry);
        Assert.Equal(0x089A28, rom.Number(rom.Number(0x00F8D8 + 2 * 0x1D, 2) + 1, 3));
        Check(0x078AA3, 0x330, "618CEB910811177E715DA9D3B5D82612A85C8CE7D5CB040358B03F5BFDFA3CAF");
        Check(0x058E14, 0x58A, "F238E0C3EC93AD851001312EA295DC2658CC0BABFD1F5CB5FD1DF009D19501AF");
        Check(0x32F2E9, 0x44D, "CF1611E493C86155598F577617C47C5F2253F1BF67CF39CA21FE873720B440DD");
        Check(0x089A28, 0x2C0, "30F207E43BDD9FC353E8A5ACC4958881D01DD6895AE638F4F304D810500A51DB");
        int row = 0x06E4A5 + rom.Number(0x06E4A5 + 2 * 0x14, 2);
        for (int i = 0; i < 38; i++) Assert.Equal(rom.Number(row + i), GodkarmachineControl.Damage(i));
        Assert.True(rom.Read(0x3FC78F, Scripts.Length).SequenceEqual(Scripts));
        void Check(int address, int length, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
    }
}
