using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Small08 variants25/26 ($01:F068). Geometry/palette are resident
/// Crystal Hunter resources; allocation and the four total RNG draws are external.</summary>
[Serializable]
public sealed class X2CrystalHunterFragmentControl
{
    private int x,y;private short vx,vy;private byte age;
    public bool Alive {get;private set;}
    public bool Visible {get;private set;}
    public byte Image {get;private set;}
    public Vector Origin=>new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    public Vector Velocity=>new(FixedSingle.FromSubpixels(vx),FixedSingle.FromSubpixels(-vy));
    public void Begin(Vector origin,bool alternate,uint horizontalRandom,uint verticalRandom)
    {
        x=Wrap(origin.X.RawValue>>8);y=Wrap(origin.Y.RawValue>>8);age=0;Alive=true;Visible=false;
        vx=X2CrystalHunterData.ShatterHorizontal[(horizontalRandom&14)>>1];
        vy=X2CrystalHunterData.ShatterVertical[(verticalRandom&14)>>1];Image=alternate?(byte)15:(byte)14;
    }
    // X3 $02:FDAD..FDC0, before the visibility check and gravity. A stale
    // slot limit compares the unsigned integer words, retaining the Y fraction.
    public bool TryApplyVerticalLimit(ushort limit)
    {
        ushort height = unchecked((ushort)(y >> 8));
        if (!TryApplyVerticalLimit(limit, ref height, ref vy)) return false;
        y = Wrap((height << 8) | (y & 255));
        return true;
    }

    internal static bool TryApplyVerticalLimit(ushort limit, ref ushort height, ref short velocity)
    {
        if (limit == 0 || limit >= height) return false;
        height = limit;
        velocity = (short)(unchecked((ushort)(-velocity)) >> 1);
        return true;
    }

    public void Step(int cameraX,int cameraY,bool alternateSlotPhase)
    {
        if(!Alive)return;
        age++;
        // D813 removes outside X[-64,320),Y[-64,288), before motion.
        if(unchecked((ushort)((x>>8)-cameraX+64))>=384||unchecked((ushort)((y>>8)-cameraY+64))>=352)
        {Alive=Visible=false;return;}
        vy=unchecked((short)(vy-48));x=Wrap(x+vx);y=Wrap(y-vy);
        Visible=((age&1)!=0)!=alternateSlotPhase;
    }
    private static int Wrap(int value)=>(value<<8)>>8;
}
