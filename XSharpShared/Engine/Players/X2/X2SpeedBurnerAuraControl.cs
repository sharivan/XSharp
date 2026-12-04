using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

/// <summary>Charged weapon17 ($02:B04C). Player5C/5E owns motion; this actor
/// follows integer XY, alternates enemy contact and advances its own flame clock.</summary>
[Serializable]
public sealed class X2SpeedBurnerAuraControl
{
    private NativeAnimation animation=new();private bool inhibit;
    public bool Alive {get;private set;}
    public bool Visible {get;private set;}
    public bool CanDamage=>Alive&&Visible&&!inhibit;
    public byte Image=>animation.Frame;
    public byte PalettePhase=>(byte)(animation.Flags&15);
    public bool BubbleRequested {get;private set;}
    public void Begin(bool submerged){Alive=true;Visible=!submerged;inhibit=submerged;animation.Set(0x26,0);BubbleRequested=false;}
    public void Step(bool playerBurning,bool submerged,long frame)
    {
        BubbleRequested=false;if(!Alive)return;
        if(!playerBurning){Alive=Visible=false;return;}
        inhibit=!inhibit;animation.Advance();Visible=!submerged;
        if(submerged){inhibit=true;BubbleRequested=(frame&1)==0;}
    }
}
