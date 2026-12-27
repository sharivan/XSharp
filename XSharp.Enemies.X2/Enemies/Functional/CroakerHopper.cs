using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Host-supplied scene control for the X2 weather-dependent placement.</summary>
public enum CroakerHopperCondition
{
    Active, Retreat, FireOnly, Suppressed
}

internal enum CroakerHopperAction
{
    Allocate, Decide, Rest, Toss, Hop, Volley, DoubleHop, Retreat
}

/// <summary>X2 event 17. The linked actor has its own life, collision and flight.</summary>
public sealed class CroakerHopper : ContentEnemy
{
    private enum Step
    {
        Enter, Resting, WaitingForMarker, Windup, Airborne, Landing,
        WaitForDescent, WaitForReturn, Release, Recover, Retreating
    }

    // The native volley owns projectile 05. No generic EnemyShot is configured.
    public static EnemyDefinition Data { get; } = new(typeof(CroakerHopper),
        new(EnemyMotion.Hop, EnemyAttack.None, Health: 12, Damage: 3, Speed: 1.5, JumpSpeed: 3, ShotSpeed: 2),
        nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, Mobile = (source & 255) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public override int ControllerPriority => SlotPriority(this);

    // $00:DAE5 assigns the first available enemy slot. After an earlier
    // placement returns, managed indices can run opposite to bank order.
    // Read the live reservation so slot reuse and restored games agree.
    internal static int SlotPriority(Sprite actor)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X2)
            return 0;

