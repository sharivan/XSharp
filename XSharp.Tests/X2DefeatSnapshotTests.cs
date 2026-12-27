using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Serialization;
using Xunit;
using MothPhase = XSharp.Bosses.X2.MorphMothControl.Phase;
using WirePhase = XSharp.Bosses.X2.WireSpongeControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2DefeatSnapshotTests
{
    // Retain the old declaring-type IDs. These reduced v1 records deliberately
    // omit the shared opening timer and do not need a live engine or assets.
    [XSharp.Serialization.Serializable]
    private class OldWire
    {
        [SnapshotMember("XSharp.Bosses.X2.WireSponge, XSharp.Bosses.X2/<Control>k__BackingField")]
        public WireSpongeControl Control = new();
        [SnapshotMember("XSharp.Bosses.X2.WireSponge, XSharp.Bosses.X2/defeatDelay")]
        public int Delay;
        [SnapshotMember("XSharp.Engine.Entities.Enemies.Bosses.Boss, XSharp/<Exploding>k__BackingField")]
        public bool Exploding;
    }

    [XSharp.Serialization.Serializable]
    private sealed class CurrentWire : OldWire
    {
        [SnapshotMember("XSharp.Engine.Entities.Enemies.Bosses.Boss, XSharp/x2Opening")]
        public int Opening;
    }

    [XSharp.Serialization.Serializable]
    private sealed class OldMoth
    {
        [SnapshotMember("XSharp.Bosses.X2.MorphMoth, XSharp.Bosses.X2/<Control>k__BackingField")]
        public MorphMothControl Control = new();
        [SnapshotMember("XSharp.Bosses.X2.MorphMoth, XSharp.Bosses.X2/defeatDelay")]
        public int Delay;
    }

    private sealed class ActorReader(Stream stream, Type record, Type actor) : EngineBinarySerializer(stream)
    {
        public override Type ResolveTypeName(string name) =>
            name == record.AssemblyQualifiedName ? actor : base.ResolveTypeName(name);
    }

    private static T Restore<T>(object record) where T : Boss
    {
        using var bytes = new MemoryStream();
        using var writer = new EngineBinarySerializer(bytes);
        writer.WriteSnapshotHeader();
        writer.WriteObject(record, ignoreItems: true);
        writer.WriteInt(0x78563412);
        bytes.Position = 0;
        var warnings = new List<string>();
        using var reader = new ActorReader(bytes, record.GetType(), typeof(T)) { CompatibilityWarning = warnings.Add };
        Assert.True(reader.ReadSnapshotHeader());
        var boss = Assert.IsType<T>(reader.ReadObject(ignoreItems: true));
        reader.Resolve();
        Assert.Empty(warnings);
        Assert.Equal(0x78563412, reader.ReadInt());
        Assert.Equal(bytes.Length, bytes.Position);
        boss.Alive = true;
        boss.LockPlayerOnDefeat = false;
        return boss;
    }

    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private static int Opening(Boss boss) => (int)typeof(Boss).GetField("x2Opening", Hidden)!.GetValue(boss)!;

    private static void TickOpening(Boss boss, int remaining)
    {
        Assert.False(boss.Exploding);
        Assert.Equal(remaining, Opening(boss));
        typeof(Boss).GetMethod("AdvanceX2Opening", Hidden)!.Invoke(boss, null);
        Assert.Equal(remaining - 1, Opening(boss));
        Assert.Equal(remaining == 1, boss.Exploding);
    }

    [Theory]
    [InlineData(1, 59)]
    [InlineData(35, 25)]
    [InlineData(59, 1)]
    public void WireContinuesItsElapsedWaitWithoutAnotherFreeze(int elapsed, int remaining)
    {
        var record = new OldWire { Delay = elapsed };
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(record.Control, WirePhase.Explosion);
        var wire = Restore<WireSponge>(record);
        Assert.Equal(WirePhase.Explosion, wire.Control.State);
        for (int i = remaining; i > 0; i--) TickOpening(wire, i);
        Assert.True(wire.Exploding);
    }

    [Theory]
    [InlineData(MothPhase.DeathFall, 0, 61)]
    [InlineData(MothPhase.DeathFall, 37, 24)]
    [InlineData(MothPhase.DeathFall, 59, 2)]
    [InlineData(MothPhase.DeathFall, 67, 1)]
    [InlineData(MothPhase.DeathWait, 77, 1)]
    public void MothCanFinishFallingAndReachTheBurstGate(MothPhase phase, int elapsed, int remaining)
    {
        var record = new OldMoth { Delay = elapsed };
        typeof(MorphMothControl).GetProperty(nameof(MorphMothControl.State))!.SetValue(record.Control, phase);
        typeof(MorphMothControl).GetProperty(nameof(MorphMothControl.Adult))!.SetValue(record.Control, true);
        var moth = Restore<MorphMoth>(record);
        Assert.Equal(phase, moth.Control.State);
        for (int i = remaining; i > 0; i--)
        {
            TickOpening(moth, i);
            bool released = (bool)typeof(Boss).GetProperty("X2MotionReleased", Hidden)!.GetValue(moth)!;
            Assert.Equal(i <= 2, released);
            moth.Control.Advance(new() { DeathMotionEnabled = released, Contacts = MorphMothControl.Contact.Ground });
            Assert.Equal(released ? MothPhase.DeathWait : MothPhase.DeathFall, moth.Control.State);
        }
        Assert.True(moth.Exploding);
        moth.Control.Advance(new() { DeathBurst = true });
        Assert.Equal(MothPhase.DeathFinish, moth.Control.State);
        moth.Control.Advance(new() { DeathComplete = true });
        Assert.Equal(MothPhase.Cleared, moth.Control.State);
    }

    [Theory]
    [InlineData(WirePhase.Defeat, false)]
    [InlineData(WirePhase.Split, false)]
    [InlineData(WirePhase.Complete, false)]
    [InlineData(WirePhase.Explosion, true)]
    public void UnrelatedAndAlreadyExplodingStatesDoNotRestart(WirePhase phase, bool exploding)
    {
        var record = new OldWire { Delay = 60, Exploding = exploding };
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(record.Control, phase);
        var wire = Restore<WireSponge>(record);
        Assert.Equal(0, Opening(wire));
        Assert.Equal(exploding, wire.Exploding);
    }

    [Fact]
    public void CurrentOpeningWinsOverAnOldDelay()
    {
        var record = new CurrentWire { Opening = 7, Delay = 38 };
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(record.Control, WirePhase.Explosion);
        var wire = Restore<WireSponge>(record);
        for (int i = 7; i > 0; i--) TickOpening(wire, i);
    }
}
