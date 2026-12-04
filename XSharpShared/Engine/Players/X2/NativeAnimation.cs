using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

[Serializable]
internal sealed class NativeAnimation
{
    public NativeAnimation()
    {
    }
    public NativeAnimation(byte sheet, byte id) => Set(sheet, id);
    public byte Sheet
    {
        get; private set;
    }
    public byte Id
    {
        get; private set;
    }
    public byte Remaining
    {
        get; private set;
    }
    private int entry;
    private NativeAnimationScript Script => Sheet switch
    {
        0 => X2PlayerAnimationData.Get(Id),
        0x83 => X2GigaCrushData.AmbientAnimation(Id),
        0x93 => X2ItemTracerData.Get(Id),
        0x46 => X2SpinWheelData.Get(Id),
        0x47 => X2StrikeChainData.Get(Id),
        0x25 => X2SpeedBurnerData.Get(Id),
        0x26 => X2SpeedBurnerAuraData.Get(Id),
        0x17 => X2WaterVaporData.Get(Id),
        0x10 => X2CrystalHunterData.Get(Id),
        _ => BusterAnimationData.Get(Sheet, Id)
    };
    public byte Flags => Script.Entries[entry].Flags;
    public byte Frame => Script.Entries[entry].Frame;
    public bool Marker => (Flags & 128) != 0;
    public ushort Address => (ushort) (Script.Address + entry * 3);
    public void Set(byte sheet, byte id)
    {
        Sheet = sheet;
        Id = id;
        entry = Script.InitialEntry;
        Remaining = Script.Entries[entry].Duration;
    }
    public bool Advance()
    {
        Remaining = unchecked((byte) (Remaining - 1));
        if (Remaining != 0)
            return false;
        entry = Marker ? Script.Loop : entry + 1;
        Remaining = Script.Entries[entry].Duration;
        return true;
    }
    internal void Restore(byte sheet, byte id, ushort address, byte remaining)
    {
        Set(sheet, id);
        int offset = address - Script.Address;
        if (offset < 0 || offset % 3 != 0 || offset / 3 >= Script.Entries.Length)
            throw new ArgumentOutOfRangeException(nameof(address));
        entry = offset / 3;
        Remaining = remaining;
    }
    internal void SetCountdown(byte remaining)
    {
        Remaining = remaining;
    }
}
