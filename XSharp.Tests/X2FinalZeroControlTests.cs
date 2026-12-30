using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using Xunit;
using Phase = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Tests;

public sealed class X2FinalZeroControlTests
{
    private static X2HunterAnimation? Original()
    {
        using var source = typeof(X2FinalZeroControlTests).Assembly.GetManifestResourceStream("Objects/X2/X2FinalZero.bin");
        if (source == null && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return null;
        Assert.NotNull(source);
        source.Seek(-293, SeekOrigin.End);
        var bytes = new byte[293];
        source.ReadExactly(bytes);
        return new(bytes, 26, 54);
    }

    private static X2FinalZeroControl.Input Entry(bool allParts) =>
        new(3648, 440, 3584, true, allParts, (_, y) => y >= 464 ? (CollisionData)0x3F : CollisionData.NONE);

    [Fact]
    public void TheSwordReplacementNeedsThePositionThenBothCameraAndSupportThenGraphics()
    {
        if (Original() is not { } bank) return;
        var control = new X2FinalZeroControl();
        var input = Entry(false);
        Assert.False(control.Advance(input with { PlayerX = 3647 }, bank).Seal);
        Assert.True(control.Advance(input with { Grounded = false }, bank).Seal);
        Assert.False(control.Advance(input with { Grounded = false }, bank).Align);
        Assert.False(control.Advance(input with { CameraX = 3583 }, bank).Align);
        Assert.False(control.Advance(input with { CameraX = 3585 }, bank).Align);
        var load = control.Advance(input, bank);
        Assert.True(load.Load && load.Align);
        Assert.False(control.Advance(input with { GraphicsBusy = true }, bank).Project);
        Assert.True(control.Advance(input, bank).Project);
    }

    // test_x2_bank29_fortress and test_x2_bank29_reunion execute $29:BA44
    // and the text worker separately. Here the input supplies only its busy bit.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheReplacementTakesOnlyTheChosenRoute(bool parts)
    {
        if (Original() is not { } bank) return;
        var control = new X2FinalZeroControl();
        var input = Entry(parts);
        var contacts = new List<int>();
        var hp = new List<int>();
        var dialogue = new List<(int, byte)>();
        var music = new List<(int, byte)>();
        int end = parts ? 2112 : 921;
        for (int visit = 2; visit <= end; visit++)
        {
            var previous = control.State;
            var step = control.Advance(input with
            {
                MessageOpen = visit is > 384 and < 696 or > 895 and < 1321 or > 1441 and < 1761 or > 1880 and < 2069
            }, bank);
            if (previous == Phase.Drop && control.State != previous)
            {
                Assert.Equal(441, control.Y);
                contacts.Add(visit);
            }
            if (step.Message is byte message) dialogue.Add((visit, message));
            if (step.Music is byte track) music.Add((visit, track));
            if (control.Health > hp.Count) hp.Add(visit);
            Assert.Equal(visit == end, step.Release);
            if (parts)
            {
                Assert.Equal(visit == 696, step.OpenLeft);
                Assert.Equal(visit == 784, step.Explode);
                Assert.Equal(visit == 1819, step.OpenFloor);
                Assert.Equal(visit == 1880, step.OpenRight);
            }
        }
        Assert.Equal(new[] { 240, 270, 295, 317, 336, 353, 369, 383 }, contacts);
        if (parts)
        {
            Assert.Empty(hp);
            Assert.Equal([(384, (byte)0x31), (895, (byte)0x32), (1441, (byte)0x33), (1880, (byte)0x14)], dialogue);
            Assert.Equal([(844, (byte)0x21), (1807, (byte)0x19)], music);
            Assert.Equal((Phase.Done, 3905, 442), (control.State, control.X, control.Y));
        }
        else
        {
            Assert.Equal(Enumerable.Range(0, 32).Select(i => 857 + i * 2), hp);
            Assert.Equal([(384, (byte)0x31)], dialogue);
            Assert.Equal([(797, (byte)0x21)], music);
            Assert.Equal((Phase.Fight, 3760, 441, 9), (control.State, control.X, control.Y, control.Cursor.Selector));
        }
    }

    [Theory]
    [InlineData(-20, -1, X2FinalZeroControl.Attack.Carry, 975, 3642, 248, -2072, 18)]
    [InlineData(-65, 0, X2FinalZeroControl.Attack.Shot, 971, 3760, 0, -4224, 9)]
    [InlineData(-127, 0, X2FinalZeroControl.Attack.Volley, 1023, 3760, 0, -4224, 8)]
    [InlineData(-23, 50, X2FinalZeroControl.Attack.Smash, 983, 3760, 0, -4224, 29)]
    [InlineData(-90, 40, X2FinalZeroControl.Attack.Smash, 1021, 3700, 240, -1568, 29)]
    public void FirstChoiceUsesTheClosedWallsAndTheActualAnimationEvents(int dx, int dy,
        X2FinalZeroControl.Attack choice, int end, int x, int subpixel, int velocity, int pose)
    {
        if (Original() is not { } bank) return;
        var control = new X2FinalZeroControl();
        var input = new X2FinalZeroControl.Input(3760 + dx, 441 - dy, 3584, true, false,
            (x, y) => y >= 464 || y >= 416 && (x < 3600 || x >= 3824) ? (CollisionData)0x3F : CollisionData.NONE);
        for (int t = 2; t <= end; t++)
        {
            control.Advance(input with { PlayerX = t < 922 ? 3648 : input.PlayerX, MessageOpen = t is > 384 and < 696 }, bank);
            if (t == 928) Assert.Equal(1, control.Timer);
            if (t >= 929 && t < end) Assert.Equal(choice, control.Action);
        }
        Assert.Equal(X2FinalZeroControl.Attack.Choose, control.Action);
        Assert.Equal((x * 256 + subpixel, 441), (control.X256, control.Y));
        Assert.Equal((velocity, pose), (control.Horizontal, (int)control.Cursor.Pose));
    }

    [Fact]
    public void LastHitKeepsOnePointAndHandsTheSameActorBackToTheScene()
    {
        if (Original() is not { } bank) return;
        var control = new X2FinalZeroControl();
        var input = Entry(false);
        var lines = new List<(int, byte)>();
        for (int t = 2; t <= 1937; t++)
        {
            var output = control.Advance(input with
            {
                MessageOpen = t is > 384 and < 696 or > 1152 and < 1580 or > 1705 and < 1894,
                PlayerReady = t >= 1056
            }, bank);
            if (t == 922) Assert.True(control.ReceiveAppliedDamage(127, bank));
            if (t >= 922) Assert.Equal(1, control.Health);
            if (output.Message is byte message) lines.Add((t, message));
            Assert.Equal(t == 923, output.Freeze);
            Assert.Equal(t is 3 or 984, output.Align);
            Assert.Equal(t == 1112, output.HideMeter);
            Assert.Equal(t == 1644, output.OpenFloor);
            Assert.Equal(t is 921 or 1937, output.Release);
        }
        Assert.Equal([(384, (byte)0x31), (1152, (byte)0x34), (1705, (byte)0x14)], lines);
        Assert.Equal((Phase.Done, 3905), (control.State, control.X));
    }
}
