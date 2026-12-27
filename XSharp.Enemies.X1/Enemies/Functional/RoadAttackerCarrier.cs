using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Timing;
using XSharp.Gameplay.X1;
using XSharp.Engine.Levels;
using XSharp.Objects.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct CarrierSignals(int? TargetX, bool Recall, bool Boarded, bool DepartureClear,
    int? ClampRemaining = null);

// X1 $88:9439. The carrier is a stage controller, separate from the
// vehicle and from the scrolling artwork of the ship.
[XSharp.Serialization.Serializable]
internal sealed partial class RoadCarrierMotion
{
    private static ReadOnlySpan<int> Durations => [200, 30, 100, 60];
    private int x8, y2, bob = -1;
    internal int Bob => bob;
    internal const byte EnginePeriod = 30;
    internal byte EngineTimer = EnginePeriod;
    internal bool EnginePulseRequested { get; private set; }
    internal int Phase, Horizontal, TurnTimer, DropTimer;
    internal int Step, CameraLeft = -1;
    internal Vector Arrival;
    internal bool Finished;
    private int transferTicks;
    internal bool DecoderOverran => Step == 8 &&
        X1TransferBudget.ArrivalOverruns(X1TransferBudget.ArrivalUpdates - transferTicks);
    internal RoadAttackerArrival Passenger;
    internal bool HoldingPlayer => Phase == 10 && Step >= 4 &&
        (Step < 10 || Passenger is { Ready: false, Aborted: false });
    internal Vector Position => new(x8 / 8.0, y2 / 2.0);

    internal RoadCarrierMotion(int x, int y)
    {
        x8 = x * 8;
        y2 = y * 2;
    }

    internal void Advance(int playerX, bool even, Func<int> random, Action<Vector> emit, int retired,
        Func<X1TerrainSample, byte> terrain, bool roadOccupied = false, CarrierSignals signals = default)
    {
        EnginePulseRequested = false;
        if (Finished)
            return;
        // $88:9439 decrements +$39 before motion. Above the threshold
        // the timer still wraps, but there is no request for command $19.
        EngineTimer = unchecked((byte)(EngineTimer - 1));
        if (EngineTimer == 0)
        {
            EngineTimer = EnginePeriod;
            EnginePulseRequested = y2 >= 256 * 2;
        }
        switch (Phase)
        {
            case 0:
                Phase = 2;
                break;
            case 2:
                y2++;
                if (y2 >= 640)
                {
                    Phase = 4;
                    DropTimer = 120;
                }
                break;
            case 4:
                Horizontal = x8 / 8 - 96 < playerX ? 11 : -11;
                TurnTimer = Durations[(random() & 6) >> 1];
                Phase = 6;
                x8 += Horizontal;
                break;
            case 6:
                if (--TurnTimer == 0)
                    Phase = 4;
                else if (--DropTimer == 0)
                    Phase = 8;
                else
                    x8 += Horizontal;
                break;
            case 8:
                emit(Position.RoundToFloor() - new Vector(0, 48));
                DropTimer = 240;
                Phase = 6;
                break;
            case 10:
                Passenger?.Advance(terrain, signals.ClampRemaining);
                AdvanceHandoff(playerX, roadOccupied, signals);
                // $88:955D tracks the encounter slot before bobbing and keeps
                // the carrier's own fraction. The ship can follow a new anchor.
                if (y2 < 512 && signals.TargetX is int target)
                    x8 = target * 8 + (x8 & 7);
                break;
            default:
                return;
        }
        if (retired >= 2)
            Phase = 10;
        if (Step < 4 && (x8 < 7040 * 8 || x8 >= 7488 * 8))
        {
            x8 = System.Math.Clamp(x8, 7040 * 8, 7487 * 8 + 7);
            Horizontal = 0;
        }
        if (even)
        {
            y2 += bob * 2;
            bob = -bob;
        }
    }

