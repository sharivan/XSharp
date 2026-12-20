using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;

using static XSharp.Bosses.X2.FlameStagAnimation;

namespace XSharp.Tests;

public sealed class X2FlameStagAnimationTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }

    [SourceFact]
    public void EverySelectorMatchesTheRomAcrossTwoBackwardBranches()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);
        Check(0x58, 0x2FC17D, 27, 720, Pose, Flags, Terminal, Advance);
        Check(0x59, 0x2FC33C, 8, 363, ProjectilePose, ProjectileFlags, ProjectileTerminal, AdvanceProjectile);

        void Check(int group, int table, int count, int samples, Func<int, int, int> pose,
            Func<int, int, byte> flags, Func<int, int, bool> terminal, Func<int, int, int> advance)
        {
            Assert.Equal(table, rom.Number(0x2FA000 + 3 * group, 3));
            Assert.Equal(count * 2, rom.Number(table, 2));
            int total = 0;
            for (int script = 0; script < count; script++)
            {
                int start = table + rom.Number(table + 2 * script, 2);
                int address = start, age = 0, elapsed = 0, wraps = 0;
                while (wraps < 2)
                {
                    Assert.InRange(address, start, start + 3 * 13);
                    int duration = rom.Number(address);
                    int expectedFlags = rom.Number(address + 1);
                    int frame = rom.Number(address + 2);
                    for (int tick = 0; tick < duration; tick++)
                    {
                        Assert.Equal(frame, pose(script, age));
                        Assert.Equal(frame, pose(script, elapsed));
                        Assert.Equal(expectedFlags, (int)flags(script, age));
                        Assert.Equal(expectedFlags, (int)flags(script, elapsed));
                        Assert.Equal((expectedFlags & 0x80) != 0, terminal(script, age));
                        age = advance(script, age);
                        elapsed++;
                        total++;
                    }

                    address += 3;
                    if ((expectedFlags & 0x80) == 0)
                        continue;

                    address += unchecked((short)rom.Number(address, 2));
                    int loop = 0;
                    for (int step = start; step < address; step += 3)
                        loop += rom.Number(step);
                    Assert.Equal(loop, age);
                    wraps++;
                }
            }
            Assert.Equal(samples, total);
        }
    }

    [Theory]
    [InlineData(4, 3371, 407)]
    [InlineData(12, 1357, 1176)]
    public void EntryOverwritesTheTemporaryCameraPositionBeforeTheFirstMovement(int stage, int x, int y)
    {
        var body = new FlameStagControl((byte)stage);
        var input = new FlameStagControl.Input(x, y, 256);
        body.Advance(input, _ => throw new InvalidOperationException());
        body.Advance(input, _ => throw new InvalidOperationException());
        Assert.Equal((x, y - 128, 0, 35), (body.X, body.Y, body.AnimationAge, Pose(body.Animation, body.AnimationAge)));

        body.Advance(input, p => new(p.X256, p.Y256, Wall: true));
        Assert.Equal((x + 7, ((y - 128) << 8) + 64), (body.X, body.Y256));
        Assert.Equal((1, 36), (body.AnimationAge, Pose(body.Animation, body.AnimationAge)));
        for (int i = 0; i < 14; i++)
            body.Advance(input, _ => throw new InvalidOperationException());
        Assert.True(body.Marker);
        Assert.Equal((15, 40), (body.AnimationAge, Pose(body.Animation, body.AnimationAge)));
        body.Advance(input, _ => throw new InvalidOperationException());
        Assert.Equal((1, 35), (body.AnimationAge, Pose(body.Animation, body.AnimationAge)));
    }

    [Fact]
    public void SwingSignalsGrabWithoutChangingPoseOrHeadAnchor()
    {
        Assert.Equal(28, Pose(7, 6));
        Assert.Equal(28, Pose(7, 7));
        Assert.Equal(0x21, (int)Flags(7, 6));
        Assert.Equal(0x61, (int)Flags(7, 7));
        Assert.Equal(0x22, (int)Flags(7, 8));
        Assert.False(Terminal(7, 18));
        Assert.True(Terminal(7, 19));
        Assert.Equal(19, Advance(7, 19));
        Assert.Equal(31, Pose(7, 65));
    }

    [Theory]
    [InlineData(1, 4, 2)]
    [InlineData(3, 6, 8)]
    [InlineData(5, 4, 13)]
    [InlineData(21, 10, 54)]
    public void LinkedFlamesRestartAfterTheNativePeriod(int script, int period, int firstPose)
    {
        Assert.Equal(firstPose, Pose(script, 0));
        Assert.Equal(0, Advance(script, period - 1));
        Assert.Equal(firstPose, Pose(script, 3 * period));
    }

    [Fact]
    public void TrailCollisionChangesBeforeTheTerminalStep()
    {
        Assert.Equal(27, ProjectilePose(6, 0));
        Assert.Equal(0, ProjectileFlags(6, 5) & 15);
        Assert.Equal(4, ProjectileFlags(6, 6) & 15);
        Assert.Equal(8, ProjectileFlags(6, 24) & 15);
        Assert.Equal(4, ProjectileFlags(6, 30) & 15);
        Assert.Equal(8, ProjectileFlags(6, 36) & 15);
        Assert.False(ProjectileTerminal(6, 53));
        Assert.True(ProjectileTerminal(6, 54));
        Assert.Equal(33, ProjectilePose(6, 54));
        Assert.Equal(0, AdvanceProjectile(6, 58));
        Assert.Equal(21, AdvanceProjectile(0, 21));
    }
}
