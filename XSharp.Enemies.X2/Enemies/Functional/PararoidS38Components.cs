using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Drop = XSharp.Enemies.X2.PararoidS38JunkMotion.Drop;

namespace XSharp.Enemies.X2;

/// <summary>Separate save-state owner for the native position ring and decorative pieces.</summary>
internal sealed class PararoidS38Components : Entity
{
    private static readonly byte[] LimbSubtypes = [0, 6, 8, 10];

    // $04:83CE..84AD allocates these slots in a single pass. $14/04
    // occupies the center between the two arm pairs. Its tag here matches
    // the distinct center tag used by PararoidS38ComponentMotion.
    internal static int? SubmissionIndex(byte? subtype) => subtype switch
    {
        0 => 0,
        2 => 1,
        6 => 2,
        0x84 => 3,
        4 => 4,
        8 => 5,
        10 => 6,
        _ => null
    };
    internal EntityReference<PararoidS38Junk> Chassis { get; private set; } = null!;
    private Vector[] history = new Vector[4];
    private int cursor;
    [XSharp.Serialization.NamedSnapshotOnly] private int released;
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

    private bool Dropping(byte subtype) => (released & (1 << subtype)) != 0;

    private void RequestDrop(Drop request)
    {
        if (request == Drop.None) return;
        bool Present(byte subtype) => Engine.Entities.OfType<PararoidS38Limb>().Any(limb =>
            !limb.MarkedToRemove && limb.Components.Target == this && limb.Motion.Subtype == subtype);
        // $04:886D leaves the inner pair attached until the outer pair
        // has vacated its slots. Scripted requests have no fallback.
        if ((request is Drop.Sides or Drop.TrySides) && !Present(6) &&
            pieces[0]?.Target is { MarkedToRemove: false })
            released |= (1 << 2) | (1 << 4);
        else if ((request is Drop.Arms or Drop.TrySides or Drop.TryArms) && Present(6))
            released |= (1 << 6) | (1 << 8);
        else if ((request is Drop.Guard or Drop.TrySides or Drop.TryArms) && Present(0))
            released |= 1;
    }

    private static void Fall(Sprite actor, PararoidS38ComponentMotion motion, byte tick)
    {
        if (!motion.AdvanceFall(Engine.Camera.EventScroll, tick, out bool visible))
            actor.Kill();
        actor.Visible = visible;
        actor.Velocity = (0, motion.FallSpeed);
    }

    internal void Advance(Vector origin, Direction facing, byte pose, byte tick = 0) =>
        Advance(origin, facing, pose, tick, null);

    internal void Advance(Vector origin, Direction facing, byte pose, byte tick, X2ActorDispatcher? pendingParent)
    {
        if (Chassis?.Target?.Body?.Target is not { MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        var chassis = Chassis.Target.Motion;
        RequestDrop(chassis.RequestedDrop);
        // $04:84EF writes the ring on combat visits. Once its parent
        // changes lifecycle, the remaining parts sample the last entry.
        if (!chassis.Dismantling || chassis.ReleaseAge == 0)
        {
            cursor = (cursor + 1) & 3;
            history[cursor] = origin.RoundToFloor();
        }
        foreach (var reference in pieces)
        {
            if (reference?.Target is not { MarkedToRemove: false } part)
                continue;
            if (Dropping(part.Motion.Subtype))
                Fall(part, part.Motion, tick);
            else
                part.Motion.Advance(history[(cursor + 3) & 3], pose, pose != previousPose);
            part.Direction = facing;
            part.Sync();
            if (!Dropping(part.Motion.Subtype))
                part.Visible = PararoidS38.RequestsDraw(part.Origin);
        }
        var receiver = body.Armor;
        bool active = receiver == null || receiver.Health > 0;
        PararoidS38Limb? upper = null, feet = null;
        foreach (byte subtype in LimbSubtypes)
        {
            var limb = Engine.Entities.OfType<PararoidS38Limb>()
                .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Components.Target == this && actor.Motion.Subtype == subtype);
            bool falling = Dropping(subtype);
            if (limb == null && !falling && Engine.Entities.Count < Consts.MAX_ENTITIES)
            {
                limb = Engine.Entities.Create<PararoidS38Limb>().Target;
                limb.Components = Engine.Entities.GetReferenceTo(this);
                limb.Motion = new(subtype, origin.RoundToFloor());
                limb.Spawn();
            }
            if (limb != null)
            {
                // The upper guard samples the preceding entry, the two
                // contact arms use the older pair and the feet use +$05/08.
                int delay = subtype == 0 ? 1 : 2;
                if (falling)
                    Fall(limb, limb.Motion, tick);
                else if (subtype == 10 && chassis.LoweringFeet)
                    limb.Motion.LowerFeet(origin);
                else
                    limb.Motion.Advance(subtype == 10 ? origin : history[(cursor - delay) & 3], pose, pose != previousPose);
                limb.Direction = facing;
                // $08:D752 and $08:D79A both read +$0E from the previous
                // submission before $00:D859 updates it for this visit.
                limb.SetContactEnabled(active && !falling && limb.Visible);
                if (subtype == 0) upper = limb;
                if (subtype == 10) feet = limb;
                limb.Sync();
                if (!falling)
                    limb.Visible = PararoidS38.RequestsDraw(limb.Origin);
            }
        }
        var center = Engine.Entities.OfType<PararoidS38CenterVisual>()
            .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Components.Target == this);
        // $00:D1C1 visits ascending slots. The seven children were
        // allocated in order, but a recycled chassis can leave the body
        // between them. The armor uses the center visual's slot.
        int bodyPriority = pendingParent?.LinkedEnemyPriority(body) ?? 0;
        void ScanParentBefore(Sprite? part)
        {
            if (pendingParent == null || part == null || pendingParent.LinkedEnemyPriority(part) < bodyPriority)
                return;
            body.ScanProtectedBody();
            pendingParent = null;
        }

        ScanParentBefore(upper);
        PararoidS38.ScanAssemblyWeapon(upper);
        ScanParentBefore(center);
        if (active && receiver is { Detached: false })
        {
            receiver.Origin = origin;
            receiver.Direction = facing;
            if (center is { Visible: true })
                PararoidS38.ScanAssemblyWeapon(receiver);
        }
        ScanParentBefore(feet);
        PararoidS38.ScanAssemblyWeapon(feet);
        if (pendingParent != null)
            body.ScanProtectedBody();
        previousPose = pose;
        if (center == null && Engine.Entities.Count < Consts.MAX_ENTITIES)
        {
            center = Engine.Entities.Create<PararoidS38CenterVisual>().Target;
            center.Initialize(this, origin);
            center.Spawn();
        }
        // +$39 blocks contact. The center still follows and draws until
        // the chassis header clears, long after the free body takes over.
        // The collider and the drawing share slot $14/04 on the SNES.
        // Only this sheet uses row 0 for the hit, never the arms or plates.
        center?.Advance(origin, facing, pose, receiver?.PaletteName == "flashingPalette");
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