    // $88:9558..9677. The carrier stays alive after both deliveries.
    private void AdvanceHandoff(int playerX, bool roadOccupied, CarrierSignals signals)
    {
        switch (Step)
        {
            case 0:
                if (!roadOccupied)
                    Step = 2;
                break;
            case 2:
                TurnTimer = 60;
                Step = 4;
                break;
            case 4:
                // The camera pins the player's integer X on the first locked update.
                if (CameraLeft < 0)
                    CameraLeft = playerX - 32;
                Horizontal = x8 / 8 - 180 < CameraLeft + 32 ? 4 : -4;
                if (--TurnTimer == 0)
                    Step = 6;
                break;
            case 6:
                // Test before moving. The final half-pixel step still runs.
                int distance = x8 / 8 - 180 - (CameraLeft + 32);
                if (distance is >= -8 and < 8)
                {
                    Step = 8;
                    // Group 8 starts decoding on this update, before the next stage dispatch.
                    transferTicks = X1TransferBudget.ArrivalUpdates;
                }
                x8 += Horizontal;
                break;
            case 8:
                if (--transferTicks == 0)
                {
                    Arrival = Position.RoundToFloor() - new Vector(0, 64);
                    Passenger = new RoadAttackerArrival(Arrival);
                    Step = 10;
                    TurnTimer = 232;
                }
                break;
            case 10:
                if (--TurnTimer == 0)
                {
                    Step = 12;
                    TurnTimer = 180;
                }
                break;
            case 12:
                y2--;
                if (--TurnTimer == 0)
                    Step = 14;
                break;
            // $88:9678..9718. Wait for the encounter, descend to collect
            // the passenger, then depart once boarding has completed.
            case 14:
                if (signals.Recall && !HoldingPlayer)
                {
                    Step = 16;
                    TurnTimer = 180;
                }
                break;
            case 16:
                if (--TurnTimer == 0)
                {
                    Step = 18;
                    TurnTimer = 90;
                }
                break;
            case 18:
                y2 += 2;
                if (--TurnTimer == 0)
                    Step = 20;
                break;
            case 20:
                if (signals.Boarded)
                {
                    Step = 22;
                    TurnTimer = 180;
                }
                break;
            case 22:
                // Unlike the first ascent, the last update skips integration.
                if (--TurnTimer == 0)
                    Step = 24;
                else
                    y2--;
                break;
            case 24:
                Finished = signals.DepartureClear;
                break;
        }
    }
}

[Entity("logic_road_attacker_carrier")]
public sealed partial class RoadAttackerCarrier : Entity, IX1MusicTransferClient, ICameraUpdateObserver, IHorizontalCameraPin, IBackgroundScrollSource, ICameraShakeSource
{
    private RoadCarrierMotion motion;
    // $88:93BA..9438 hides BG2 while it streams two adjacent pages.
    // The exported layout already contains both. Its hull pivot is $0B20,$0150.
    private const int PageLoadTicks = 17;
    private const int InitialX = 7040, InitialY = 256;
    private int startup, retired;
    internal int Startup => startup;
    internal int Retired => retired;
    internal byte? EngineTimer => startup > 0 ? motion?.EngineTimer ?? RoadCarrierMotion.EnginePeriod : null;
    internal RoadCarrierMotion Motion => motion;
    private X1HorizontalShakeControl arrivalShake = new();
    private SteppedShakeControl landingShake = new();
    private bool arrivalRequested, approaching;
    public Vector CameraShakeOffset => new(arrivalShake.Offset, landingShake.Offset);
    private Vector initialBackground;
    public bool ControlsBackground => startup > 0;
    public bool BackgroundVisible => startup > 2 * PageLoadTicks;
    public bool RepeatHorizontally => false;
    public bool UpperBackgroundOverActors => true;
    public XSharp.Graphics.Color? BackdropColor => new XSharp.Graphics.Color(80, 56, 72, 255); // Sky, palette 3 entry 5.
    public Vector BackgroundCameraPosition => motion == null
        ? PageScroll(initialBackground, startup)
        : HullScroll(Engine.Camera.LeftTop, Origin);

