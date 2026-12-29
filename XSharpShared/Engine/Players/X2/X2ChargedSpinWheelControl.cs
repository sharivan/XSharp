using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>X2 USA actor13 ($07:894E..8AAD). This owns the charged wheel
/// parent or one fragment, independently of rendering, audio and allocation.
/// Host admission, native weapon slots, receiver resistance and tile actions
/// remain host responsibilities; no ROM executes in the gameplay controller.</summary>
[Serializable]
public sealed class X2ChargedSpinWheelControl
{
    public readonly record struct State(bool Alive, byte Fragment, byte Routine, byte Phase,
        bool CanDamage, bool Visible, int X, int Y, short Vx, short Vy, byte Selector, ushort Script, byte Remaining);
    private NativeAnimation animation = new();
    private int x, y;
    private short vx, vy;
    private byte fragment, routine, phase, selector;
    public bool Alive { get; private set; }
    public bool CanDamage { get; private set; }
    public bool Visible { get; private set; }
    public bool BurstRequested { get; private set; }
    public byte? SoundRequested { get; private set; }
    public byte Image => animation.Frame;
    public byte Flags => animation.Flags;
    public byte Remaining => animation.Remaining;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public Box Hitbox => new(Vector.NULL_VECTOR,(-Radius,-Radius),(Radius,Radius));
    private int Radius => fragment == 0 ? 7 : 6;
    /// <summary>Original8A1B..8A6B allocation order. Every request is attempted,
    /// even when an earlier first-free allocation failed; no random draw occurs.</summary>
    public static ReadOnlySpan<byte> BurstOrder => [8,7,6,5,4,3,2,1];
    public State Snapshot => Alive ? new(true,fragment,routine,phase,CanDamage,Visible,x,y,vx,vy,selector,animation.Address,animation.Remaining) : default;

    /// <param name="gunOrigin">Integer gun position supplied by player gun
    /// placement ($01:892B), not the center of the player's collision box.</param>
    public void Begin(Vector gunOrigin) => Begin(gunOrigin, 0, 0);

    public void Begin(Vector gunOrigin, byte retainedX, byte retainedY)
    {
        Initialize(0, new(FixedSingle.FromPixelsAndSubPixels(gunOrigin.X.Floor(), retainedX),
            FixedSingle.FromPixelsAndSubPixels(gunOrigin.Y.Floor(), retainedY)), 0, 0, 10);
        SoundRequested=0x4F;
    }
    /// <summary>Native child XY copies overwrite only the integer coordinate.
    /// Pass the allocated slot's retained fractions explicitly; a new unrestricted
    /// engine slot normally supplies zero. Launch vectors ignore facing.</summary>
    public void BeginFragment(int number,Vector parentOrigin,byte retainedX=0,byte retainedY=0)
    {
        if(number is <1 or >8) throw new ArgumentOutOfRangeException(nameof(number));
        var f=X2SpinWheelData.Fragments[number-1];
        var origin=new Vector(FixedSingle.FromSubpixels(((parentOrigin.X.Floor()+f.X)<<8)|retainedX),
            FixedSingle.FromSubpixels(((parentOrigin.Y.Floor()+f.Y)<<8)|retainedY));
        Initialize((byte)number,origin,f.Vx,f.Vy,(byte)(number+11));
    }
    private void Initialize(byte number,Vector origin,short speedX,short speedY,byte script)
    {
        if(Alive) throw new InvalidOperationException("Charged Spin Wheel is already active.");
        fragment=number; x=Wrap(origin.X.RawValue>>8); y=Wrap(origin.Y.RawValue>>8);
        vx=speedX; vy=speedY; routine=2; phase=0; selector=script;
        Alive=true; CanDamage=Visible=BurstRequested=false; SoundRequested=null;
        animation.Set(0x46,selector);
    }
    // The parent and fragments use $07:89CD on 6. A reflection or
    // a surviving target closes the gate before the next receiver.
    public void Hit()
    {
        if (!Alive) return;
        routine = 4;
        CanDamage = false;
    }

