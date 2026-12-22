using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Separate save-state owner for the native position ring and decorative pieces.</summary>
internal sealed class PararoidS38Components : Entity
{
    private static readonly byte[] LimbSubtypes = [6, 8];
    internal EntityReference<PararoidS38Junk> Chassis { get; private set; } = null!;
    private Vector[] history = new Vector[4];
    private int cursor;
    private byte previousPose = 2;
    private EntityReference<PararoidS38Part>[] pieces = [];

    internal void Initialize(PararoidS38Junk chassis, Vector origin)
    {
        Chassis = Engine.Entities.GetReferenceTo(chassis);
        Array.Fill(history, origin.RoundToFloor());
        pieces = new byte[] { 2, 4 }.Select(subtype =>
        {
            var part = Engine.Entities.Create<PararoidS38Part>().Target;
            part.Components = Engine.Entities.GetReferenceTo(this);
            part.Motion = new(subtype, origin.RoundToFloor());
            part.Spawn();
            return Engine.Entities.GetReferenceTo(part);
        }).ToArray();
    }

    internal void Advance(Vector origin, Direction facing, byte pose)
    {
        if (Chassis?.Target?.Body?.Target is not { MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        cursor = (cursor + 1) & 3;
        history[cursor] = origin.RoundToFloor();
        foreach (var reference in pieces)
        {
            if (reference?.Target is not { MarkedToRemove: false } part)
                continue;
            part.Motion.Advance(history[(cursor + 3) & 3], pose, pose != previousPose);
            part.Direction = facing;
            part.Sync();
        }
        bool active = body.Armor is not { } receiver || receiver.Health > 0;
        foreach (byte subtype in LimbSubtypes)
        {
            var limb = Engine.Entities.OfType<PararoidS38Limb>()
                .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Components.Target == this && actor.Motion.Subtype == subtype);
            if (limb == null && Engine.Entities.Count < Consts.MAX_ENTITIES)
            {
                limb = Engine.Entities.Create<PararoidS38Limb>().Target;
                limb.Components = Engine.Entities.GetReferenceTo(this);
                limb.Motion = new(subtype, origin.RoundToFloor());
                limb.Spawn();
            }
            if (limb != null)
            {
                limb.Motion.Advance(history[(cursor + 2) & 3], pose, pose != previousPose);
                limb.Direction = facing;
                limb.SetContactEnabled(active);
                limb.Sync();
            }
        }
        previousPose = pose;
        var center = Engine.Entities.OfType<PararoidS38CenterVisual>()
            .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Components.Target == this);
        if (center == null && Engine.Entities.Count < Consts.MAX_ENTITIES)
        {
            center = Engine.Entities.Create<PararoidS38CenterVisual>().Target;
            center.Initialize(this, origin);
            center.Spawn();
        }
        center?.Advance(origin, facing, pose, active);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Chassis?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    protected override void OnDeath()
    {
        foreach (var piece in pieces)
            piece?.Target?.Kill();
        foreach (var limb in Engine.Entities.OfType<PararoidS38Limb>()
            .Where(actor => actor.Components.Target == this).ToArray())
            limb.Kill();
        foreach (var center in Engine.Entities.OfType<PararoidS38CenterVisual>()
            .Where(actor => actor.Components.Target == this).ToArray())
            center.Kill();
        base.OnDeath();
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
