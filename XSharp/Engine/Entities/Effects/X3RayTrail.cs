using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// $01:8578 samples positions at -8 and -12 bytes from the next write,
// i.e. the two preceding updates. Read them after weapon simulation.
public sealed class X3RayTrail : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    private EntityReference<X3RaySplasherWeapon> ray;
    public X3RaySplasherWeapon Ray { get => ray; set => ray = Engine.Entities.GetReferenceTo(value); }
    public bool Far { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.RaySplasherSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = Visible = false;
        SetCurrentAnimationByName("Original", Far ? 15 : 14);
        Animating = false;
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (Ray is not { Alive: true, MarkedToRemove: false } source || source.TrailEnded(Far))
        {
            Kill();
            return;
        }
        if (!source.TryTrail(Far, out var position)) return;
        Origin = position;
        Visible = X3WeaponArea.Contains(Origin, Engine.Camera);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
