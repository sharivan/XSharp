using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Reviewed three-byte X3 weapon script; image timing never depends on rendering.</summary>
[Serializable]
internal sealed class X3WeaponAnimation
{
    private byte sheet, selector, remaining;
    private int entry;
    private X3BusterAnimationScript Script => X3BusterAnimationData.Get(sheet, selector);
    internal byte Remaining => remaining;
    internal byte Flags => Script.Entries[entry].Flags;
    internal byte Frame => Script.Entries[entry].Frame;
    internal ushort Address => (ushort)(Script.Address + entry * 3);
    internal byte Selector => selector;
    internal void Restore(byte sheet, byte selector, ushort address, byte countdown)
    {
        Set(sheet, selector); int offset = address - Script.Address;
        if (offset < 0 || offset % 3 != 0 || offset / 3 >= Script.Entries.Length || countdown == 0)
            throw new System.ArgumentException("Invalid native animation snapshot.");
        entry = offset / 3; remaining = countdown;
    }
    internal bool Marker => (Flags & 128) != 0;
    internal void Set(byte sheet, byte selector)
    {
        this.sheet = sheet; this.selector = selector; entry = 0; remaining = Script.Entries[entry].Duration;
    }
    internal void Advance()
    {
        remaining = unchecked((byte)(remaining - 1));
        if (remaining != 0) return;
        entry = Marker ? Script.Loop : entry + 1; remaining = Script.Entries[entry].Duration;
    }
}
