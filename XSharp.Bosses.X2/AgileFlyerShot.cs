using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Projectile pool $1318, dispatch $29:CCE3/ CD6B/ CE33.
/// Split parents, their two children and the six routes compete for slots.</summary>
public sealed class AgileFlyerShot : Sprite, INativeProjectileContact
{
    private EntityReference<AgileFlyer>? owner;
    private bool mirrored, runOnAllocation, release, grounded;
    [XSharp.Serialization.NamedSnapshotOnly] private bool submitted;
    private int target, counter;
    public AgileFlyer? Owner => owner?.Target;
    public int Variant { get; private set; }
    public byte Route { get; private set; }
    public int Age { get; private set; }
    public int Pose { get; private set; }
    public bool Grounded => grounded;
    public ushort NativeSlot { get; private set; }
    // $29:CCE3, CD6B and CE33. The flash precedes its two children.
    // The independent volley follows X, alongside the extension arms.
    protected override byte? OriginalObjectQueue => Variant switch { 0 => 0, 6 => 4, _ => 2 };
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => Variant == 6 ? (byte)4 : (byte)5;
    // The open pool has no room addresses. The entity factory also
    // reuses the first vacant index and never imposes the eight-shot cap.
    private int DispatchIndex => NativeSlot == 0 ? Index : NativeSlot;
    protected override int? ObjectSubmissionIndex => DispatchIndex;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x2A;
    public override bool InitializeInCurrentUpdate => runOnAllocation;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() { }

    public static bool Launch(AgileFlyer body, int variant, Vector origin, bool mirrored, byte route = 0,
        ushort parentSlot = 0) => LaunchAfter(body, variant, origin, mirrored, route, parentSlot);

