using System.Security.Cryptography;
using XSharp.Bosses.X2;
using Xunit;
using Virus = XSharp.Bosses.X2.X2SigmaVirusControl;
using Phase = XSharp.Bosses.X2.X2SigmaVirusControl.Phase;

namespace XSharp.Tests;

public sealed class X2SigmaVirusControlTests
{
    private static readonly Virus.Input Ready = new(3632, 3503, true) { PlayerReady = true };

    // test_x2_bank2a_sigma. The move to camera + 48 is allowed to take
    // any number of player passes. Rotation begins only after both waits.
    [Fact]
    public void TheSecondGreetingAndSpinEndOnTheFirstVulnerableVisit()
    {
        var body = new Virus();
        for (int i = 0; i < 6; i++)
            Assert.False(body.Advance(Ready with { Grounded = false }).Align);
        for (int t = 1; t <= 484; t++)
        {
            var result = body.Advance(Ready with { PlayerReady = t >= 58 });
            Assert.Equal(t == 1, result.Align);
            Assert.Equal(t == 59 ? (byte?)0x2E : null, result.Music);
            Assert.Equal(t >= 186, body.Visible);
            Assert.Equal(t >= 483, body.Contact);
            Assert.Equal(t == 483, result.Release);
            Assert.Equal(System.Math.Clamp(t - 186, 0, 136), body.Scale);
            Assert.Equal(t is >= 187 and < 357 ? 3 * (t - 186) & 127 : 0, body.Yaw);
            Assert.Equal(t >= 357 ? (t - 356) & 63 : 0, body.Bias);
        }
        Assert.Equal((Phase.Fight, 4, 0, 64, 28), (body.State, body.Action, body.Step, body.Health, body.Receiver));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    public void DamagePulsesOnlyTheBackgroundOnTheSchedulerClock(int phase, bool lethal)
    {
        var body = Active();
        Assert.False(body.ReceiveAppliedDamage(0));
        body.AdvanceBackground(0);
        Assert.Equal(1, body.BackgroundMosaicSize);
        Assert.Equal(lethal, body.ReceiveAppliedDamage(lethal ? 64 : 1));
        int[] sizes = [1, 2, 3, 4, 5, 4, 3, 2, 1];
        for (int n = 0, index = 0; n < 40; n++)
        {
            int clock = (252 + phase + n) & 255;
            body.AdvanceBackground(clock);
            if ((clock & 3) == 0 && index < 8) index++;
            Assert.Equal(sizes[index], body.BackgroundMosaicSize);
        }
    }

    [Fact]
    public void ASecondAcceptedHitRestartsTheTableWithoutResettingTheClock()
    {
        var body = Active();
        Assert.False(body.ReceiveAppliedDamage(1));
        for (int clock = 0; clock <= 12; clock++) body.AdvanceBackground(clock);
        Assert.Equal(5, body.BackgroundMosaicSize);
        Assert.False(body.ReceiveAppliedDamage(1));
        body.AdvanceBackground(13);
        Assert.Equal(5, body.BackgroundMosaicSize);
        body.AdvanceBackground(16);
        Assert.Equal(2, body.BackgroundMosaicSize);
    }

    private static Virus Active()
    {
        var body = new Virus();
        for (int t = 1; t <= 427; t++)
        {
            var result = body.Advance(Ready);
            Assert.Equal(t == 427, result.Release);
        }
        return body;
    }

    [Fact]
    public void TwoWireframeCommandsShareTheSameSurface()
    {
        if (!X2SigmaVirus.HasGeometry && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
            return;
        Assert.True(X2SigmaVirus.HasGeometry);
        var body = Active();
        var closed = new byte[96 * 96];
        X2SigmaVirus.DrawWireframe(body, closed);
        Assert.Contains((byte)1, closed);
        Assert.Contains((byte)2, closed);
        Assert.All(closed, index => Assert.InRange(index, (byte)0, (byte)3));
        var open = new byte[closed.Length];
        for (int i = 0; i < 300 && body.Jaw >= 0; i++) body.Advance(Ready);
        Assert.Equal(-1, body.Jaw);
        X2SigmaVirus.DrawWireframe(body, open);
        Assert.NotEqual(closed, open);
        Assert.Contains(open, pixel => pixel != 0);
    }

    [Fact]
    public void TheVirusAndRecoveryRowsTreatTheSameWeaponDifferently()
    {
        for (int column = 0; column < 38; column++)
        {
            int expected = column switch
            {
                2 or 3 or 21 or 29 => 1,
                4 or 12 => 2,
                36 => 7, 37 => 127,
                _ => 128
            };
            Assert.Equal(expected, Virus.Response(28, column));
            Assert.Equal(CrystalSnailContact.Response(5, column), Virus.Response(5, column));
        }
    }

    [Fact]
    public void AChaseAlternatesTheBeamAndThePair()
    {
        var body = Active();
        int beam = 0, shots = 0, sounds = 0, impacts = 0;
        for (int t = 0; t < 1000; t++)
        {
            var result = body.Advance(Ready);
            if (result.StartBeam)
            {
                Assert.Equal((12, 14, 105, -9), (body.Action, body.Step, body.Timer, body.Jaw));
                Assert.Equal(0, shots);
            }
            if (result.Sound == 0x77) sounds++;
            if (result.Sweep)
            {
                Assert.Equal(beam % 9 == 0, result.Sound == 0x77);
                Assert.Equal(beam % 8 == 0, result.FloorBurstX.HasValue);
                if (result.FloorBurstX is int x)
                {
                    Assert.Equal(body.X + 16, x);
                    impacts++;
                }
                beam++;
            }
            else Assert.Null(result.FloorBurstX);
            if (result.EndBeam) Assert.Equal((105, 12, 14), (beam, sounds, impacts));
            if (result.Projectiles)
            {
                Assert.Equal((10, 10, 31, -9), (body.Action, body.Step, body.Timer, body.Jaw));
                shots++;
            }
            if (shots == 1 && body.Action == 2) break;
        }
        Assert.Equal((105, 1, 0, 2), (beam, shots, body.Jaw, body.Action));
    }

    [Theory]
    [InlineData(16, 3, 4)]
    [InlineData(15, 3, 8)]
    [InlineData(15, 2, 6)]
    public void OnlyLowHealthDrawsABranch(int hp, byte value, int action)
    {
        var body = Active();
        Assert.False(body.ReceiveAppliedDamage(64 - hp));
        body.FinishScan();
        Assert.Equal(5, body.Receiver);
        int draws = 0;
        var input = Ready with { Random = () => { draws++; return value; } };
        body.Advance(input);
        Assert.Equal((hp < 16 ? 1 : 0, action), (draws, body.Action));
        for (int t = 1; t <= 29; t++)
        {
            if (t > 1) body.Advance(input);
            body.FinishScan();
            Assert.Equal(t == 29 ? 28 : 5, body.Receiver);
        }
        if (action != 6) return;
        Assert.False(body.Contact);
        Assert.False(body.Visible);
        for (int t = 0; t < 80 && body.Action != 14; t++) body.Advance(input);
        Assert.Equal((14, 114, Ready.PlayerX, Ready.PlayerY), (body.Action, body.Segments, body.X, body.Y));
        body.Advance(input);
        for (int t = 1; t <= 120; t++)
        {
            body.Advance(input with { PlayerX = Ready.PlayerX + t / 3 });
            Assert.Equal((14, Ready.PlayerX + t / 3, 3 * t & 255), (body.Action, body.X, body.Yaw));
        }
        for (int t = 1; t <= 30; t++)
        {
            body.Advance(input);
            Assert.Equal(14, body.Action);
            body.Advance(input with { ButtonPressed = true });
            Assert.Equal(t < 30 ? 14 : 2, body.Action);
        }
    }

    // $2A:D939. Compare the submitted head and jaw poses separately
    // from their combined 144 two-plane tiles, in CX4 memory order.
    [Fact]
    public void RedVirusReturnsAtTheCenterAndRebuildsOneSegmentPerVisit()
    {
        if (!X2SigmaVirus.HasGeometry && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
            return;
        Assert.True(X2SigmaVirus.HasGeometry);
        using var commands = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var tiles = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var body = Active();
        Assert.True(body.ReceiveAppliedDamage(127));
        var indices = new byte[96 * 96];
        var planes = new byte[2304];
        for (int t = 1; t <= 996; t++)
        {
            body.Advance(Ready);
            if (t < 435) continue;
            Assert.Equal(t is >= 495 and <= 995, body.Visible);
            if (!body.Visible) continue;
            Assert.Equal((3712, 3456, 6), (body.X, body.Y, body.Colors));
            Assert.Equal(System.Math.Min(t - 494, 114), body.Segments);
            commands.AppendData(new byte[] { (byte)body.Pitch, (byte)body.ViewYaw, (byte)body.Roll,
                (byte)body.Scale, (byte)body.Segments, (byte)(body.Pitch + body.Jaw), 31 });
            X2SigmaVirus.DrawWireframe(body, indices);
            Array.Clear(planes);
            for (int y = 0; y < 96; y++)
            for (int x = 0; x < 96; x++)
            {
                int pixel = indices[96 * y + x];
                int offset = (y / 8) * 192 + (x / 8) * 16 + (y % 8) * 2;
                if ((pixel & 1) != 0) planes[offset] |= (byte)(128 >> (x % 8));
                if ((pixel & 2) != 0) planes[offset + 1] |= (byte)(128 >> (x % 8));
            }
            tiles.AppendData(planes);
        }
        Assert.Equal("5F1E6A28EE199AB62D12B0534DB6FCD02BA1326303F5782FE478F2E332AF87B3", Convert.ToHexString(commands.GetHashAndReset()));
        Assert.Equal("4793FA79154201D3446298D15929081B40F246BEED3A641D73820BC00EF1B57C", Convert.ToHexString(tiles.GetHashAndReset()));
    }

    // test_x2_room_effects.py observes $1F72 = FF throughout. The task
    // never reaches 5, so the ordinary defeat path would hang at the end.
    [Fact]
    public void TheLastMessagePrecedesTheShortPaletteAndTheSingleClear()
    {
        var body = Active();
        Assert.True(body.ReceiveAppliedDamage(127));
        int[] transitions = [1, 121, 122, 123, 435, 495, 608, 621, 634, 642, 651, 660, 668, 677, 686, 694, 699, 704,
            712, 725, 738, 746, 755, 764, 772, 781, 790, 798, 803, 808, 816, 829, 860, 996, 1236, 1237];
        for (int t = 1; t <= 1237; t++)
        {
            var result = body.Advance(Ready);
            Assert.Equal(Phase.Defeat, body.State);
            int index = transitions.Count(v => v <= t);
            Assert.Equal(index < 10 ? 2 * index : index < 31 ? 14 + 2 * ((index - 10) % 3) : (index - 21) * 2, body.Action);
            Assert.Equal(t switch
            {
                123 or 312 or 501 or 608 => (byte?)0x7B,
                996 => 0x7C,
                _ => null
            }, result.Sound);
            Assert.Equal(t == 1, result.Hold);
            Assert.Equal(t == 121, result.Resume);
            Assert.Equal(t == 1237, result.Message);
            Assert.Equal(t >= 996, result.Particles);
            Assert.Null(body.PaletteTick);
            Assert.False(result.Clear);
        }
        for (int t = 0; t < 75; t++)
        {
            body.Advance(Ready with { MessageOpen = true });
            Assert.Null(body.PaletteTick);
        }
        for (int t = 0; t <= 311; t++)
        {
            var result = body.Advance(Ready with { PaletteDone = body.PaletteTick >= 246 });
            Assert.Equal(t == 310, result.Clear);
        }
        Assert.Equal(Phase.Done, body.State);
    }
}
