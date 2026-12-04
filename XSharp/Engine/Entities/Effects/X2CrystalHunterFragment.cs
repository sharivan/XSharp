using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities.Effects;

public sealed class X2CrystalHunterFragment : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    private X2CrystalHunterFragmentControl control=new();
    private long initializedFrame;
    public bool AlternateImage {get;set;}
    public bool AlternateSlotPhase {get;set;}
    public SnesObjectSlot NativeSlot {get;set;}
    public override bool InitializeInCurrentUpdate=>true;
    protected override void OnCreate(){base.OnCreate();SpriteSheetName=BaseEngine.CrystalHunterSheet;SetAnimationNames("Original");}
    protected override void OnSpawn()
    {
        var origin=Origin;var direction=Direction;base.OnSpawn();Direction=direction;DefaultDirection=Direction.LEFT;
        CheckCollisionWithWorld=CheckCollisionWithSolidSprites=CheckTouchingEntities=false;KillOnOffscreen=false;
        initializedFrame=Engine.FrameCounter;
        control.Begin(NativeSlot.ApplyFractions(origin),AlternateImage,Engine.RNG.NextValue(),Engine.RNG.NextValue());Sync();
    }
    protected override void OnPostSpawn(){base.OnPostSpawn();Sync();}
    protected override void OnThink()
    {
        base.OnThink();
        if(Engine.FrameCounter!=initializedFrame)control.Step(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),
            NativeSlot.Address!=0?((NativeSlot.Address-0x1818)&32)!=0:AlternateSlotPhase);
        if(!control.Alive){Kill();return;}Sync();
    }
    private void Sync()
    {
        Origin=control.Origin;Velocity=control.Velocity;Visible=control.Visible;PaletteName=BaseEngine.CrystalHunterSheet;
        SetCurrentAnimationByName("Original",control.Image);Animating=false;
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox()=>Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if(NativeSlot.Address!=0)SnesObjectPoolController.GetOrCreate(Engine,0xB48,32,12).Pool.Release(Index,Origin);
        NativeSlot=default;base.OnDeath();
    }
}
