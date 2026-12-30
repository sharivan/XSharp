using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 camera impacts outlast the moving actor. Each axis
/// restarts independently. Retain the type name for existing saves.</summary>
internal sealed class CrystalImpact : Entity, ICameraShakeSource
{
    private SteppedShakeControl horizontal = new(), vertical = new();
    [XSharp.Serialization.NamedSnapshotOnly] private long horizontalRequest = -1;
    [XSharp.Serialization.NamedSnapshotOnly] private long verticalRequest = -1;

    [XSharp.Serialization.NamedSnapshotOnly] private bool halfVerticalBackground;

    public override bool InitializeInCurrentUpdate => true;
    public bool PublishesEventScroll => true;
    public bool CameraShakeActive => horizontal.Active || vertical.Active;
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);
    public Vector GetBackgroundShakeOffset(Vector foreground) => halfVerticalBackground
        ? new Vector(foreground.X, foreground.Y / 2) : foreground;

    [Precache]
    internal static void Precache() { }

    internal static void Request(bool y) => StartImpact(y, 30, 3, false);

    // $04:87F8 -> $08:DFB2. BG1 moves by two pixels, BG2 by one.
    internal static void RequestChassisLanding() => StartImpact(true, 32, 2, true);

    private static void StartImpact(bool y, byte duration, byte amplitude, bool halfBackground)
    {
        var actor = Engine.Entities.OfType<CrystalImpact>().FirstOrDefault(a => !a.MarkedToRemove);
        if (actor is null)
        {
            if (!Engine.Entities.TryCreate<CrystalImpact>(out var result)) return;
            actor = result.Target;
            actor.Spawn();
        }
        // The original consumes one tick on the impact update.
        // The new controller joins the scene after the ordinary actor
        // snapshot, while a live one can run on either side of this call.
        var axis = y ? actor.vertical : actor.horizontal;
        if (y) actor.halfVerticalBackground = halfBackground;
        axis.Begin(duration, amplitude, 1);
        axis.Advance();
        if (y) actor.verticalRequest = Engine.FrameCounter;
        else actor.horizontalRequest = Engine.FrameCounter;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (horizontalRequest != Engine.FrameCounter) horizontal.Advance();
        if (verticalRequest != Engine.FrameCounter) vertical.Advance();
        if (!CameraShakeActive) Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
