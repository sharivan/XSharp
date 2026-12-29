using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA01:A9F6. The first drill advances, waits, then accelerates;
/// the next request splits into opposite vertical paths. Native motion is16.8,
/// with positive vertical velocity upward. No device or ROM is used at runtime.</summary>
[Serializable]
public sealed class X3TornadoFangControl
{
    private X3WeaponAnimation animation = new();
    private int x, y;
    private short vx, vy, limit;
    private byte phase, motionRow, motionTimer, timer, admission, contacts, disabled;
    private bool right, split, lower, reflected, contactPending;
    public readonly record struct State(bool Alive, bool Right, bool Split, bool Lower, bool Reflected,
        int X, int Y, short Vx, short NativeVy, byte Phase, byte MotionRow, byte MotionTimer,
        byte Timer, byte Admission, byte Contacts, byte Disabled, byte Image, ushort Animation, byte Remaining);
    public State Snapshot => new(Alive,right,split,lower,reflected,x,y,vx,vy,phase,motionRow,motionTimer,
        timer,admission,contacts,disabled,Image,animation.Remaining==0?(ushort)0:animation.Address,animation.Remaining);
    public bool Alive { get; private set; }
    public bool AdmissionMarker => Alive && !split && admission != 0;
    // $04:CF60 queues routine $06 on a kill, leaving +$30 clear.
    // A later receiver can still replace that pending response.
    public bool CanDamage => Alive && !reflected && disabled == 0;
    public bool Visible { get; private set; }
    public bool ExplosionRequested { get; private set; }
    public bool DebrisRequested { get; private set; }
    public byte? SoundRequested { get; private set; }
    public byte Image => animation.Remaining==0?(byte)0:animation.Frame;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    internal const ushort HitboxAddress = 0xBA32;
    internal byte Admission => admission;
    public Box Hitbox => X3WeaponHitboxes.At(HitboxAddress, right);

