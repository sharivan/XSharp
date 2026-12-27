using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Serialization;
using Xunit;
using P = XSharp.Engine.Entities.PlayerState;

namespace XSharp.Tests;

public sealed class X2PlayerAnimationControlTests
{
    private static X2PlayerAnimationControl Create()
    {
        var memory = new byte[0x2000];
        const int p = 0x9D8;
        memory[p + 0x10] = 255;
        memory[p + 0x13] = 4;
        memory[p + 0x14] = 0xD1;
        memory[p + 0x15] = 0xA4;
        memory[p + 0x31] = 9;
        memory[p + 0x32] = 0x96;
        memory[p + 0x50] = 255;
        memory[p + 0x6F] = 73;
        var control = new X2PlayerAnimationControl();
        control.ImportInitialState(memory);
        return control;
    }
    private static X2PlayerAnimationInput Input(P before, P after, int beforeVy = 0, int vy = 0, bool moved = true,
        bool landed = false, bool wall = false, int age = 0, bool ladderMoving = false)
    {
        return new(before, after, FixedSingle.FromSubpixels(beforeVy), FixedSingle.FromSubpixels(vy), moved, landed, wall, age, ladderMoving);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CompleteEngineControlCaptureGeneratesNativeAnimationAndTransfersWithoutOriginalAnimationCommands(bool restore)
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        string text = File.ReadAllText(Path.Combine(directory, "player-animation-control-gap.csv")).Replace("\r\n", "\n");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-player-animation-control-source.json")));
        Assert.Equal(source.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))));
        var transfers = File.ReadLines(Path.Combine(directory, "player-graphics-transfers-gap.csv")).Skip(1)
            .Select(line => line.Split(',')).ToDictionary(row => int.Parse(row[0]), row => row[9]);
        var checkpoints = new HashSet<int> { 125, 233, 618, 849, 1514, 2170, 2184, 3041, 3580, 3629, 3948 };
        var control = Create();
        int previousCounter = -1, updates = 0, states = 0, queued = 0, bytes = 0;
        foreach (string line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            var row = line.Split(',');
            int frame = int.Parse(row[0]), counter = int.Parse(row[19]);
            bool tick = frame > 0 && counter != previousCounter;
            if (tick)
            {
                Assert.Equal(1, (counter - previousCounter) & 255);
                foreach (string pose in row[10].Split(';', StringSplitOptions.RemoveEmptyEntries))
                    control.QueueShot(byte.Parse(pose));
                control.Step(new((P) int.Parse(row[1]), (P) int.Parse(row[2]), FixedSingle.FromSubpixels(int.Parse(row[3])),
                    FixedSingle.FromSubpixels(int.Parse(row[4])), row[5] == "1", row[6] == "1", row[7] == "1", int.Parse(row[8]),
                    row[9] == "1", row[16] == "1", row[17] == "1", row[18] == "1", int.Parse(row[20])));
                string actual = string.Join(';', control.LastTransfers.Select(t => $"{t.VramIncrement}:{t.DestinationWord}:{t.SourceAddress}:{t.ByteCount}"));
                Assert.True(transfers[frame] == actual, $"Native transfer requests differ at movie frame {frame}.");
                updates++;
                queued += control.LastTransfers.Length;
                bytes += control.LastTransfers.Sum(t => t.ByteCount);
            }
            int[] expected = row[11..16].Select(int.Parse).ToArray();
            var state = control.State;
            int[] actualState = [state.Remaining, state.Flags, state.FrameFlags, state.ScriptAddress, control.CachedFrame];
            Assert.True(expected.SequenceEqual(actualState), $"Native player animation differs at movie frame {frame}: expected {string.Join(';', expected)}, got {string.Join(';', actualState)}.");
            if (restore && checkpoints.Contains(frame))
            {
                using var stream = new MemoryStream();
                using var serializer = new BinarySerializer(stream);
                serializer.WriteObject(control);
                stream.Position = 0;
                control = (X2PlayerAnimationControl) serializer.ReadObject();
            }
            previousCounter = counter;
            states++;
        }
        Assert.Equal(4187, states);
        Assert.Equal(4185, updates);
        Assert.Equal(2097, queued);
        Assert.Equal(883648, bytes);
    }

    [Fact]
    public void RejectedOddGunPoseDoesNotChangeThePendingValidShot()
    {
        var control = Create();
        control.QueueShot(0);
        Assert.Throws<ArgumentOutOfRangeException>(() => control.QueueShot(1));
        control.Step(Input(P.STAND, P.STAND, moved: false));
        Assert.Equal(new X2PlayerAnimationState(4, 0, 49, 0xA540), control.State);
    }

    [Fact]
    public void IdleShotStartsItsOwnDurationRatherThanRetainingTheIdleCountdown()
    {
        var control = Create();
        control.Step(Input(P.STAND, P.STAND, moved: false, landed: true));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 0, 0xA4D1), control.State);
        control.QueueShot(0);
        control.Step(Input(P.STAND, P.STAND, moved: false, landed: true));
        Assert.Equal(new X2PlayerAnimationState(4, 0, 49, 0xA540), control.State);
    }

    [Fact]
    public void StationaryPreWalkRequestAdvancesIdleBeforeInstallingTheTurnRow()
    {
        var control = Create();
        control.Step(Input(P.STAND, P.PRE_WALK, moved: false, landed: true) with { DirectionHeld = true });
        Assert.Equal(new X2PlayerAnimationState(3, 0, 0, 0xA4D1), control.State);
        Assert.Empty(control.LastTransfers);
        control.Step(Input(P.PRE_WALK, P.PRE_WALK, landed: true));
        Assert.Equal(new X2PlayerAnimationState(7, 128, 81, 0xA5E9), control.State);
        Assert.NotEmpty(control.LastTransfers);
        control.Step(Input(P.PRE_WALK, P.PRE_WALK, landed: true));
        Assert.Equal(6, control.State.Remaining);
        Assert.Empty(control.LastTransfers);
    }

    [Fact]
    public void WalkingInitializationKeepsTheTurnUntilTheFollowingControlUpdate()
    {
        var control = Create();
        control.Step(Input(P.STAND, P.PRE_WALK, landed: true));
        var turn = control.State;
        Assert.Equal(new X2PlayerAnimationState(7, 128, 81, 0xA5E9), turn);
        control.Step(Input(P.PRE_WALK, P.WALK, moved: false, landed: true));
        Assert.Equal(turn, control.State);
        control.Step(Input(P.WALK, P.WALK, landed: true));
        Assert.Equal(new X2PlayerAnimationState(1, 0, 3, 0xA4F7), control.State);
    }

    private static void EnterWall(X2PlayerAnimationControl control)
    {
        control.Step(Input(P.STAND, P.JUMP, moved: false, landed: true));
        control.Step(Input(P.JUMP, P.JUMP, vy: -1280));
        control.Step(Input(P.GOING_UP, P.WALL_SLIDE, beforeVy: -64, vy: 64));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 25, 0xA52A), control.State);
        control.Step(Input(P.WALL_SLIDE, P.WALL_SLIDE, moved: false));
        Assert.Equal(new X2PlayerAnimationState(5, 0, 39, 0xA5F6), control.State);
    }

    [Fact]
    public void WallRequestConsumesTheAirAnimationBeforeInitializingWallSlide()
    {
        var control = Create();
        EnterWall(control);
        control.Step(Input(P.WALL_SLIDE, P.WALL_SLIDE, moved: false));
        control.Step(Input(P.WALL_SLIDE, P.WALL_SLIDE, moved: false, wall: true, age: 1));
        Assert.Equal(3, control.State.Remaining);
    }

    private static void Kick(X2PlayerAnimationControl control)
    {
        EnterWall(control);
        for (int age = 2; age <= 5; age++)
            control.Step(Input(P.WALL_SLIDE, P.WALL_JUMP, vy: -1500, wall: true, age: age));
        Assert.Equal(new X2PlayerAnimationState(255, 129, 43, 0xA5F1), control.State);
        var expected = control.State;
        control.Step(Input(P.WALL_JUMP, P.WALL_JUMP, vy: -1500, wall: true, age: 6));
        Assert.Equal(expected, control.State);
    }

    [Fact]
    public void WallKickImpulseTransitionHoldsItsAnimationAfterEnteringTheTerminalEntry()
    {
        var control = Create();
        Kick(control);
    }

    [Fact]
    public void WallKickCancellationDefersFallingInitializationToTheNextControllerUpdate()
    {
        var control = Create();
        Kick(control);
        var expected = control.State;
        control.Step(Input(P.WALL_JUMP, P.FALL, vy: 64));
        Assert.Equal(expected, control.State);
        control.Step(Input(P.FALL, P.GOING_UP, beforeVy: 64, vy: 64));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 25, 0xA52A), control.State);
    }

    [Fact]
    public void LadderRequestAndCompletionKeepTheirPrecedingAnimationUntilInitialization()
    {
        var control = Create();
        control.Step(Input(P.STAND, P.FALL, vy: 64));
        var falling = control.State;
        control.Step(Input(P.GOING_UP, P.PRE_LADDER_CLIMB, vy: 64));
        Assert.Equal(falling, control.State);
        control.Step(Input(P.PRE_LADDER_CLIMB, P.PRE_LADDER_CLIMB, moved: false));
        Assert.Equal(6, control.State.Remaining);
        for (int update = 0; update < 6; update++)
            control.Step(Input(P.PRE_LADDER_CLIMB, P.PRE_LADDER_CLIMB, moved: false));
        var completed = control.State;
        Assert.Equal(new X2PlayerAnimationState(255, 128, 195, 0xA467), completed);
        control.Step(Input(P.PRE_LADDER_CLIMB, P.LADDER, moved: false));
        Assert.Equal(completed, control.State);
        control.Step(Input(P.LADDER, P.LADDER, moved: false));
        Assert.Equal(new X2PlayerAnimationState(8, 0, 71, 0xA482), control.State);
        var ladder = control.State;
        control.Step(Input(P.LADDER, P.FALL, moved: false));
        Assert.Equal(ladder, control.State);
        control.Step(Input(P.FALL, P.GOING_UP, vy: 64));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 25, 0xA52A), control.State);
    }

    [Fact]
    public void DashStopRequestsAndWalkingReleaseDeferTheirOwnAnimationInitialization()
    {
        var control = Create();
        control.Step(Input(P.STAND, P.DASH, landed: true));
        for (int update = 0; update < 8; update++)
            control.Step(Input(P.DASH, P.DASH, landed: true));
        var dash = control.State;
        control.Step(Input(P.DASH, P.POST_DASH, moved: false, landed: true));
        Assert.Equal(dash, control.State);
        control.Step(Input(P.POST_DASH, P.WALK, moved: false, landed: true));
        Assert.Equal(new X2PlayerAnimationState(2, 0, 54, 0xA622), control.State);
        control.Step(Input(P.WALK, P.WALK, landed: true));
        Assert.Equal(new X2PlayerAnimationState(1, 0, 3, 0xA4F7), control.State);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void APreparedWalkingJumpWithoutAnAdmittedDashRetainsItsAnimation(bool pressed, bool blocked)
    {
        var control = Create();
        control.Step(Input(P.WALK, P.WALK, landed: true));
        var walk = control.State;
        control.Step(Input(P.WALK, P.JUMP, vy: -1363, moved: false) with
        {
            DashPressed = pressed,
            PreviousFacingBlocked = blocked
        });
        Assert.Equal(walk, control.State);
        Assert.Empty(control.LastTransfers);
        control.Step(Input(P.JUMP, P.JUMP, beforeVy: -1363, vy: -1299));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 23, 0xA517), control.State);
    }

    [Fact]
    public void JumpPreparationDoesNotConsumeTheShootingTimeout()
    {
        var control = Create();
        control.QueueShot(0);
        control.Step(Input(P.STAND, P.STAND, moved: false));
        var shot = control.State;
        control.Step(Input(P.STAND, P.JUMP, moved: false));
        Assert.Equal(shot, control.State);
        control.Step(Input(P.JUMP, P.JUMP, vy: -1363));
        Assert.Equal(new X2PlayerAnimationState(3, 0, 32, 0xA5C8), control.State);
    }

    [Theory]
    [InlineData(false, 4)]
    [InlineData(true, 3)]
    public void IdleWalkingRequestUsesCurrentDirectionAndThePreviousFacingContact(bool blocked, byte remaining)
    {
        var control = Create();
        control.Step(new(P.STAND, P.STAND, 0, 0, false, true, false, 0, false, DirectionHeld: true, PreviousFacingBlocked: blocked, WalkingResumeUpdates: 3));
        Assert.Equal(remaining, control.State.Remaining);
        Assert.Equal(0xA4D1, control.State.ScriptAddress);
    }

    [Fact]
    public void TopLadderExitHoldsAnimationWhileMovingAndRestartsItsStationarySequence()
    {
        var control = Create();
        control.Step(Input(P.LADDER, P.LADDER, moved: false));
        var ladder = control.State;
        control.Step(Input(P.LADDER, P.TOP_LADDER_CLIMB, moved: false));
        Assert.Equal(ladder, control.State);
        for (int update = 0; update < 4; update++)
        {
            control.Step(Input(P.TOP_LADDER_CLIMB, P.TOP_LADDER_CLIMB, vy: -512));
            Assert.Equal(4, control.State.Remaining);
        }
        control.Step(Input(P.TOP_LADDER_CLIMB, P.TOP_LADDER_CLIMB, moved: false));
        Assert.Equal(4, control.State.Remaining);
        control.Step(Input(P.TOP_LADDER_CLIMB, P.TOP_LADDER_CLIMB, moved: false));
        Assert.Equal(3, control.State.Remaining);
    }

    [Fact]
    public void PendingShotAndGeneratedTransfersRestoreAcrossASimulationSnapshot()
    {
        var control = Create();
        control.Step(Input(P.STAND, P.STAND, moved: false));
        control.QueueShot(0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(control);
        stream.Position = 0;
        var restored = (X2PlayerAnimationControl) serializer.ReadObject();
        var input = Input(P.STAND, P.STAND, moved: false);
        control.Step(input);
        restored.Step(input);
        Assert.Equal(control.State, restored.State);
        Assert.Equal(control.CachedFrame, restored.CachedFrame);
        Assert.Equal(control.LastTransfers, restored.LastTransfers);
        Assert.Equal(new X2PlayerAnimationState(4, 0, 49, 0xA540), restored.State);
    }
}
