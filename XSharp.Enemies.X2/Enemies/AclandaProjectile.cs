using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public enum AclandaProjectileKind : byte
{
    NarrowBody = 0,
    WideBody = 2,
    BallisticHead = 4
}

public readonly record struct AclandaProjectileOriginalState(AclandaProjectileKind Kind, byte Routine, byte Timer, byte FlashRemaining,
    byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>Original Aclanda projectile dispatch 29, including delay, expansion and free flight.</summary>
public sealed class AclandaProjectile : Enemy, INativeProjectileContact
{
    public void OnWeaponDisplacement(Vector delta) => control?.Displace(delta);
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x29;
    private AclandaProjectileControl control = new();
    private SnesObjectSlot nativeSlot;
    private EntityReference<Aclanda> owner;
    public AclandaProjectileKind Kind
    {
        get; set;
    }
    public bool FacingRight
    {
        get; set;
    }
    public Vector LaunchVelocity
    {
        get; set;
    }
    public Aclanda Owner
    {
        get => owner; set => owner = Engine.Entities.GetReferenceTo(value);
    }
    public ushort NativeSlotAddress => nativeSlot.Address;
    public override int ControllerPriority => nativeSlot.Address == 0 ? -100 : -100 + (nativeSlot.Address - 0x1318) / 64;
    internal void AssignNativeSlot(SnesObjectSlot slot)
    {
        nativeSlot = slot;
        // $29:AFC4/$AFCD and the other five producers write +05/+08
        // before the projectile's first visit to $29:CA69.
        if (slot.Address != 0) Origin = slot.ApplyFractions(Origin);
    }

    public AclandaProjectileOriginalState OriginalState => new(Kind, control.Routine, control.Timer, control.FlashRemaining,
        control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame, control.Animation.ScriptAddress);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = "Aclanda";
        PaletteName = "aclandaPalette";
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = FacingRight ? Direction.RIGHT : Direction.LEFT;
        Health = Kind == AclandaProjectileKind.BallisticHead ? 2 : 3;
        ContactDamage = Health;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
        control.Initialize(Kind, nativeSlot.ApplyFractions(Origin), FacingRight, LaunchVelocity);
        SyncMotion(true);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SyncMotion(true);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().Single();
        var action = control.Step(Owner != null && Owner.Alive && Owner.Health > 0,
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), dispatcher.CurrentLogicCounter);
        if (action.SoundCommand is { } command)
            PlayNativeSound(command, "Aclanda body projectile release");
        SyncMotion(action.Visible);
        if (action.CheckPlayerContact && Engine.Player is { Alive: true } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            Hurt(player, ContactDamage);
        if (!action.Alive)
            Kill();
    }

    private void SyncMotion(bool visible)
    {
        Origin = control.Origin;
        Velocity = new Vector(FixedSingle.FromSubpixels(control.VelocityX), FixedSingle.FromSubpixels(-control.VelocityY));
        SetCurrentAnimationByName("Original", control.Animation.Frame);
        Animating = false;
        Visible = visible;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        Engine.Entities.OfType<X2ActorDispatcher>().Single().ReleaseProjectileSlot(this);
        base.OnDeath();
    }
    protected override Box GetHitbox()
    {
        return Kind switch
        {
            AclandaProjectileKind.NarrowBody => ((0, 0), (-3, -1), (3, 1)),
            AclandaProjectileKind.WideBody => ((0, 0), (-16, -16), (16, 16)),
            _ => ((0, 0), (-1, -1), (1, 1))
        };
    }
}
