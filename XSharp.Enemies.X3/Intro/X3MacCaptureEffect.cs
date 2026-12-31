using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$03:AAE9 and $03:AB59 allocate effects, not enemies. The fixed
/// record owns contact and motion even if the effect pool is full.</summary>
internal sealed class X3MacCaptureEffect : Sprite
{
    internal enum Role { Shock, Holder }
    private EntityReference<Mac>? owner;
    private Role role;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => role == Role.Shock ? (byte)5 : (byte)7;
    protected override byte? OriginalObjectQueue => 2;

    [Precache]
    internal static void Precache() { }

    internal static void Request(Mac source, Role role)
    {
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3MacCaptureEffect>(out var link)) return;
        var effect = link.Target;
        if (slots != null && !slots.TryReserveUntilDeath(effect, out _))
            throw new InvalidOperationException("The capture effect slot changed during allocation.");
        effect.owner = Engine.Entities.GetReferenceTo(source);
        effect.role = role;
        effect.SpriteSheetName = effect.PaletteName = role == Role.Shock ? Mac.ProjectileSheet : Hangerter.Data.Key;
        effect.Origin = role == Role.Shock ? source.Fixed!.Origin : source.Fixed!.Beam;
        effect.Spawn();
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null) SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        Direction = DefaultDirection = Direction.LEFT;
        Visible = Animating = false;
        Layer = 0;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Present();
    }

    private void Present()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Fixed: { } scene } ||
            (role == Role.Shock ? scene.Bound : !scene.ShowBeam))
        {
            Visible = false;
            Kill();
            return;
        }
        Origin = role == Role.Shock ? scene.Origin : scene.Beam;
        Visible = role == Role.Shock ? scene.Flash && !scene.RetireShot : X3ProjectileSlots.InDrawWindow(Origin);
        int image = role == Role.Shock ? scene.ShockImage :
            scene.Bound ? Hangerter.HangerImage(scene.BeamAge) : 6 + scene.BeamAge / 2 % 2;
        if (SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", image);
        Animating = false;
    }
}
