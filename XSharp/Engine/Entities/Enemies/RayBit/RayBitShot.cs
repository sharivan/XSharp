using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities.Enemies.RayBit;
public class RayBitShot : Enemy
{
    public static readonly FixedSingle CONTACT_DAMAGE=2;
    public static readonly Box HITBOX=((0,0),(-7,-7),(7,7));
    public static readonly Vector SPEED=(576/256.0,0);
    public EntityReference<RayBit> shooter;
    public RayBit Shooter { get=>shooter;set=>shooter=value; }
    public SnesObjectSlot NativeSlot { get; set; }
    public X1RayBitShotControl OriginalControl { get; }=new();
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate=>true;
    protected override bool AutomaticallyRetireOffscreen=>false;
    [Precache]
    new internal static void Precache()=>Engine.CallPrecacheAction<RayBit>();
    protected override void OnCreate()
    {
        base.OnCreate();SpawnFacedToPlayer=false;DefaultDirection=Direction.LEFT;
        SpriteSheetName="RayBit";PaletteName="rayBitPalette";SetAnimationNames("Shot");InitialAnimationName="Shot";
    }
    protected override Box GetHitbox()=>HITBOX;
    protected override Box GetCollisionBox()=>HITBOX;
    public override FixedSingle GetGravity()=>0;
    protected override void DoPhysics() { }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        Health=2;ContactDamage=0;HitResponse=HitResponse.IGNORE;Invincible=true;Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();if(NativeSlot.Address!=0)Origin=NativeSlot.ApplyFractions(Origin);
        initializedFrame=Engine.FrameCounter;OriginalControl.Initialize(Origin,Direction==Direction.RIGHT);
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor());Sync();
    }
    private void Sync()
    {
        Origin=OriginalControl.Origin;Velocity=OriginalControl.Velocity;Visible=OriginalControl.Visible;
        ContactDamage=OriginalControl.ContactEnabled?CONTACT_DAMAGE:0;
        SetCurrentAnimationByName("Shot",OriginalControl.Animation.Frame);Animating=false;
    }
    protected override void OnThink()
    {
        base.OnThink();if(Engine.Paused)return;
        if(Engine.FrameCounter!=initializedFrame && OriginalControl.Advance(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen))
            if(!PlayNativeSound(0x33,"Ray Bit laser release"))Engine.PlaySound(4,"Armadillo Laser");
        Sync();if(!OriginalControl.Alive)Kill();
    }
    protected override void OnContactDamage(Player player) { base.OnContactDamage(player);Kill(); }
    protected override void OnDeath()
    {
        if(NativeSlot.Address!=0)SnesObjectPoolController.GetOrCreate(Engine,0x1428,64,8).Pool.Release(Index,Origin);
        NativeSlot=default;base.OnDeath();
    }
}
