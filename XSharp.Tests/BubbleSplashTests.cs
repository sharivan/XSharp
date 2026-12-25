using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class BubbleSplashTests
{
    private sealed class X2SourceFactAttribute : FactAttribute
    {
        public X2SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM.";
        }
    }

    private static Stream Open() => typeof(BubbleSplashTests).Assembly.GetManifestResourceStream(BaseEngine.BubbleResource)!;

    [Fact]
    public void RepeatTimerLeavesLegacyPlayerSnapshotsUnchanged()
    {
        var timer = typeof(XSharp.Engine.Entities.Player).GetField("bubbleRepeat",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.NotNull(timer);
        Assert.True(timer.IsDefined(typeof(XSharp.Serialization.NamedSnapshotOnlyAttribute), false));
    }

    [Fact]
    public void MissingRepeatTimerUsesFullFirstDelayThenRepeatsEveryOtherTick()
    {
        int remaining = 0;
        for (int held = 1; held <= 10; held++)
            Assert.Equal(held >= 4 && held % 2 == 0, X2BubbleProgram.AdvanceRepeat(ref remaining));
        remaining = 1; // A partially consumed delay restored from a newer save.
        Assert.True(X2BubbleProgram.AdvanceRepeat(ref remaining));
        Assert.Equal(2, remaining);
    }

    [X2SourceFact]
    public void EachPoseUsesTheTwoOriginalTileRowsAndTheX2Palette()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        using var stream = Open();
        var poses = BaseEngine.ReadWeaponPoses(stream, 32);
        byte[] palette = rom.Read(0x05BA60, 32);
        for (int frame = 0; frame < 32; frame++)
        {
            var pose = poses.Frames[frame];
            Assert.Equal((8, 8, 16, 16), (pose.X, pose.Y, pose.Width, pose.Height));
            int transfer = 0x059D7A + rom.Number(0x059D7A + frame * 2, 2);
            for (int row = 0; row < 2; row++, transfer += 6)
            {
                byte[] data = rom.Read(rom.Number(transfer + 1, 3), 64);
                for (int y = 0; y < 8; y++)
                for (int x = 0; x < 16; x++)
                {
                    int index = 0;
                    for (int plane = 0; plane < 4; plane++)
                        index |= (data[32 * (x / 8) + 2 * y + 16 * (plane / 2) + plane % 2] >> (7 - x % 8) & 1) << plane;
                    int rgb = BitConverter.ToUInt16(palette, 2 * index);
                    int color = index == 0 ? 0 : unchecked((int)0xFF000000) |
                        (rgb % 32 * 8 << 16) | (rgb / 32 % 32 * 8 << 8) | (rgb / 1024 % 32 * 8);
                    Assert.Equal(color, pose.Pixels[(row * 8 + y) * 16 + x]);
                }
            }
        }
        using var reader = new BinaryReader(stream);
        Assert.Equal(rom.Read(0x05CC60, 32), reader.ReadBytes(32));
        Assert.Equal(rom.Read(0x2FECE0, 242), reader.ReadBytes(242));
        Assert.Equal(rom.Read(0x06B6B2, 27), reader.ReadBytes(27));
        Assert.Equal(rom.Read(0x06B841, 14), reader.ReadBytes(14));
        Assert.Equal(rom.Read(0x06B85D, 175), reader.ReadBytes(175));
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal(0x018FDB, rom.Number(0x00F982, 3));
        Assert.Equal(0x019F1D, rom.Number(0x00F9AF, 3));
        Assert.Equal(32, rom.Number(0x06AF2C, 2));
        Assert.Equal(0, rom.Number(0x06AF42, 2));
        Assert.Equal(7, rom.Number(0x06AF58));
        foreach (int box in new[] { 0x06B6AE, 0x06B83D })
            Assert.Equal(new byte[] { 0, 0, 7, 7 }, rom.Read(box, 4));
    }

    [X2SourceFact]
    public void OrdinaryBurstRequestsExpandingVaporOnlyWithFloatTimeRemaining()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        // LDA $37, BEQ to RTS, JSR $9130. The charged selector returns directly.
        Assert.Equal(Convert.FromHexString("A537F00320309160"), rom.Read(0x01910F, 8));
        Assert.Equal(Convert.FromHexString("2290C60860"), rom.Read(0x01A0DC, 5));
        Assert.Equal(0x00DA97, rom.Number(0x019131, 3)); // Allocate a large effect.
        int actor = rom.Number(0x01913A);
        Assert.Equal(0x31, actor);
        Assert.Equal(Convert.FromHexString("9E0B00"), rom.Read(0x01913E, 3)); // STZ subtype.
        int dispatch = rom.Number(0x00F653 + actor * 2, 2);
        Assert.Equal(0x01F177, rom.Number(dispatch + 1, 3));
    }

    [X2SourceFact]
    public void ChargedContactIsEnabledBeforeTheFirstOrbitDraw()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal(0xA02B, rom.Number(0x01A01F, 2)); // Child initializer.
        Assert.Equal(Convert.FromHexString("6430"), rom.Read(0x01A033, 2)); // STZ +$30.
        Assert.Equal(Convert.FromHexString("A93DB88520"), rom.Read(0x01A042, 5)); // Hit descriptor.
        // The receiver checks its own +$0E, then each weapon's occupied and disabled bytes.
        Assert.Equal(Convert.FromHexString("A50EF024A2D810E220BD0000F00EBD3000D0092265D808"), rom.Read(0x08D7A8, 23));
        Assert.Equal(Convert.FromHexString("BC2000D0037A186B"), rom.Read(0x08D86D, 8));
        // Both branches return. Only the next dispatch runs motion and submits a sprite.
        Assert.Equal(Convert.FromHexString("C637D004A90285026B"), rom.Read(0x01A095, 9));
        Assert.Equal(0x00D9AF, rom.Number(0x01A0AC, 3));
        Assert.Equal(0x00D859, rom.Number(0x01A0B8, 3));
    }

    [Fact]
    public void MotionAndAnimationSelectorsCoverAllSevenSlotsAndAllLaunchRolls()
    {
        using var stream = Open();
        var poses = BaseEngine.ReadWeaponPoses(stream, 32);
        stream.Position += 32;
        var program = new X2BubbleProgram(stream);
        var animation = new NativeSpriteAnimation();
        for (int i = 0; i < 16; i++)
        {
            int script = program.Flight(i);
            Assert.Equal(2 + i % 9, script);
            Assert.InRange(program.Burst(script), 11, 13);
        }
        for (int slot = 1; slot <= 7; slot++)
        {
            Assert.Equal(new[] { 2, 3, 5, 6, 8, 9, 8 }[slot - 1], program.Orbit(slot, false));
            Assert.Equal(new[] { 13, 11, 12, 13, 11, 12, 13 }[slot - 1], program.Orbit(slot, true));
        }
        for (int selector = 1; selector < 14; selector++)
        {
            animation.Set(X2BubbleProgram.Table, selector, program.Read);
            for (int t = 0; t < 64; t++)
            {
                Assert.Contains(poses.Frames[animation.Frame].Pixels, p => p != 0);
                if (selector == 1) Assert.Equal(t < 5 ? 1 : 2, animation.Frame);
                animation.Advance(0x2F0000, program.Read);
            }
        }
        for (int i = 0; i < 29; i++)
        {
            var step = program.Motion(i);
            Assert.Equal(2, step.Duration);
            Assert.True(step.Priority is 2 or 4);
        }
        Assert.Equal(0, program.Motion(29).Duration);
        Assert.Equal(FixedSingle.FromSubpixels(1664), program.Motion(0).Speed.X);
        Assert.Equal(FixedSingle.FromSubpixels(-384), program.Motion(0).Speed.Y);
        Assert.Equal(FixedSingle.FromSubpixels(-767), X2BubbleProgram.LaunchSpeed(-2, 255, false));
        Assert.Equal(FixedSingle.FromSubpixels(256), X2BubbleProgram.LaunchSpeed(0, 0, true));
    }
}
