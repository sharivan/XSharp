using XSharp.Engine.Content;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private X2GigaCrushControl gigaCrush;
    [XSharp.Serialization.NotSerializable] private X2GigaWindowControl gigaWindow;
    [XSharp.Serialization.NotSerializable] private bool gigaMotionPrepared,gigaOwnsFreeze;
    private X2GigaCrushControl GigaCrush=>gigaCrush??=new();
    public bool GigaCrushing=>gigaCrush?.Active==true;
    private bool GigaCrushInvulnerable=>GigaCrushing&&gigaCrush.Phase!=0;
    internal X2GigaCrushControl.State GigaCrushState=>gigaCrush?.Snapshot??default;
    internal bool GigaOwnsFreeze=>gigaOwnsFreeze;
    internal X2GigaWindowControl GigaWindow => gigaWindow;
    internal void RestoreGigaWindow(X2GigaWindowControl value) => gigaWindow = value;
    internal void RestoreGigaCrush(X2GigaCrushControl.State state,bool ownsFreeze)
    {GigaCrush.Restore(state);gigaOwnsFreeze=ownsFreeze;gigaMotionPrepared=false;}
    internal void CancelGigaCrush()
    {
        if(gigaOwnsFreeze)Engine.UnfreezeSprites();
        gigaOwnsFreeze=false;gigaMotionPrepared=false;gigaCrush?.Cancel();gigaWindow=null;
    }
    internal bool TryBeginGigaCrush()
    {
        if(!Engine.CanUseNativeGigaCrush||GigaCrushing||Engine.Paused||Engine.FreezingSprites||Engine.Freezing||!Engine.CanAllocateGigaWeapon||
            spawning||teleporting||TakingDamage||Dying||NoClip||CrossingBossDoor||ScriptedWalking||InputLocked||
            MountedVehicle!=null||IsCaptured||OnLadder||PreLadderClimbing||TopLadderClimbing||TopLadderDescending||ForcedState!=PlayerState.NONE)return false;
        GigaCrush.Begin(Origin,Direction==Direction.RIGHT);return true;
    }
    private bool UpdateGigaCrush()
    {
        gigaMotionPrepared=false;if(!GigaCrushing)return false;
        if(Engine.Paused)return true;
        if(Dying||Health<=0||spawning||teleporting||IsCaptured||MountedVehicle!=null)
        {CancelGigaCrush();return false;}
        bool entering=GigaCrush.Phase==0;
        // The input update queued state58 before completing ordinary motion.
        // Its entry consumes that completed position/facing on the next update.
        if(entering)
        {
            GigaCrush.Cancel();GigaCrush.Begin(Origin,Direction==Direction.RIGHT);
            gigaWindow=new();
            byte[] shadow=new byte[13];shadow[0]=0x13;
            gigaWindow.Initialize(shadow,0,0,new byte[65536],new byte[20],new byte[14]);
        }
        // Consume the PRE-update native state. HDMA changes are simulation
        // state, never advanced by Render; this also keeps saves deterministic.
        var native=GigaCrush.Snapshot;
        gigaWindow?.Step(native.Phase,GigaCrush.Origin,
            Engine.Camera.Left.Floor()+(Engine.Camera.Width.Floor()-256)/2,
            Engine.Camera.Top.Floor()+(Engine.Camera.Height.Floor()-224)/2,
            native.Radius,native.Inner,native.Timer,true);
        GigaCrush.Step(Engine.Camera.Left.Floor());gigaMotionPrepared=true;
        if(entering)
        {
            jumping=WallJumping=false;armorAirDashControl?.Cancel();nativeArmFiring?.Cancel();
            SetState(PlayerState.FALL,Direction,0);Shooting=false;
            Engine.EmitGigaAmbient(this,initial:true);
        }
        Velocity=GigaCrush.Velocity;
        if(GigaCrush.SoundRequested is {} sound)Engine.PlayNativeSound(OriginalGame.X2,sound,"Giga Crush","Player");
        if(GigaCrush.BlastRequested)
        {
            var blast=Engine.SpawnGigaBlast(this);
            Engine.FreezeGigaWorld(this,blast);gigaOwnsFreeze=true;
        }
        if(GigaCrush.AmbientPairRequested)Engine.EmitGigaAmbient(this,initial:false);
        if(gigaOwnsFreeze&&!GigaCrush.WorldFrozen){Engine.UnfreezeSprites();gigaOwnsFreeze=false;}
        if(!GigaCrush.Active)
        {SetState(PlayerState.FALL,Direction,0);initializeFallAfterTransition=true;}
        return true;
    }
}
