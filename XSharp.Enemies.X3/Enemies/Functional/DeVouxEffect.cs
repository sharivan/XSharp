using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 event 29. Ceiling pieces (effect 15) and manually launched impact pieces (effect 2B).</summary>
public sealed class DeVouxEffect : SpriteEffect
{
    private enum Phase { Hanging, Falling, Impact, Release }

    private EntityReference<DeVoux> owner;
    private Phase phase;
    private int pose, horizontalAcceleration, remaining;
    private bool alternate;
    private long initializedFrame;
    private Vector launch;
    private Direction facing;
    private bool flipped;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    private static DeVouxEffect Create(DeVoux body, Vector point, int index, int pose)
    {
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        var piece = Engine.Entities.Create<DeVouxEffect>().Target;
        SnesObjectSlot slot = default;
        if (slots != null && !slots.TryReserveUntilDeath(piece, out slot))
            throw new InvalidOperationException("De Voux effect slot changed during allocation.");
        piece.alternate = slots == null ? (index & 1) != 0 : ((slot.Address - 0x1818) & 32) != 0;
        piece.Origin = slot.ApplyFractions(point);
        piece.Layer = body.Layer;
        piece.SpriteSheetName = body.SpriteSheetName;
        piece.pose = pose;
        piece.facing = body.Direction;
        return piece;
    }

    internal static void Hang(DeVoux body)
    {
        // $07:EDBC and $06:C309. The setup at $02:F667 clears both initial speeds.
        ReadOnlySpan<(int X, int Y, int Acceleration, int Pose)> layout =
            [(-7, 8, 8, 5), (7, 8, -8, 5), (-10, 0, 16, 6), (10, 0, -16, 6)];
        for (int i = 0; i < layout.Length; i++)
        {
            var (x, y, acceleration, frame) = layout[i];
            var piece = Create(body, body.PixelOrigin + (x, y), i, frame);
            if (piece == null) break;
            piece.phase = Phase.Hanging;
            piece.owner = Engine.Entities.GetReferenceTo(body);
            piece.horizontalAcceleration = acceleration;
            piece.remaining = 30;
            piece.Spawn();
        }
    }

    internal static void Impact(DeVoux body)
    {
        // $07:EE2E changes only the low byte of the pixel coordinate.
        int y = body.Origin.Y.Floor();
        var point = new Vector(body.Origin.X, (y & ~255) | ((y + 22) & 255));
        for (int i = 0; i < 2; i++)
        {
            int flip = Engine.RNG.NextValue();
            // $07:EE58 is called even after a rejected allocation. The high
            // selector bit skips the usual two velocity rolls at $02:FD68.
            int vx = Sample(0x80F0);
            int vy = Sample(0x83F0);
            var piece = Create(body, point, i, 7);
            if (piece == null) continue;
            piece.phase = Phase.Impact;
            piece.launch = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
            if ((flip & 0x40) != 0) piece.facing = body.Direction.Oposite();
            piece.flipped = (flip & 0x80) != 0;
            piece.Spawn();
        }

        static int Sample(int mask)
        {
            int value = Engine.RNG.NextAccumulatorValue() & mask;
            return (value & 0x8000) == 0 ? value : unchecked((short)(value ^ 0x7FFF));
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        UpsideDown = flipped;
        CheckCollisionWithSolidSprites = KillOnOffscreen = Visible = false;
        initializedFrame = Engine.FrameCounter;
        PaletteName = SpriteSheetName;
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = launch;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (phase == Phase.Release)
        {
            Kill();
            return;
        }
        if (phase == Phase.Impact)
        {
            // $02:FD95 tests retention before motion and submits after it.
            if (!X3ProjectileSlots.InDrawWindow(Origin, 64))
            {
                Kill();
                return;
            }
            Velocity += (0, FixedSingle.FromSubpixels(32));
            Origin += Velocity;
            alternate = !alternate;
            Visible = alternate && X3ProjectileSlots.InDrawWindow(Origin);
            return;
        }

        // $02:F682 checks the owner first, then culls after the state update.
        Visible = false;
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            phase = Phase.Release;
            return;
        }
        if (phase == Phase.Hanging)
        {
            Visible = X3ProjectileSlots.InDrawWindow(Origin);
            if (body.State == DeVouxState.Shaking)
                Origin += (0, (Origin.Y.Floor() & 2) == 0 ? 2 : -2);
            else if (body.State != DeVouxState.Hanging)
                phase = Phase.Falling;
        }
        else if (--remaining == 0)
            phase = Phase.Release;
        else
        {
            Visible = (remaining & 1) == 0 && X3ProjectileSlots.InDrawWindow(Origin);
            // $02:D7C2 subtracts both signed acceleration bytes in positive-up coordinates.
            Velocity += (FixedSingle.FromSubpixels(-horizontalAcceleration), FixedSingle.FromSubpixels(64));
            Origin += Velocity;
        }
        if (!X3ProjectileSlots.InDrawWindow(Origin, 64)) phase = Phase.Release;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
