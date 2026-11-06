using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

[Serializable]
internal sealed class NativeAnimation
{
    public NativeAnimation() { }
    public NativeAnimation(byte sheet, byte id) => Set(sheet, id);
    public byte Sheet { get; private set; }
    public byte Id { get; private set; }
    public byte Remaining { get; private set; }
    private int entry;
    private NativeAnimationScript Script => BusterAnimationData.Get(Sheet, Id);
    public byte Flags => Script.Entries[entry].Flags;
    public byte Frame => Script.Entries[entry].Frame;
    public bool Marker => (Flags & 128) != 0;
    public ushort Address => (ushort)(Script.Address + entry * 3);
    public void Set(byte sheet, byte id)
    {
        Sheet = sheet; Id = id; entry = 0; Remaining = Script.Entries[0].Duration;
    }
    public void Advance()
    {
        Remaining = unchecked((byte)(Remaining - 1));
        if (Remaining != 0) return;
        entry = Marker ? Script.Loop : entry + 1;
        Remaining = Script.Entries[entry].Duration;
    }
}
