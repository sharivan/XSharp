using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

internal enum PressShot { Nozzle, Cargo, Flood, Turret }

// X3 $00:F90E -> $00:F9C0 -> $08:CEFD. The four dispatch entries share projectile $1B.
public sealed class PressDisposerShot : Enemy, INativeProjectileContact, IPlayerSolidContactSource
{
    private EntityReference<PressDisposer> owner;
    private NativeSpriteAnimation animation = new();
    private PressShot kind;
    private int selector, timer;
    private bool stationary, armed;
    private PlayerSolidContact contact;
    public bool IsBlock => IsCargo && !armed;
    public override bool OwnsPlayerCollisionPass => true;
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        IsBlock && Alive && !MarkedToRemove && player == Engine.Player ? contact : default;
    // $08:CF17, $08:CF82 and $08:CFC3.
    protected override byte? OriginalObjectQueue => kind is PressShot.Flood or PressShot.Turret ? (byte)4 : (byte)6;
    public bool IsCargo => kind == PressShot.Cargo;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x1B;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => kind != PressShot.Turret && kind != PressShot.Nozzle;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -1 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);

    [Precache]
    internal static void Precache() { }

    internal static PressDisposerShot? Fire(PressDisposer body, PressShot kind, Vector turret = default)
    {
        Vector origin = kind switch
        {
            PressShot.Nozzle => body.Room + (body.Control.NozzleX - 8, body.Control.NozzleY),
            PressShot.Cargo => body.Room + (body.Control.DispenserX, 8),
            PressShot.Flood => body.Room + (181, 148),
            _ => turret - (8, 0)
        };
        if (!X3BossProjectiles.TryCreate(origin, out PressDisposerShot shot)) return null;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.kind = kind;
        shot.SpriteSheetName = kind is PressShot.Nozzle or PressShot.Flood ? PressDisposer.ShotSheet : PressDisposer.Sheet;
        shot.Spawn();
        return shot;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Animating = false;
        HitResponse = HitResponse.IGNORE;
        var player = Engine.Player;
        switch (kind)
        {
            case PressShot.Nozzle:
                ContactDamage = 2;
                Velocity = new(PressDisposerControl.ShotSpeed(Origin.X.Floor(), player.Origin.X.Floor()), 0);
                Select(11);
                break;
            case PressShot.Cargo:
                armed = (Engine.RNG.NextValue() & 1) == 0;
                ContactDamage = armed ? 4 : 0;
                Select(armed ? 4 : 6);
                InitializeHealth(16);
                HitResponse = HitResponse.ACCEPT;
                break;
            case PressShot.Flood:
                ContactDamage = 3;
                Select(15);
                break;
            default:
                ContactDamage = 4;
                int angle = (NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                    (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor()) | 24) & 27;
                Velocity = new(PressDisposerControl.Component(angle) * 3 / 2, -PressDisposerControl.Component(angle + 8) * 3 / 2);
                Select(14);
                break;
        }
    }

    private void Select(int next)
    {
        animation.Set(PressDisposer.Scripts, selector = next, PressDisposer.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetCollisionBox() => GetHitbox();
    protected override Box GetHitbox() => kind switch
    {
        PressShot.Nozzle => new(-5, -5, 10, 10),
        PressShot.Cargo => armed ? new(-7, -17, 16, 24) : new(-15, -15, 30, 30),
        PressShot.Flood => stationary ? new(-128, -8, 256, 16) : new(-8, -2, 16, 4),
        _ => new(-4, -4, 8, 8)
    };

    protected override void OnThink()
    {
        base.OnThink();
        contact = default;
        if (owner?.Target is not { Alive: true, Exploding: false, MarkedToRemove: false } body ||
            !X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop))
        {
            Kill();
            return;
        }
        switch (kind)
        {
            case PressShot.Nozzle:
                if (stationary)
                {
                    if (--timer == 0) { Kill(); return; }
                    Convey(body);
                }
                else
                {
                    Fall(body, 5);
                    if (stationary) timer = 120;
                }
                break;
            case PressShot.Cargo:
                if (body.Control.Phase == PressPhase.Descending &&
                    body.Control.Offset >= 48 && Origin.X >= body.Room.X + 200 ||
                    Origin.X >= body.Room.X + 232) { Kill(); return; }
                if (!stationary)
                {
                    var bottom = Hitbox.Bottom;
                    Fall(body, armed ? 8 : 16);
                    // $08:CF50 sets damage 4. $08:D13F still tests the landing
                    // step, then $08:D144 switches the block to solid support.
                    if (!armed && Engine.Player is { Alive: true, IsCaptured: false } target)
                    {
                        var rider = target.MountedVehicle ?? target;
                        var box = rider.Hitbox;
                        if (bottom <= box.Top + (rider.LastOrigin.Y - rider.Origin.Y) &&
                            Hitbox.Bottom >= box.Top && Hitbox.Left < box.Right && Hitbox.Right > box.Left)
                            Hurt(rider, 4);
                    }
                    if (stationary) timer = 60;
                }
                else
                {
                    // $08:D409. Flooded loads sink instead of firing.
                    if (body.Control.Flooded)
                    {
                        PlaceWithoutCollision(Origin + (0, 1));
                        if (Origin.Y >= body.Room.Y + 208) { Kill(); return; }
                        break;
                    }
                    var previous = Origin;
                    Convey(body);
                    if (!armed) contact = X3BossPlatform.Resolve(previous, Origin, 16, 16);
                    if (armed && selector == 4 && --timer == 0) Select(5);
                    if (selector == 5 && animation.ConsumeEventFlags() == 1 &&
                        Fire(body, PressShot.Turret, Origin) != null) body.Cue(0x2E);
                    if (selector == 5 && (animation.Flags & 128) != 0) { Select(4); timer = 60; }
                }
                CheckFirstX3Weapon();
                if (MarkedToRemove) return;
                break;
            case PressShot.Flood:
                if (selector == 15 && (animation.Flags & 128) != 0) { Select(16); timer = 96; }
                else if (selector == 16)
                {
                    // $08:D42C increments BG3 vertical scroll from $138 to $150.
                    body.SurfaceY = 200 - System.Math.Min(24, 97 - timer);
                    if (--timer == 0) Select(17);
                }
                else if (selector == 17 && !stationary && (animation.Flags & 128) != 0)
                {
                    stationary = true;
                    PlaceWithoutCollision(body.Room + (128, 184));
                    body.FinishFlood();
                }
                if (stationary) Visible = false;
                break;
            default:
                PlaceWithoutCollision(Origin + Velocity);
                break;
        }
        animation.Advance(0x3F0000, PressDisposer.Read);
        CurrentAnimation.CurrentFrame = animation.Frame;
        if (IsBlock || Engine.Player is not { Alive: true, IsCaptured: false } player) return;
        var victim = player.MountedVehicle ?? player;
        if (X3BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, ContactDamage);
    }

    // $08:D144 uses the non-crushing $04:BFAE contact pass. Only
    // riders inherit the integer displacement of the conveyor load.
    private void Convey(PressDisposer body)
    {
        if (body.Control.ConveyorActive)
            PlaceWithoutCollision(Origin + (FixedSingle.FromSubpixels(128), 0));
    }

    private void Fall(PressDisposer body, int halfHeight)
    {
        FixedSingle vx = Velocity.X;
        FixedSingle vy = FixedSingle.Min(3, Velocity.Y + FixedSingle.FromSubpixels(64));
        if (Origin.X + vx < body.Room.X + 21) vx = 0;
        var floor = body.Room.Y + 192 - halfHeight;
        stationary = Origin.Y + vy >= floor;
        PlaceWithoutCollision(new(Origin.X + vx, stationary ? floor : Origin.Y + vy));
        Velocity = stationary ? Vector.NULL_VECTOR : new(vx, vy);
    }
}
