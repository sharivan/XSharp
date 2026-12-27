using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal sealed partial class TargetingScanner
{
    private int assembly, outstanding;
    internal bool ReleasePieces { get; private set; }

    private void Assemble()
    {
        switch (assembly)
        {
            case 0:
                RequestPieces(7, 4, false);
                assembly = 1;
                break;
            case 1 when outstanding == 0:
                assembly = 2;
                break;
            case 2:
                RequestPieces(3, 0, false);
                assembly = 3;
                break;
            case 3 when outstanding == 0:
                ReleasePieces = true;
                assembly = 4;
                break;
        }
    }

    private void RequestPieces(int first, int last, bool outbound)
    {
        outstanding = 0;
        ReleasePieces = false;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
        for (int index = first; index >= last; index--)
        {
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<ScannerPiece>(out var result)) break;
            var piece = result.Target;
            if (!pool.TryReserveUntilDeath(piece, out var slot))
                throw new InvalidOperationException("The checked scanner fragment slot became unavailable.");
            piece.Initialize(this, index, outbound, slot);
            piece.Spawn();
            outstanding++;
        }
    }

    internal void AcknowledgePiece() => outstanding--;
}

/// <summary>$03:C609, small object $14. Diagonal departure precedes
/// the four cardinal pieces. Admission can stop at any free-slot count.</summary>
internal sealed class ScannerPiece : Sprite
{
    private static readonly Vector[] Directions =
        [(-1, -1), (1, -1), (-1, 1), (1, 1), (0, -1), (-1, 0), (0, 1), (1, 0)];
    private EntityReference<TargetingScanner>? owner;
    private bool outbound, waiting, initialized, pendingRemoval;
    private int index, priority;
    private Vector center;
    public override int ControllerPriority => priority;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(TargetingScanner.SheetName)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = TargetingScanner.SheetName;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    internal void Initialize(TargetingScanner scanner, int number, bool leaving, SnesObjectSlot slot)
    {
        owner = Engine.Entities.GetReferenceTo(scanner);
        priority = slot.Address == 0 ? -200 : -200 + (slot.Address - 0x1518) / 48;
        center = scanner.PixelOrigin;
        index = number;
        outbound = leaving;
        Origin = slot.ApplyFractions(leaving ? center : center + 264 * Directions[number]);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = KillOnOffscreen = false;
        Velocity = Directions[index] * (outbound ? 12 : -12);
        waiting = outbound && index >= 4;
        if (CurrentAnimation != null) SetCurrentAnimationByName("Original", 12 + index);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (pendingRemoval || owner?.Target is not { Alive: true, MarkedToRemove: false } scanner)
        {
            Kill();
            return;
        }
        if (!initialized) initialized = true;
        else if (waiting)
        {
            if (scanner.ReleasePieces)
            {
                if (!outbound) pendingRemoval = true;
                waiting = false;
            }
        }
        else if (!outbound && PixelOrigin == center)
        {
            scanner.AcknowledgePiece();
            waiting = true;
        }
        else Origin += Velocity;
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (outbound && !Visible && !waiting)
        {
            scanner.AcknowledgePiece();
            pendingRemoval = true;
        }
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