    public void Begin(Vector gun, bool facingRight, bool splitVolley = false, bool lowerDrill = false, bool fastSurface = false)
    {
        if (Alive) throw new InvalidOperationException("Tornado Fang is already active.");
        right=facingRight;split=splitVolley;lower=lowerDrill;reflected=contactPending=false;
        x=gun.X.RawValue>>8;y=gun.Y.RawValue>>8;phase=motionRow=disabled=0;
        timer=admission=60;contacts=7;limit=(short)(fastSurface?-1024:-768);
        Alive=true;Visible=true;ClearRequests();SetMotion();animation.Set(0x13,13);
    }
    private void ClearRequests() { ExplosionRequested=DebrisRequested=false;SoundRequested=null; }
    private void SetMotion()
    {
        bool drilling = phase is 6 or 8;
        int variant=drilling?2:split?1:0;
        int at=X3TornadoFangData.Motion[variant]+motionRow*5;
        motionTimer=X3TornadoFangData.Motion[at];
        // $01:AB9B loads both words even for the zero-duration row.
        // These registers remain readable while motion is suspended.
        short Word(int i)=>(short)(X3TornadoFangData.Motion[i]|X3TornadoFangData.Motion[i+1]<<8);
        vx=(short)(Word(at+1)*(right?-1:1));vy=(short)(Word(at+3)*(lower && !drilling?-1:1));
    }
    private void StartAcceleration()
    {
        phase=4;vx=vy=0;disabled=0;animation.Set(0x13,1);SoundRequested=0x44;
    }
    /// <summary>Native reflection enters AC4A: half horizontal momentum and an
    /// upward arc. Accepted native drilling responses enter AC1D instead.</summary>
    public void Reflect()
    {
        if (!CanDamage) return;
        contactPending=false;reflected=true;phase=4;vx=(short)(vx/2);vy=768;animation.Set(0x13,3);
    }
    public void DrillContact(bool receiverDestroyed = false)
    {
        if (!CanDamage) return;
        // Both $06 and $08 enter $01:AC1D on the next update. Only the
        // surviving receiver resets the phase and sets the one-tick gate.
        if (!receiverDestroyed)
        {
            phase = 0;
            disabled = 1;
        }
        contactPending=true;
    }
    private void BeginDrilling()
    {
        contactPending=false;
        if (--contacts==0) { ExplosionRequested=true;Alive=Visible=false;return; }
        disabled=16;phase=6;motionRow=0;SetMotion();animation.Set(0x13,2);
        DebrisRequested=true;SoundRequested=0x45;
    }
    public void Retire() { Alive=Visible=false; }
    public void Step(int cameraX, int cameraY, int width=256, int height=224)
    {
        ClearRequests();if (!Alive) return;
        if (contactPending)
        {
            BeginDrilling();
            if (!Alive) return;
        }
        // $01:AAC5 decrements the response clock only on phase 6.
        // Phase 8 reloads row zero and falls through to movement.
        if (phase==8) { phase=6;motionRow=0;SetMotion(); }
        else if (phase==6 && --disabled==0) StartAcceleration();
        else if (phase==2 && --timer==0) StartAcceleration();
        else if (phase==4)
        {
            Accelerate();
        }
        if (phase is 0 or 6)
        {
            timer=unchecked((byte)(timer-1));Integrate();
            if (motionTimer!=0 && --motionTimer==0)
            {
                motionRow++;SetMotion();
                if (motionTimer==0) { phase+=2;animation.Set(0x13,0); }
            }
        }
        if (admission!=0) admission--;
        // $01:AB43 checks the last draw flag after movement, but before
        // advancing the script. The last invisible step still updates velocity.
        if (!Visible) { Retire(); return; }
        animation.Advance();
        Visible=Origin.X.Floor()>=cameraX-32 && Origin.X.Floor()<cameraX+width+32 &&
            Origin.Y.Floor()>=cameraY-32 && Origin.Y.Floor()<cameraY+height+32;
    }
    private void Accelerate()
    {
        if (reflected) vy=unchecked((short)(vy-16));
        else vx=unchecked((short)(vx+(right?32:-32)));
        Integrate();
        // $01:AB23 compares the same negative terrain word in both directions.
        // CMP followed by BMI/BPL tests the sign of the 16-bit difference.
        bool negative = unchecked((short)(limit-vx)) < 0;
        if (!reflected && right != negative) vx=limit;
    }
    private void Integrate() { x=(x+vx)&0xFFFFFF;y=(y-vy)&0xFFFFFF; }
}

/// <summary>X3 USA01:BE58. Held drill follows image-specific native gun/OAM
/// offsets, changes pose on wall contact and repeats charged request04 each64
/// updates. A55A interprets04 as a request kind, not a fractional energy amount.
/// Release retires via AF4A. BF1B is a separate routine-04 launch.</summary>
[Serializable]
public sealed class X3ChargedTornadoFangControl
{
    private X3WeaponAnimation animation = new();
    private int x, y;
    private short vx, vy;
    private byte age, graphicsClock, graphicsPhase, image, contactClock;
    private bool right, detached;
    // While attached, +13..+15 are opaque bytes from the previous actor.
    // They need not point to a script in the drill's own animation table.
    [XSharp.Serialization.NamedSnapshotOnly] private ushort heldAnimation;
    [XSharp.Serialization.NamedSnapshotOnly] private byte heldRemaining;
    public bool ChargedGraphicsReady { get; private set; }
    public bool Alive { get; private set; }
    public bool Attached => Alive && !detached;
    public bool Visible { get; private set; }
    public bool DebrisRequested { get; private set; }
    public int EnergyDebit { get; private set; }
    public byte Image => detached ? animation.Frame : image;
    public byte GraphicsPhase => graphicsPhase;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public readonly record struct State(bool Alive, bool Attached, bool Right, int X,int Y,short Vx,short NativeVy,
        byte Age,byte GraphicsClock,byte GraphicsPhase,bool ChargedGraphicsReady,byte Image,byte ContactClock,ushort Animation,byte Remaining);
    public State Snapshot => new(Alive,Attached,right,x,y,vx,vy,age,graphicsClock,graphicsPhase,ChargedGraphicsReady,Image,contactClock,
        detached ? animation.Address : heldAnimation, detached ? animation.Remaining : heldRemaining);
    // $01:BF1B changes the displayed image but keeps the last attached box.
    internal ushort HitboxAddress => (ushort)(0xBAEE + (image - 12) * 4);
    internal byte GraphicsClock => graphicsClock;
    public Box Hitbox => Alive ? X3WeaponHitboxes.At(HitboxAddress, right) : Box.EMPTY_BOX;

