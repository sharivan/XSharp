using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

internal enum FusionShot { Wave, Up, Down, Left, Right }

/// <summary>X3 projectile $1D, $08:9A28. The cannon stays attached to its owner.</summary>
public sealed class GodkarmachineShot : Enemy, INativeProjectileContact
{
    private EntityReference<Godkarmachine> owner;
    private NativeSpriteAnimation animation = new();
    private FusionShot kind;
    private int age, angle;
    private bool dissipating;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x1D;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => false;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<GodkarmachineShot>? Fire(Godkarmachine body, FusionShot kind, Vector origin)
    {
        if (!X3BossProjectiles.TryCreate(origin, out GodkarmachineShot shot)) return null;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.kind = kind;
        shot.Spawn();
        return Engine.Entities.GetReferenceTo(shot);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Godkarmachine.ShotSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CheckCollisionWithWorld = kind <= FusionShot.Down;
        HitResponse = HitResponse.ACCEPT;
        angle = kind == FusionShot.Left ? 24 : 8;
        ContactDamage = kind switch { FusionShot.Wave => 8, FusionShot.Up or FusionShot.Down => 6, _ => 15 };
        InitializeHealth(ContactDamage);
        Velocity = kind switch
        {
            FusionShot.Up => (0, -4),
            FusionShot.Down => (0, 4),
            FusionShot.Right => (4, 0),
            _ => (-4, 0)
        };
        Select(kind switch { FusionShot.Wave => 10, FusionShot.Up or FusionShot.Down => 12, _ => 11 });
    }

    private void Select(int selector)
    {
        animation.Set(GodkarmachineControl.Scripts, selector, Godkarmachine.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetCollisionBox() => GetHitbox();
    protected override Box GetHitbox() => kind switch
    {
        FusionShot.Wave => new(-16, -24, 32, 48),
        FusionShot.Up or FusionShot.Down => new(-18, -8, 36, 16),
        _ => new(-8, -8, 16, 16)
    };

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, Exploding: false, MarkedToRemove: false } body ||
            !X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop))
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        if (dissipating)
        {
            if ((animation.Flags & 128) != 0)
            {
                if (kind == FusionShot.Wave)
                {
                    Fire(body, FusionShot.Up, Origin);
                    Fire(body, FusionShot.Down, Origin);
                    body.Cue(0x4E);
                }
                Kill();
                return;
            }
        }
        else
        {
            if (kind >= FusionShot.Left)
            {
                if (++age > 30)
                {
                    PlaceWithoutCollision(Origin + Velocity);
                    if (age <= 90 && (age & 1) == 0)
                    {
                        int goal = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                            (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor());
                        int delta = (goal - angle) & 31;
                        if (delta != 0) angle = (angle + (delta <= 16 ? 1 : -1)) & 31;
                        Velocity = DirectionVector(angle) / (delta == 0 ? 1 : 2);
                    }
                    else if (age >= 91) Velocity = DirectionVector(angle);
                }
            }
            else
            {
                PlaceWithoutCollision(Origin + Velocity);
                if (kind == FusionShot.Wave ? BlockedLeft : kind == FusionShot.Up ? BlockedUp : Landed)
                {
                    Velocity = Vector.NULL_VECTOR;
                    dissipating = true;
                    HitResponse = HitResponse.IGNORE;
                    Select(11);
                }
            }
            if (!dissipating && !CheckFirstX3Weapon())
            {
                var victim = player.MountedVehicle ?? player;
                if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
            }
        }
        animation.Advance(0x3F0000, Godkarmachine.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    internal static Vector DirectionVector(int angle) =>
        new(PressDisposerControl.Component(angle), -PressDisposerControl.Component(angle + 8));
}