        foreach (var entity in Engine.Entities)
        {
            if (entity is not X2ActorDispatcher { Alive: true, MarkedToRemove: false } dispatcher)
                continue;
            int priority = dispatcher.LinkedEnemyPriority(actor);
            if (priority != 0)
                return priority;
        }
        return 0;
    }

    [XSharp.Serialization.NamedSnapshotOnly] private bool cameraOwner;
    [XSharp.Serialization.NamedSnapshotOnly] private bool cameraExitPending;
    internal bool UsesCameraDispatch => cameraOwner;
    protected override bool AutomaticallyRetireOffscreen => !cameraOwner;
    public bool Mobile { get; set; } = true;
    private bool hasConditionOverride;
    private CroakerHopperCondition conditionOverride;

    // $07:A65E checks admission. $07:A745 samples again only on a decision,
    // so a weather change does not interrupt a volley already in progress.
    public CroakerHopperCondition Condition
    {
        get => hasConditionOverride ? conditionOverride : IX2WeatherSource.Read(this) switch
        {
            0 => CroakerHopperCondition.Retreat,
            1 => CroakerHopperCondition.FireOnly,
            2 => CroakerHopperCondition.Suppressed,
            _ => CroakerHopperCondition.Active
        };
        set
        {
            conditionOverride = value;
            hasConditionOverride = true;
        }
    }
    internal CroakerHopperAction Action { get; private set; }
    internal CroakerHopperPose Pose { get; private set; } = new();

    private EntityReference<CroakerHopperCompanion>? linked;
    internal CroakerHopperCompanion? Companion => linked?.Target is { MarkedToRemove: false } child ? child : null;
    private Step step;
    private int age, homeX, remaining, hops;
    private bool alternateChoices, combined;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<CroakerHopperCompanion>();
        Engine.PrecacheEntityAssets<CroakerHopperProjectile>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        cameraOwner = ControllerPriority != 0;
        cameraExitPending = false;
        age = remaining = hops = 0;
        alternateChoices = combined = false;
        linked = null;
        homeX = Origin.X.Floor();
        CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        Pose = new();
        Pose.Set(0);
        ChangeAction(CroakerHopperAction.Allocate);
        ShowPose();
    }

    private void ShowPose()
    {
        SetCurrentAnimationByName("Original", Pose.Frame);
        Animating = false;
    }

    private void ChangeAction(CroakerHopperAction action)
    {
        Action = action;
        step = Step.Enter;
    }

    protected override void UpdateController()
    {
        age++;
        if (cameraOwner)
        {
            // $07:A65E..A6A6 initializes and returns. Action zero is a
            // later visit, and a full companion bank retries that action.
            if (age == 1)
            {
                if (Condition == CroakerHopperCondition.Suppressed)
                    RetireForProximity();
                return;
            }
            if (cameraExitPending)
            {
                // $07:AB32..AB3F releases the child before rearming the row.
                RetireForProximity();
                return;
            }
            // $07:A6A7 tests the previous camera before advancing AI or pose.
            if (KillOnOffscreen && X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
            {
                CheckTouchingEntities = Visible = false;
                cameraExitPending = true;
                return;
            }
        }
        Vector target = Engine.Player?.PixelOrigin ?? PixelOrigin;
        switch (Action)
        {
            case CroakerHopperAction.Allocate:
                if (!cameraOwner && Condition == CroakerHopperCondition.Suppressed)
                {
                    Kill();
                    return;
                }
                AllocateCompanion();
                break;
            case CroakerHopperAction.Decide:
                Decide(target);
                break;
            case CroakerHopperAction.Rest:
                Rest();
                break;
            case CroakerHopperAction.Toss:
                Toss(target);
                break;
            case CroakerHopperAction.Hop:
            case CroakerHopperAction.DoubleHop:
                Hop(target);
                break;
            case CroakerHopperAction.Volley:
                Volley(target);
                break;
            case CroakerHopperAction.Retreat:
                if (step == Step.Enter)
                {
                    combined = Companion != null;
                    Pose.Set(combined ? 12 : 11);
                    remaining = 180;
                    step = Step.Retreating;
                }
                else if (--remaining == 0)
                {
                    ReleaseCompanion();
                    Kill();
                    return;
                }
                else if (Engine.CurrentGame == OriginalGame.X2 && (ILogicClockSource.GetTick(this) & 7) == 0)
                {
                    // $07:AB20..AB2F skips both the entry and terminal visit.
                    IX2DustEmitter.RequestRisingDust(this);
                }
                break;
        }
        Pose.Advance();
        ShowPose();
        // Event 18 reads the owner's flags after the event 17 animation tick.
        Companion?.Follow(this);
    }

    private void AllocateCompanion()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var dispatcher = Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault(d => d.Alive);
        if (dispatcher is { HasFreeEnemySlot: false })
            return;
        linked = Engine.Entities.Create<CroakerHopperCompanion>(new { Origin });
        var child = linked.Target;
        if (dispatcher != null && !dispatcher.AllocateLinkedEnemy(child, out _))
            throw new InvalidOperationException("Croaker Hopper companion allocation changed during spawn.");
        child.Initialize(this, dispatcher != null);
        child.Spawn();
        ChangeAction(CroakerHopperAction.Decide);
    }

    // $07:A745. Placement zero bypasses the scene and proximity choices.
    private void Decide(Vector target)
    {
        var condition = Condition;
        if (!Mobile || condition == CroakerHopperCondition.FireOnly)
            ChangeAction(CroakerHopperAction.Volley);
        else if (condition == CroakerHopperCondition.Retreat)
            ChangeAction(CroakerHopperAction.Retreat);
        else if (Distance(Origin.X, target.X) < 64 && Distance(Origin.Y, target.Y) < 48)
            ChangeAction(Distance(Origin.X, homeX) >= 128 ? CroakerHopperAction.Hop : CroakerHopperAction.DoubleHop);
        else
        {
            // $06:C4BB/C4CB. A rest removes itself from the next draw.
            ushort previous;
            do
            {
                previous = Engine.RNG.Value;
                int index = (Engine.RNG.NextValue() >> 4) & 15;
                var choice = index < (alternateChoices ? 0 : 5) ? CroakerHopperAction.Rest
                    : index < (alternateChoices ? 4 : 8) ? CroakerHopperAction.Toss
                    : index < (alternateChoices ? 12 : 13) ? CroakerHopperAction.Hop
                    : CroakerHopperAction.Volley;
                if (Companion != null || choice is CroakerHopperAction.Hop or CroakerHopperAction.Volley)
                {
                    ChangeAction(choice);
                    break;
                }
                // A fixed-point host RNG seed must not hang a frame after companion loss.
            } while (Engine.RNG.Value != previous);
        }
    }

    private static int Distance(FixedSingle a, FixedSingle b) =>
        System.Math.Abs((int) unchecked((short) (a.Floor() - b.Floor())));

    private void Face(Vector target) => Direction = target.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;

    private void Rest()
    {
        if (step == Step.Enter)
        {
            combined = Companion != null;
            Companion?.Mount(this, hidden: true);
            remaining = (Engine.RNG.NextValue() & 3) + 1;
            Pose.Set(0);
            step = Step.Resting;
        }
        else if (Pose.End)
        {
            if (--remaining != 0)
                Pose.Set(0);
            else
            {
                alternateChoices = true;
                ChangeAction(CroakerHopperAction.Decide);
            }
        }
    }

    private void Toss(Vector target)
    {
        var child = Companion;
        if (child == null)
        {
            ChangeAction(CroakerHopperAction.Decide);
            return;
        }
        if (step == Step.Enter)
        {
            combined = false;
            Face(target);
            child.PrepareFlight(this, diagonal: false);
            Pose.Set(4);
            step = Step.WaitForDescent;
        }
        else if (step == Step.WaitForDescent && child.Descending)
        {
            Pose.Set(5);
            step = Step.WaitForReturn;
        }
        else if (step == Step.WaitForReturn && child.Returned)
        {
            combined = true;
            step = Step.Recover;
        }
        else if (step == Step.Recover && Pose.End)
            FinishAction();
    }

    private void Hop(Vector target)
    {
        bool twice = Action == CroakerHopperAction.DoubleHop;
        switch (step)
        {
            case Step.Enter:
                Face(target);
                if (twice)
                {
                    combined = false;
                    Companion?.PrepareFlight(this, diagonal: true);
                    Pose.Set(4);
                    remaining = 4;
                    hops = 2;
                    step = Step.Windup;
                }
                else
                {
                    combined = Companion != null;
                    Companion?.Mount(this, hidden: false);
                    // $07:A8CB uses unsigned comparisons, including a wrapped lower bound.
                    if (unchecked((ushort) (homeX - 128)) >= (ushort) Origin.X.Floor())
                        Direction = Direction.RIGHT;
                    else if ((ushort) Origin.X.Floor() > unchecked((ushort) (homeX + 128)))
                        Direction = Direction.LEFT;
                    hops = 1;
                    Launch(0x180, 0x300);
                }
                break;
            case Step.Windup:
                // $07:AA50 counts down before pose 6 replaces pose 4.
                if (--remaining == 0)
                    Launch(0x2A0, 0x200);
                break;
            case Step.WaitingForMarker:
                // Both jump tables select $07:AAF4. This visit only changes
                // the substate. Gravity and displacement begin on the next one.
                if (Pose.Marker)
                    step = Step.Airborne;
                break;
            case Step.Airborne:
                Velocity += (0, FixedSingle.FromSubpixels(64));
                base.DoPhysics();
                if (BlockedLeft || BlockedRight)
                    Velocity = Velocity.YVector;
                if (Landed)
                {
                    Pose.Set(7);
                    step = Step.Landing;
                }
                break;
            case Step.Landing:
                if (!Pose.End)
                    break;
                if (--hops > 0)
                {
                    // A wall-stopped first leap leaves the second leap vertical.
                    Velocity = (Velocity.X, -2);
                    Pose.Set(6);
                    step = Step.WaitingForMarker;
                }
                else if (twice)
                    step = Step.WaitForReturn;
                else
                    FinishAction();
                break;
            case Step.WaitForReturn:
                if (Companion is not { Returned: false })
                {
                    combined = Companion != null;
                    FinishAction();
                }
                break;
        }
    }

    private void Launch(int horizontal, int upward)
    {
        Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * horizontal), FixedSingle.FromSubpixels(-upward));
        Pose.Set(6);
        step = Step.WaitingForMarker;
    }

    private void Volley(Vector target)
    {
        switch (step)
        {
            case Step.Enter:
                Face(target);
                Velocity = Vector.NULL_VECTOR;
                combined = Companion != null;
                Companion?.Mount(this, hidden: true);
                Pose.Set(combined ? 10 : 8);
                step = Step.WaitingForMarker;
                break;
            case Step.WaitingForMarker:
                if (Pose.Marker)
                    step = Step.Release;
                break;
            case Step.Release:
                // $06:C4DB is read backwards. Allocation failure skips just that shot.
                Shoot(195, 473);
                Shoot(425, 284);
                Shoot(512, 0);
                PlayNativeSound(0x2E, "Croaker Hopper volley");
                step = Step.Recover;
                break;
            case Step.Recover:
                if (Pose.End)
                    FinishAction();
                break;
        }
    }

    private void Shoot(int horizontal, int upward)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        // $07:A9A0 attempts all three entries separately. A full bank
        // skips only this vector and the launch sound still occurs.
        IX2ProjectileSlotSource? pool = Engine.CurrentGame == OriginalGame.X2 && Engine.UseOriginalObjectSlots
            ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if (pool is { HasFreeProjectileSlot: false })
            return;
        var shot = Engine.Entities.Create<CroakerHopperProjectile>().Target;
        XSharp.Engine.Parity.SnesObjectSlot slot = default;
        if (pool != null && !pool.ReserveProjectile(shot, out slot))
            throw new InvalidOperationException("Croaker Hopper projectile allocation changed during the volley.");
        shot.Initialize(PixelOrigin + (0, -10), Direction, horizontal, upward, slot);
        shot.Spawn();
    }

    private void FinishAction()
    {
        alternateChoices = false;
        ChangeAction(CroakerHopperAction.Decide);
    }

    private void ReleaseCompanion()
    {
        Companion?.Detach();
        linked = null;
    }

    protected override void OnExplode()
    {
        // $07:A6CD requests $08:E0F0 before the drop service.
        if (Engine.CurrentGame == OriginalGame.X2)
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
        else
            base.OnExplode();
    }

    protected override void DropItems()
    {
        if (Engine.CurrentGame != OriginalGame.X2)
        {
            base.DropItems();
            return;
        }
        // $07:A6D1..A6D6 selects row zero, including unsuccessful rolls.
        int kind = X2RowZeroDrop.Select((byte)Engine.RNG.NextValue());
        if (kind == 1)
            Item.DropX2Health(Engine, PixelOrigin, large: false);
        else
            X2RowZeroDrop.SpawnItem(Engine, PixelOrigin, kind);
    }

    protected override void OnDeath()
    {
        ReleaseCompanion();
        base.OnDeath();
    }

    // $06:C4A7/C4B1 have different damage regions and the same terrain probe.
    protected override Box GetHitbox() => combined
        ? new(Direction == Direction.RIGHT ? -10 : -8, -19, 18, 30)
        : new(-9, -8, 18, 18);
    protected override Box GetCollisionBox() => new(-14, -13, 28, 24);
    protected override FixedSingle GetCollisionBoxLegsHeight() => 6;
    public override FixedSingle GetGravity() => 0;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override void DoPhysics()
    {
        // The airborne action alone runs the movement service.
    }
}
