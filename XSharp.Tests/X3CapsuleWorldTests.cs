using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X3ArmorCapsuleWorldControl;
using Acquisition = XSharp.Engine.Players.X3ArmorCapsuleAcquisitionControl;

namespace XSharp.Tests;

public sealed class X3CapsuleWorldTests
{
    public static IEnumerable<object[]> Cases()
    {
        for (int stage = 1; stage <= 8; stage++)
        {
            yield return [stage, ArmorCapsuleAdmission.Available];
            if (stage is 1 or 3 or 4 or 6)
            {
                yield return [stage, ArmorCapsuleAdmission.RequiresBasePart];
                yield return [stage, ArmorCapsuleAdmission.AnotherChipInstalled];
            }
        }
    }

    private static Control Open(int stage, ArmorCapsuleAdmission admission = ArmorCapsuleAdmission.Available)
    {
        var control = new Control(stage, admission);
        control.Advance(); control.Advance(new(OuterContact: true));
        control.Advance(new(CameraSettled: true));
        for (int i = 0; i < 7; i++) control.Advance();
        Assert.Equal(Control.Phase.Open, control.Snapshot.Phase);
        return control;
    }

    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)]
    [InlineData(5)] [InlineData(6)] [InlineData(7)] [InlineData(8)]
    public void InitializationAndCameraWaitPreserveNativeBodyClock(int stage)
    {
        var control = new Control(stage);
        var initial = control.Advance(new(OuterContact: true));
        Assert.Equal(Control.Request.InitializeBody, initial.Requests); Assert.False(initial.Draw);
        for (int i = 0; i < 5; i++)
            Assert.Equal(Control.Request.None, control.Advance(new(InteractionSuppressed: true, OuterContact: true)).Requests);
        var enter = control.Advance(new(OuterContact: true));
        Assert.Equal(Control.Request.EnterScene, enter.Requests); Assert.Equal((byte)0xF1, enter.AudioControlCommand);
        var clock = (control.Snapshot.Entry, control.Snapshot.AnimationRemaining);
        for (int i = 0; i < 20; i++)
        {
            var held = control.Advance();
            Assert.Equal(clock, (control.Snapshot.Entry, control.Snapshot.AnimationRemaining));
            if (control.ChangesCameraBounds) Assert.Equal(Control.Phase.WaitForCamera, control.Snapshot.Phase);
            else { Assert.Equal(Control.Phase.OpeningStart, control.Snapshot.Phase); break; }
            Assert.Null(held.SoundCommand);
        }
        if (control.ChangesCameraBounds) control.Advance(new(CameraSettled: true));
        var opening = control.Advance();
        Assert.Equal(Control.Request.StartOpening, opening.Requests); Assert.Equal((byte)0x5C, opening.SoundCommand);
        Assert.Equal((byte)4, opening.Image); // Select image3, then advance its one-update duration.
        for (int i = 0; i < 5; i++) Assert.Equal(Control.Request.None, control.Advance().Requests);
        Assert.Equal(Control.Phase.Opening, control.Snapshot.Phase);
        Assert.Equal((byte)0x80, control.Advance().AnimationFlags);
        Assert.Equal(Control.Phase.Open, control.Snapshot.Phase);
    }

    [Theory, MemberData(nameof(Cases))]
    public void OpenCapsuleRequiresItsInnerContactAndRefusalsNeverStartAcquisition(int stage, ArmorCapsuleAdmission admission)
    {
        var control = Open(stage, admission);
        var step = control.Advance(new(InteractionSuppressed: true, InnerContact: true));
        Assert.Equal(Control.Request.None, step.Requests);
        Assert.Equal((byte)10, step.Image);
        if (admission != ArmorCapsuleAdmission.Available)
        {
            Assert.Equal(Control.Phase.WaitForDespawn, control.Snapshot.Phase);
            for (int i = 0; i < 100; i++) Assert.Null(control.Advance(new(InnerContact: true)).Acquisition);
        }
        else
        {
            Assert.Equal(Control.Phase.Open, control.Snapshot.Phase);
            // Open is an ongoing interaction phase, not just the first update's animation1 terminal.
            var snap = control.Snapshot;
            var restored = new Control(stage); restored.Restore(snap);
            var capture = control.Advance(new(InnerContact: true));
            Assert.Equal(Control.Request.CapturePlayer, capture.Requests);
            var begin = control.Advance(tryAllocateParticle: () => false, randomWord: () => throw new Exception("Unexpected RNG"));
            Assert.Equal(Acquisition.Boundary.BeginAcquisition, begin.Acquisition?.Boundary);
            Assert.Equal((byte)0x1B, begin.Acquisition?.SoundCommand);
        }
    }

    [Theory, MemberData(nameof(Cases))]
    public void FullBodyDialogueRewardSchedulingKeepsSceneLocksAndRewardsSeparate(int stage, ArmorCapsuleAdmission admission)
    {
        var control = new Control(stage, admission);
        X3ArmorCapsuleHologramControl? hologram = null;
        X3ArmorCapsuleOverlayControl? overlay = null;
        bool continuation = false, awarded = false;
        int locks = 0, holograms = 0, captures = 0, rewards = 0, complete = 0;
        int budget = 600 + X3ArmorCapsuleWalkoutData.Get(stage).Sum(e => e.Duration);
        for (int tick = 0; tick < budget; tick++)
        {
            bool inner = hologram is { Active: false };
            bool childActive = overlay?.IsAcquisitionAnimation == true;
            var step = control.Advance(new(OuterContact: true, InnerContact: inner, CameraSettled: true,
                OverlayInAcquisition: childActive), () => true, () => 0xA55A);
            if (step.Requests.HasFlag(Control.Request.EnterScene)) locks++;
            if (step.Requests.HasFlag(Control.Request.CreateHologram)) { holograms++; hologram = new(stage, admission); }
            if (step.Requests.HasFlag(Control.Request.CapturePlayer)) { captures++; locks++; }
            if (step.Requests.HasFlag(Control.Request.CompleteAcquisition)) { complete++; locks--; }
            if (step.Acquisition?.Boundary == Acquisition.Boundary.CreateIncomingOverlay)
                overlay = new(control.Part, control.Enhanced);
            if (hologram is { Active: true })
            {
                var talk = hologram.Advance(new(Visible: true, ContinuationPending: continuation));
                if (talk.SetContinuation is { } flag) continuation = flag;
                if (talk.ReleaseSceneLock) locks--;
            }
            if (overlay is { Active: true })
            {
                var frame = overlay.Advance();
                if (frame.RequestReward && !awarded) { awarded = true; rewards++; }
            }
        }
        Assert.Equal(1, holograms); Assert.Equal(0, locks);
        Assert.Equal(admission == ArmorCapsuleAdmission.Available ? (1, 1, 1) : (0, 0, 0), (captures, rewards, complete));
        Assert.Equal(Control.Phase.WaitForDespawn, control.Snapshot.Phase);
        Assert.True(control.Advance(new(Despawn: true)).Remove); Assert.False(control.Active);
    }

    [Theory, MemberData(nameof(Cases))]
    public void EveryUpdateBinaryAndJsonRestorationContinuesWithoutRepeatingRequests(int stage, ArmorCapsuleAdmission admission)
    {
        var control = new Control(stage, admission);
        int budget = 600 + X3ArmorCapsuleWalkoutData.Get(stage).Sum(e => e.Duration);
        for (int tick = 0; tick < budget; tick++)
        {
            using var stream = new MemoryStream(); using var binary = new BinarySerializer(stream);
            binary.WriteObject(control); stream.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var json = new Control(stage, admission);
            json.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            var input = new Control.Input(OuterContact: true, InnerContact: true, CameraSettled: tick > 8);
            var expected = control.Advance(input, () => true, () => 0xA55A);
            Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(restored.Advance(input, () => true, () => 0xA55A)));
            Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(json.Advance(input, () => true, () => 0xA55A)));
            Assert.Equal(control.Snapshot, restored.Snapshot); Assert.Equal(control.Snapshot, json.Snapshot);
        }
    }

    [Fact]
    public void SourceReceiptMatchesStageRewardsCameraPositionsAndEveryBodyFrame()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-capsule-world-source.json")));
        foreach (var stage in doc.RootElement.GetProperty("stages").EnumerateArray())
        {
            var control = new Control(stage.GetProperty("stage").GetInt32());
            Assert.Equal(stage.GetProperty("part").GetString() == "All" ? "Helmet, Body, Arms, Legs" : stage.GetProperty("part").GetString(), control.Part.ToString());
            Assert.Equal(stage.GetProperty("enhanced").GetBoolean(), control.Enhanced);
            Assert.Equal((stage.GetProperty("x").GetInt32(), stage.GetProperty("y").GetInt32()), (control.OriginX, control.OriginY));
            Assert.Equal((stage.GetProperty("cameraX").GetInt32(), stage.GetProperty("cameraY").GetInt32()), (control.CameraTargetX, control.CameraTargetY));
        }
        foreach (var script in doc.RootElement.GetProperty("animations").EnumerateArray())
        {
            int selector = script.GetProperty("selector").GetInt32(), i = 0;
            Assert.Equal(script.GetProperty("loop").GetInt32(), X3CapsuleWorldData.Loops[selector]);
            foreach (var frame in script.GetProperty("entries").EnumerateArray())
                Assert.Equal((frame.GetProperty("duration").GetByte(), frame.GetProperty("flags").GetByte(), frame.GetProperty("image").GetByte()),
                    (X3CapsuleWorldData.Animations[selector][i].Duration, X3CapsuleWorldData.Animations[selector][i].Flags, X3CapsuleWorldData.Animations[selector][i++].Image));
            Assert.Equal(i, X3CapsuleWorldData.Animations[selector].Length);
        }
    }

    [Fact]
    public void CollectedCapsulesDisappearAndInvalidSnapshotsAreRejectedAtomically()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(9));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(2, ArmorCapsuleAdmission.RequiresBasePart));
        var collected = new Control(3, ArmorCapsuleAdmission.AlreadyAcquired);
        var gone = collected.Advance(); Assert.True(gone.Remove); Assert.False(gone.Draw);
        Assert.Equal(default, collected.Advance());
        var control = Open(3);
        var good = control.Snapshot;
        foreach (var bad in new[] { good with { Stage = 9 }, good with { AnimationRemaining = 0 },
            good with { Phase = (Control.Phase)255 }, good with { Animation = 0 }, good with { Entry = 0 } })
        {
            Assert.ThrowsAny<ArgumentException>(() => control.Restore(bad));
            Assert.Equal(good, control.Snapshot);
        }
    }

    [Fact]
    public void AcquisitionHoldsBodyPoseAndValidatesNestedStateBeforeMutation()
    {
        var control = Open(3);
        control.Advance(new(InnerContact: true));
        var initial = control.Snapshot;
        var pose = (initial.Animation, initial.Entry, initial.AnimationRemaining);
        Assert.Throws<ArgumentNullException>(() => control.Advance());
        Assert.Equal(initial, control.Snapshot);
        for (int i = 0; i < 300; i++)
        {
            control.Advance(new(OverlayInAcquisition: true), () => false, () => throw new Exception("No successful allocation"));
            Assert.Equal(pose, (control.Snapshot.Animation, control.Snapshot.Entry, control.Snapshot.AnimationRemaining));
        }
        var good = control.Snapshot;
        foreach (var bad in new[] { good with { Acquisition = null },
            good with { Acquisition = good.Acquisition!.Value with { Stage = 8 } },
            good with { Acquisition = good.Acquisition!.Value with { Enhanced = false } },
            good with { Acquisition = good.Acquisition!.Value with { Phase = (Acquisition.Phase)255 } } })
        {
            Assert.ThrowsAny<ArgumentException>(() => control.Restore(bad));
            Assert.Equal(good, control.Snapshot);
        }
        Assert.True(control.Advance(new(Despawn: true)).Remove);
        var gone = new Control(3); gone.Restore(control.Snapshot);
        Assert.Equal(default, gone.Advance());
    }
}
