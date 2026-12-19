using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using Tracker = XSharp.Bosses.X3.BlastHornetTrackerControl;
using Phase = XSharp.Bosses.X3.BlastHornetTrackerControl.Phase;

namespace XSharp.Tests;

public sealed class X3BlastHornetTrackerControlTests
{
    private static readonly Vector Camera = (0, 0);
    private static readonly Vector Player = (115.75, 108.25);
    private static readonly Box Contact = new(108, 106, 8, 8);

    private static Tracker Start(bool right = true, Vector? origin = null)
    {
        var tracker = new Tracker();
        tracker.Initialize(origin ?? new Vector(100, 100), right);
        Assert.Equal(Phase.Starting, tracker.State);
        tracker.Advance(Camera, Player, new Box(90, 90, 30, 30));
        Assert.Equal(Phase.Seeking, tracker.State);
        Assert.False(tracker.Visible);
        Assert.False(tracker.Finished);
        Assert.Equal(0, tracker.Sound);
        Assert.Equal((300, 10, 48), (tracker.Timer, tracker.RetargetTicks, tracker.RetargetsRemaining));
        Assert.Equal((0, 0), (tracker.Frame, tracker.AnimationAge));
        Assert.Equal(new Box(-6, -6, 12, 12), tracker.Hitbox);
        return tracker;
    }

    [Theory]
    [InlineData(true, 120)]
    [InlineData(false, 80)]
    public void RetargetsAfterMotionEveryTenTurnsEvenWhenDisplayIsSkipped(bool right, int x)
    {
        var tracker = Start(right);
        Assert.Equal(new Vector(100, 100), tracker.Origin);
        for (int i = 1; i <= 9; i++)
        {
            tracker.Advance(Camera, (x, 40), Box.EMPTY_BOX, updateDisplay: (i & 1) != 0);
            Assert.Equal(new Vector(right ? 2 : -2, 0), tracker.Velocity);
            Assert.Equal(10 - i, tracker.RetargetTicks);
            Assert.Equal((i & 1) != 0, tracker.Visible);
            Assert.Equal(i < 7 ? 0 : 3, tracker.Frame);
        }
        var copy = BossSnapshot.Restore(tracker);
        foreach (var current in new[] { tracker, copy })
        {
            current.Advance(Camera, (x, 40), Box.EMPTY_BOX, updateDisplay: false);
            Assert.Equal(new Vector(x, 100), current.Origin);
            Assert.Equal(new Vector(0, -1.5), current.Velocity);
            Assert.Equal((290, 10, 47), (current.Timer, current.RetargetTicks, current.RetargetsRemaining));
            for (int i = 0; i < 10; i++)
                current.Advance(Camera, (x + 40, 85), Box.EMPTY_BOX);
            Assert.Equal(new Vector(x, 85), current.Origin);
            Assert.Equal(new Vector(1.5, 0), current.Velocity);
            Assert.Equal(right, current.Right);
        }
    }

    [Theory]
    [InlineData(108, 106, true)]
    [InlineData(109, 106, false)]
    [InlineData(108, 107, false)]
    [InlineData(88, 86, true)]
    [InlineData(87, 86, false)]
    [InlineData(88, 85, false)]
    public void IntegerHitboxIncludesBothCornersAfterMotion(int left, int top, bool hit)
    {
        var tracker = Start();
        var target = new Box(new FixedSingle(left, 255), new FixedSingle(top, 255), 8, 8);
        tracker.Advance(Camera, Player, target, updateDisplay: false);
        Assert.Equal(hit ? Phase.Acquiring : Phase.Seeking, tracker.State);
        Assert.Equal(hit ? 0x72 : 0, tracker.Sound);
        Assert.Equal(new Vector(102, 100), tracker.Origin);
        Assert.False(tracker.Finished);
    }

    [Theory]
    [InlineData(true, 39)]
    [InlineData(false, 40)]
    public void ContactBeepsOnceAndOnlyTheOldMarkerGrantsLock(bool firstOdd, int turnsToMarker)
    {
        var tracker = Start(origin: new Vector(100.25, 101.5));
        for (int turn = 1; turn <= turnsToMarker; turn++)
        {
            bool odd = (turn % 2 == 1) == firstOdd;
            tracker.Advance(Camera, Player, Contact, updateDisplay: odd);
            Assert.Equal(Phase.Acquiring, tracker.State);
            Assert.False(tracker.Finished);
            Assert.Equal(turn == 1 ? 0x72 : 0, tracker.Sound);
            Assert.Equal(turn == 1 ? new Vector(102.25, 101.5) : new Vector(115.25, 108.5), tracker.Origin);
            Assert.Equal(299, tracker.Timer);
            int ticks = (turn + (firstOdd ? 1 : 0)) / 2;
            Assert.Equal(ticks, tracker.AnimationAge);
            Assert.Equal(ticks switch { < 4 => 1, < 8 => 4, < 12 => 1, < 16 => 4, < 20 => 2, _ => 5 },
                tracker.Frame);
        }

        foreach (var current in new[] { tracker, BossSnapshot.Restore(tracker) })
        {
            current.Advance(Camera, (150, 160), Box.EMPTY_BOX, updateDisplay: false);
            Assert.Equal(Phase.Tracking, current.State);
            Assert.True(current.Locked && current.Finished);
            Assert.False(current.Expired);
            Assert.Equal((2, 2, 0), (current.Selector, current.Frame, current.AnimationAge));
            Assert.Equal(new Vector(150.25, 160.5), current.Origin);
            Assert.Equal(new Vector(2, 0), current.Velocity);
            for (int i = 1; i <= 8; i++)
            {
                current.Advance(Camera, Player, Contact);
                Assert.Equal(i is >= 4 and < 8 ? 5 : 2, current.Frame);
                Assert.Equal(0, current.Sound);
            }
            current.Advance(Camera, Player, Contact, beesReturned: true);
            Assert.Equal(Phase.Retiring, current.State);
            Assert.False(current.Expired);
            current.Advance(Camera, Player, Contact);
            Assert.False(current.Alive);
            Assert.True(current.Locked && current.Expired);
        }
    }

