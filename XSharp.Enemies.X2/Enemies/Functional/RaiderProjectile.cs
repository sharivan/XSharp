using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$03:DF41, projectile family $15. The delayed emitter owns
/// three independent allocation attempts in the eight-slot projectile pool.</summary>
internal sealed partial class RaiderProjectile : Enemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x15;
    private static readonly Vector[] Offsets = [(47, -10), (47, 14), (21, 15), (0, 21), (12, 20), (-12, 20), (28, -8)];
    private SnesObjectSlot slot;
    private int timer, referenceX;
    private bool pendingRemoval;
    private RaiderAnimation pose = new();
    internal int Pattern { get; private set; }
    public override int ControllerPriority => slot.Address == 0 ? 0 : -100 + (slot.Address - 0x1318) / 64;

    [Precache]
    internal static void Precache() => PrecacheWave();

    internal static EntityReference<RaiderProjectile>? Fire(Sprite source, int pattern)
    {
        IX2ProjectileSlotSource pool = X2EnemyFactories.EnsureDispatcher(Engine);
        if (!pool.HasFreeProjectileSlot || !Engine.Entities.TryCreate<RaiderProjectile>(out var reference)) return null;
        var shot = reference.Target;
        if (!pool.ReserveProjectile(shot, out shot.slot))
            throw new InvalidOperationException("The checked Raider Killer projectile slot became unavailable.");
        shot.Pattern = pattern;
        shot.referenceX = Engine.Camera.Left.Floor();
        shot.DefaultDirection = Direction.LEFT;
        var offset = Offsets[pattern];
        Vector origin = source.PixelOrigin + (offset.X * source.Direction.GetHorizontalSignal(), offset.Y);
        shot.Origin = pattern == 6 ? origin : shot.slot.ApplyFractions(origin);
        shot.Spawn();
        shot.Direction = source.Direction;
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        if (Engine.GetSpriteSheetByName(RaiderKiller.ShotSheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = PaletteName = RaiderKiller.ShotSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
        int sign = Direction.GetHorizontalSignal();
        if (Pattern < 2)
        {
            pose.Set(11);
            Health = 2;
            timer = 11;
        }
        else if (Pattern == 2)
        {
            pose.Set(13);
            Health = 255;
        }
        else if (Pattern == 6)
        {
            pose.Set(17);
            Health = 10;
            timer = 31 + 30;
            Velocity = (sign, 0);
            HitResponse = HitResponse.REFLECT;
        }
        else
        {
            pose.Set((byte)(14 + Pattern - 3));
            Health = ContactDamage = 3;
            int angle = Pattern == 3 ? 16 : (Pattern == 4) == (sign > 0) ? 12 : 20;
            Velocity = X2AimedVelocity.Velocity(angle) * 2;
            HitResponse = HitResponse.REFLECT;
        }
        ShowPose();
    }

    private void ShowPose()
    {
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", pose.Frame);
        Animating = false;
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override Box GetHitbox() => Pattern switch
    {
        0 or 1 => new(-19, -10, 20, 20),
        2 => Box.EMPTY_BOX,
        3 => new(-3, -6, 6, 12),
        4 or 5 => new(-5, -4, 8, 8),
        _ => new(-16, -22, 32, 44)
    };

    protected override void OnThink()
    {
        base.OnThink();
        if (pendingRemoval)
        {
            if (Pattern == 6) EmitDeathExplosion(PixelOrigin);
            Kill();
            return;
        }
        if (Pattern == 6)
        {
            if (timer > 0)
            {
                timer--;
                pose.Advance();
            }
            else
            {
                HitResponse = HitResponse.ACCEPT;
                ContactDamage = 2;
                Velocity += (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 16), 0);
                Origin += Velocity;
                int edge = (ushort)(((Origin.X.Floor() - referenceX) ^ 255) + 21);
                pendingRemoval = Direction == Direction.LEFT ? edge >= 248 : edge < 48;
            }
        }
        else if (Pattern == 2)
        {
            pose.Advance();
            if (pose.EndMarker)
            {
                for (int i = 3; i < 6; i++) Fire(this, i);
                pendingRemoval = true;
            }
        }
        else if (timer > 0)
        {
            pose.Advance();
            if (--timer == 0) pose.Set(12);
        }
        else
        {
            if (X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
            {
                pendingRemoval = true;
                return;
            }
            if (Pattern < 2)
            {
                ContactDamage = 2;
                HitResponse = HitResponse.REFLECT;
                Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x3C0), 0);
            }
            pose.Advance();
            Origin += Velocity;
        }
        ShowPose();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (Pattern == 6 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } weapon)
            return RideroidG.WeaponDamage(weapon.NativeWeaponIndex, false) ?? 0;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void DropItems() { }
    protected override void DoPhysics() { }
}
