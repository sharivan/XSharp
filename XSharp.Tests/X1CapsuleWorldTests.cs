using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Serialization;
using Xunit;
using Control = XSharp.Engine.Players.X1ArmorCapsuleWorldControl;

namespace XSharp.Tests;

public sealed class X1CapsuleWorldTests
{
    [Theory]
    [InlineData("0102020182E0097A70024D0098FA810025280208E5B62601", 0)]
    [InlineData("0102020182E0097A70024D0098FA81002528020AE8B62600", 1)]
    [InlineData("0102020182E0097A70024D0098FA81002528020AEBB62602", 2)]
    [InlineData("0102020182E0097A70024D0098FA81802528020AEEB62600", 3)]
    public void IdleImportChecksTheWholeScriptRow(string prefix, int expected)
    {
        // First occurrence of each idle cell, Penguin capsule $0E68.
        var actor = new byte[64];
        Convert.FromHexString(prefix).CopyTo(actor, 0);
        Assert.True(Control.TryReadIdle(actor, out int entry));
        Assert.Equal(expected, entry);
        Assert.False(Control.TryReadIdle(actor.AsSpan(0, 63), out _));
        foreach (int field in new[] { 0, 1, 2, 3, 10, 14, 15, 19, 20, 21, 22, 23 })
        {
            actor[field] ^= 128;
            Assert.False(Control.TryReadIdle(actor, out _));
            actor[field] ^= 128;
        }
        actor[20]++;
        Assert.False(Control.TryReadIdle(actor, out _));
        actor[20]--;
        actor[19] = 0;
        Assert.False(Control.TryReadIdle(actor, out _));
    }

