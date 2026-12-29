using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Results from the native collision protocol, adapted by the host.
/// ReferenceY is the integer24 scratch coordinate supplied by that protocol;
/// it must not be synthesized from the last rendered frame.</summary>
public readonly record struct X2SpinWheelContact(Vector Origin, bool Floor, bool Wall, byte Material, int ReferenceY);

/// <summary>Device-independent terrain access. Native collision2F selects two
/// different floor adjustment paths; a general-purpose host may implement these
/// with its collision engine without embedding the ROM or an emulator.</summary>
public interface IX2SpinWheelTerrain
{
    byte MaterialAt(Vector origin);
    int SlopeAccelerationIndex(Vector origin, short horizontalSpeed, bool facingRight);
    X2SpinWheelContact Resolve(Vector origin, Vector velocity, bool fallingMode);
}

/// <summary>X2 USA actor0A ($07:848D..894D). All native controller branches are
/// retained; world probes, ground-effect actor allocation and damage dispatch
/// are host adapters. One call is one admitted controller update.</summary>
[Serializable]
public sealed class X2SpinWheelControl
{
    public readonly record struct State(bool Alive, byte Routine, byte Phase, byte Subphase, byte ImpactPhase,
        int X, int Y, short Vx, short NativeVy, short Speed, byte Gravity, bool Right,
        bool ContactInhibited, bool Visible, byte Timer, byte ImpactTimer,
        bool EffectVisible, byte EffectAnimation, byte Selector, ushort Script, byte Remaining);
    private NativeAnimation animation = new();
    private int x, y;
    private short vx, vy, speed;
    private byte routine, phase, subphase, impactPhase, gravity, timer, impactTimer, selector;
    private bool right, inhibit;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool CanDamage => Alive && !inhibit;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public bool FacingRight => right;
    public byte Image => animation.Frame;
    public byte Flags => animation.Flags;
    public byte? SoundRequested { get; private set; }
    public bool GroundEffectRequested { get; private set; }
    public bool GroundEffectReleaseRequested { get; private set; }
    public bool GroundEffectSyncRequested { get; private set; }
    public bool GroundEffectAnimationRequested { get; private set; }
    public bool GroundEffectVisible { get; private set; }
    public byte GroundEffectAnimation { get; private set; }
    public Vector GroundEffectOrigin => new(Origin.X.Floor(),Origin.Y.Floor()+10);
    public Vector GroundEffectSpawnOrigin => new(Origin.X.Floor(),Origin.Y.Floor()+8);
    public Box Hitbox => new(Vector.NULL_VECTOR,(-9,-9),(9,9));
    public State Snapshot => Alive ? new(true,routine,phase,subphase,impactPhase,x,y,vx,vy,speed,gravity,right,inhibit,Visible,
        timer,impactTimer,GroundEffectVisible,GroundEffectAnimation,selector,animation.Address,animation.Remaining) : default;

    public void Begin(Vector gunOrigin,bool facingRight,byte retainedX=0,byte retainedY=0)
    {
        if(Alive) throw new InvalidOperationException("Spin Wheel is already active.");
        x=Wrap((gunOrigin.X.Floor()<<8)|retainedX); y=Wrap((gunOrigin.Y.Floor()<<8)|retainedY);
        right=facingRight; vx=vy=0; speed=1024; gravity=0;
        routine=2; phase=subphase=impactPhase=timer=impactTimer=0;
        Alive=inhibit=true; Visible=false; GroundEffectVisible=false; GroundEffectAnimation=5;
        ClearRequests(); SetAnimation(0);
        //848D's initialization dispatch also falls through C673 and D859.
        // Advance once here so the first active update starts at the source age.
        animation.Advance(); Visible=true;
    }
    public void Hit() => Contact(4);

    // $08:DB02 clears +02 on a surviving hit. $08:DB28 keeps the
    // secondary state and lets the next receiver inspect the same slot.
    public void Hit(bool lethal) => Contact(lethal ? (byte)6 : (byte)8);

    private void Contact(byte response)
    {
        if (!CanDamage) return;
        routine = response;
        if (response == 6) return;
        inhibit = true;
        impactPhase = 0;
    }
    public void Retire() { if(Alive) { speed=-1; routine=8; impactPhase=0; } }
    private void ClearRequests() { SoundRequested=null; GroundEffectRequested=GroundEffectReleaseRequested=GroundEffectSyncRequested=GroundEffectAnimationRequested=false; }
    private void SetAnimation(byte id) { selector=id; animation.Set(0x46,id); }

