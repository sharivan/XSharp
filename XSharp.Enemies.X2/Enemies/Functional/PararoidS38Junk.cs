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
    [XSharp.Serialization.NamedSnapshotOnly] private bool runsBeforeBody;
    [XSharp.Serialization.NamedSnapshotOnly] private bool skippedFirstVisit;
    [XSharp.Serialization.NamedSnapshotOnly] private byte fragmentIndex;
    [XSharp.Serialization.NamedSnapshotOnly] private byte fragmentDelay;
    [XSharp.Serialization.NamedSnapshotOnly] private byte landingFragments;

    internal void Initialize(PararoidS38 body, Vector placement, bool rebuilding = false)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        runsBeforeBody = X2ActorDispatcher.PararoidSlots(Engine, body)?.ReservePararoidChassis(body, this) == true;
        Motion = new(rebuilding ? placement : placement.RoundToFloor() + body.ChassisOffset,
            rebuilding ? body.Direction : Direction.LEFT);
        Origin = Motion.Origin;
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

    internal bool RunsBeforeBody => runsBeforeBody;

    private PararoidS38Components? EnsureComponents(out X2ActorDispatcher? slots)
    {
        slots = null;
        var components = Engine.Entities.OfType<PararoidS38Components>()
            .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Chassis.Target == this);
        if (components == null && Engine.Entities.Count <= Consts.MAX_ENTITIES - 3)
        {
            slots = X2ActorDispatcher.PararoidSlots(Engine, this);
            if (slots is { PararoidCapacity: < 7 })
                return null;
            components = Engine.Entities.Create<PararoidS38Components>().Target;
            components.Initialize(this, Motion.Origin);
            components.Spawn();
            // $04:84AE and $04:84C9 are optional allocations, in that order.
            int covers = slots == null ? 2 : System.Math.Min(2, slots.PararoidCapacity - 7);
            for (int i = 0; i < covers && Engine.Entities.Count < Consts.MAX_ENTITIES; i++)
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
        // $00:D1C1 never revisits an earlier slot within this pass.
        if (runsBeforeBody && !Alive)
        {
            skippedFirstVisit = true;
            return;
        }
        skippedFirstVisit = false;
        var components = EnsureComponents(out var slots);
        components?.Advance(Motion.Origin, Motion.Facing, (byte)Motion.Pose);
        if (components != null)
            slots?.ReservePararoidParts(this, components);
        OpenCovers(opening: false);
    }

    // $04:8BD6..8C0F arms the sequence on the first active visit.
    // On the final visit the upper guard can still emit both effects.
    private void EmitFloorEffects(X2ActorDispatcher dispatcher, int state, int pose, Vector upper)
    {
        int y = Engine.Camera.EventScroll.Y.Floor() + 192;
        if (state == 0)
            fragmentDelay = 1;
        else if (state is 2 or 4 && (dispatcher.CurrentLogicCounter & 1) == 0)
        {
            Vector origin = (upper.X.Floor(), y);
            dispatcher.SpawnPararoidDust(origin);
            ReadOnlySpan<byte> delays = [28, 16, 7, 5, 3, 3, 5, 7, 16];
            if (fragmentIndex < delays.Length && --fragmentDelay == 0)
            {
                fragmentDelay = delays[fragmentIndex];
                if (dispatcher.SpawnPararoidDebris(origin))
                    fragmentIndex++;
            }
        }
        if (landingFragments != 0)
        {
            for (int i = 0; i < landingFragments; i++)
                dispatcher.SpawnPararoidDebris((Motion.Origin.X.Floor(), y));
            landingFragments = 0;
        }
        // $04:904D runs on the next feet visit after selecting pose 0A.
        if (pose != 10 && Motion.Pose == 10)
            landingFragments = Motion.NativeAction == 6 ? (byte)5 : (byte)3;
    }

    internal void Advance(PararoidS38 body, bool presentAssembledBody)
    {
        if (skippedFirstVisit)
        {
            PresentParked();
            return;
        }
        var components = EnsureComponents(out var slots);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        var previousOrigin = Motion.Origin;
        var previousFacing = Motion.Facing;
        bool previouslyFighting = Motion.Fighting;
        int state = Motion.NativeState, pose = Motion.Pose;
        int playerX = Engine.Player?.PixelOrigin.X.Floor() ?? Motion.Origin.X.Floor();
        byte cue = Motion.Advance(playerX, Engine.Camera.Top.Floor(), dispatcher.CurrentLogicCounter,
            Engine.RNG.NextValue, CollisionAt, () => dispatcher.SpawnPararoidScrap(Motion.Origin, Motion.Facing));
        Origin = Motion.Origin;
        if (cue == 0x32) // $04:87F8 requests a vertical impact on touchdown.
            CrystalImpact.RequestChassisLanding();
        if (cue != 0)
            body.PlayJunkCue(cue);
        // A reused lower slot moves the chassis before the parasite.
        // Its armor and either guard can straddle the parent's address.
        bool scanParent = runsBeforeBody && presentAssembledBody && body.Arena is { CombatReady: true }
            && body.Armor is { Detached: false, Alive: true } shell && shell.Health > 0;
        if (!Motion.Retired && components != null)
            components.Advance(Motion.Origin, Motion.Facing, (byte) Motion.Pose, dispatcher.CurrentLogicCounter,
                scanParent ? dispatcher : null);
        else if (scanParent)
            body.ScanProtectedBody();
        if (components != null)
            slots?.ReservePararoidParts(this, components);
        if (components != null && !Motion.Dismantling)
            EmitFloorEffects(dispatcher, state, pose, previousOrigin);
        OpenCovers(opening: true);
        if (!presentAssembledBody)
            return;

        // $01:C6C3 samples the position available when the parent runs.
        // Combat also writes back integer coordinates from the later slot.
        bool writesBack = (runsBeforeBody || previouslyFighting) && !Motion.Dismantling;
        body.Origin = (writesBack ? Motion.Origin : previousOrigin).RoundToFloor() +
            (body.Origin - body.PixelOrigin);
        body.Velocity = Motion.Dismantling ? Vector.NULL_VECTOR : Motion.Velocity;
        body.Direction = runsBeforeBody ? Motion.Facing : previousFacing;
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
