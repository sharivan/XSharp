using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Native fractional resource1FCA. Ownership/menu flags are separate
/// from this0..1C00 energy value. Only projectile contacts reach the converter.</summary>
[Serializable]
public sealed class X2GigaCrushEnergy
{
    public ushort Energy { get; private set; }
    public bool FullSoundRequested { get; private set; }
    public void Restore(ushort energy)
    {
        if(energy>0x1C00)throw new ArgumentOutOfRangeException(nameof(energy));
        Energy=energy;FullSoundRequested=false;
    }
    public void Absorb(byte nativeProjectileId,bool bodyEquipped)
    {
        FullSoundRequested=false;if(!bodyEquipped||Energy>=0x1C00)return;
        int next=unchecked((ushort)(Energy+X2GigaCrushData.Charge[nativeProjectileId]));
        FullSoundRequested=next>=0x1C00;Energy=(ushort)System.Math.Min(0x1C00,next);
    }
    public bool TrySpend(bool freeWeaponSlot)
    {
        FullSoundRequested=false;if(!freeWeaponSlot||Energy<0x1C00)return false;
        Energy=0;return true;
    }
}

/// <summary>USA X2 Player state58 ($08:9E21..A1B5). One call represents
/// one completed native controller update, independently of SNES/NMI lag.</summary>
[Serializable]
public sealed class X2GigaCrushControl
{
    public readonly record struct State(bool Active,bool Right,byte Phase,byte Radius,byte Inner,byte Timer,
        int X,int Y,short Vx,short Vy,bool WorldFrozen,ushort Script,byte Remaining);
    private NativeAnimation animation=new();
    private int x,y;
    private short vx,vy;
    private byte phase,radius,inner,timer;
    private bool right,active,worldFrozen;
    public bool Active => active;
    public bool WorldFrozen => worldFrozen;
    public byte Phase => phase;
    public byte Radius => radius;
    public byte Inner => inner;
    public byte Timer => timer;
    public byte Image => animation.Frame;
    public byte Flags => animation.Flags;
    public byte Remaining => animation.Remaining;
    public ushort Script => animation.Address;
    public Vector Origin => new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public byte? SoundRequested { get; private set; }
    public bool BlastRequested { get; private set; }
    /// <summary>Each requested pair allocates before drawing its native RNG value.</summary>
    public bool AmbientPairRequested { get; private set; }
    public State Snapshot => active?new(true,right,phase,radius,inner,timer,x,y,vx,vy,worldFrozen,Script,Remaining):default;

    public void Cancel(){active=worldFrozen=false;ClearRequests();}
    public void Restore(State value)
    {
        if(!value.Active)
        {if(value!=default)throw new ArgumentException("Inactive Giga Crush state must be empty.");Cancel();return;}
        bool frozen=value.Phase is 2 or 4 or 6 or 8 or 10 or 12 or 14 or 16;
        if(value.Phase is not (0 or 2 or 4 or 6 or 8 or 10 or 12 or 14 or 16 or 18 or 20 or 22 or 24 or 26)||
            value.WorldFrozen!=frozen || value.Timer>31 || value.Inner>126 || value.Remaining==0 ||
            value.X!=Wrap(value.X)||value.Y!=Wrap(value.Y)||
            (value.Phase==0?(value.Vx!=0||value.Vy!=0):(value.Vx!=(value.Right?64:-64)||value.Vy!=128)))
            throw new ArgumentException("Invalid Giga Crush state.");
        var restored=new NativeAnimation();
        restored.Restore(0,(byte)(value.Phase is >=12 and <=22?0x7A:0x79),value.Script,value.Remaining);
        animation=restored;active=true;right=value.Right;phase=value.Phase;radius=value.Radius;inner=value.Inner;
        timer=value.Timer;x=value.X;y=value.Y;vx=value.Vx;vy=value.Vy;worldFrozen=value.WorldFrozen;ClearRequests();
    }