    internal static Vector PageScroll(Vector initial, int tick)
    {
        if (tick <= 0 || tick > 2 * PageLoadTicks)
            return initial;
        int row = (tick - 1) % PageLoadTicks;
        return initial + (tick > PageLoadTicks ? 256 : 0, 256 - row * 16);
    }

    internal static Vector HullScroll(Vector camera, Vector carrier) =>
        new Vector(2848, 336) + camera.RoundToFloor() - carrier.RoundToFloor();

    private bool activated;
    private int lockedLeft;
    private bool closingBounds, panLockedView;
    private int publishedLeft, publishedRight;

    // The approach opens a region before the handoff pins a single viewport.
    // $1E5E/60 remain the request while $1E56/58 close over many updates.
    FixedSingle? IHorizontalCameraPin.RequestedCameraLeft
    {
        get
        {
            if (!Alive || MarkedToRemove || !HasPublishedBounds())
                return null;
            if (lockedLeft >= 0)
                return lockedLeft;
            return arrivalRequested || approaching ? (FixedSingle)6976 : null;
        }
    }

    FixedSingle? IHorizontalCameraPin.RequestedCameraRight =>
        Alive && !MarkedToRemove && lockedLeft < 0 && (arrivalRequested || approaching) && HasPublishedBounds()
            ? (FixedSingle)7680 : null;

    private bool HasPublishedBounds()
    {
        var limits = Engine.CameraConstraintsBox;
        return limits.Left == publishedLeft && limits.Right == publishedRight;
    }

    private EntityReference anchor;
    private EntityReference<RoadAttackerPassenger> passenger;
    private bool recall, boarded, departureClear, holdingExitView;

    [Input] public void TrackEncounter(Entity target) => anchor = Engine.Entities.GetReferenceTo(target);
    // $83:D43B and $88:A5FB sample their source once on entry to the action.
    [Input] public void CenterOnPlayer() => PanTo(Engine.Player, Engine.Camera.Width.Floor() / 2);
    [Input] public void FrameEscape(Entity actor) => PanTo(actor, Engine.Camera.Width.Floor() * 3 / 8);

    private void PanTo(Entity source, int offset)
    {
        if (source is not { Alive: true, MarkedToRemove: false } || MarkedToRemove ||
            motion is not { Step: >= 14 and < 24 } || lockedLeft < 0)
            return;
        if (!HasPublishedBounds())
            return;
        lockedLeft = source.Origin.X.Floor() - offset;
        panLockedView = closingBounds = true;
    }

    [Input] public void RecallCarrier() => recall = true;
    [Input] public void ConfirmBoarding() => boarded = true;
    [Input] public void ClearDeparture() => departureClear = true;
    [Output("OnReadyToBoard")] public event EntityEvent ReadyToBoard;
    [Output("OnDeparted")] public event EntityEvent Departed;
    [Output("OnEncounterEnded")] public event EntityEvent EncounterEnded;

    [Output("OnBossArrival")] public event EntityEvent BossArrival;
    [Output("OnPassengerLanded")] public event EntityEvent PassengerLanded;
    [Output("OnEncounterReady")] public event EntityEvent EncounterReady;
    public Vector BossOrigin => motion?.Arrival ?? Vector.NULL_VECTOR;
    // After touchdown the combat controller moves the actor independently
    // of the completed descent. Keep the arrival data as a fallback only.
    public Vector PassengerOrigin => passenger?.Target is { MarkedToRemove: false } body && (body.Alive || body.Spawning)
        ? body.Origin
        : motion?.Passenger?.Position ?? BossOrigin;