    public void Hit(bool lethal)
    {
        if (!CanDamage) return;
        routine = lethal ? (byte)6 : (byte)8;
        if (!lethal) CanDamage = false;
    }
    /// <param name="activeWeaponCount">Original global0A0D, including this parent
    /// and unrelated active weapon actors. Parent retirement waits for count&lt;2.</param>
    public void Step(int cameraX,int cameraY,int activeWeaponCount)
    {
        if(activeWeaponCount<0) throw new ArgumentOutOfRangeException(nameof(activeWeaponCount));
        BurstRequested=false; SoundRequested=null; Visible=false;
        if(!Alive) return;
        if(routine is not (2 or 6)) { Alive=CanDamage=false; return; }
        // D813 runs before moving and uses unsigned16-bit integer subtraction.
        if(unchecked((ushort)((x>>8)-cameraX+64))>=384 || unchecked((ushort)((y>>8)-cameraY+64))>=352)
        { routine=8; return; }
        if(fragment!=0)
        {
            CanDamage=true; //8A95 clears the native contact-inhibit byte30.
            x=Wrap(x+vx); y=Wrap(y-vy);
            // Fragment scripts are static single-image loops. The fragment path
            // calls D9AF/D859, not the animation advance routine C673.
            Draw(cameraX,cameraY);
            return;
        }
        switch(phase)
        {
            case 0:
                selector=11; animation.Set(0x46,selector); CanDamage=true; phase=2;
                break;
            case 2:
                if((Flags&127)!=0) { BurstRequested=true; phase=4; }
                Draw(cameraX,cameraY);
                break;
            case 4:
                if((Flags&128)!=0) phase=6;
                else Draw(cameraX,cameraY);
                break;
            case 6:
                if(activeWeaponCount<2) routine=8;
                break;
        }
        animation.Advance();
    }
    private void Draw(int cameraX,int cameraY) => Visible=
        unchecked((ushort)((x>>8)-cameraX+32))<320 && unchecked((ushort)((y>>8)-cameraY+16))<256;
    private static int Wrap(int value)=>(value<<8)>>8;

    public void Restore(State value)
    {
        if(!value.Alive)
        {
            if(value!=default) throw new ArgumentException("Invalid inactive charged wheel state.");
            Alive=CanDamage=Visible=BurstRequested=false; SoundRequested=null; return;
        }
        if(value.Fragment>8 || value.Routine is not (2 or 4 or 6 or 8) || value.Phase is not (0 or 2 or 4 or 6) ||
            value.X!=Wrap(value.X) || value.Y!=Wrap(value.Y) || value.Remaining==0)
            throw new ArgumentException("Invalid charged wheel state.");
        if(value.Fragment==0)
        {
            if(value.Vx!=0 || value.Vy!=0 || value.Selector!=(value.Phase==0?10:11) || (value.Routine is 2 or 6) && value.CanDamage!=(value.Phase!=0))
                throw new ArgumentException("Invalid charged parent state.");
        }
        else
        {
            var f=X2SpinWheelData.Fragments[value.Fragment-1];
            if(value.Phase!=0 || value.Selector!=value.Fragment+11 || value.Vx!=f.Vx || value.Vy!=f.Vy)
                throw new ArgumentException("Invalid charged fragment state.");
        }
        var clock=new NativeAnimation(); clock.Restore(0x46,value.Selector,value.Script,value.Remaining);
        var script=X2SpinWheelData.Get(value.Selector);
        if(value.Remaining>script.Entries[(value.Script-script.Address)/3].Duration)
            throw new ArgumentException("Invalid charged wheel animation countdown.");
        Alive=true; fragment=value.Fragment; routine=value.Routine; phase=value.Phase; CanDamage=value.CanDamage;
        Visible=value.Visible; x=value.X; y=value.Y; vx=value.Vx; vy=value.Vy; selector=value.Selector; animation=clock;
        BurstRequested=false; SoundRequested=null;
    }
}
