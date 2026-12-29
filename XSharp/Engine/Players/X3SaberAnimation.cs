using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

[Serializable]
public sealed class X3SaberAnimation
{
    [Serializable] public readonly record struct State(bool Initialized, bool Weapon, byte Selector, byte Entry, byte Remaining)
    {
        [field: XSharp.Serialization.NamedSnapshotOnly]
        public bool Zero { get; init; }
    }
    public State Snapshot { get; private set; }
    [XSharp.Serialization.NotSerializable] private X3SaberData.Script cached;
    private static X3SaberData.Script Lookup(bool weapon, byte selector, bool zero) =>
        zero ? X3ZeroSaber.Select(weapon, selector) : X3SaberData.Get(weapon, selector);
    private X3SaberData.Script Script => cached ??= Lookup(Snapshot.Weapon, Snapshot.Selector, Snapshot.Zero);
    public byte Image => Snapshot.Initialized ? Script.Entries[Snapshot.Entry].Image : (byte)0;
    public byte Flags => Snapshot.Initialized ? Script.Entries[Snapshot.Entry].Flags : (byte)0;
    public void Select(bool weapon, byte selector) => Select(weapon, selector, false);
    internal void Select(bool weapon, byte selector, bool zero)
    {
        cached = Lookup(weapon, selector, zero);
        Snapshot = new(true, weapon, selector, 0, cached.Entries[0].Duration) { Zero = zero };
    }
    public void Advance()
    {
        if (!Snapshot.Initialized) throw new InvalidOperationException("Saber animation is not initialized.");
        byte remaining = (byte)(Snapshot.Remaining - 1), entry = Snapshot.Entry;
        if (remaining == 0)
        {
            entry = (byte)((Flags & 128) != 0 ? Script.Loop : entry + 1); remaining = Script.Entries[entry].Duration;
        }
        Snapshot = Snapshot with { Entry = entry, Remaining = remaining };
    }
    public void Restore(State state)
    {
        if (!state.Initialized)
        {
            if (state != default) throw new ArgumentException("Invalid inactive saber animation.");
            Snapshot = default; cached = null; return;
        }
        var script = Lookup(state.Weapon, state.Selector, state.Zero);
        if (state.Entry >= script.Entries.Length || state.Remaining < 1 || state.Remaining > script.Entries[state.Entry].Duration)
            throw new ArgumentException("Invalid saber animation clock.");
        cached = script; Snapshot = state;
    }
}
