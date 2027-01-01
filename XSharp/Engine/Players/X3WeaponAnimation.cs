using XSharp.Engine.Entities;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Reviewed three-byte X3 weapon script; image timing never depends on rendering.</summary>
[Serializable]
internal sealed class X3WeaponAnimation
{
    // The shared atlas repeats each frame by its duration. Project the
    // displayed pose to an X3 image, then use the weapon's own offset table.
    internal static byte GunPose(PlayerState state, int frame) => state switch
    {
        PlayerState.WALK => frame switch
        {
            <= 0 => 13, <= 2 => 14, <= 5 => 15, <= 8 => 16, <= 11 => 17,
            <= 13 => 18, <= 15 => 19, <= 18 => 20, <= 21 => 21, <= 24 => 22, _ => 13
        },
        PlayerState.JUMP => frame < 3 ? (byte)32 : (byte)33,
        PlayerState.GOING_UP => 34,
        PlayerState.FALL => frame < 4 ? (byte)35 : (byte)36,
        PlayerState.LAND => frame < 2 ? (byte)37 : (byte)38,
        PlayerState.WALL_JUMP => frame < 3 ? (byte)45 : (byte)46,
        PlayerState.WALL_SLIDE => 41,
        PlayerState.LADDER => 40,
        PlayerState.PRE_DASH => frame <= 0 ? (byte)57 : (byte)58,
        PlayerState.DASH => 59,
        PlayerState.POST_DASH => 57,
        PlayerState.PRE_WALK => 13,
        _ => 49
    };

    private byte sheet;
    private int entry;
    private X3BusterAnimationScript Script => sheet switch
    {
        0x0B => X3TriadThunderData.Get(Selector),
        0x0F => X3GravityWellData.Get(Selector),
        0x10 => X3FrostShieldData.Get(Selector),
        0x13 => X3TornadoFangData.Get(Selector),
        0x33 or 0x34 when Selector == 0x36 => X3ArmorDashData.StoredShotEntry,
        _ => X3BusterAnimationData.Get(sheet, Selector)
    };
    internal byte Remaining
    {
        get; private set;
    }
    internal bool AtEntry => Remaining == Script.Entries[entry].Duration;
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