    private static bool LaunchAfter(AgileFlyer body, int variant, Vector origin, bool mirrored, byte route, int parent)
    {
        if (variant is not (0 or 2 or 4 or 6)) throw new ArgumentOutOfRangeException(nameof(variant));
        if (variant == 6 && (route & 127) > 7) throw new ArgumentOutOfRangeException(nameof(route));
        if (!X2FortressSlots.HasProjectileSlot(Engine) ||
            !Engine.Entities.TryCreate<AgileFlyerShot>(out var created)) return false;
        var shot = created.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, shot, out var slot))
            throw new InvalidOperationException("The checked Agile Flyer projectile slot became unavailable.");
        shot.NativeSlot = slot.Address;
        shot.owner = Engine.Entities.GetReferenceTo(body);
        shot.Variant = variant;
        shot.Route = route;
        shot.mirrored = mirrored;
        shot.runOnAllocation = variant is 2 or 4 && (parent == 0 || shot.DispatchIndex > parent);
        shot.Origin = slot.ApplyFractions(origin.RoundToFloor());
        string sheet = variant == 6 ? AgileFlyerArt.Volley : AgileFlyerArt.Split;
        if (Engine.GetSpriteSheetByName(sheet) != null)
        {
            shot.SpriteSheetName = sheet;
            shot.SetAnimationNames("Original");
            shot.InitialAnimationName = "Original";
        }
        shot.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = mirrored ? Direction.RIGHT : Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        Age = 0;
        release = grounded = submitted = false;

        // $00:D1AA still visits slots above the parent in this sweep.
        // The engine admits those children late and runs only PreThink.
        // Initialize their hidden pose now, before the next movement.
        if (runOnAllocation && Owner is { } body)
        {
            Age = 1;
            Begin(body);
        }
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Variant is 2 or 4 ? new(-9, -9, 18, 18) : Box.EMPTY_BOX;

    // $06:E197. Each row has its own distance to the publishing point.
    public static (int Start, int Height, int Speed, int Target) Path(byte route) => (route & 127) switch
    {
        0 => (3024, 80, 4, 3104), 1 => (3032, 64, 4, 3120),
        2 => (3040, 48, 4, 3120), 3 => (3048, 32, 4, 3136),
        4 => (3384, 80, -4, 3296), 5 => (3376, 64, -4, 3280),
        6 => (3368, 48, -4, 3280), 7 => (3360, 32, -4, 3264),
        _ => throw new ArgumentOutOfRangeException(nameof(route))
    };

    private void Begin(AgileFlyer body)
    {
        if (Variant == 6)
        {
            var path = Path(Route);
            PlaceWithoutCollision(Origin + (path.Start - Origin.X.Floor(),
                body.Control.PlatformY - path.Height - Origin.Y.Floor()));
            target = path.Target;
            Velocity = (path.Speed, 0);
            Direction = path.Speed < 0 ? Direction.LEFT : Direction.RIGHT;
            Pose = 15;
        }
        else if (Variant == 0)
        {
            PlaceWithoutCollision(Origin + (mirrored ? 4 : -4, 0));
            Pose = 8;
        }
        else
        {
            PlaceWithoutCollision(Origin + (mirrored ? -6 : 6, 0));
            Velocity = (0, FixedSingle.FromSubpixels(Variant == 2 ? -896 : 896));
            Pose = 13;
            counter = 1;
        }
    }

    internal static bool Outside(Vector position)
    {
        var relative = position.RoundToFloor() - Engine.Camera.LeftTop.RoundToFloor();
        return relative.X < -64 || relative.X >= 320 || relative.Y < -64 || relative.Y >= 288;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (release || Owner is not { Alive: true, MarkedToRemove: false } body ||
            body.Control.Phase >= AgileFlyerPhase.Defeat)
        {
            Kill();
            return;
        }

        if (Age++ == 0)
        {
            Begin(body);
            return;
        }
        if (Variant != 0 && (Route & 128) == 0 && Outside(Origin))
        {
            release = true;
            Visible = false;
            return;
        }

        switch (Variant)
        {
            case 0:
                Pose = 8 + (Age - 1) / 2;
                if (Pose == 10)
                {
                    // The parent still occupies one record on this pass.
                    LaunchAfter(body, 2, PixelOrigin, mirrored, 0, DispatchIndex);
                    LaunchAfter(body, 4, PixelOrigin, mirrored, 0, DispatchIndex);
                    release = true;
                }
                break;
            case 2:
            case 4:
                MoveSplit(body);
                break;
            case 6:
                PlaceWithoutCollision(Origin + Velocity);
                if ((Route & 128) != 0 && Origin.X.Floor() == target)
                {
                    body.Control.PublishedX = target;
                    body.Control.PublishedY = Origin.Y.Floor();
                    body.Control.PublishedSpeed = Velocity.X.Floor();
                    body.Control.Handshake = 0;
                    release = true;
                }
                break;
        }
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", Pose);
        // $00:D859 runs after movement and contact. The following visit
        // tests +$0E even when a host has no sprite sheet or render pass.
        var camera = Engine.Camera.LeftTop;
        submitted = unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + 16)) < 256;
        Visible = submitted && CurrentAnimation != null;
        Animating = false;
    }

    private void MoveSplit(AgileFlyer body)
    {
        Pose = ((Age - 1) & 3) switch { 0 => 13, 1 => 14, 2 => 11, _ => 12 };
        var before = Origin;
        PlaceWithoutCollision(Origin + Velocity);
        if (Variant == 4)
        {
            if (--counter == 0)
            {
                counter = 10;
                body.PlayCue(0x70);
            }
            var hit = X2FlatTerrain.Resolve(Origin.X.RawValue >> 8, Origin.Y.RawValue >> 8,
                before.X.RawValue >> 8, before.Y.RawValue >> 8, -(Velocity.Y.RawValue >> 8),
                0, 0, 9, 9, 0, MagnaCentipede.MaterialAt);
            PlaceWithoutCollision((FixedSingle.FromSubpixels(hit.X256), FixedSingle.FromSubpixels(hit.Y256)));
            if (grounded) release = hit.Wall || !hit.Floor;
            else if (hit.Floor)
            {
                grounded = true;
                Velocity = (FixedSingle.FromSubpixels(mirrored ? -896 : 896), 0);
            }
        }
        // $29:CDEE -> $08:D758 reads the previous submission, then
        // $08:D865 accepts equality at the outer edge of both shapes.
        if (!submitted || Engine.Player is not { Alive: true, Dying: false, NoClip: false } player) return;
        var target = player.MountedVehicle ?? player;
        for (int i = 0; i < target.HitboxPartCount; i++)
            if (X2BusterControl.Intersects(Hitbox, target.GetHitboxPart(i)))
            {
                Hurt(target, 2);
                break;
            }
    }
}
