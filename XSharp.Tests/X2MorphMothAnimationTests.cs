using XSharp.Bosses.X2;
using XSharp.Tools.Enemies;
using Xunit;
using Event = XSharp.Bosses.X2.MorphMothControl.Event;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;

using static XSharp.Bosses.X2.MorphMothAnimation;

namespace XSharp.Tests;

public sealed class X2MorphMothAnimationTests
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
        Assert.Equal(178, Verify(0x4E, 0x2FF0C9, 7));
        Assert.Equal(512, Verify(0x4F, 0x2FF154, 16));
        Assert.Equal(808, Verify(0x50, 0x2FF1C4, 12));
        Assert.Equal(64, Verify(0x69, 0x2FF2A5, 2));

        int Verify(int group, int table, int count)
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
                    Assert.InRange(address, start, start + 3 * 14);
                    int duration = rom.Number(address);
                    int expectedFlags = rom.Number(address + 1);
                    int frame = rom.Number(address + 2);
                    for (int tick = 0; tick < duration; tick++)
                    {
                        Assert.Equal(frame, Pose(group, script, age));
                        Assert.Equal(frame, Pose(group, script, elapsed));
                        Assert.Equal(expectedFlags, (int)Flags(group, script, age));
                        Assert.Equal(expectedFlags, (int)Flags(group, script, elapsed));
                        Assert.Equal((expectedFlags & 0x40) != 0, Marker(group, script, age));
                        Assert.Equal((expectedFlags & 0x80) != 0, Terminal(group, script, age));
                        age = Advance(group, script, age);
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
            return total;
        }
    }

    [Theory]
    [InlineData(0x4E, 1, 20, 21, 20)]
    [InlineData(0x4E, 2, 12, 28, 12)]
    [InlineData(0x50, 2, 6, 10, 6)]
    [InlineData(0x50, 4, 16, 32, 0)]
    [InlineData(0x50, 7, 52, 68, 0)]
    [InlineData(0x69, 1, 12, 16, 0)]
    public void TerminalFlagCanPrecedeTheBackwardBranch(int group, int script, int terminal, int period, int loop)
    {
        Assert.False(Terminal(group, script, terminal - 1));
        for (int age = terminal; age < period; ++age)
            Assert.True(Terminal(group, script, age));
        Assert.Equal(loop, Advance(group, script, period - 1));
        Assert.Equal(Pose(group, script, loop), Pose(group, script, period));
    }

    [Fact]
    public void WingsAndBodyUseDistinctClocksEvenWhenFlightRepeats()
    {
        Assert.Equal(15, Pose(0x50, 1, 8));
        Assert.Equal(3, Pose(0x50, 1, 40));
        Assert.Equal(4, Pose(0x50, 1, 96));
        int[] wings = [1, 0, 2, 0];
        for (int age = 0; age < 96; age++)
        {
            Assert.Equal(wings[(age / 8) % 4], Pose(0x50, 0, age));
            Assert.Equal(2, Pose(0x50, 3, age));
            Assert.Equal(1, Pose(0x50, 6, age));
        }
    }

    [Fact]
    public void AdultActionsUsePreTickFlagsAndAdvanceTheNewSelectorImmediately()
    {
        var body = new MorphMothControl();
        body.Initialize(0x1480, 0x0710, false, false);
        int age = 0;
        void Tick(MorphMothControl.Inputs input = default)
        {
            bool ended = Terminal(body.Adult ? 0x50 : 0x4E, body.Script, age);
            body.Advance(input with { ScriptEnded = ended }, signal =>
            {
                if (signal.Kind == Event.Script)
                    age = 0;
                if (signal.Kind == Event.AdvanceScript)
                    age = Advance(body.Adult ? 0x50 : 0x4E, body.Script, age);
            });
        }

        void Repeat(int count)
        {
            for (int i = 0; i < count; i++) Tick();
        }

        Repeat(2 + 96 + 1 + 66);
        Assert.Equal(Phase.StartSwing, body.State);
        Tick(new() { Damage = 32 });
        Tick();
        Tick(new() { Contacts = MorphMothControl.Contact.Ground });
        Tick(new() { ThreadLength = 1 });
        Repeat(128 + 29 + 120 + 3);
        Assert.Equal(Phase.Flight, body.State);
        Tick(new() { PlayerY = (ushort)((body.Y >> 8) + 128) });
        Tick();
        Assert.Equal(Phase.Fold, body.State);
        Assert.Equal(1, age);
        Repeat(5);
        Assert.Equal(Phase.Fold, body.State);
        Assert.Equal(6, age);
        Tick();
        Assert.Equal(Phase.Dive, body.State);
        Assert.Equal(1, age);
        Repeat(15);
        Assert.Equal(Phase.Dive, body.State);
        Assert.Equal(16, age);
        Tick();
        Assert.Equal(Phase.Sweep, body.State);
        Assert.Equal(1, age);
        Tick(new() { OnScreen = true, Contacts = MorphMothControl.Contact.Left });
        Assert.Equal(Phase.StartBeam, body.State);
        Tick();
        Repeat(6);
        Assert.Equal(Phase.Traverse, body.State);
        Repeat(48);
        Assert.Equal(Phase.Aim, body.State);
        Repeat(51);
        Assert.Equal(Phase.Aim, body.State);
        Assert.Equal(52, age);
        Tick();
        Assert.Equal(Phase.Beam, body.State);
        Assert.Equal(1, age);
    }
}