    [Fact]
    public void FinalSeekingTurnStillAcceptsContactButTheNextTurnOnlyMovesAndExpires()
    {
        var tracker = Start();
        for (int turn = 1; turn <= 299; turn++)
            tracker.Advance(tracker.Origin, tracker.Origin + (20, 0), Box.EMPTY_BOX);
        Assert.Equal(1, tracker.Timer);
        Assert.Equal(new Vector(553.5, 100), tracker.Origin);
        var copy = BossSnapshot.Restore(tracker);
        var target = new Box(550, 96, 12, 8);
        copy.Advance(copy.Origin, (570, 100), target);
        Assert.Equal(Phase.Acquiring, copy.State);
        Assert.Equal(0, copy.Timer);
        Assert.Equal(0x72, copy.Sound);
        Assert.False(copy.Finished);

        tracker.Advance(tracker.Origin, (570, 100), Box.EMPTY_BOX);
        Assert.Equal((0, 10, 18), (tracker.Timer, tracker.RetargetTicks, tracker.RetargetsRemaining));
        Assert.False(tracker.Finished);
        tracker.Advance(tracker.Origin, (570, 100), target);
        Assert.True(tracker.Alive && tracker.Expired && tracker.Finished);
        Assert.False(tracker.Locked);
        Assert.Equal(0, tracker.Sound);
        Assert.Equal(new Vector(556.5, 100), tracker.Origin);
        tracker.Advance(tracker.Origin, (570, 100), target);
        Assert.Equal(new Vector(558, 100), tracker.Origin);
        Assert.Equal(10, tracker.RetargetTicks);
    }

    [Theory]
    [InlineData(-32, -32, true)]
    [InlineData(287, 255, true)]
    [InlineData(-33, 0, false)]
    [InlineData(288, 0, false)]
    [InlineData(0, -33, false)]
    [InlineData(0, 256, false)]
    public void OffscreenRetirementChecksOnlyOddTurnsAndPublishesExpiryOnCleanup(int x, int y, bool visible)
    {
        var tracker = Start();
        tracker.Advance((500, 500), Player, Box.EMPTY_BOX, updateDisplay: false);
        Assert.Equal(Phase.Seeking, tracker.State);
        tracker.Advance((104 - x, 100 - y), Player, Box.EMPTY_BOX);
        Assert.Equal(visible, tracker.Visible);
        Assert.Equal(visible ? Phase.Seeking : Phase.Retiring, tracker.State);
        Assert.False(tracker.Expired);
        tracker.Advance(Camera, Player, Box.EMPTY_BOX);
        Assert.Equal(visible, tracker.Alive);
        Assert.Equal(!visible, tracker.Expired);
    }

    [Fact]
    public void OwnerDefeatSkipsNormalExpiryAndReinitializationClearsTheStatus()
    {
        var tracker = Start();
        tracker.Advance(Camera, Player, Box.EMPTY_BOX, swarmActive: false, updateDisplay: false);
        Assert.Equal(Phase.Retiring, tracker.State);
        tracker.Advance(Camera, Player, Box.EMPTY_BOX);
        Assert.True(tracker.Expired);
        tracker.Initialize((99, 88), false);
        Assert.False(tracker.Finished);
        tracker.Advance(Camera, Player, Box.EMPTY_BOX);
        tracker.Advance(Camera, Player, Contact, interrupted: true);
        Assert.False(tracker.Alive);
        Assert.False(tracker.Finished);
        Assert.Equal(0, tracker.Sound);
        Assert.Equal(new Vector(99, 88), tracker.Origin);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void SourceMatchesTrackerInitializationAndEveryDirection()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        var tracker = Start();
        Assert.Equal(tracker.Timer, rom.Number(0x08A134, 2));
        Assert.Equal(tracker.RetargetTicks, rom.Number(0x08A145));
        Assert.Equal(tracker.RetargetsRemaining, rom.Number(0x08A149));
        int descriptor = 0x060000 | rom.Number(0x08A128, 2);
        Assert.Equal(tracker.Hitbox.Width.Floor(), rom.Number(descriptor + 2) * 2);
        Assert.Equal(tracker.Hitbox.Height.Floor(), rom.Number(descriptor + 3) * 2);
        int scripts = rom.Number(0x3F8000 + 3 * Tracker.Group, 3);
        Assert.Equal(0x3FB1CD, scripts);
        int marker = scripts + rom.Number(scripts + 2, 2);
        int delay = 0;
        while (delay < 24 && rom.Number(marker + 1) < 128)
        {
            delay += rom.Number(marker);
            marker += 3;
        }
        Assert.Equal(20, delay);
        Assert.Equal(5, rom.Number(marker + 2));
        for (int angle = 0; angle < 32; angle++)
        {
            int offset = 0x06E10E + angle * 4;
            int x = unchecked((short)rom.Number(offset, 2));
            int y = unchecked((short)rom.Number(offset + 2, 2));
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(-y)),
                Tracker.VelocityFor(angle));
        }
    }
}
