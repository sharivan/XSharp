using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;
namespace XSharp.Gameplay.X2;

public enum SpeedBurnerExit : byte {None,Jump,SupportLost,GroundRecovery,AirRecovery,Interrupted}
public readonly record struct SpeedBurnerDashInput(bool Grounded,bool BlockedAhead,bool OppositeHeld,bool JumpPressed,bool CanJump=true);

/// <summary>Native player5C/5E ($08:AC7E..ADAB). D9E3 moves X only:
/// stored VY is retained with high byteFF but does not move the player vertically.</summary>
[Serializable]
public sealed class X2SpeedBurnerDashControl
{
    public const short Speed=0x475;
    private bool ground,right,entered;private byte timer;private short nativeVy;
    public bool Active {get;private set;}
    public bool SoundRequested {get;private set;}
    public SpeedBurnerExit Exit {get;private set;}
    public byte Timer=>timer;
    public bool GroundedStart=>ground;
    public Vector Velocity=>new(FixedSingle.FromSubpixels(right?Speed:-Speed),FixedSingle.FromSubpixels(-nativeVy));
    public Vector Motion {get;private set;}
    public void Begin(bool grounded,bool facingRight,short incomingNativeVy)
    {ground=grounded;right=facingRight;nativeVy=incomingNativeVy;entered=false;timer=0;Active=true;Exit=SpeedBurnerExit.None;Motion=default;SoundRequested=false;}
    public void Cancel(){Active=false;Exit=SpeedBurnerExit.Interrupted;Motion=default;}
    public void Step(SpeedBurnerDashInput input)
    {
        SoundRequested=false;Motion=default;if(!Active)return;
        if(!entered){entered=true;nativeVy=unchecked((short)(0xFF00|(nativeVy&255)));timer=ground?(byte)48:(byte)24;SoundRequested=true;}
        if(ground&&input.JumpPressed&&input.CanJump){End(SpeedBurnerExit.Jump);return;}
        if(ground&&!input.Grounded){End(SpeedBurnerExit.SupportLost);return;}
        if(input.BlockedAhead||input.OppositeHeld){End(input.Grounded?SpeedBurnerExit.GroundRecovery:SpeedBurnerExit.AirRecovery);return;}
        // $08:ACEA and $08:AD4C call C610 before decrementing +52.
        // The update that underflows the timer still moves horizontally.
        Motion=Velocity.XVector;
        timer=unchecked((byte)(timer-1));
        if((sbyte)timer<0)End(input.Grounded?SpeedBurnerExit.GroundRecovery:SpeedBurnerExit.AirRecovery);
    }
    private void End(SpeedBurnerExit reason){Active=false;Exit=reason;}
}
