using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Reviewed three-byte X3 weapon script; image timing never depends on rendering.</summary>
[Serializable]
internal sealed class X3WeaponAnimation
{
    private byte sheet, selector, remaining;
    private int entry;
    private X3BusterAnimationScript Script => X3BusterAnimationData.Get(sheet,selector);
    internal byte Remaining => remaining;
    internal byte Flags => Script.Entries[entry].Flags;
    internal byte Frame => Script.Entries[entry].Frame;
    internal ushort Address => (ushort)(Script.Address+entry*3);
    internal bool Marker => (Flags & 128) != 0;
    internal void Set(byte sheet,byte selector)
    {
        this.sheet=sheet;this.selector=selector;entry=0;remaining=Script.Entries[entry].Duration;
    }
    internal void Advance()
    {
        remaining=unchecked((byte)(remaining-1));
        if(remaining!=0)return;
        entry=Marker?Script.Loop:entry+1;remaining=Script.Entries[entry].Duration;
    }
}
