using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Linked chassis state, separate from the damageable Pararoid body and its save layout.</summary>
internal sealed class PararoidS38Junk : Entity
{
    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    internal PararoidS38JunkMotion Motion { get; private set; } = null!;
    private readonly NativeSpriteAnimation animation = new();
    private int previousPose = 2;

    internal void Initialize(PararoidS38 body, Vector placement, bool rebuilding = false)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(rebuilding ? placement : placement.RoundToFloor() + body.ChassisOffset,
            rebuilding ? body.Direction : Direction.LEFT);
        var scripts = PararoidS38.Data.Art.OriginalAnimation;
        animation.Set(scripts.Table, 0x1B, scripts.Read);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    private PararoidS38Components? EnsureComponents()
    {
        var components = Engine.Entities.OfType<PararoidS38Components>()
            .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Chassis.Target == this);
        if (components == null && Engine.Entities.Count <= Consts.MAX_ENTITIES - 3)
        {
            components = Engine.Entities.Create<PararoidS38Components>().Target;
            components.Initialize(this, Motion.Origin);
            components.Spawn();
            // $04:84AE and $04:84C9 are optional allocations, in that order.
            for (int i = 0; i < 2 && Engine.Entities.Count < Consts.MAX_ENTITIES; i++)
            {
                var cover = Engine.Entities.Create<PararoidS38Panel>().Target;
                cover.Initialize(this, latch: i == 1);
                cover.Spawn();
            }
        }
        return components;
    }

    private void OpenCovers(bool opening)
    {
        foreach (var cover in Engine.Entities.OfType<PararoidS38Panel>()
            .Where(actor => !actor.MarkedToRemove && actor.Chassis.Target == this))
            cover.Advance(opening);
    }

    internal void PresentParked()
    {
        EnsureComponents()?.Advance(Motion.Origin, Motion.Facing, (byte)Motion.Pose);
        OpenCovers(opening: false);
    }

    internal void Advance(PararoidS38 body, bool presentAssembledBody)
    {
        var components = EnsureComponents();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        var previousOrigin = Motion.Origin;
        var previousFacing = Motion.Facing;
        bool previouslyFighting = Motion.Fighting;
        int playerX = Engine.Player?.PixelOrigin.X.Floor() ?? Motion.Origin.X.Floor();
        byte cue = Motion.Advance(playerX, Engine.Camera.Top.Floor(), dispatcher.CurrentLogicCounter,
            Engine.RNG.NextValue, CollisionAt, () => dispatcher.SpawnPararoidScrap(Motion.Origin, Motion.Facing));
        if (cue != 0)
            body.PlayJunkCue(cue);
        if (!Motion.Retired)
            components?.Advance(Motion.Origin, Motion.Facing, (byte) Motion.Pose, dispatcher.CurrentLogicCounter);
        OpenCovers(opening: true);
        if (!presentAssembledBody)
            return;

        // During emergence and descent the parent samples the chassis
        // before its slot runs. Only the combat pass writes back new X/Y.
        bool writesBack = previouslyFighting && !Motion.Dismantling;
        body.Origin = (writesBack ? Motion.Origin : previousOrigin).RoundToFloor() +
            (body.Origin - body.PixelOrigin);
        body.Velocity = Motion.Dismantling ? Vector.NULL_VECTOR : Motion.Velocity;
        // The parasite ran before the chassis. All seven parts use the
        // new direction this visit, the parasite samples it on the next.
        body.Direction = previousFacing;
        body.Visible = PararoidS38.RequestsDraw(body.Origin);
        UpdateBodyPose(body);
    }

    protected override void OnDeath()
    {
        // Detachment can run after the component pass. Retire the assembly
        // before the factory invalidates the chassis reference at frame end.
        foreach (var components in Engine.Entities.OfType<PararoidS38Components>()
            .Where(actor => actor.Chassis?.Target == this).ToArray())
            components.Kill();
        foreach (var cover in Engine.Entities.OfType<PararoidS38Panel>()
            .Where(actor => actor.Chassis?.Target == this).ToArray())
            cover.Kill();
        base.OnDeath();
    }

    private void UpdateBodyPose(PararoidS38 body)
    {
        var scripts = PararoidS38.Data.Art.OriginalAnimation;
        if (previousPose != Motion.Pose)
        {
            previousPose = Motion.Pose;
            int selector = previousPose switch
            {
                2 => 0x1B,
                4 => 0x1D,
                6 => 0x1E,
                10 => 0x1F,
                _ => 0
            };
            if (selector != 0)
                animation.Set(scripts.Table, selector, scripts.Read);
        }
        animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
        body.SetCurrentAnimationByName("Original", animation.Frame);
    }

    private static CollisionData CollisionAt(Vector point)
    {
        return Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;
    }
}