    public static bool TryAttachment(Vector player,byte playerImage,bool facingRight,out Vector gun,out byte pose)
    {
        int key=playerImage&127;
        int at=key<100?X3TornadoFangData.Gun[key]:0;
        if(at==0) { gun=default;pose=0;return false; }
        int index=100+at;
        gun=new(player.X.Floor()+(sbyte)X3TornadoFangData.Gun[index+1]*(facingRight?-1:1),
            player.Y.Floor()+(sbyte)X3TornadoFangData.Gun[index]);
        pose=X3TornadoFangData.Gun[index+2];return true;
    }
    public static int AtlasFrame(byte nativeImage,byte phase)
    {
        int index=nativeImage is >=12 and <=17 ? nativeImage-12 : nativeImage is >=36 and <=41 ? nativeImage-30 : -1;
        if(index<0 || phase>3) throw new ArgumentOutOfRangeException(nameof(nativeImage));
        return phase*12+index;
    }
    internal void TranslateAttachment(Vector delta)
    {
        x += delta.X.RawValue >> 8;
        y += delta.Y.RawValue >> 8;
    }

    public void Begin(Vector gun, bool facingRight, byte pose = 12) =>
        Begin(gun, facingRight, pose, default, 0, 0);

    // $01:BE69 and $01:BEB4 project the gun directly. Only the detached
    // path at $01:BF1B initializes the speed words and starts a new script.
    internal void Begin(Vector gun, bool facingRight, byte pose, Vector retainedVelocity,
        ushort retainedAnimation, byte retainedRemaining)
    {
        if(Alive)throw new InvalidOperationException("Charged Tornado Fang is already active.");
        if(pose is <12 or >17)throw new ArgumentOutOfRangeException(nameof(pose));
        x=gun.X.RawValue>>8;y=gun.Y.RawValue>>8;right=facingRight;image=pose;
        vx = (short)(retainedVelocity.X.RawValue >> 8);
        vy = (short)(-retainedVelocity.Y.RawValue >> 8);
        heldAnimation = retainedAnimation;
        heldRemaining = retainedRemaining;
        age=graphicsClock=graphicsPhase=contactClock=0;detached=false;Alive=Visible=true;
        EnergyDebit=0;DebrisRequested=ChargedGraphicsReady=false;
    }
    public void Step(Vector gun,bool facingRight,byte pose,bool held,bool wallContact=false)
    {
        EnergyDebit=0;DebrisRequested=false;if(!Alive)return;
        if(detached)
        {
            if(!Visible) { Retire();return; }
            vy=unchecked((short)(vy-64));x=(x+vx)&0xFFFFFF;y=(y-vy)&0xFFFFFF;animation.Advance();return;
        }
        if(!held) { Retire();return; }
        age++;if((age&63)==0)EnergyDebit=X3TornadoFangData.BaseCost+X3TornadoFangData.ChargedExtraCost;
        // $01:BF62 returns carry for a missing entry after the age/debit
        // check. Leave the previous coordinates and collision record intact.
        if (pose == 0) { Retire(); return; }
        right=facingRight;x=gun.X.RawValue>>8;y=gun.Y.RawValue>>8;image=pose;
        if(image==14 && wallContact)
        {
            image=15;contactClock++;DebrisRequested=(contactClock&15)==0;
        }
        // BF00 changes the raw upload on even updates; other updates retain it.
        if((age&1)==0) { graphicsPhase=(byte)(graphicsClock++&3);ChargedGraphicsReady=true; }
    }
    public void SetVisible(bool value)=>Visible=value;
    public void Detach()
    {
        if(!Attached)return;
        detached=true;vx=(short)(right?768:-768);vy=768;animation.Set(0x13,14);
    }
    public void Retire() { Alive=Visible=false; }
}
