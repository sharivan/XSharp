using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

/// <summary>$02:A82B and $02:A832. Both allocations are independent
/// and precede movement. The late pass first initializes the script,
/// then tracks integer displacement on subsequent visits.</summary>
public sealed class RideChaserTrail : Sprite, IMovieActorState, IX2CameraSlotExpiry, IX2ObjectLayout
{
    // Native OBJ group $22. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces03 =
    [
        new(-30, 3, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces04 =
    [
        new(-32, 1, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces05 =
    [
        new(-34, 0, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces25 =
    [
        new(-41, -6, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces26 =
    [
        new(-49, 11, 8), new(-49, -13, 8), new(-49, -5, 8), new(-49, 3, 8), new(-41, 2, 16), new(-41, -13, 16)
    ];

    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces => CurrentAnimation.CurrentFrame switch
    {
        0 => Pieces03,
        1 => Pieces04,
        2 => Pieces05,
        3 => Pieces25,
        4 => Pieces26,
        _ => default
    };

    private SnesObjectSlot slot;
    private EntityReference<Sprite> owner;
    private Vector previous;
    private Direction facing;
    private bool boost;
    private int age;
    protected override byte? OriginalObjectQueue => 0;
    protected override int? ObjectSubmissionIndex => slot.Address == 0 ? null : slot.Address;
    public override byte? OriginalObjectPalette => 7;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = 0x10, facingRight = facing == Direction.RIGHT,
        ownedSlots = slot.Address == 0 ? null : new[] { slot.Address },
        controller = new { action = 0x14, subtype = boost ? 0x1F : 0x20, age }
    };
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    private ReadOnlySpan<byte> Poses => boost ? [3, 3, 4, 4, 3, 3, 4, 4, 4] : [0, 0, 1, 1, 2, 2, 2];
    bool IX2CameraSlotExpiry.ExpiresOnNextVisit => age >= Poses.Length;

    public static void Request(RideChaser source, bool alternate) => Request(source, alternate, 0x0CC8);

    public static void Request(Sprite source, bool alternate, ushort ownerAddress)
    {
        if ((ILogicClockSource.GetTick(source) & 7) != 0 || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<RideChaserTrail>(out var reference)) return;
        var effect = reference.Target;
        if (!pool.TryReserveUntilDeath(effect, out effect.slot))
            throw new InvalidOperationException("The checked Ride Chaser trail slot became unavailable.");
        // $02:A832 stores the vehicle link in +$0C. Release keeps this
        // word, which $01:F068 reads again if debris reuses the record.
        if (effect.slot.Address != 0)
            pool.Pool.WriteRetainedWord(effect.Index, 0x0C, ownerAddress);
        effect.owner = Engine.Entities.GetReferenceTo(source);
        effect.boost = alternate;
        effect.facing = source.Direction;
        effect.Origin = effect.slot.ApplyFractions(source.Origin);
        effect.Spawn();
    }

    public static void PrecacheVisuals(BaseEngine engine) => RideChaserVisuals.Precache(engine);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        if (Engine.GetSpriteSheetByName(RideChaserVisuals.Sheet)?.GetFrameSequence("Trail") == null) return;
        SpriteSheetName = PaletteName = RideChaserVisuals.Sheet;
        SetAnimationNames("Trail");
        InitialAnimationName = "Trail";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = facing;
        // The late pass initializes newly admitted effects without a
        // DoFrame. Save the hull position after this tick's movement.
        previous = owner?.Target?.PixelOrigin ?? PixelOrigin;
        age = 1;
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites || Engine.Paused) return;
        if (owner?.Target is { } body)
        {
            Origin += body.PixelOrigin - previous;
            previous = body.PixelOrigin;
        }
        age++;
        // The script's final flagged entry is displayed for one visit.
        // $03:EC15 releases on entry to the following visit.
        var poses = Poses;
        if (age > poses.Length)
        {
            Kill();
            return;
        }
        if (CurrentAnimation == null) return;
        SetCurrentAnimationByName("Trail", poses[age - 1]);
        Visible = RideChaser.InsideDrawWindow(this);
    }
}
