using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage $06 impact requests outlast the moving solid. Each
/// axis restarts independently at $08:DF87 or $08:DFA9.</summary>
internal sealed class CrystalImpact : Entity, ICameraShakeSource
{
    private SteppedShakeControl horizontal = new(), vertical = new();
    [XSharp.Serialization.NamedSnapshotOnly] private long horizontalRequest = -1;
    [XSharp.Serialization.NamedSnapshotOnly] private long verticalRequest = -1;

    public override bool InitializeInCurrentUpdate => true;
    public bool PublishesEventScroll => true;
    public bool CameraShakeActive => horizontal.Active || vertical.Active;
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);

    [Precache]
    internal static void Precache() { }

    internal static void Request(bool y)
    {
        var actor = Engine.Entities.OfType<CrystalImpact>().FirstOrDefault(a => !a.MarkedToRemove);
        if (actor is null)
        {
            if (!Engine.Entities.TryCreate<CrystalImpact>(out var result)) return;
            actor = result.Target;
            actor.Spawn();
        }
        // $08:DF87 / $08:DFA9 precede $00:E104 on the same visit.
        // The new controller joins the scene after the ordinary actor
        // snapshot, while a live one can run on either side of this call.
        var axis = y ? actor.vertical : actor.horizontal;
        axis.Begin(30, 3, 1);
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
