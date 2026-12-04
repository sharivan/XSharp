using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities.Effects;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2CrystalHunterTimeEffect : Entity
{
    [Graphics.Precache] internal static void Precache() { }
    private EntityReference<Player> player;
    private X2CrystalHunterTimeControl time=new();
    private long initializedFrame;
    public Player PlayerOwner {get=>player;set=>player=Engine.Entities.GetReferenceTo(value);}
    public X2CrystalHunterTimeControl.State OriginalState=>time.Snapshot;
    public override bool InitializeInCurrentUpdate=>true;
    internal bool AdmitGameplay()=>time.Admit();
    protected override void OnSpawn()
    {
        base.OnSpawn();KillOnOffscreen=false;CheckTouchingEntities=false;
        initializedFrame=Engine.FrameCounter;time.Begin();time.Step();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if(PlayerOwner==null||!PlayerOwner.Alive||PlayerOwner.Dying||PlayerOwner.Teleporting||
            Engine.SelectedSpecialWeapon?.Id!=BaseEngine.CrystalHunterWeaponId){Kill();return;}
        if(Engine.FrameCounter!=initializedFrame)time.Step();
        if(time.SoundRequested is {} cue)Engine.PlayNativeSound(OriginalGame.X2,cue,"Crystal Hunter time slowdown",GetType().FullName);
        if(!time.Alive)Kill();
    }
    protected override void OnDeath(){time.Cancel();base.OnDeath();}
    protected override Box GetHitbox()=>Box.EMPTY_BOX;
}
