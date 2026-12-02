using Moq;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;
using Control = XSharp.Engine.Players.X3ArmorCapsuleAcquisitionControl;

namespace XSharp.Tests;

public sealed class X3ArmorCapsuleAcquisitionControlTests
{
    public static IEnumerable<object[]> Stages => from stage in Enumerable.Range(1, 8)
                                                  from enhanced in new[] { false, true }
                                                  select new object[] { stage, enhanced };

    [Theory, MemberData(nameof(Stages))]
    public void AcceptedSequencePreservesLoadingChargeWaitsAndEveryAuthoredWalkoutInput(int stage, bool enhanced)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x3-capsule-overlay-source.json")));
        var entries = receipt.RootElement.GetProperty("walkouts")[stage - 1].GetProperty("entries").EnumerateArray().ToArray();
        var expectedInput = new List<Keys>();
        foreach (var entry in entries)
        {
            Keys keys = entry.GetProperty("keys").EnumerateArray().Aggregate(Keys.NONE, (current, name) =>
                current | Enum.Parse<Keys>(name.GetString()!));
            expectedInput.AddRange(Enumerable.Repeat(keys, entry.GetProperty("duration").GetInt32()));
        }
        var control = new Control(stage, enhanced);
        int randomCalls = 0, allocationCalls = 0;
        var boundaries = new List<(int, Control.Boundary)>();
        var inputs = new List<Keys>();
        Keys previous = Keys.NONE;
        for (int tick = 1; control.Active; tick++)
        {
            Assert.True(tick < 2000);
            // Simulate a missing child: allocation failure must not deadlock entry.
            var update = control.Advance(false, () => { allocationCalls++; return false; }, () => { randomCalls++; return 0; });
            if (update.Boundary != Control.Boundary.None)
                boundaries.Add((tick, update.Boundary));
            if (tick == 1)
            {
                Assert.Equal((byte) 0x1B, update.SoundCommand);
                Assert.Equal((ushort) 0x100, update.PaletteResource);
                Assert.Equal(Keys.NONE, update.ForcedHeld);
            }
            if (tick == 276)
            {
                Assert.Null(update.PaletteResource);
                Assert.Equal(Control.Phase.Recede, control.Snapshot.Phase);
            }
            if (tick == 277)
                Assert.Equal(enhanced ? (ushort) 0xD6 : (ushort) 0x162, update.PaletteResource);
            if (tick >= 398 && update.ForcedHeld is { } held)
            {
                Assert.Equal((held ^ previous) & held, update.Pressed);
                inputs.Add(held);
                previous = held;
            }
        }
        Assert.Equal(new[] { (1, Control.Boundary.BeginAcquisition), (21, Control.Boundary.RestoreObjectLoadSet),
            (256, Control.Boundary.CreateIncomingOverlay), (277, Control.Boundary.EndBeam),
            (307, Control.Boundary.CreateOutgoingOverlay), (337, Control.Boundary.RequestExitPose),
            (397, Control.Boundary.BeginWalkout), (398 + expectedInput.Count, Control.Boundary.Complete) }, boundaries);
        Assert.Equal(expectedInput, inputs);
        Assert.True(allocationCalls > 0);
        Assert.Equal(0, randomCalls);
        Assert.Null(control.Advance(false, () => true, () => 0).ForcedHeld);
    }

    [Fact]
    public void RecedingWaitFollowsChildStateRatherThanTheUnusedNative128Assignment()
    {
        var control = new Control(1, false);
        for (int tick = 1; tick <= 276; tick++)
            control.Advance(true, () => false, () => 0);
        for (int tick = 0; tick < 300; tick++)
        {
            Assert.Equal(Control.Boundary.None, control.Advance(true, () => false, () => 0).Boundary);
            Assert.Equal(Control.Phase.Recede, control.Snapshot.Phase);
        }
        Assert.Equal(Control.Boundary.EndBeam, control.Advance(false, () => false, () => 0).Boundary);
        Assert.Equal(Control.Phase.WaitBeforeExitOverlay, control.Snapshot.Phase);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EveryUpdateCanBeSavedAndRestoredIncludingNestedPulseAndScriptEdges(bool enhanced)
    {
        var control = new Control(8, enhanced);
        for (int tick = 1; tick <= 900; tick++)
        {
            var restored = new Control(1, !enhanced);
            restored.Restore(JsonSerializer.Deserialize<Control.State>(JsonSerializer.Serialize(control.Snapshot)));
            bool childActive = tick < 330;
            var actual = control.Advance(childActive, () => true, () => 0xFFFF);
            var replay = restored.Advance(childActive, () => true, () => 0xFFFF);
            Assert.Equal(actual.Particles, replay.Particles);
            Assert.Equal(actual with
            {
                Particles = Array.Empty<X3ArmorCapsulePulseControl.Particle>()
            },
                replay with
                {
                    Particles = Array.Empty<X3ArmorCapsulePulseControl.Particle>()
                });
            Assert.Equal(control.Snapshot, restored.Snapshot);
        }
    }

    [Fact]
    public void PaletteDoesNotAdvanceOnChargeExpiryButParticleClockDoes()
    {
        var control = new Control(1, false);
        for (int tick = 1; tick <= 275; tick++)
            control.Advance(true, () => false, () => 0);
        var before = control.Snapshot.Pulse;
        var expiry = control.Advance(true, () => false, () => 0);
        var after = control.Snapshot.Pulse;
        Assert.Null(expiry.PaletteResource);
        Assert.Equal(before.PaletteRemaining, after.PaletteRemaining);
        Assert.Equal(before.PaletteFrame, after.PaletteFrame);
        Assert.NotEqual(before.ParticleRemaining, after.ParticleRemaining);
    }

    [Fact]
    public void ParentAndAllocatedOverlayCoordinateTheRewardAndFillTheArmChipResourceOnce()
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("capsule-sequence", new LevelDefinition("stage", () => new MemoryStream())));
        engine.EquipArmor(new ArmorLoadout { Arms = new(OriginalGame.X3), Legs = new(OriginalGame.X2) });
        engine.RegisterSpecialWeapon(new(BaseEngine.HyperChargeWeaponId, "Hyper Charge", 0x1C00, 0)
        {
            InitialEnergy = 0
        }, _ => false);
        var parent = new Control(8, true);
        X3ArmorCapsuleOverlayControl? child = null;
        var boundaries = new List<(int, Control.Boundary)>();
        var rewards = new List<int>();
        var grants = new List<int>();
        int sounds = 0;
        for (int tick = 1; parent.Active; tick++)
        {
            Assert.True(tick < 1000);
            // Explicit parent-before-child scheduler fixture. This checks the
            // control contract, not original object-slot dispatch order.
            var update = parent.Advance(child?.IsAcquisitionAnimation == true, () => false, () => 0);
            if (update.Boundary != Control.Boundary.None)
                boundaries.Add((tick, update.Boundary));
            if (update.Boundary is Control.Boundary.CreateIncomingOverlay or Control.Boundary.CreateOutgoingOverlay)
                child = new(ArmorParts.Arms, true, update.Boundary == Control.Boundary.CreateOutgoingOverlay);
            var overlay = child?.Advance();
            if (overlay?.SoundCommand != null)
                sounds++;
            if (overlay?.RequestReward == true)
            {
                rewards.Add(tick);
                if (engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, true))
                    grants.Add(tick);
            }
            Assert.Equal(tick < 325 ? 0 : 0x1C00, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        }
        Assert.Equal(new[] { 325, 326 }, rewards);
        Assert.Equal(new[] { 325 }, grants);
        Assert.Equal(1, sounds);
        Assert.Contains((330, Control.Boundary.EndBeam), boundaries);
        Assert.Contains((360, Control.Boundary.CreateOutgoingOverlay), boundaries);
        Assert.Contains((450, Control.Boundary.BeginWalkout), boundaries);
        Assert.Contains((861, Control.Boundary.Complete), boundaries);
        Assert.Equal(new ArmorPartEquipment(OriginalGame.X2), engine.PlayerArmorEquipment.Legs);
        Assert.Null(engine.SelectedSpecialWeapon);
    }

    [Fact]
    public void MalformedNestedOrOuterSnapshotsCannotPartiallyReplaceTheSequence()
    {
        var control = new Control(1, false);
        var initial = control.Snapshot;
        foreach (var invalid in new[] { initial with { Stage = 0 }, initial with { Stage = 10 }, initial with { Phase = (Control.Phase)99 },
            initial with { Remaining = 1 }, initial with { Held = Keys.JUMP },
            initial with { Phase = Control.Phase.Warmup, Remaining = 21 },
            initial with { Phase = Control.Phase.Walkout, WalkoutEntry = 999, WalkoutRemaining = 1 },
            initial with { Phase = Control.Phase.Complete, WalkoutRemaining = 1 },
            initial with { Pulse = initial.Pulse with { PaletteRemaining = 0 } } })
        {
            Assert.ThrowsAny<ArgumentException>(() => control.Restore(invalid));
            Assert.Equal(initial, control.Snapshot);
        }
    }
}
