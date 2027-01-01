using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Small effect $10, stationary $00 or rising $10. Group $17 selector zero at $3F:A98E.</summary>
public sealed class X3MovementTrail : SpriteEffect, IX3TaskActor
{
    private int age;
    private bool stationary;
    private int riseSpeed;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool advanceOnSpawn;
    [XSharp.Serialization.NamedSnapshotOnly]
    private ushort submissionSlot;
    // $04:F795. A rising Head Gunner puff joins selector two during
    // allocation, before its first visit in the late effect walk.
    protected override byte? OriginalObjectQueue => advanceOnSpawn ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(submissionSlot);
    X3TaskActor IX3TaskActor.Visit => new(0x10, (byte)(advanceOnSpawn ? 16 : 0), age);
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { } // SpriteEffect prepares the common sheet.

    internal static bool Emit(Sprite source, int offsetX, int offsetY, bool stationary = false, int riseSpeed = 192)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return false;
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3MovementTrail>(out var reference)) return false;
        var trail = reference.Target;
        trail.advanceOnSpawn = pool != null && !stationary && source is HeadGunnerShot &&
            Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X3;
        var origin = source.Origin.RoundToFloor() + (offsetX, offsetY);
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(trail, out var slot))
                throw new InvalidOperationException("Movement trail slot allocation changed.");
            if (trail.advanceOnSpawn) trail.submissionSlot = slot.Address;
            origin = slot.ApplyFractions(origin);
        }
        trail.stationary = stationary;
        trail.riseSpeed = riseSpeed;
        trail.Layer = source.Layer;
        trail.Origin = origin;
        trail.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Effects";
        SetAnimationNames("WallSlideEffect");
        InitialAnimationName = "WallSlideEffect";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        MirrorAnimationFromDirection = false;
        Velocity = stationary ? Vector.NULL_VECTOR : (0, FixedSingle.FromSubpixels(-riseSpeed));
        age = 0;
        Animating = Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceTrail();
    }

    protected override void OnPostThink()
    {
        // $04:F72E creates rising exhaust before the effect dispatcher.
        // A late spawn joins after the host's camera controller loop. It
        // still gets its first move here unless OnThink already ran.
        if (advanceOnSpawn && age == 0 && Alive && !MarkedToRemove && !Engine.Paused)
            AdvanceTrail();
        base.OnPostThink();
    }

    private void AdvanceTrail()
    {
        // $02:F2CE and $02:F35B read the previous end marker before advancing.
        if (age == 24)
        {
            Kill();
            return;
        }
        age++;
        Origin += Velocity;
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor(), y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = x >= -32 && x < camera.Width.Floor() + 32 && y >= -32 && y < camera.Height.Floor() + 32;

        // The six common frames are stored mirrored and repeated for wall sliding.
        // Undo that orientation and align the asymmetric art to the $17 hotspots.
        var animation = CurrentAnimation;
        animation.Mirrored = true;
        animation.CurrentFrame = age switch
        {
            < 6 => 0, < 11 => 4, < 16 => 9, < 19 => 14, < 22 => 17, _ => 20
        };
        animation.Offset = animation.CurrentFrame switch
        {
            4 => new Vector(0, 0.5),
            9 => new Vector(-0.5, 0.5),
            20 => new Vector(0, -4),
            _ => Vector.NULL_VECTOR
        };
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
