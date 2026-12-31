using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Enemy $3E/00. The gate keeps its own slot, receivers and
/// lifetime. Only the three later writers publish the shared countdown.</summary>
public sealed class RexGate : Enemy, IX3WeaponTarget
{
    internal const string Sheet = "X3.Rex.Gate";
    internal const int Scripts = 0x3FE151;
    internal EntityReference<Rex> Body { get; set; }
    internal bool Retiring { get; private set; }
    internal bool Held => Body?.Target?.Restricted == true;
    private NativeSpriteAnimation pose = new();
    private bool started, quiet, hit;
    private long requested;
    public override bool InitializeInCurrentUpdate => true;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => hit ? (byte)0 : (byte)4;
    protected override byte? OriginalObjectQueue => 6;
    protected override bool UsesSingleHitFlash => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    bool IX3WeaponTarget.ActiveForTargeting => CheckTouchingEntities;
    bool IX3WeaponTarget.Submitted => Visible;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void OnExplode() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => new(-24, -24, 48, 48);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<RexTimer>();
        Engine.PrecacheEntityAssets<RexGatePiece>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    internal static RexGate Allocate(Rex owner)
    {
        if (!CameraEventSpawner.TryCreateX3Enemy(owner.Origin, out RexGate gate)) return null;
        gate.Body = Engine.Entities.GetReferenceTo(owner);
        gate.requested = Engine.FrameCounter;
        gate.Layer = owner.Layer;
        gate.Spawn();
        return gate;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Animating = Visible = CheckTouchingEntities = false;
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        CanGoOutOfMapBounds = true;
        Health = 48;
        ContactDamage = 3;
        HitResponse = HitResponse.IGNORE;
        pose = new();
        started = hit = quiet = Retiring = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // $3C:B369 runs later in the same scan as $51. A recycled
        // slot below the body has already missed that scan.
        if (Engine.FrameCounter == requested && Body?.Target is { } owner &&
            (CameraEventSlotAddress == 0 || CameraEventSlotAddress > owner.Record))
            InitializeWriters();
    }

    private void InitializeWriters()
    {
        started = true;
        Origin += new Vector(3024, 680) - PixelOrigin;
        pose.Set(Scripts, 0, Rex.Read);
        SetCurrentAnimationByName("Original", pose.Frame);
        for (int variant = 1; variant <= 3; variant++)
        {
            // Each request runs once, including those after allocation
            // failure. A full room can therefore start with count zero.
            if (!CameraEventSpawner.TryCreateX3Enemy(Origin, out RexTimer timer)) continue;
            timer.Configure(this, variant);
            timer.Spawn();
        }
    }

    internal void Publish(int count) => Body?.Target?.Publish(count);

    internal void Signal()
    {
        if (!Retiring) quiet = true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Held || Engine.FrameCounter == requested) return;
        if (!started)
        {
            InitializeWriters();
            return;
        }
        if (Retiring)
        {
            if (!quiet)
            {
                RexGatePiece.Emit(this);
                // $3C:B511 reads the four signed pairs at $06:C6BB.
                Engine.EmitX3SmallExplosion(PixelOrigin + (-16, -16), nameof(RexGate));
                Engine.EmitX3SmallExplosion(PixelOrigin + (16, -4), nameof(RexGate));
                Engine.EmitX3SmallExplosion(PixelOrigin + (-20, 8), nameof(RexGate));
                Engine.EmitX3SmallExplosion(PixelOrigin + (24, 16), nameof(RexGate));
            }
            Kill();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        hit = false;
        pose.Advance(0x3F0000, Rex.Read);
        SetCurrentAnimationByName("Original", pose.Frame);
        X3EnemyContact.ResolvePlatform(this, new(0, 0, 24, 24), out _);
        // $3C:B417 still checks weapons after the quiet exit was set.
        if (quiet) Retiring = true;
        CheckTouchingEntities = Visible;
        HitResponse = Visible ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (Visible) CheckFirstX3Weapon();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        CheckTouchingEntities && (!X3EnemyDamage.TryReceiver02(attacker, damage, out var value) || value != 0) &&
        base.OnTakeDamage(attacker, ref damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        hit = Health > 0;
        if (!hit)
        {
            Retiring = true;
            quiet = false;
        }
    }

    protected override bool OnBreak() => !Retiring && base.OnBreak();
}

/// <summary>Enemy $3E/01..03. No standalone map placement.</summary>
public sealed class RexTimer : DopplerTerrain
{
    private EntityReference<RexGate> parent;
    private long initialized;
    internal RexTimerControl Control { get; private set; } = new();
    protected override byte? OriginalObjectQueue => 12;

    [Precache]
    internal static void Precache() { }

    internal void Configure(RexGate owner, int variant)
    {
        parent = Engine.Entities.GetReferenceTo(owner);
        initialized = Engine.FrameCounter;
        Control = new();
        Control.Start(variant);
        Origin += Control.Origin - PixelOrigin;
        owner.Publish(Control.Remaining);
    }

    protected override void OnThink()
    {
        base.OnThink();
        var owner = parent?.Target;
        if (owner?.Held == true || initialized == Engine.FrameCounter) return;
        if (Control.Retiring)
        {
            Kill();
            return;
        }
        if (!Control.Advance(owner is { Alive: true, MarkedToRemove: false, Retiring: false }, out var patch)) return;
        // $02:C411 floors the anchor to the 16-pixel block containing it.
        // Successive three-row writes overlap by two rows.
        Patch(patch, 10, [
            0xCC, 0xCD, 0x2B8, 0x2B8, 0x2B8, 0x2B8, 0x2B8, 0x2B8, 0xCE, 0xCF,
            0xDC, 0xDD, 0x2B7, 0x2B7, 0x2B7, 0x2B7, 0x2B7, 0x2B7, 0xDE, 0xDF,
            0x2A8, 0x2A8, 0x2A8, 0x2A8, 0x2A8, 0x2A8, 0x2A8, 0x2A8, 0x2A8, 0x2A8]);
        PlayNativeSound(0x49, "REX-2000 terrain");
        Engine.BeginX3ImpactShake(horizontal: false, duration: 16);
        if (Control.Retiring) return;
        owner.Publish(Control.Remaining);
        Origin += Control.Origin - PixelOrigin;
    }
}

public sealed class RexGatePiece : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void Emit(RexGate owner) =>
        EmitPieces<RexGatePiece>(owner, [3, 4, 5, 6], randomOrientation: true, paletteName: RexGate.Sheet);
}
