using XSharp.Engine;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal readonly record struct CannonDriverLaunch(byte Id, Vector Origin, short Horizontal);

/// <summary>Active subtypes 1/2: $03:8EC6..8FBD. The intro and engine bridge are separate review work.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverBodyMotion
{
    internal Vector Origin { get; }
    internal Direction Facing { get; }
    internal byte Subtype { get; }
    internal byte HeavyStep { get; private set; }
    internal byte HeavyCount { get; private set; }
    internal byte HeavyTimer { get; private set; } = 1;
    internal byte LightCount { get; private set; }
    internal byte LightTimer { get; private set; } = 1;
    /// <summary>Native byte $35: 0/2/6 are no-ops; 4 dispatches the light weapon.</summary>
    internal byte LightSelector { get; set; }
    internal NativeSpriteAnimation Animation { get; } = new();

    internal CannonDriverBodyMotion(Vector origin,Direction facing,byte subtype)
    {
        if(subtype is not (1 or 2))throw new ArgumentOutOfRangeException(nameof(subtype),"The introductory subtype requires its own activation control.");
        Origin=origin;Facing=facing;Subtype=subtype;LightSelector=subtype==2?(byte)2:(byte)0;Set(0);
    }

    /// <summary>Allocation is explicit: failed allocation consumes the attempt timer but emits no cue or count.</summary>
    internal void Advance(Func<CannonDriverLaunch,bool> allocate,Action<byte> sound)
    {
        switch(HeavyStep)
        {
            case 0: HeavyCount=0;HeavyTimer=20;Set(0);HeavyStep=2;break;
            case 2:
                if(HeavyCount<6){Set(14);HeavyStep=4;}
                break;
            case 4:
                if((Animation.Flags&64)!=0)
                {
                    int y=(Animation.Flags&1)!=0?-9:-21;
                    // The native direction byte $1E is zero in these stationary subtypes.
                    // It is independent of the resource's displayed facing bit.
                    if(HeavyCount<6&&allocate(new(1,Origin.RoundToFloor()+(-30,y),-640)))
                    {HeavyCount++;sound(0x24);}
                    else {Set(0);HeavyStep=2;}
                }
                break;
            default:throw new InvalidOperationException("Invalid Cannon Driver heavy control step.");
        }
        // Table $8D90 belongs to $35. Table $8D98 belongs to $36, whose
        // stationary entry is a no-op. The ordinary subtypes do not enable light fire.
        if(LightSelector is not (0 or 2 or 4 or 6))throw new InvalidOperationException("Invalid Cannon Driver light selector.");
        if(LightSelector==4&&LightCount<3&&--LightTimer==0&&allocate(new(2,Origin.RoundToFloor()+(-8,-40),0)))
        {LightCount++;LightTimer=10;sound(1);}
        var data=CannonDriver.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table&0xFF0000,data.Read);
    }

    /// <summary>Native cleanup decrements the owner's live-projectile count, not a lifetime shot count.</summary>
    internal void ReleaseProjectile(byte id)
    {
        if(id==1)HeavyCount=unchecked((byte)(HeavyCount-1));
        else if(id==2)LightCount=unchecked((byte)(LightCount-1));
        else throw new ArgumentOutOfRangeException(nameof(id));
    }
    private void Set(int selector)
    {var data=CannonDriver.Data.Art.OriginalAnimation;Animation.Set(data.Table,selector,data.Read);}
}
