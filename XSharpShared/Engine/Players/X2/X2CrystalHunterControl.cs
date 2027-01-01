using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

public readonly record struct X2CrystalContact(Vector Origin, byte Flags);
public interface IX2CrystalHunterTerrain
{
    X2CrystalContact Probe(Vector origin);
}

public enum CrystalHunterPhase { Flight, Capture, Falling, Bounce, Settled, Shatter, Retired }

/// <summary>X2 actor07, $01:8D1C. Steps are admitted gameplay updates;
/// target ownership, source collision probing and allocation belong to the host.</summary>
[Serializable]
public sealed class X2CrystalHunterControl
{
    private NativeAnimation animation = new();
    private int x,y;
    private short vx,vy;
    private byte contact,expiry,reflectionCooldown;
    private bool captureStarted,shatterStarted;
    public CrystalHunterPhase Phase { get; private set; }
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public byte? SoundRequested { get; private set; }
    public bool ExplosionRequested { get; private set; }
    public byte Image => animation.Frame;
    public byte AnimationFlags => animation.Flags;
    // Routine 6 is still occupied until the next weapon visit. Only
    // the last accepted receiver determines the outgoing response.
    private bool FlightBox => Phase == CrystalHunterPhase.Flight || Alive && Phase == CrystalHunterPhase.Retired;
    public bool CaptureStarted => captureStarted;
    public bool CanDamage => Alive && FlightBox && reflectionCooldown == 0;
    public bool Solid => Alive && Phase is CrystalHunterPhase.Falling or CrystalHunterPhase.Bounce or CrystalHunterPhase.Settled;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public Box Hitbox => FlightBox ? new(Vector.NULL_VECTOR,(-8,-8),(8,8)) :
        new(Vector.NULL_VECTOR,(-16,-21),(16,21));
    public readonly record struct State(CrystalHunterPhase Phase,bool Alive,bool Visible,int X,int Y,short Vx,short NativeVy,
        byte Contact,byte Expiry,byte ReflectionCooldown,byte Image,ushort Script,byte Remaining);
    public State Snapshot=>new(Phase,Alive,Visible,x,y,vx,vy,contact,expiry,reflectionCooldown,Image,animation.Address,animation.Remaining);
    public void Begin(Vector origin,bool right,bool upward=false)
    {
        if(Alive)throw new InvalidOperationException("Crystal Hunter is already active.");
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);vx=(short)((right?1:-1)*(upward?0x300:0x340));vy=upward?(short)0x140:(short)0;
        Alive=Visible=true;Phase=CrystalHunterPhase.Flight;expiry=contact=reflectionCooldown=0;
        captureStarted=shatterStarted=false;SoundRequested=null;ExplosionRequested=false;animation.Set(0x10,1);
    }
    public void Reflect()
    {
        if (!FlightBox) return;
        Phase = CrystalHunterPhase.Flight;
        vx=unchecked((short)-vx);reflectionCooldown=30;
    }
    public void Capture(Vector targetOrigin,bool expires=false)
    {
        if (!FlightBox) return;
        // Native writes integer XY, retaining the weapon slot's fractions.
        x=Wrap((targetOrigin.X.Floor()<<8)|(x&255));y=Wrap((targetOrigin.Y.Floor()<<8)|(y&255));
        vy=0;expiry=expires?(byte)240:(byte)0;Phase=CrystalHunterPhase.Capture;captureStarted=false;
    }
    public void Shatter(){if(Alive)Phase=CrystalHunterPhase.Shatter;}
    public void ScheduleImpact()
    {
        if (CanDamage) Phase = CrystalHunterPhase.Retired;
    }

    public void Retire(){Alive=Visible=false;Phase=CrystalHunterPhase.Retired;}
    public void Step(IX2CrystalHunterTerrain terrain,int cameraX,int cameraY,bool dashContact=false)
    {
        SoundRequested=null;ExplosionRequested=false;if(!Alive)return;
        if (Phase == CrystalHunterPhase.Retired)
        {
            Retire();
            return;
        }
        if(Phase==CrystalHunterPhase.Shatter)
        {
            if(!shatterStarted){shatterStarted=true;ExplosionRequested=true;SoundRequested=0x2C;Visible=false;}
            else Retire();
            return;
        }
        // $01:8DD6 calls $8EFC before checking the previous draw flag.
        // A settled crystal still advances the timer and animation on
        // the release visit. Flight uses its own early visibility test.
        bool retiringSettled = !Visible && Phase == CrystalHunterPhase.Settled;
        if (!Visible && Phase != CrystalHunterPhase.Capture && !retiringSettled)
        {
            Retire();
            return;
        }
        bool wasSolid=Solid;
        switch(Phase)
        {
            case CrystalHunterPhase.Flight:
                if(reflectionCooldown>0)reflectionCooldown--;
                Move(16);CapFallHighByte();animation.Advance();break;
            case CrystalHunterPhase.Capture:
                if(!captureStarted){captureStarted=true;animation.Set(0x10,2);break;}
                if(animation.Marker)
                {
                    SoundRequested=0x43;animation.Set(0x10,3);vx=vy=0;
                    Phase=(contact&4)!=0?CrystalHunterPhase.Settled:CrystalHunterPhase.Falling;
                }
                Probe(terrain);animation.Advance();break;
            case CrystalHunterPhase.Falling:
                Probe(terrain);
                if((contact&4)!=0)
                {
                    Phase=CrystalHunterPhase.Bounce;
                    // $8EB5 negates then LSRs the native falling velocity.
                    vy=unchecked((short)(unchecked((ushort)-vy)>>1));
                }
                else {Move(64);CapFallHighByte();}
                break;
            case CrystalHunterPhase.Bounce:
                Probe(terrain);
                if((contact&4)!=0)Phase=CrystalHunterPhase.Settled;
                else {Move(64);CapFallHighByte();}
                break;
            case CrystalHunterPhase.Settled:
                if(expiry!=0 && --expiry==0)Shatter();
                animation.Advance();break;
        }
        if (retiringSettled)
        {
            Retire();
            return;
        }
        if(wasSolid && Solid && dashContact)Shatter();
        Visible=unchecked((ushort)((x>>8)-cameraX+32))<320 && unchecked((ushort)((y>>8)-cameraY+16))<256;
    }
    private void Move(int gravity){vy=unchecked((short)(vy-gravity));x=Wrap(x+vx);y=Wrap(y-vy);}
    private void CapFallHighByte(){if((vy>>8)<=-5)vy=unchecked((short)(0xFB00|(vy&255)));}
    private void Probe(IX2CrystalHunterTerrain terrain)
    {
        var result=terrain.Probe(Origin);x=Wrap(result.Origin.X.RawValue>>8);y=Wrap(result.Origin.Y.RawValue>>8);contact=result.Flags;
    }
    private static int Wrap(int value)=>(value<<8)>>8;
}