    /// <param name="specialFloor">Explicit native stage0E floor override. It is
    /// separate from ordinary terrain collision and disabled for normal stages.</param>
    public void Step(IX2SpinWheelTerrain terrain,int cameraX,int cameraY,long globalFrame,bool specialFloor=false)
    {
        ArgumentNullException.ThrowIfNull(terrain); ClearRequests(); Visible=false;
        if(!Alive) return;
        int previousBand=speed>>8;
        if(routine==8)
        {
            if(speed>=0) SlowAfterContact();
            else Expire(terrain);
        }
        else if(routine is 4 or 6) SlowAfterContact();
        else if(unchecked((ushort)((x>>8)-cameraX+64))>=384 || unchecked((ushort)((y>>8)-cameraY+64))>=352)
        { speed=-1; Retire(); }
        else
        {
            switch(phase)
            {
                case 0: Deploy(); break;
                case 2: Fall(terrain,globalFrame,specialFloor); break;
                case 4: Roll(terrain,specialFloor); break;
                case 6: Stalled(terrain); break;
            }
        }
        if(!Alive) return;
        if((speed>>8)!=previousBand && speed>=0)
        {
            int band=speed>>8;
            SetAnimation(X2SpinWheelData.RollingSelectors[band]);
            GroundEffectAnimation=X2SpinWheelData.GroundEffectSelectors[band];
            GroundEffectAnimationRequested=true;
            GroundEffectVisible=true;
        }
        animation.Advance();
        Visible=unchecked((ushort)((x>>8)-cameraX+32))<320 && unchecked((ushort)((y>>8)-cameraY+16))<256;
    }
    private void Deploy()
    {
        if(subphase==0) { SoundRequested=0x4D; inhibit=false; subphase=1; }
        else if(animation.Marker) { phase=2; subphase=0; }
    }
    private void Fall(IX2SpinWheelTerrain world,long frame,bool specialFloor)
    {
        switch(subphase)
        {
            case 0:
                if(world.MaterialAt(Origin)>=0x33) { speed=-1; Retire(); return; }
                vx=vy=0; gravity=64; timer=10; SetAnimation(1); subphase=2;
                break;
            case 2:
                GravityMove(); var contact=Resolve(world,true);
                if(!contact.Floor && !(specialFloor && unchecked((ushort)(y>>8))>=168)) return;
                GroundEffectRequested=true; SoundRequested=0x50; timer=30; vy=0; subphase=4;
                break;
            case 4:
                if((frame&15)==0) SoundRequested=0x50;
                GroundEffectSyncRequested=true;
                if(--timer==0) { phase=4; subphase=0; }
                break;
        }
    }
    private void Roll(IX2SpinWheelTerrain world,bool specialFloor)
    {
        GroundEffectSyncRequested=true;
        switch(subphase)
        {
            case 0:
                vx=0; SoundRequested=0x4E; gravity=64; GroundEffectVisible=true;
                subphase=specialFloor?(byte)6:(byte)2;
                if(specialFloor) vy=0;
                break;
            case 2:
                inhibit=false;
                if(speed<0) { phase=6; subphase=0; return; }
                int slope=world.SlopeAccelerationIndex(Origin,vx,right);
                if(slope is <0 or >5) throw new InvalidOperationException("Invalid native Spin Wheel slope class.");
                short candidate=unchecked((short)(speed+X2SpinWheelData.SlopeAcceleration[slope]));
                if(candidate<1024) speed=candidate;
                SetHorizontal(); GravityMove(); var ground=Resolve(world,false);
                if(ground.Wall) { phase=6; subphase=0; return; }
                if(ground.Floor) { vy=0; return; }
                vy=unchecked((short)((ground.ReferenceY-(y>>8))*256));
                SoundRequested=0x50; subphase=4; GroundEffectVisible=false;
                break;
            case 4:
                inhibit=false;
                if(speed<0) { GroundEffectVisible=true; phase=6; subphase=0; return; }
                SetHorizontal(); GravityMove(); var falling=Resolve(world,true);
                if(falling.Floor)
                {
                    if(falling.Wall) { GroundEffectVisible=true; phase=6; subphase=0; return; }
                    GroundEffectVisible=true;
                    // Logical LSR of two's-complement negation, not arithmetic
                    // division. Preserve the original upward bounce convention.
                    vy=unchecked((short)(unchecked((ushort)-vy)>>1));
                    if(unchecked((ushort)vy)<1536 || falling.Material<0x33) subphase=2;
                    return;
                }
                if(falling.Wall)
                {
                    right=!right; speed=unchecked((short)(speed-16)); return;
                }
                speed=unchecked((short)(speed-4)); GroundEffectVisible=false;
                break;
            case 6:
                SetHorizontal(); Move();
                break;
        }
    }
    private void Stalled(IX2SpinWheelTerrain world)
    {
        GroundEffectSyncRequested=true;
        switch(subphase)
        {
            case 0:
                GroundEffectVisible=true; timer=30; subphase=2; break;
            case 2:
                inhibit=false;
                if(speed<0) { Retire(); return; }
                if(--timer!=0) speed=unchecked((short)(speed-8));
                else { vy=speed; GroundEffectVisible=false; subphase=4; }
                break;
            case 4:
                inhibit=false;
                if(speed<0) { vx=0; subphase=6; GroundEffectVisible=false; return; }
                GravityMove(); speed=vy; var bounce=Resolve(world,true);
                if(!bounce.Wall) { phase=4; subphase=0; }
                break;
            case 6:
                inhibit=false; GravityMove();
                if(Resolve(world,true).Floor) Retire();
                break;
        }
    }
    private void SlowAfterContact()
    {
        if(impactPhase==0) { inhibit=true; vy=0; impactTimer=10; impactPhase=2; return; }
        speed=unchecked((short)(speed-8));
        if(speed<0) { routine=8; impactPhase=0; return; }
        inhibit=true;
        if(--impactTimer==0) { inhibit=false; impactTimer=10; routine=2; }
    }
    private void Expire(IX2SpinWheelTerrain world)
    {
        if(impactPhase==0)
        {
            GroundEffectReleaseRequested=true; vx=0; inhibit=true; SetAnimation(10); impactPhase=2;
        }
        else if(animation.Marker) { Alive=false; return; }
        else
        {
            GravityMove();
            if(world.MaterialAt(Origin)>=0x33 || Resolve(world,true).Floor) vy=0;
        }
    }
    private X2SpinWheelContact Resolve(IX2SpinWheelTerrain world,bool fallingMode)
    {
        var contact=world.Resolve(Origin,Velocity,fallingMode);
        x=Wrap(contact.Origin.X.RawValue>>8); y=Wrap(contact.Origin.Y.RawValue>>8);
        return contact;
    }
    private void SetHorizontal() => vx=right?speed:unchecked((short)-speed);
    private void GravityMove()
    {
        vy=unchecked((short)(vy-gravity)); Move();
        if(vy < -1024) vy=-1024; //8937 clamps after integration, not before.
    }
    private void Move() { x=Wrap(x+vx); y=Wrap(y-vy); }
    private static int Wrap(int value)=>(value<<8)>>8;

