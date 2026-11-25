using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Destruction/fade $03:8FFB..9046 and its shared emitter $08:E10B..E166.</summary>
[XSharp.Serialization.Serializable]
internal sealed class CannonDriverDeathMotion
{
    internal Vector Origin { get; }
    internal byte State { get; private set; }
    internal byte Timer { get; private set; }
    internal byte Fade { get; private set; }
    internal byte FadeStep { get; private set; }
    internal bool RequestsDraw { get; private set; }
    internal bool RequestsDrop { get; private set; }
    internal bool Finished { get; private set; }
    internal CannonDriverDeathMotion(Vector origin,byte oldTimer,byte oldFade,byte oldStep,bool culled=false)
    {Origin=origin;Timer=oldTimer;Fade=oldFade;FadeStep=oldStep;State=culled?(byte)4:(byte)0;}

    internal void Advance(byte tick,Func<ushort> random,Action<Vector> effect,Action<byte> sound)
    {
        RequestsDraw=RequestsDrop=false;if(Finished)return;
        if(State==0){Timer=175;FadeStep=16;Fade=0;State=2;return;}
        if(State==4){RequestsDrop=Finished=true;return;}
        if(State!=2)throw new InvalidOperationException("Invalid Cannon Driver destruction state.");
        // Sound is selected before position draws; the two schedules are independent.
        if((tick&15)==0)
        {
            var data=CannonDriver.Data.Art.OriginalAnimation;
            sound((byte)data.Read(0x06B094+(random()&1),true));
        }
        if((tick&7)==0)
        {
            int x=Origin.X.Floor()-31+(random()&31),y=Origin.Y.Floor()-31+(random()&31);
            // Allocation happens inside the callback after both RNG draws, even
            // when the native small-object pool cannot allocate the effect.
            effect((unchecked((short)x),unchecked((short)y)));
        }
        if(--Timer==0){RequestsDrop=Finished=true;return;}
        int sum=Fade+FadeStep;Fade=unchecked((byte)sum);
        if(sum>255)FadeStep=unchecked((byte)(FadeStep+4));else RequestsDraw=true;
    }
}
