using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

public sealed partial class PlayerWeaponController : IX2DashDustEmitter
{
    public bool TryEmitDashDust(Vector position, bool right)
        => TryEmitSmoke(position, right, scatter: false);

    void IX2DustEmitter.EmitVehicleHit(Vector origin, bool right)
        => TryEmitSmoke(origin.RoundToFloor(), right, scatter: true);

    private bool TryEmitSmoke(Vector position, bool right, bool scatter)
    {
        if (!EnableNativeDust || Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree) return false;
        var particle = Engine.Entities.Create<NativeDashDust>(new { FacingRight = right }).Target;
        if (!pool.TryAllocate(particle.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during dash smoke emission.");
        // $02:A7C1 consumes both random offsets only after a successful reservation.
        // A configured Origin would overwrite these offsets in PostSpawn.
        particle.Origin = position;
        if (scatter)
            particle.Origin += ((Engine.RNG.NextValue() & 31) - 16, (Engine.RNG.NextValue() & 31) - 16);
        particle.AssignSlot(slot);
        particle.Spawn();
        return true;
    }
}

/// <summary>Dash smoke initializes stationary, then rises with native 1/16-pixel upward acceleration.</summary>
public sealed class NativeDashDust : NativeWallSlideDust
{
    private X2DustMotion motion = new();
    public override byte NativeDispatchId => 0x31;
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        motion.Initialize(Origin);
        Velocity = Vector.NULL_VECTOR;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Alive || MarkedToRemove)
            return;
        motion.Step();
        Origin = motion.Origin;
        Velocity = new Vector(0, FixedSingle.FromSubpixels(-motion.VelocityY));
        SyncVisibility(); // Native smoke moves before D859 checks its draw window.
    }
}

/// <summary>Stationary dash spark, removed when the dash ends or its native script completes.</summary>
public sealed class NativeDashSpark : NativeWallSlideDust
{
    private EntityReference<Player> playerOwner = null!;
    public Player PlayerOwner
    {
        get => playerOwner; set => playerOwner = Engine.Entities.GetReferenceTo(value);
    }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool Airborne { get; set; }
    public NativeDashSpark() : base(96, 1) { }
    public override byte NativeDispatchId => 0x0B;
    protected override byte AnimationSheet => 96;
    public override byte? OriginalObjectPalette => 1;
    public override Palette Palette
    {
        get => SpriteSheetName == "X Armor" ? PlayerOwner?.Palette ?? base.Palette : base.Palette;
        set => base.Palette = value;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName("X Armor")?.GetFrameSequence(VisualAnimation) is { Count: 7 })
            SpriteSheetName = "X Armor";
    }
    protected override byte AnimationId => 1;
    protected override string VisualAnimation => "DashSparkEffect";
    protected override int VisualFrame => System.Math.Min(OriginalState.AnimationFrame - 5, 6);
    protected override void OnThink()
    {
        // $01:EB52 checks $14 or $54 only after initialization. The
        // $5C/$5E Burner scripts also emit sparks but fail that next visit.
        var owner = PlayerOwner;
        if (owner == null || (Airborne ? !owner.AirDashing : !owner.Dashing) ||
            PlayerWeaponController.ActiveBurner(owner) != null)
        {
            Kill();
            return;
        }
        base.OnThink();
    }
}
