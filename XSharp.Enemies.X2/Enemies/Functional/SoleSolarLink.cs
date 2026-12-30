using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$03:EB98. Independent small effects for Sole Solar's stem and charging light.</summary>
internal sealed partial class SoleSolarLink : Sprite
{
    private SnesObjectSlot slot;
    internal ushort NativeSlotAddress => slot.Address;
    private bool charge;
    private Direction launchFacing;
    private byte bank;
    private int ticks;
    private long? detachedAt;
    [XSharp.Serialization.NamedSnapshotOnly] private int finalPoseTicks;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override byte? OriginalObjectQueue => charge ? (byte) 0 : (byte) 4;
    protected override int? ObjectSubmissionIndex => slot.Address != 0 ? slot.Address : null;
    public override byte? OriginalObjectPalette => bank;

    internal static EntityReference<SoleSolarLink>? Create(SoleSolar body, bool charge)
    {
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots?.Pool.HasFree == false || !Engine.Entities.TryCreate<SoleSolarLink>(out var link))
            return null;
        var part = link.Target;
        if (slots != null && !slots.TryReserveUntilDeath(part, out part.slot))
            throw new InvalidOperationException("Sole Solar attachment allocation changed during initialization.");
        part.charge = charge;
        part.Layer = body.Layer;
        part.Origin = part.Position(body);
        part.launchFacing = charge ? body.Direction : Direction.LEFT;
        part.Spawn();
        return link;
    }

    private Vector Position(SoleSolar body) =>
        slot.ApplyFractions(body.Origin.RoundToFloor() + (0, charge ? 0 : 32));

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = SoleSolar.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        bank = SoleSolar.AttachmentPalette;
        Direction = launchFacing;
        Select(charge ? 36 : 35, false);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Select(charge ? 36 : 35, false);
    }

    // The parent changes the two whole position words before the small
    // effects run. Each child retains the fractions left by its own slot.
    internal void Follow(SoleSolar body)
    {
        if (MarkedToRemove || !Alive) return;
        Origin = Position(body);
    }

    private void Select(int frame, bool submit)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        var camera = Engine.Camera.EventScroll;
        Visible = submit && X2ActorCulling.IsInsideDrawWindow(
            Origin.X.Floor(), Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
    }

    internal void Detach()
    {
        detachedAt = SimulationFrame;
        finalPoseTicks = ticks;
        ticks = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $00:D008 still runs after a lethal hit in the main bank.
        if (detachedAt is not long last || last == SimulationFrame)
        {
            // Keep the animation counter separate from the falling delay.
            int elapsed = detachedAt.HasValue ? ++finalPoseTicks : ++ticks;
            Select(charge ? 36 + ((elapsed >> 2) & 7) : 35, true);
            return;
        }
        // $07:B225 removes the charge and selects the falling stem on
        // the visit after a lethal hit. $B2A8 frees it before the last draw.
        if (charge || ++ticks == 66)
        {
            Kill();
            return;
        }

        if (ticks > 2) Origin += (0, 1);
        Select(44, true);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
