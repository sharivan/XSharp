using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>$05:87F6. The rotating surface is independent of the breakable $52 walls.</summary>
internal sealed class OstrichSegmentedSlope : X2RoomEnemy, IPlayerSolidContactSource
{
    private const int Capacity = 13;
    private EntityReference<OstrichSlopePart>[] parts = new EntityReference<OstrichSlopePart>[Capacity];
    private int count, angle, timer;
    private int strip, pending, displayed;
    private bool supporting;

    // The fixed pivot is drawn before the thirteen linked parts. Only
    // the latter participate in the weapon sweep at $05:8988.
    protected override string Sheet => OstrichSlopePart.Sheet;
    protected override int? ObjectSubmissionIndex => X2ActorDispatcher.CameraEnemyAddress(this);
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => 4;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool ReflectCrystalHunter => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override int HitboxPartCount => count;
    public override Box GetHitboxPart(int index) => parts[index].Target.PixelOrigin + new Box(-10, -8, 20, 16);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(supporting ? Direction.DOWN : Direction.NONE);

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/OstrichSlope.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheStripRotations(path, OstrichSlopePart.Sheet, 511 - 416, -2, 35);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
    }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 7 || subtype != 0 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var slope = engine.Entities.Create<OstrichSegmentedSlope>(new { Origin = origin }).Target;
        slope.Place();
        return slope;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (CurrentAnimation != null) PaletteName = Sheet;
        Health = 10;
        HitResponse = HitResponse.REFLECT;
        supporting = false;
        count = angle = timer = strip = 0;
        pending = displayed = -1;
    }

    private void InitializeParts()
    {
        angle = 416;
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        while (count < Capacity && slots.Pool.HasFree && Engine.Entities.TryCreate<OstrichSlopePart>(out var item))
        {
            var part = item.Target;
            if (!slots.TryReserveUntilDeath(part, out var slot))
                throw new InvalidOperationException("The checked slope slot became unavailable.");
            parts[count++] = item;
            part.Address = slot.Address;
            part.Origin = slot.ApplyFractions(PixelOrigin);
            part.Spawn();
        }
    }

    // $05:8988 checks segments in order, then weapon slots within each segment.
    private bool ReflectFirst()
    {
        for (int i = 0; i < count; i++)
        {
            var shot = SnesObjectPoolController.FirstX2PlayerWeapon(this, overlaps:
                weapon => weapon.Damage > 0 && IntersectsInclusiveHitboxPart(weapon, i));
            if (shot == null) continue;
            shot.Hit(this);
            return true;
        }
        return false;
    }

    internal static (int X, int Rise) Components(int angle)
    {
        var v = X2Cx4Geometry.Velocity(angle, 256);
        return (v.X.RawValue >> 8, v.Y.RawValue >> 8);
    }

    internal static Vector Center((int X, int Rise) step, int number) =>
        new(step.X * 15 * number >> 8, -step.Rise * 15 * number >> 8);

    // $05:8A12 always uses the full reach, even for a partially allocated list.
    internal static int? Contact((int X, int Rise) step, int dx, int dy, bool shortBias)
    {
        if (dx < 0 || dx > (step.X * 195 >> 8)) return null;
        int slope = (step.Rise << 8) / step.X;
        int surface = -(slope * dx >> 8);
        int depth = dy + (shortBias ? 26 : 31) - surface;
        return depth is >= 0 and < 24 ? surface - 26 : null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        if (angle == 0) InitializeParts();
        else if (ReflectFirst() && angle < 484) timer = 3;
        bool advanced = timer > 0 && angle < 484;
        if (advanced)
        {
            angle += 2;
            timer--;
        }

        // $05:8954 requests one strip per visit. The fourth transfer
        // and the OAM built on this visit appear in the same scanout.
        if (strip == 0) pending = (angle - 416) / 2 << 3;
        else if (advanced) pending |= 1 << (strip - 1);
        if (strip == 3) displayed = pending;
        strip = (strip + 1) & 3;

        if (displayed >= 0 && CurrentAnimation != null) ShowPose(displayed);
        var step = Components(angle);
        for (int i = 0; i < count; i++)
            parts[i].Target.UpdateSegment(PixelOrigin + Center(step, i + 1), displayed);

        supporting = false;
        var player = Engine.Player;
        if (player == null) return;
        var vehicle = RideChaser.ActiveBody(Engine);
        if (vehicle?.Rider == null && player is { Alive: true, Dying: false, NoClip: false, MountedVehicle: null })
        {
            var delta = player.PixelOrigin - PixelOrigin;
            if (Contact(step, delta.X.Floor(), delta.Y.Floor(), player.Jumping || player.GoingUp || player.Falling) is int target)
            {
                player.Origin += (0, target - delta.Y.Floor());
                supporting = true;
            }
        }
        if (vehicle != null)
        {
            var delta = vehicle.PixelOrigin - PixelOrigin;
            if (Contact(step, delta.X.Floor(), delta.Y.Floor(), true) is int target)
                vehicle.ApplySlopeContact(target - delta.Y.Floor(), angle < 448);
        }
        if (player.PixelOrigin.X.Floor() is < 2128 or >= 2816) RetireForProximity();
    }

    protected override void OnDeath()
    {
        for (int i = 0; i < count; i++)
        {
            parts[i]?.Target?.Kill();
            parts[i] = null!;
        }
        count = 0;
        base.OnDeath();
    }
}

internal sealed class OstrichSlopePart : Sprite
{
    internal const string Sheet = "X2 Ostrich Slope";
    internal ushort Address { get; set; }
    protected override int? ObjectSubmissionIndex => Address;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => 4;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (Engine.GetSpriteSheetByName(Sheet) == null) return;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    internal void UpdateSegment(Vector center, int frame)
    {
        // $05 writes the integer center only. The next small effect
        // inherits both fractions after the slope leaves the camera.
        Origin += center - PixelOrigin;
        if (!Alive || frame < 0 || CurrentAnimation == null) return;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        Visible = X2ActorCulling.IsInsideDrawWindow(center.X.Floor(), center.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = false;
    }
}