    /// <summary>08:D6FA/D71C classify the previous floor material, then remap
    /// rightward travel through06:B08F. Flat/no-floor is4 rightward,5 leftward.</summary>
    public static int SlopeClass(byte material,short horizontalSpeed,bool facingRight)
    {
        int slope=material==0?4:material<3?0:material<5?1:material<9?2:material<13?3:4;
        bool rightward=horizontalSpeed==0?facingRight:horizontalSpeed>0;
        if(slope==4) return rightward?4:5;
        return rightward ? slope switch {0=>1,1=>0,2=>3,_=>2} : slope;
    }

    public void Restore(State value)
    {
        if(!value.Alive)
        {
            if(value!=default) throw new ArgumentException("Invalid inactive Spin Wheel state.");
            Alive=Visible=false; ClearRequests(); return;
        }
        if(value.Routine is not (2 or 4 or 6 or 8) || value.Phase is not (0 or 2 or 4 or 6) ||
            (value.Phase==0 ? value.Subphase>1 : value.Subphase is not (0 or 2 or 4 or 6)) ||
            value.ImpactPhase is not (0 or 2) || value.X!=Wrap(value.X) || value.Y!=Wrap(value.Y) ||
            value.Speed>=2048 || value.Gravity is not (0 or 64) || value.Timer>30 || value.ImpactTimer>10 ||
            value.EffectAnimation>7 || value.Selector>10 || value.Remaining==0)
            throw new ArgumentException("Invalid Spin Wheel state.");
        var clock=new NativeAnimation(); clock.Restore(0x46,value.Selector,value.Script,value.Remaining);
        var script=X2SpinWheelData.Get(value.Selector);
        if(value.Remaining>script.Entries[(value.Script-script.Address)/3].Duration)
            throw new ArgumentException("Invalid Spin Wheel animation countdown.");
        animation=clock; Alive=true; routine=value.Routine; phase=value.Phase; subphase=value.Subphase; impactPhase=value.ImpactPhase;
        x=value.X; y=value.Y; vx=value.Vx; vy=value.NativeVy; speed=value.Speed; gravity=value.Gravity;
        right=value.Right; inhibit=value.ContactInhibited; Visible=value.Visible; timer=value.Timer; impactTimer=value.ImpactTimer;
        GroundEffectVisible=value.EffectVisible; GroundEffectAnimation=value.EffectAnimation; selector=value.Selector; ClearRequests();
    }
}