    public void Begin(Vector origin,bool facingRight)
    {
        if(active)throw new InvalidOperationException("Giga Crush is already active.");
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);right=facingRight;
        vx=vy=0;phase=radius=inner=timer=0;worldFrozen=false;active=true;
        animation.Set(0,0x79);ClearRequests();
    }
    private void ClearRequests(){SoundRequested=null;BlastRequested=AmbientPairRequested=false;}
    public void Step(int cameraX)
    {
        ClearRequests();if(!active)return;
        switch(phase)
        {
            case 0:
                phase=24;vx=(short)(right?0x40:-0x40);vy=0x80;timer=30;
                animation.Set(0,0x79);return;
            case 24:
                if(--timer==0)phase=26;
                x=Wrap(x+vx);y=Wrap(y-vy);return;
            case 26:
                phase=2;radius=0x7E;timer=8;worldFrozen=true;
                SoundRequested=0x56;BlastRequested=true;return;
            case 2:
                timer=(byte)System.Math.Min(31,timer+2);
                radius=unchecked((byte)(radius-16));if(radius<0x30)phase=4;
                break;
            case 4:
                timer=(byte)System.Math.Min(31,timer+1);
                if(radius==0){phase=6;radius=10;}else radius--;
                break;
            case 6:
                if(--radius==0){phase=8;radius=16;}break;
            case 8:
                int expanded=radius+16;
                if(expanded>255){phase=10;radius=8;}else radius=(byte)expanded;
                break;
            case 10:
                if(--radius==0){phase=12;radius=32;inner=16;animation.Set(0,0x7A);}break;
            case 12:
                radius=(byte)System.Math.Min(127,radius+22);
                inner=(byte)System.Math.Min(126,inner+24);
                if(inner==126)phase=14;
                AmbientPairRequested=true;break;
            case 14:
                phase=16;radius=0;inner=1;SoundRequested=0x57;return;
            case 16:
                int center=unchecked((byte)((x>>8)-cameraX));
                if(radius>center&&center+radius>255)
                {phase=18;radius=60;worldFrozen=false;return;}
                radius=(byte)System.Math.Min(255,radius+inner);
                inner=(byte)System.Math.Min(16,inner+2);
                AmbientPairRequested=true;break;
            case 18:
                if(--radius==0)phase=20;break;
            case 20:
                if(--timer==0){phase=22;return;}break;
            case 22:
                active=false;return;
            default:throw new InvalidOperationException("Invalid Giga Crush phase.");
        }
        animation.Advance();
    }
    private static int Wrap(int value)=>(value<<8)>>8;
}

/// <summary>USA X2 weapon0F ($01:9C7A..9CCE). It begins updating after
/// the owning attack restores the weapon dispatcher, not at allocation time.</summary>
[Serializable]
public sealed class X2GigaCrushBlastControl
{
    public static byte CommonDamage => X2GigaCrushData.CommonDamage;
    private bool alive,initialized;
    private byte remaining,damageFlags;
    private Vector origin;
    public bool Alive => alive;
    public bool Initialized => initialized;
    public byte Remaining => remaining;
    public byte DamageFlags => damageFlags;
    public bool CanDamage => alive&&initialized&&(damageFlags&1)!=0;
    public Vector Origin => origin;
    public Box Hitbox => new(origin,(-127,-127),(127,127));
    public void Allocate(Vector retainedSlotOrigin=default)
    {alive=true;initialized=false;remaining=damageFlags=0;origin=retainedSlotOrigin;}
    public void Step(int cameraX,int cameraY,bool playerLiving)
    {
        if(!alive)return;
        if(!initialized)
        {
            initialized=true;remaining=120;damageFlags=0;
            origin=new Vector(cameraX+128+FixedSingle.FromSubpixels((origin.X.RawValue>>8)&255),
                cameraY+112+FixedSingle.FromSubpixels((origin.Y.RawValue>>8)&255));return;
        }
        if(!playerLiving||remaining==0){alive=false;damageFlags=0;return;}
        damageFlags^=1;
        if(--remaining==0)damageFlags=10; // Native routine0A retirement request remains visible until cleanup.
    }
}
