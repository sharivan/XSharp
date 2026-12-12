using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Reviewed three-byte X3 weapon script; image timing never depends on rendering.</summary>
[Serializable]
internal sealed class X3WeaponAnimation
{
    private byte sheet;
    private int entry;
    private X3BusterAnimationScript Script => sheet switch
    {
        0x10 => X3FrostShieldData.Get(Selector),
        0x13 => X3TornadoFangData.Get(Selector),
        _ => X3BusterAnimationData.Get(sheet, Selector)
    };
    internal byte Remaining
    {
        get; private set;
    }
    internal byte Flags => Script.Entries[entry].Flags;
    internal byte Frame => Script.Entries[entry].Frame;
    internal ushort Address => (ushort) (Script.Address + entry * 3);
    internal byte Selector { get; private set;
    }
    internal void Restore(byte sheet, byte selector, ushort address, byte countdown)
    {
        Set(sheet, selector);
        int offset = address - Script.Address;
        if (offset < 0 || offset % 3 != 0 || offset / 3 >= Script.Entries.Length || countdown == 0)
            throw new System.ArgumentException("Invalid native animation snapshot.");
        entry = offset / 3;
        Remaining = countdown;
    }
    internal bool Marker => (Flags & 128) != 0;
    internal void Set(byte sheet, byte selector)
    {
        this.sheet = sheet;
        Selector = selector;
        entry = 0;
        Remaining = Script.Entries[entry].Duration;
    }
    internal void Advance()
    {
        Remaining = unchecked((byte) (Remaining - 1));
        if (Remaining != 0)
            return;
        entry = Marker ? Script.Loop : entry + 1;
        Remaining = Script.Entries[entry].Duration;
    }
}
