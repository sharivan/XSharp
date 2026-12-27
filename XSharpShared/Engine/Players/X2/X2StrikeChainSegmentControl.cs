using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Small actor03 ($01:849D..84E6). Every allocated link owns its
/// animation clock; the parent supplies integer rope coordinates.</summary>
[Serializable]
public sealed class X2StrikeChainSegmentControl
{
    private NativeAnimation animation = new();
    public byte Image => animation.Frame;
    internal byte Selector => animation.Id;
    internal ushort Script => animation.Address;
    internal byte Remaining => animation.Remaining;
    internal byte Flags => animation.Flags;
    public void Begin(bool charged) { animation.Set(0x47, charged ? (byte)10 : (byte)4); animation.Advance(); }
    public void Step() => animation.Advance();
}
