using XSharp.Engine;
using XSharp.Objects.Common;
using XSharp.Objects.X2;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X2RabbitRideArmorControlSourceTests
{
    private sealed class RabbitSourceFactAttribute : FactAttribute
    {
        public RabbitSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Requires a local X2 reference ROM.";
        }
    }

    [RabbitSourceFact]
    public void VehicleAndPilotShareOneClockAndAllFourPunchDescriptorsMatchTheSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("x2", rom.Profile.Game);
        var metadata = NativeAnimationExtractor.Extract(rom, 0x1E, 17);
        Assert.Equal(0x2FD1E0, metadata.Table);
        foreach (int pilot in new[] { 0x6A, 0x6B })
            Assert.Equal(metadata.Table, rom.Number(0x2FA000 + pilot * 3, 3));

        var source = new OriginalObjectAnimationData
        {
            RomSha1 = rom.Sha1,
            Table = metadata.Table,
            Segments = metadata.Segments.Select(segment => new OriginalObjectAnimationData.Segment
            {
                Address = segment.Address,
                Bytes = segment.Bytes
            }).ToArray()
        };
        var c = new RabbitRideArmorControl();
        c.Reset(1);
        void Tick(Keys held = Keys.NONE, Keys edge = Keys.NONE, bool floor = true)
            => c.Step(held, edge, floor, false, false);

        // Compare the semantic clock with a separate interpreter of the supplied
        // three-byte records. Entry selection and advance are distinct calls.
        void Run(int pose, int updates, Keys held = Keys.NONE, Keys edge = Keys.NONE,
            bool floor = true, bool advance = true)
        {
            var clock = new OriginalObjectAnimation();
            clock.Set(pose, source);
            for (int tick = 0; tick < updates; tick++)
            {
                Tick(held, tick == 0 ? edge : Keys.NONE, floor);
                if (advance)
                    clock.Advance(source);
                Assert.Equal((int)clock.Frame, c.Image);
                if (c.Mounted)
                    Assert.Equal(pose, (int)c.RiderPose);
                Assert.Equal((clock.Flags & 0x40) != 0, c.PunchActive);
                if (!c.PunchActive)
                    continue;
                int stage = (clock.Flags >> 4) & 3;
                int weapon = (clock.Flags & 8) != 0 ? 0x1A : 0x19;
                Assert.Equal((stage, weapon), (c.PunchStage, (int)c.PunchKind));
                int record = 0x06BA3D + 4 * stage;
                Assert.Equal(-(sbyte)rom.Number(record) * c.Facing, c.PunchX);
                Assert.Equal(rom.Number(record + 1), c.PunchY);
                Assert.Equal(rom.Number(record + 2), c.PunchHalfWidth);
                Assert.Equal(rom.Number(record + 3), c.PunchHalfHeight);
                Assert.Equal(rom.Number(0x06F4C8 + weapon), c.PunchDamage);
            }
        }

        Run(9, 2, advance: false);
        Assert.True(c.Mount());
        Run(9, 29);
        Tick();
        Run(0, 1, advance: false);
        Tick(Keys.RIGHT, Keys.RIGHT);
        Run(1, 54, Keys.RIGHT);
        Tick();
        Tick(Keys.SHOT, Keys.SHOT);
        Run(2, 18);
        Tick();
        Tick(Keys.JUMP, Keys.JUMP);
        Run(3, 1, Keys.JUMP, floor: false, advance: false);
        Tick(Keys.JUMP, Keys.SHOT, false);
        Run(5, 18, Keys.JUMP, floor: false);
        Tick();
        Run(4, 14);
        Tick();
        Run(6, 18, Keys.DASH, Keys.DASH);
        Tick(Keys.DASH, Keys.SHOT);
        Run(8, 18, Keys.DASH);
        Tick(Keys.DASH);
        Tick();
        Run(7, 20);
        Tick();

        foreach (bool boosted in new[] { false, true })
        {
            for (int i = 0; i < 61; i++)
                Tick(Keys.SHOT);
            Run(11, 7, Keys.SHOT);
            if (boosted)
            {
                Tick(Keys.SHOT | Keys.DASH, Keys.DASH);
                Run(12, 7, Keys.SHOT | Keys.DASH);
            }
            Run(boosted ? 16 : 15, 16);
            Run(14, 3);
            Tick();
        }
        Tick(Keys.UP | Keys.JUMP, Keys.JUMP);
        Run(10, 16);
    }
}
