using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

/// <summary>
/// Aclanda's original animation cursor. The AI observes the last-entry flag
/// before decrementing the timer; that flag is not a renderer completion event.
/// </summary>
[Serializable]
internal sealed class AclandaAnimation
{
    internal byte Id { get; private set; }
    internal byte Remaining { get; private set; }
    private int entry;

    internal byte Frame => AclandaAnimationData.Get(Id).Entries[entry].Frame;
    internal byte Flags => AclandaAnimationData.Get(Id).Entries[entry].Flags;
    internal bool EndMarker => (Flags & 0x80) != 0;
    internal ushort ScriptAddress => (ushort)(AclandaAnimationData.Get(Id).Address + entry * 3);

    internal void Set(byte id)
    {
        var script = AclandaAnimationData.Get(id);
        Id = id;
        entry = 0;
        Remaining = script.Entries[0].Duration;
    }

    internal void Advance()
    {
        Remaining = unchecked((byte)(Remaining - 1));
        if (Remaining != 0)
            return;
        var script = AclandaAnimationData.Get(Id);
        entry = EndMarker ? script.LoopEntry : entry + 1;
        Remaining = script.Entries[entry].Duration;
    }
}
