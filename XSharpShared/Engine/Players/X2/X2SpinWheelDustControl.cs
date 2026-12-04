using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

[Serializable]
public sealed class X2SpinWheelDustControl
{
    private NativeAnimation animation=new();
    private byte requested;
    public byte Image=>animation.Frame;
    public ushort Script=>animation.Address;
    public byte Remaining=>animation.Remaining;
    public bool Visible {get;private set;}
    public void Begin() {animation.Set(0x46,5);requested=0;Visible=false;}
    public void RequestSelector(byte selector)
    {
        if(selector is <5 or >7) throw new ArgumentOutOfRangeException(nameof(selector));
        requested=selector;
    }
    public void Step(bool drawEnabled)
    {
        if(requested!=0) {animation.Set(0x46,requested);requested=0;}
        else animation.Advance();
        //03 gates D859 after script selection/advancement; hidden dust keeps its
        // animation clock. It is a draw-enable byte, not an animation pause.
        Visible=drawEnabled;
    }
}
