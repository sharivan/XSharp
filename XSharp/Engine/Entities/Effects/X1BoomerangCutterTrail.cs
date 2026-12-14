using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities.Effects;

public sealed class X1BoomerangCutterTrail : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }
    private EntityReference<X1BoomerangCutterWeapon> blade;
    public override bool InitializeInCurrentUpdate => true;

    internal void Bind(X1BoomerangCutterWeapon owner)
    {
        blade = Engine.Entities.GetReferenceTo(owner);
        Layer = owner.Layer;
        Origin = owner.Origin;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.BoomerangCutterSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Sync();
    }

    private void Sync()
    {
        if (blade?.Target is not { Alive: true, MarkedToRemove: false } owner) { Kill(); return; }
        Direction = owner.Direction;
        Origin = owner.TrailPosition;
        Visible = Engine.X1WeaponView.Contains(Origin);
        SetCurrentAnimationByName("Original", 9 + owner.TrailImage);
        PaletteName = BaseEngine.BoomerangCutterSheet;
        Animating = false;
    }

    protected override void DoPhysics() { }
}
