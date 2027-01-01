using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

internal readonly record struct X2AnimationEntry(byte Duration, byte Flags, byte Frame);
internal sealed record X2AnimationScript(ushort Address, X2AnimationEntry[] Entries, int LoopEntry);

/// <summary>Simulation-side $08:C690/C673 cursor; markers are visible before their timer expires.</summary>
[Serializable]
internal abstract class X2AnimationCursor
{
    internal byte Id
    {
        get; private set;
    }
    internal byte Remaining
    {
        get; private set;
    }
    private int entry;
    protected abstract X2AnimationScript Script(byte id);
    internal byte Frame => Script(Id).Entries[entry].Frame;
    internal byte Flags => Script(Id).Entries[entry].Flags;
    internal bool EndMarker => (Flags & 0x80) != 0;
    internal ushort ScriptAddress => (ushort) (Script(Id).Address + entry * 3);
    internal int Elapsed
    {
        get
        {
            var entries = Script(Id).Entries;
            int ticks = entries[entry].Duration - Remaining;
            for (int i = 0; i < entry; ++i)
                ticks += entries[i].Duration;
            return ticks;
        }
    }

    internal void Set(byte id)
    {
        Id = id;
        entry = 0;
        Remaining = Script(id).Entries[0].Duration;
    }
    internal void Advance()
    {
        Remaining = unchecked((byte) (Remaining - 1));
        if (Remaining != 0)
            return;
        var script = Script(Id);
        entry = EndMarker ? script.LoopEntry : entry + 1;
        Remaining = script.Entries[entry].Duration;
    }
}

[Serializable]
internal sealed class ScriverAnimation : X2AnimationCursor
{
    protected override X2AnimationScript Script(byte id)
    {
        return ScriverAnimationData.Get(id);
    }
}
