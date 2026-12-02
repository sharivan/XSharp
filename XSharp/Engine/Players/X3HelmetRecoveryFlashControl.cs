using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Effect07/subid01 ($01:8851). Initialization selects the script but
/// does not draw; the terminal image is drawn once before removal.</summary>
[Serializable]
public sealed class X3HelmetRecoveryFlashControl
{
    private X3WeaponAnimation animation = new();
    public bool Active
    {
        get; private set;
    }
    public bool Visible
    {
        get; private set;
    }
    public byte Image => animation.Frame;
    public byte Remaining => animation.Remaining;
    public ushort Script => animation.Address;
    public byte Flags => animation.Flags;
    public void Initialize()
    {
        animation.Set(100, 0);
        Active = true;
        Visible = false;
    }
    public void Advance(bool cancelled = false)
    {
        if (!Active)
            return;
        if (cancelled || animation.Marker)
        {
            Active = Visible = false;
            return;
        }
        animation.Advance();
        Visible = true;
    }
}