    [Theory]
    [InlineData(2, 1752, 496, 0, 0, 525)]
    [InlineData(4, 2363, 659, 2304, 512, 821)]
    [InlineData(5, 4040, 721, 3840, 496, 645)]
    [InlineData(8, 2528, 624, 2480, 512, 663)]
    public void SourceWorldRouteAndAcquisitionContinueAcrossJsonAndBinarySnapshots(int stage, int x, int y, int cx, int cy, int acquisitionUpdates)
    {
        var control = new Control(stage);
        Assert.Equal((x, y, cx, cy), (control.OriginX, control.OriginY, control.CameraTargetX, control.CameraTargetY));
        int risingUpdates = 0, acquiringUpdates = 0, holograms = 0, captures = 0, completed = 0;
        for (int tick = 0; tick < 1000 && control.Snapshot.Phase != Control.Phase.WaitForDespawn; tick++)
        {
            var copy = new Control(stage);
            copy.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            using var bytes = new MemoryStream(); using var binary = new BinarySerializer(bytes);
            binary.WriteObject(control); bytes.Position = 0;
            var restored = Assert.IsType<Control>(binary.ReadObject()); binary.Resolve();
            var before = control.Snapshot.Phase;
            if (before == Control.Phase.Rising) risingUpdates++;
            if (before == Control.Phase.Acquiring) acquiringUpdates++;
            var input = new Control.Input(OuterContact: true, InnerContact: true, CameraSettled: tick > 7,
                MaterialAtRiseProbe: risingUpdates < 3 ? (byte)0x34 : (byte)0x33, GlobalFrame: 1);
            var step = control.Advance(input, () => true, () => 31);
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(copy.Advance(input, () => true, () => 31)));
            Assert.Equal(JsonSerializer.Serialize(step), JsonSerializer.Serialize(restored.Advance(input, () => true, () => 31)));
            Assert.Equal(control.Snapshot, restored.Snapshot);
            if (step.Requests.HasFlag(Control.Request.CreateHologram)) holograms++;
            if (step.Requests.HasFlag(Control.Request.CapturePlayer)) captures++;
            if (step.Requests.HasFlag(Control.Request.CompleteAcquisition)) completed++;
            if (before is Control.Phase.WaitForCamera or Control.Phase.OpeningStart)
                Assert.Equal(0, step.MotionY);
        }
        Assert.Equal(Control.Phase.WaitForDespawn, control.Snapshot.Phase);
        Assert.Equal(acquisitionUpdates, acquiringUpdates);
        Assert.Equal((1, 1, 1), (holograms, captures, completed));
        Assert.Equal(stage is 2 or 5 ? y - 6 : y, control.OriginY);
        Assert.True(control.Advance(new(Despawn: true)).Remove);
        Assert.False(control.Active);
        Assert.Equal(default, control.Advance());
    }

    [Fact]
    public void RisingUsesTheTerrainProbeAndAllocatesIndependentSparkAfterFailedLargeBurst()
    {
        var c = new Control(2);
        var initialized = c.Advance();
        Assert.True(initialized.Requests.HasFlag(Control.Request.CreateEmergence));
        var attempts = new List<Control.RisingDebrisKind>(); int rng = 0;
        var first = c.Advance(new(MaterialAtRiseProbe: 0x34, GlobalFrame: 16),
            randomWord: () => { rng++; return 31; }, tryAllocateRisingDebris: kind =>
            { attempts.Add(kind); return kind == Control.RisingDebrisKind.Spark; });
        Assert.Equal(new[] { Control.RisingDebrisKind.LargeD, Control.RisingDebrisKind.Spark }, attempts);
        Assert.Equal(1, rng);
        Assert.Equal(new Control.RisingDebris(Control.RisingDebrisKind.Spark, 1752 + 15, 496 - 48), Assert.Single(first.Debris));
        Assert.Equal((byte)0x20, first.SoundCommand);
        Assert.Equal(-2, first.MotionY);
        Assert.Equal(Control.Phase.Rising, c.Snapshot.Phase);
        var last = c.Advance(new(MaterialAtRiseProbe: 0x33, GlobalFrame: 17));
        Assert.Equal(-2, last.MotionY); // The crossing update still moves.
        Assert.Equal(Control.Phase.Idle, c.Snapshot.Phase);
        Assert.Equal(492, c.OriginY);
        Assert.Null(last.SoundCommand);
    }

    [Fact]
    public void RisingSuccessfulBurstPreservesDescendingNativeVariantOrderAndSourceHeight()
    {
        var c = new Control(2); c.Advance();
        c.Advance(new(MaterialAtRiseProbe: 0x34, GlobalFrame: 1));
        int random = 0;
        var step = c.Advance(new(MaterialAtRiseProbe: 0x34, GlobalFrame: 16),
            randomWord: () => (ushort)random++, tryAllocateRisingDebris: _ => true);
        Assert.Equal(new[] { Control.RisingDebrisKind.LargeD, Control.RisingDebrisKind.LargeC,
            Control.RisingDebrisKind.LargeB, Control.RisingDebrisKind.LargeA, Control.RisingDebrisKind.Spark }, step.Debris.Select(c => c.Kind));
        Assert.All(step.Debris, p => Assert.Equal(448, p.Y));
        Assert.Equal(Enumerable.Range(1736, 5), step.Debris.Select(c => c.X));
        Assert.Equal(5, random);
    }

    [Fact]
    public void EagleRisingHasNoDebrisAndOwnedOrdinaryCapsulesNeverInitialize()
    {
        var eagle = new Control(5); eagle.Advance();
        var step = eagle.Advance(new(MaterialAtRiseProbe: 0x34, GlobalFrame: 0));
        Assert.Null(step.SoundCommand); Assert.Empty(step.Debris);
        Assert.True(step.Requests.HasFlag(Control.Request.BeginRising));
        var owned = new Control(8, true);
        Assert.True(owned.Advance().Remove); Assert.False(owned.Active);
        Assert.Throws<ArgumentOutOfRangeException>(() => new Control(3)); // Hadouken is separate.
    }

    [Fact]
    public void OpeningWaitsForCameraAndUsesOldTerminalMarkerBeforeCreatingNpc()
    {
        var c = new Control(8); c.Advance();
        c.Advance(new(OuterContact: true));
        var saved = c.Snapshot;
        for (int i = 0; i < 20; i++)
        { Assert.False(c.Advance().Requests.HasFlag(Control.Request.StartOpening)); Assert.Equal(saved, c.Snapshot); }
        c.Advance(new(CameraSettled: true));
        var open = c.Advance(); Assert.Equal((byte)0x2A, open.SoundCommand);
        for (int i = 0; i < 5; i++) Assert.False(c.Advance().Requests.HasFlag(Control.Request.CreateHologram));
        Assert.True(c.Advance().Requests.HasFlag(Control.Request.CreateHologram));
        Assert.Equal(Control.Phase.Open, c.Snapshot.Phase);
    }

    [Fact]
    public void InvalidRestoreIsRejectedWithoutReplacingLiveState()
    {
        var c = new Control(8); c.Advance(); var saved = c.Snapshot;
        Assert.Throws<ArgumentException>(() => c.Restore(saved with { Animation = 1, Entry = 99 }));
        Assert.Equal(saved, c.Snapshot);
        Assert.Throws<ArgumentException>(() => c.Restore(saved with { RisingStarted = true, Phase = Control.Phase.Rising }));
        Assert.Equal(saved, c.Snapshot);
        Assert.Throws<ArgumentException>(() => c.Restore(saved with { Y = (ushort)(saved.Y + 2) }));
        Assert.Equal(saved, c.Snapshot);
        var rising = new Control(2); rising.Advance(); var risingState = rising.Snapshot;
        Assert.Throws<ArgumentException>(() => rising.Restore(risingState with { Y = (ushort)(risingState.Y + 1) }));
        Assert.Equal(risingState, rising.Snapshot);
    }
}
