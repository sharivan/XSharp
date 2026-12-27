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
        (y ? actor.vertical : actor.horizontal).Begin(30, 3, 1);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        horizontal.Advance();
        vertical.Advance();
        if (!CameraShakeActive) Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
