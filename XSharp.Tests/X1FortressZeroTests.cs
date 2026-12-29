using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Enemies.X1;
using Xunit;
using Text = XSharp.Engine.Players.X1CapsuleDialogueTextControl;
using Window = XSharp.Engine.Players.X1CapsuleDialogueWindowControl;
using Zero = XSharp.Enemies.X1.FortressZeroControl;

namespace XSharp.Tests;

public sealed class X1FortressZeroTests
{
    [Theory]
    [InlineData(0, "start", 334, "F27638D729845391762C5051B1E01C644AC4500F40356CDE4A21AD3F164A4C34")]
    [InlineData(0, "advance", 416, "574CE99BE08ECA0525097D3D6585830E8A6DA3A99034B770813F4C9ADBE91F8F")]
    [InlineData(0, "page", 728, "CF9E0F064E0697CCC59C0EE3D31715F53748FB4282CA6E8A50F12A60C6A99A95")]
    [InlineData(3, "start", 338, "C8EDB78448F002B2FD6637DBAA794C5A0BEC0991C719948F4E16E30D9D19E71C")]
    [InlineData(3, "advance", 418, "D533239C74214E739B35E2912B6D6BBD7EBCEF42CD3644E6F0532B55A1122FF1")]
    [InlineData(3, "page", 724, "923CA9312500B36A428AF5E7A21EE5798A4889A123D702C81561F31CE398A4C5")]
    public void EveryActorVisitMatchesThePoseAndWindowClock(int point, string mode, int count, string expected)
    {
        // test_x1_zero_motion.py observes after the actor, before the
        // portrait and window. The player controller is not advanced.
        bool victory = point == 3;
        int top = victory ? 1280 : 2304;
        byte progress = victory ? (byte)64 : (byte)0, cue = 0, mouth = 0;
        int request = 0, player = 0, lockMode = 0, playerX = 128;
        var actor = new Zero();
        actor.Initialize((160, top + 16), victory, ref progress);
        Window? window = null;
        Text? task = null;
        bool printing = false;
        byte[]? program = null;
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int t = 0; t < count; t++)
        {
            if (t != 0)
            {
                var step = actor.Advance(new(victory, player == 0, cue, mouth, printing, 0, top),
                    p => (byte)(p.Y >= top + 176 ? 0x13 : 0));
                if (step.PlacePlayer) playerX = 96;
                if (step.Hold) player = lockMode = 30;
                if (step.Release) player = lockMode = 0;
                if (step.Victory) request = 10;
                if (step.Message is byte message)
                {
                    Assert.Null(window);
                    window = new(9);
                    printing = true;
                    using var source = typeof(FortressZero).Assembly.GetManifestResourceStream(
                        $"X1FortressDialogue.{message:X2}.bin");
                    Assert.NotNull(source);
                    using var data = new MemoryStream();
                    source.CopyTo(data);
                    program = data.ToArray();
                }
            }

            Assert.Equal(t == count - 1, actor.Phase == 0);
            int[] row =
            [
                t, actor.Phase == 0 ? 0 : 1, actor.Phase, actor.Action, actor.Step,
                actor.Origin.X.Floor(), (actor.Origin.X.RawValue >> 8) & 255,
                actor.Origin.Y.Floor(), (actor.Origin.Y.RawValue >> 8) & 255,
                actor.Velocity.X.RawValue >> 8, -actor.Velocity.Y.RawValue >> 8,
                actor.Visible ? 129 : 0, actor.Flags, actor.Remaining, actor.Cursor, 0x53, actor.Image,
                actor.Contact, actor.Timer, actor.LastMouth, cue, mouth, printing ? 128 : 0,
                request, progress, player, lockMode, playerX
            ];
            foreach (int field in row) writer.Write(unchecked((ushort)field));
            if (window is { Active: true })
            {
                var tick = window.Advance(new(TextRunning: task?.Active == true));
                if (tick.BeginText) task = new(program!);
                if (tick.FinishPrinting) printing = false;
            }
            if (task is { Active: true })
            {
                bool page = task.Snapshot.Phase == Text.Phase.PageWait;
                task.Advance(new(AdvanceRequested: mode == "advance" || page,
                    StartHeld: mode == "start", Frame: unchecked((byte)t)));
                cue = task.Snapshot.Visible;
                mouth = task.Snapshot.Mouth;
            }
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(1, false, 2, 129)]
    [InlineData(193, false, 4, 193)]
    [InlineData(1, true, 2, 1)]
    [InlineData(193, true, 2, 193)]
    public void AdmissionPreservesNeighboringBitsAndOnlyTheOrdinaryArrivalChecksPriorProgress(
        byte progress, bool victory, byte expected, byte after)
    {
        var actor = new Zero();
        actor.Initialize((160, 2320), victory, ref progress);
        Assert.Equal(expected, actor.Phase);
        Assert.Equal(after, progress);
        var step = actor.Advance(new(victory, false, 0, 0, false, 0, 2304), _ => 0);
        Assert.Equal(expected == 2, step.PlacePlayer);
        Assert.Equal(expected == 2 ? 2 : 0, actor.Phase);
        Assert.False(step.Hold);
    }

    [Fact]
    public void TransferListDecodesEveryPoseWithoutBorrowingTilesFromAnotherGroup()
    {
        using var stream = typeof(FortressZero).Assembly.GetManifestResourceStream("X1FortressZero.53.bin");
        Assert.NotNull(stream);
        var art = NativeObjectArt.ReadTransfers(stream, 35, 256);
        Assert.Equal(35, art.Frames.Length);
        Assert.All(art.Frames, frame => Assert.Contains(frame.Pixels, pixel => pixel != 0));
    }
}