    private static byte SampleRoad(X1TerrainSample point) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<RoadAttacker>();
        Engine.PrecacheEntityAssets<RoadAttackerPassenger>();
        Engine.PrecacheEntityAssets<XSharp.NPCs.X1.Zero>();
        Engine.PrecacheEntityAssets<IntroRescueShot>();
        Engine.PrecacheEntityAssets<IntroDialoguePortrait>();
        Engine.PrecacheEntityAssets<IntroArmorFragment>();
        Engine.PrecacheEntityAssets<IntroArmorFlash>();
        Engine.PrecacheEntityAssets<IntroArmorTrail>();
        Engine.PrecacheEntityAssets<IntroReleasePulse>();
        Engine.PrecacheEntityAssets<IntroBoardingClamp>();
        Engine.PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1BossSmoke>();
        Engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.Dialogue>();
        Engine.PrecacheNativeMusic(XSharp.Engine.Content.OriginalGame.X1, 0x23, 0x24, 0x25, 0x26);
        Engine.PrecacheNativeSoundContext(XSharp.Engine.Content.OriginalGame.X1);
        Engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X1CapsuleDialogueHUD>();
        IntroMessages.Prepare();
        Engine.PrecacheDialogue(text: Warning);
        Engine.PrecacheDialogue(text: Farewell);
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    internal static SnesObjectPoolController EnemySlots(BaseEngine engine) =>
        engine.UseOriginalObjectSlots && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15) : null;

    protected override Box GetHitbox() => new(-1, -1, 2, 2);
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnOnNear = true;
        Respawnable = KillOnOffscreen = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        motion = null;
        activated = arrivalRequested = approaching = false;
        arrivalShake = new();
        landingShake = new();
        lockedLeft = -1;
        panLockedView = closingBounds = false;
        anchor = null;
        passenger = null;
        boardingClamp = null;
        recall = boarded = departureClear = holdingExitView = false;
        startup = -1;
        retired = 0;
    }

    internal void VehicleRetired() => retired++;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { } player || Engine.Camera is not { } camera)
            return;

        if (holdingExitView)
        {
            if (!player.InputLocked)
                Kill();
            return;
        }

        if (activated)
            camera.CarryX1ScrollPulse(CameraShakeOffset);
        arrivalShake.Advance();
        landingShake.Advance();
        int x = player.Origin.X.Floor();
        if (!activated)
        {
            if (x < 7008)
                return;
            activated = true;
            // $82:FB50 stores the respawn selector on the threshold pass.
            // Enemy admission follows later. Camera and graphics retain
            // their own schedules even if that allocation has to wait.
            if (Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && Engine.CurrentStage == 0 &&
                Engine.CurrentLevelPackage?.NativeControllersEnabled != false &&
                Engine.CurrentCheckpoint is { Point: < 2 } && Engine.Checkpoints is { Count: > 2 } points &&
                points[2].Target is { Point: 2 } checkpoint)
                Engine.RecordRespawnCheckpoint(checkpoint);
            var bounds = Engine.CameraConstraintsBox;
            if (player.Physics is StrictMegaManXPhysicsProfile && camera.Left < 6976)
            {
                // $82:FB36 publishes the request after this frame's camera pass.
                arrivalRequested = true;
                publishedLeft = bounds.Left.Floor();
                publishedRight = bounds.Right.Floor();
            }
            else
                SetHorizontalBounds(6976, 7680);
            return;
        }
        if (motion == null)
        {
            // USA Rev 1 $82:FB58 allocates type $1A and retires the
            // event. The first $88:93BA page transfer is on the next update.
            if (startup < 0)
            {
                if (camera.Left < 6880)
                    return;
                var slots = EnemySlots(Engine);
                if (slots != null && !slots.Pool.TryGetOwnedSlot(Index, out _) &&
                    !slots.TryReserveUntilDeath(this, out _))
                    return;
                startup = 0;
                return;
            }
            if (++startup == 1)
            {
                // $88:93BA calls $84:A316. The camera consumes tick one
                // before displaying the first row of the page transfer.
                // $88:93D5 sets the logical position before the hull is visible.
                // $88:93C4 requests the approach sound while BG2 is hidden.
                Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x18, "Carrier approach", GetType().FullName);
                Origin = new Vector(InitialX, InitialY);
                arrivalShake.Begin(250, 3, 1);
                arrivalShake.Advance();
            }
            if (startup <= 2 * PageLoadTicks + 1)
                return;
            motion = new RoadCarrierMotion(InitialX, InitialY);
        }
        bool held = motion.HoldingPlayer;
        bool landed = motion.Passenger?.Landed == true;
        bool landingImpact = motion.Passenger is { Phase: 0x24, Step: 2, Landed: true };
        bool launching = motion.Passenger is { Phase: 0x24, Step: 0 };
        int previous = motion.Step;
        bool occupied = motion.Phase == 10 && previous == 0 &&
            Engine.Entities.OfType<RoadAttacker>().Any(car => !car.MarkedToRemove && (car.Alive || car.Spawning));
        var tracked = anchor?.Target;
        bool available = tracked is { MarkedToRemove: false } && (tracked.Alive || tracked.Spawning);
        // Do not leave the camera pinned waiting for a passenger that was
        // removed. Boarding itself removes the actor before the next tick.
        if (previous is >= 14 and <= 20 && !motion.HoldingPlayer && !available &&
            !(previous == 20 && boarded))
        {
            Kill();
            return;
        }
        int? targetX = available && tracked.Alive ? tracked.Origin.X.Floor() : speakerX;
        // $88:9474 applies the vertical offset after dispatch on even $0B9C ticks.
        motion.Advance(x, (player.X1LogicPhase & 1) == 0, () => Engine.RNG.NextValue(), Emit, retired, SampleRoad,
            occupied, new CarrierSignals(targetX, recall, boarded, departureClear, ActiveClamp?.Remaining));
        if (motion.EnginePulseRequested)
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x19, "Carrier engine", GetType().FullName);
        // $88:969C repeats the approach cue when the second descent starts.
        if (previous == 16 && motion.Step == 18)
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x18, "Carrier approach", GetType().FullName);
        // $88:9614 stores $1F08 before $80:B085 begins the transfer.
        // The carrier owns this wait. Do not queue a splitter transfer too.
        if (previous == 6 && motion.Step == 8 &&
            Engine.CurrentLevelPackage is { Game: XSharp.Engine.Content.OriginalGame.X1, Stage: 0,
                NativeControllersEnabled: true } package &&
            package.AvailableResourceStates.Contains(Engine.CurrentResourceState with { ObjectTile = 8 }))
            Engine.ObjectTile = 8;
        if (motion.DecoderOverran)
            Engine.MissX1GraphicsDispatch(this);
        if (previous == 4 && motion.Step == 6 && Engine.RequestX1IntroMusic(this, 0x23))
            return;
        var previousOrigin = Origin;
        Origin = motion.Position;
        if (!held && motion.HoldingPlayer)
            player.BeginEncounterHold(this);
        if (previous == 8 && motion.Step == 10)
        {
            if (!SpawnPassenger())
            {
                Kill();
                return;
            }
            DeployClamp(motion.Arrival + (0, 32));
        }
        else if (previous == 18 && motion.Step == 20 && Rescuing)
            DeployClamp(previousOrigin.RoundToFloor() + (0, -32));
        if (Rescuing)
        {
            AdvanceRescue(player, SampleRoad, motion.Step);
            if (MarkedToRemove)
                return;
        }
        else if (passenger is not null)
        {
            if (passenger.Target is not { MarkedToRemove: false } body || motion.Passenger.Aborted)
            {
                Kill();
                return;
            }
            if (body.Combat != null)
                body.AdvanceCombat(this, player, SampleRoad);
            else if (!motion.Passenger.Ready)
                body.Sync(motion.Passenger);
            if (launching)
                EmitArmorTrail(body, true);
            if (landingImpact)
            {
                // $83:D667 consumes the previous update's floor contact.
                Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x39, "Intro armor landing", body.GetType().FullName);
                landingShake.Begin(10, 2, 1);
                landingShake.Advance();
                EmitArmorTrail(body, false);
                RideArmorDust.EmitPair(body);
            }
        }
        if (!landed && motion.Passenger?.Landed == true)
            PassengerLanded?.Invoke(this);
        if (held && !motion.HoldingPlayer)
        {
            // $83:D6D2 blocks on the upload before $84:A003 releases X.
            if (motion.Passenger?.Ready == true && Engine.RequestX1IntroMusic(this, 0x24))
            {
                passenger.Target.SuspendSubmission();
                return;
            }
            available = ReleasePlayer(player);
        }
        FinishHandoff(player, previous, available);
    }

    // An index can still resolve to a carrier in a stale or damaged save.
    // Verify the suspended phase before allowing it to resume the call.
    bool IX1MusicTransferClient.CanResumeMusicTransfer(byte command) =>
        Alive && !MarkedToRemove && motion is { Phase: 10 } && command switch
        {
            0x23 => motion.Step == 6 && motion.HoldingPlayer,
            0x24 => motion.Passenger is { Ready: true } && !motion.HoldingPlayer,
            0x25 => rescue is { AllyPhase: 10, AllyStep: 4 },
            0x26 => rescue is { AllyPhase: 6, AllyStep: 6 },
            _ => false
        };

    void IX1MusicTransferClient.OnMusicTransferred(byte command)
    {
        if (command == 0x23)
        {
            // This transition only advances the carrier timer and vertical bob.
            Origin = motion.Position;
            FinishHandoff(Engine.Player, 4, false);
        }
        else if (command == 0x24)
            FinishHandoff(Engine.Player, motion.Step, ReleasePlayer(Engine.Player));
        else if (command == 0x26 && ally?.Target is { Alive: true, MarkedToRemove: false } support)
        {
            // $88:A667 changes the script before the transfer. The old
            // sprite stays on screen until the next OAM submission.
            support.ShowImage(rescue.AllyImage);
        }
    }

    private bool ReleasePlayer(Player player)
    {
        player.EndEncounterHold(this);
        EncounterReady?.Invoke(this);
        // Explicit map outputs can supply their own encounter controller.
        if (anchor?.Target is { MarkedToRemove: false } actor && (actor.Alive || actor.Spawning))
            ReleasePassenger();
        else if (passenger?.Target is { MarkedToRemove: false } armor)
        {
            armor.BeginCombat(motion.Passenger);
            TrackEncounter(armor);
        }
        else
            return false;
        return true;
    }

    private void FinishHandoff(Player player, int previous, bool available)
    {
        if (motion.CameraLeft >= 0 && lockedLeft < 0)
        {
            // $88:95C6 requests right-facing via $0C11. The first held
            // update publishes it without changing the retained walking speed.
            if (player.EncounterHeld)
                player.Direction = Direction.RIGHT;
            lockedLeft = motion.CameraLeft;
            var bounds = Engine.CameraConstraintsBox;
            publishedLeft = bounds.Left.Floor();
            publishedRight = bounds.Right.Floor();
            closingBounds = true;
        }
        if (previous == 8 && motion.Step == 10)
            BossArrival?.Invoke(this);
        if (previous == 18 && motion.Step == 20)
            ReadyToBoard?.Invoke(this);
        if (previous == 22 && motion.Step == 24)
            Departed?.Invoke(this);
        if (motion.Finished)
        {
            if (rescue != null)
            {
                if (exitTicks >= 0)
                    return;
                // Phase 4 retains the hull and pinned camera through X's
                // walk and teleport. Only the rescue actors retire here.
                EndRescue();
                holdingExitView = true;
            }
            EncounterEnded?.Invoke(this);
            if (!holdingExitView)
                Kill();
        }
        // A map without an encounter controller must remain playable.
        else if (motion.Step == 14 && !motion.HoldingPlayer && !available)
            Kill();
    }

    // $88:9773 writes integer coordinates only. Preserve the subpixels
    // from the previous owner of the passenger's slot until the handoff.
    private bool SpawnPassenger()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        var slots = EnemySlots(Engine);
        if (slots?.Pool.HasFree == false)
            return false;
        passenger = Engine.Entities.Create<RoadAttackerPassenger>();
        var body = passenger.Target;
        body.Origin = motion.Arrival;
        body.Spawn();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(body, out var slot))
            {
                body.Kill();
                return false;
            }
            body.Origin = motion.Passenger.Position = slot.ApplyFractions(motion.Arrival);
            if (slots.Pool.TryGetOwnedSlot(Index, out var carrierSlot))
                body.ReserveArrival(motion.Passenger, slots.Pool, slot.Address > carrierSlot.Address);
        }
        return true;
    }

    private void ReleasePassenger()
    {
        passenger?.Target?.Kill();
        passenger = null;
    }

    protected override void OnDeath()
    {
        EndRescue();
        ReleasePassenger();
        Engine.Player?.EndEncounterHold(this);
        if (lockedLeft >= 0 && HasPublishedBounds())
            SetHorizontalBounds(6976, 7680);
        closingBounds = false;
        base.OnDeath();
    }

    public void OnCameraUpdated()
    {
        if (MarkedToRemove)
            return;
        if (startup == 1)
            initialBackground = HullScroll(Engine.Camera.LeftTop, Origin);
        if (!arrivalRequested && !closingBounds && !approaching && lockedLeft < 0)
            return;

        // A completed pin still owns the view during the encounter. Once
        // replaced, a later pan or death must not reclaim matching edges.
        if (!HasPublishedBounds())
        {
            arrivalRequested = closingBounds = approaching = false;
            publishedLeft = publishedRight = -1;
            return;
        }
        if (arrivalRequested)
        {
            arrivalRequested = false;
            approaching = true;
            return;
        }
        if (!closingBounds && !approaching)
            return;

        // The camera consumes the previous effective bounds before $1E56/58
        // close toward the $1E5E/60 request.
        var camera = Engine.Camera;
        int left = camera.Left.Floor();
        int width = camera.Width.Floor();
        if (approaching && !closingBounds)
        {
            // $80:DDEB applies the pulse before $80:E1B5 advances the
            // effective left edge. The far edge opens immediately.
            publishedLeft = System.Math.Min(6976, left + arrivalShake.Offset + 2);
            publishedRight = 7680;
            approaching = publishedLeft < 6976;
            SetHorizontalBounds(publishedLeft, publishedRight);
            return;
        }
        approaching = false;
        if (panLockedView)
        {
            // Once pinned, both edges travel together, including the last odd pixel.
            publishedLeft = left + System.Math.Clamp(lockedLeft - left, -2, 2);
            publishedRight = publishedLeft + width;
        }
        else
        {
            publishedLeft = System.Math.Min(lockedLeft, left + 2);
            publishedRight = System.Math.Max(lockedLeft, left - 2) + width;
        }
        closingBounds = publishedLeft != lockedLeft || publishedRight != lockedLeft + width;
        SetHorizontalBounds(publishedLeft, publishedRight);
        camera.PublishX1HorizontalPin(this);
    }

    private void SetHorizontalBounds(int left, int right)
    {
        var bounds = Engine.CameraConstraintsBox;
        Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
            new CameraConstraintRequest(left, right, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
    }

    internal void Emit(Vector position)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 2 ||
            Engine.Entities.OfType<RoadAttacker>().Count(car => !car.MarkedToRemove && (car.Alive || car.Spawning)) >= 2)
            return;
        var slots = EnemySlots(Engine);
        if (slots != null && slots.Pool.FreeCount < 3)
            return;
        RoadAttacker car = Engine.Entities.Create<RoadAttacker>(new
        {
            Origin = position,
            Carrier = Engine.Entities.GetReferenceTo(this)
        });
        car.Respawnable = car.SpawnOnNear = false;
        car.KillOnOffscreen = true;
        car.Spawn();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(car, out var slot))
            {
                car.Kill();
                return;
            }
            car.Origin = slot.ApplyFractions(position);
        }
    }
}
