using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;
using static XSharp.Engine.Functions;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Active owners of the X3 encounter bit tested by the room panel at $01:E0AE.</summary>
public interface IX3RoomDoorLock
{
    bool BlocksRoomDoor { get; }
}

/// <summary>Stage-zero owners take the input lock as the floor panel releases X.</summary>
public interface IX2HatchEncounter
{
    void OnHatchClosed(Player player);
}

public enum BossDoorState
{
    READY = 0,
    OPENING = 1,
    OPEN = 2,
    CLOSING = 3
}

public enum BossDoorOrientation
{
    VERTICAL,
    HORIZONTAL
}

public enum BossDoorStyle
{
    Standard,
    Room
}

public enum BossDoorDirection
{
    FORWARD,
    BACKWARD
}

/// <summary>Prepare the destination at opening completion, before the door scrolls.</summary>
public interface IBossRoomPreparation
{
    void PrepareRoom();

    /// <summary>Room actor that continues to run before the boss is admitted.</summary>
    Sprite DoorController => null;

    /// <summary>Optional landing origin for a dynamic floor while actors are frozen.</summary>
    int? DoorLandingY(Vector target);
}

public delegate void BossDoorEvent(BossDoor source);

public class BossDoor : BaseTrigger, IFSMEntity<BossDoorState>, IWorldPlacement, IStageMusicEffect
{
    #region Precache
    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        Engine.PrecacheSound("Door Opening", @"X1\Door Opening.wav");
        Engine.PrecacheSound("Door Closing", @"X1\Door Closing.wav");
        Engine.PrecacheNativeSoundContext(Engine.CurrentGame);
    }
    #endregion

    private bool X3VerticalPass => IsVerticalDoor && Engine.CurrentGame == OriginalGame.X3;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal bool OpenAtEntry { get; set; }
    // $07 and $11 share the single-panel controller. Bit 6 bypasses
    // opening, but does not select a different door or closing script.
    internal bool RoomPanel => X3VerticalPass;
    internal bool FloorPanel => !IsVerticalDoor && Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 0;
    internal bool SinglePanel => RoomPanel || FloorPanel;
    private bool X2VerticalPass => IsVerticalDoor && Engine.CurrentGame == OriginalGame.X2;
    private bool StandardX2Pass => X2VerticalPass && Style == BossDoorStyle.Standard;
    private Vector EffectOrigin => SinglePanel ? Origin : Origin - (0, 1);
    private NinetyRotation EffectRotation => IsVerticalDoor || FloorPanel ? NinetyRotation.ANGLE_0 : NinetyRotation.ANGLE_90;

    // Explicit activators keep deferred map outputs independent of the
    // current input context. The existing C# callbacks keep their signatures.
    [Output] public event EntityActivatorEvent OnOpen;
    [Output] public event EntityActivatorEvent OnFullyOpen;
    [Output] public event EntityActivatorEvent OnClose;
    [Output] public event EntityActivatorEvent OnFullyClosed;
    [Output] public event EntityActivatorEvent OnLockedUse;

    public event EntityEvent Opened;
    public event EntityEvent Closed;
    public event BossDoorEvent OpeningEvent;
    public event BossDoorEvent PlayerCrossingEvent;
    public event BossDoorEvent ClosingEvent;
    public event BossDoorEvent ClosedEvent;

    private EntityReference<BossDoorSprite> effect;

    private BossDoorSprite Effect => effect;

    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<X1VerticalDoor> x1StageDoor;

    internal void BindX1StageDoor(byte parameter, ushort eventLink)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1 ||
            !IsVerticalDoor || Style != BossDoorStyle.Standard)
            return;
        x1StageDoor = Engine.Entities.Create<X1VerticalDoor>(new { Origin, SpawnOnCameraColumn = true });
        var controller = x1StageDoor.Target;
        controller.Parameter = parameter;
        controller.EventLink = eventLink;
        controller.Place(respawnable: false);
    }


    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<X2VerticalDoor> x2StageDoor;

    internal void BindX2HunterDoor(X2VerticalDoor controller) =>
        x2StageDoor = Engine.Entities.GetReferenceTo(controller);

    internal void BindX2StageDoor(bool keepsSlotOffscreen)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X2 ||
            !IsVerticalDoor || Style != BossDoorStyle.Standard)
            return;
        x2StageDoor = Engine.Entities.Create<X2VerticalDoor>(new { Origin });
        var controller = x2StageDoor.Target;
        controller.StartsBossBattle = StartBossBattle;
        controller.KeepsSlotOffscreen = keepsSlotOffscreen;
        controller.Place(respawnable: false);
    }

    // The level keeps its foreground geometry when the native record is
    // outside the camera window or the shared object bank is exhausted.
    protected override bool CheckTouching(Entity entity) =>
        (x1StageDoor is null || x1StageDoor.Target is { AdmitsContact: true }) &&
        (x2StageDoor is null || x2StageDoor.Target is { AdmitsContact: true }) && base.CheckTouching(entity);

    [Property]
    public BossDoorStyle Style { get; set; }

    [Property]
    public bool FinalSound { get; set; }

    /// <summary>Optional far scroll coordinate after crossing, in pixels.</summary>
    [Property]
    public int MaximumScroll { get; set; }

    /// <summary>Additional control hold for a room transition after the panels close.</summary>
    [Property]
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public int PostCloseHoldFrames { get; set; }

    [Property]
    public BossDoorOrientation Orientation
    {
        get;
        set
        {
            field = value;
            Effect?.Rotation = EffectRotation;
        }
    } = BossDoorOrientation.VERTICAL;

    [Property]
    public BossDoorDirection CrossDirection
    {
        get;
        set;
    } = BossDoorDirection.FORWARD;

    /// <summary>Six foreground map IDs revealed while opening, in native column order.</summary>
    [Property]
    public ushort[] OpeningMaps
    {
        get;
        set { ValidateMaps(value); field = value; }
    }

    /// <summary>Six foreground map IDs restored after closing, in native column order.</summary>
    [Property]
    public ushort[] ClosingMaps
    {
        get;
        set { ValidateMaps(value); field = value; }
    }

    private static void ValidateMaps(ushort[] maps)
    {
        if (maps is not null && maps.Length != 6)
            throw new ArgumentException("A standard boss door pattern contains six 16x16 foreground maps.");
    }

    [Property]
    public bool AutoCross { get; set; } = true;

    [Property]
    public bool Locked { get; set; }

    private string touchActivator;

    internal override void OnLayoutOutputsChanged(IO.EntityOutputSystem source, IO.EntityOutputSystem destination)
    {
        touchActivator = source.TransferIdentity(touchActivator, destination);
    }

    private bool lockedUseSent;
    private bool crossing;
    private long placementOrder;
    private Vector panelOrigin;
    private int[] closedPanels;

    long IWorldPlacement.PlacementOrder => placementOrder;
    void IWorldPlacement.RebuildGeometry() => PlacePanels();
    void IWorldPlacement.ReleaseGeometry()
    {
        if (placementOrder != 0) RevealPanels();
    }


    internal Vector Panel(int i) => Orientation == BossDoorOrientation.VERTICAL
        ? Origin + (i / 3 * 16, (i % 3 - 1) * 16)
        : Origin + ((i % 3 - 1) * 16, i / 3 * 16);

    private void SetPanels(Map[] maps)
    {
        var layout = Engine.World.ForegroundLayout;
        for (int i = 0; i < maps.Length; i++)
        {
            Vector point = Panel(i);
            if (point.X >= 0 && point.Y >= 0 && point.X < layout.Width && point.Y < layout.Height
                && layout.GetUnderlyingMap(point) != maps[i])
                layout.SetMapLocal(point, maps[i]);
        }
    }

    private static Map[] ResolvePanels(ushort[] ids)
        => ids.Select(id => Engine.ResolveLevelMap("ForegroundTilemap", id)).ToArray();

    private void CoverPanels(bool completedClosing)
    {
        if (ClosingMaps == null || placementOrder != 0 || Engine.IsInterfaceEntity(this))
            return;
        closedPanels = ResolvePanels(ClosingMaps).Select(map => map.ID).ToArray();
        panelOrigin = Origin;
        // Native stages already include the closed panels in the foreground.
        if (!completedClosing && OpeningMaps != null)
            SetPanels(ResolvePanels(OpeningMaps));
        PlacePanels();
    }

    private void PlacePanels()
    {
        var layout = Engine.World.ForegroundLayout;
        var pattern = closedPanels.Select((id, i) =>
            (Position: panelOrigin + (Panel(i) - Origin), Map: layout.GetMapByID(id)))
            .Where(cell => cell.Position.X >= 0 && cell.Position.Y >= 0 &&
                cell.Position.X < layout.Width && cell.Position.Y < layout.Height).ToArray();
        if (pattern.Length > 0)
            placementOrder = layout.PlaceGeometry(this, pattern, placementOrder);
    }

    private void RevealPanels()
    {
        if (placementOrder != 0)
        {
            Engine.World.ForegroundLayout.RemoveGeometry(this);
            placementOrder = 0;
            closedPanels = null;
        }
        else if (OpeningMaps != null && !Engine.IsInterfaceEntity(this))
            SetPanels(ResolvePanels(OpeningMaps));
    }

    private bool passageOpen;

    // A destroyed panel can still own the room transition. X3 $01:E095
    // uses a separate contact box and $01:E145/$01:E20A suppress OBJ.
    public void OpenPassage(Vector offset, Vector radius)
    {
        if (placementOrder != 0) RevealPanels();
        passageOpen = true;
        Locked = false;
        if (Effect != null) Effect.Visible = false;
        Hitbox = new Box(Origin, offset - radius, offset + radius + (1, 1));
    }

    [Input("Lock")]
    public void Lock() => Locked = true;

    [Input("Unlock")]
    public void Unlock() => Locked = false;

    [Input("Toggle")]
    public override void Toggle()
    {
        if (Locked || crossing || Effect == null)
            return;
        if (State == BossDoorState.OPEN)
            Close();
        else
            Open();
    }

    [Input("Open")]
    public void Open()
    {
        if (!Locked && !crossing && Effect != null && State == BossDoorState.READY)
            State = BossDoorState.OPENING;
    }

    [Input("Close")]
    public void Close()
    {
        if (Effect != null && !crossing && State == BossDoorState.OPEN)
            State = BossDoorState.CLOSING;
    }

    public bool Bidirectional
    {
        get;
        set;
    } = false;

    public BossDoorState State
    {
        get => Effect.State;
        set => Effect.State = value;
    }

    public bool StartBossBattle
    {
        get;
        set;
    }

    public bool AwaysVisible
    {
        get;
        set;
    } = true;

    public BossDoor()
    {
    }

    protected override void OnCreated()
    {
        base.OnCreated();

        effect = Engine.Entities.Create<BossDoorSprite>(new
        {
            Door = this,
            Visible = AwaysVisible,
            Origin = EffectOrigin,
            Rotation = EffectRotation
        });

        if (AwaysVisible)
            Effect.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        touchActivator = null;
        lockedUseSent = false;

        // Native tests include the last integer pixel on each edge.
        // $01:DFE5 compares whole pixels, including equality against
        // $06:E371 (13, 12). The trigger's overlap test excludes touching edges.
        // X1 $81:E70C admits walking X at dx = ±19 and dy = -25..27.
        // With the six-pixel half-width, a strict overlap needs 14 on X.
        bool standardX1 = Engine.CurrentGame == OriginalGame.X1 && IsVerticalDoor && Style == BossDoorStyle.Standard;
        Vector radius = RoomPanel ? (13, 12) : FloorPanel ? (12, 13) :
            standardX1 || StandardX2Pass ? (14, 13) : (13, 13);
        // A whole-pixel player box also excludes its maximum edge.
        Hitbox = new Box(Origin, RoomPanel ? -radius - (1, 1) : -radius, SinglePanel ? radius + (1, 1) : radius);

        // Level properties arrive after OnCreated. Persist the final placement
        // so the panel's PostSpawn cannot reapply the original defaults.
        var panel = Effect;
        panel.ApplyLevelProperty(nameof(Sprite.Origin), EffectOrigin);
        panel.ApplyLevelProperty(nameof(Sprite.Rotation), EffectRotation);
        panel.ApplyLevelProperty(nameof(Sprite.Visible), AwaysVisible && ClosingMaps == null);
        if (!panel.Alive && !panel.Spawning)
            panel.Spawn();

        State = BossDoorState.READY;
    }

    protected override void OnDeath()
    {
        if (x1StageDoor?.Target is { } x1Door)
        {
            x1Door.Unplace();
            x1Door.Kill();
        }
        if (x2StageDoor?.Target is { } stageDoor)
        {
            stageDoor.Unplace();
            stageDoor.Kill();
        }
        // Kill can arrive through I/O while the panel owns the player. The
        // panel's closing callback will never run once its sprite is gone.
        if (crossing)
        {
            crossing = false;
            holdRemaining = 0;
            touchActivator = null;
            Engine.CancelSpriteFreezeFor(Effect);
            if (Engine.Player is { Alive: true, MarkedToRemove: false, CrossingBossDoor: true } player)
            {
                player.Animating = true;
                player.StopBossDoorCrossing();
                player.InputLocked = false;
                Engine.Camera.NoConstraints = false;
                Engine.Camera.FocusOn = player;
            }
        }

        if (placementOrder != 0)
            RevealPanels();
        if (Effect != null)
        {
            Effect.Kill();
            effect = null;
        }

        base.OnDeath();
    }

    protected override void OnStartTouch(Entity entity)
    {
        if (entity is Player)
            lockedUseSent = false;
        base.OnStartTouch(entity);
    }

    // X3 items $07 and $11 both test $1F5F bit zero at $01:E0AE.
    // In Doppler III the dispenser sets it for every incomplete rematch mask.
    private bool BlockedByRoom(Entity entity) => X3VerticalPass && entity is Player &&
        (Engine.DopplerHubLocked || Engine.Entities.Any(e =>
            e is { Alive: true, MarkedToRemove: false } and IX3RoomDoorLock { BlocksRoomDoor: true }));

    protected override bool Activate(Entity entity) => !BlockedByRoom(entity) && base.Activate(entity);

    protected override void OnTrigger(Entity entity)
    {
        base.OnTrigger(entity);
        // Keep checking a held contact when a room unlocks or X lands at the threshold.
        if (SinglePanel && AutoCross && entity is Player && !crossing &&
            CanContinueTrigger(entity, requireContact: true))
            OnStartTrigger(entity);
    }

    protected override void OnStartTrigger(Entity entity)
    {
        if (State != BossDoorState.READY || crossing || entity is Player { StageExitActive: true })
            return;
        if (BlockedByRoom(entity))
            return;
        if (SinglePanel && entity is Player x && (x.CrossingBossDoor || x.Dying || (x.PlayerSpawning && !FloorPanel) ||
            x.IsCaptured || (x.TakingDamage && !x.Blinking) ||
            (RoomPanel && (x.WallSliding || x.Origin.Y.Floor() <= Origin.Y - 8))))
            return;
        if (passageOpen && entity is Player passing && passing.Origin.Y <= Origin.Y - 8) return;
        if (entity is Player && Locked)
        {
            // Single panels retry admission every tick during one contact.
            if (!lockedUseSent)
            {
                lockedUseSent = true;
                OnLockedUse?.Invoke(this, entity);
            }
            return;
        }
        base.OnStartTrigger(entity);

        // The output can remove the door or start an exit before this crossing owns the camera.
        if (entity is Player player && !player.StageExitActive && !Locked && CanContinueTrigger(player, requireContact: true) &&
            State == BossDoorState.READY)
        {
            touchActivator = Engine.EntityOutputs.CaptureEntityIdentity(player);
            if (!AutoCross)
            {
                Open();
                return;
            }

            crossing = true;
            Engine.Camera.NoConstraints = true;
            Engine.Camera.FocusOn = null;
            entryVelocity = player.Velocity;
            // The X1 dash body is wider than the standing body. Contact with an
            // opening panel accepts the last horizontal step before immobilizing X.
            if (player.Physics is StrictMegaManXPhysicsProfile && IsVerticalDoor &&
                player.Dashing && ClosingMaps != null && player.Velocity.X != 0)
            {
                var pending = player.RequestedPhysicsOrigin.X - player.Origin.X;
                if (pending.Signal == (Origin.X - player.Origin.X).Signal &&
                    pending.Signal == player.Velocity.X.Signal && pending.Abs <= player.Velocity.X.Abs)
                    player.Origin += (pending, 0);
            }
            // $01:DC93 sees the descending beam before X has a
            // chance to materialize on the collision map of the panel.
            if (FloorPanel && player.PlayerSpawning && player.RequestedPhysicsOrigin.Y > player.Origin.Y)
                player.Origin = (player.Origin.X, player.RequestedPhysicsOrigin.Y);
            player.StartBossDoorCrossing(SinglePanel);
            Engine.KillAllAliveEnemiesAndWeapons();
            if (!crossing) return; // A death callback may have removed this door.

            ChargingEffect chargingEffect = player.ChargingEffect;
            if (chargingEffect != null)
                Engine.FreezeSprites(player, effect, chargingEffect);
            else
                Engine.FreezeSprites(player, effect);

            Engine.Player.Animating = false;
            Engine.Player.InputLocked = true;

            if (!Bidirectional)
                Enabled = false;

            if (!AwaysVisible && !passageOpen)
                Effect.Visible = true;

            State = BossDoorState.OPENING;
        }
    }

    internal void OnStartClosed(bool completedClosing)
    {
        if (completedClosing) x1StageDoor?.Target?.EnterPanelState(BossDoorState.READY);
        if (completedClosing) x2StageDoor?.Target?.EnterPanelState(BossDoorState.READY);
        if (!passageOpen && (completedClosing || !OpenAtEntry)) CoverPanels(completedClosing);
        if (Effect != null && (ClosingMaps != null || !AwaysVisible))
            Effect.Visible = false;

        var activator = touchActivator;
        touchActivator = null;
        ClosedEvent?.Invoke(this);
        if (completedClosing)
        {
            OnFullyClosed?.Invoke(this, Engine.EntityOutputs.RestoreEntityIdentity(activator));
            Closed?.Invoke(this);
        }
    }

    [XSharp.Serialization.NamedSnapshotOnly] private NativeMusicFadeControl doorFade;
    [XSharp.Serialization.NamedSnapshotOnly] private string fadingTrack;

    float IStageMusicEffect.StageMusicGain => X3DoorMusicFade.Gain(Engine, doorFade, fadingTrack);
    void IStageMusicEffect.AdvanceAudioFrame() => X3DoorMusicFade.Advance(Engine, ref doorFade, fadingTrack);

    internal void OnStartOpening()
    {
        // X3 $01:E14E checks the high parameter bit. $F6/01 fades
        // only the old track. $F1 clears effects before the door cue.
        if (Engine.CurrentGame == OriginalGame.X3 && StartBossBattle)
        {
            doorFade = X3DoorMusicFade.Begin(Engine, out fadingTrack);
            Engine.StopNativeEffectVoices();
        }
        x1StageDoor?.Target?.EnterPanelState(BossDoorState.OPENING, entryVelocity.X.RawValue >> 8);
        x2StageDoor?.Target?.EnterPanelState(BossDoorState.OPENING);
        if (!passageOpen && !OpenAtEntry) RevealPanels();
        if (Effect != null)
        {
            Effect.Origin = EffectOrigin;
            Effect.Visible = !passageOpen && !OpenAtEntry;
        }
        if (SinglePanel)
            PlayDoorSound(false);
        OnOpen?.Invoke(this, this);
        OpeningEvent?.Invoke(this);
    }

    internal void OnOpening(long frameCounter)
    {
        // X3 $01:E13B/$E169 bypass the opening OBJ and its wait, but
        // $E182 still posts the crossing on the next item visit.
        if (OpenAtEntry && frameCounter > 0)
        {
            if (!passageOpen) RevealPanels();
            State = BossDoorState.OPEN;
            return;
        }
        if (!SinglePanel && frameCounter == 44)
            PlayDoorSound(false);
    }

    private FixedSingle destination;
    private FixedSingle previousFocus;
    private FixedSingle sampledFocus;
    private Vector entryVelocity;
    private bool IsVerticalDoor => Orientation == BossDoorOrientation.VERTICAL;

    internal void LockDestination(Camera camera)
    {
        var extent = IsVerticalDoor ? camera.Width : camera.Height;
        var world = Engine.World.ForegroundLayout;
        var limit = (IsVerticalDoor ? world.Width : world.Height) - extent;
        var edge = (IsVerticalDoor ? Origin.X : Origin.Y) + 8;
        destination = FixedSingle.Max(0, FixedSingle.Min(limit,
            CrossDirection == BossDoorDirection.FORWARD ? edge : edge - extent));
        var farEdge = MaximumScroll > 0 ? FixedSingle.Max(destination, FixedSingle.Min(limit, MaximumScroll)) : destination;
        var bounds = Engine.CameraConstraintsBox;
        // Both native horizontal registers store the left scroll coordinate.
        // Engine bounds include the viewport on their far edge.
        var request = IsVerticalDoor
            ? new CameraConstraintRequest(destination, farEdge + extent, bounds.Top, bounds.Bottom,
                CameraConstraintEdges.Left | CameraConstraintEdges.Right)
            : new CameraConstraintRequest(bounds.Left, bounds.Right, destination, farEdge + extent,
                CameraConstraintEdges.Top | CameraConstraintEdges.Bottom);
        Engine.SetCameraConstraints(Origin, Array.Empty<Vector>(), request);
    }

    // Rev 1 $81:E798 hands fixed forward doors to the ordinary X1
    // scroll pass. A custom far edge or a different viewport keeps
    // the authored crossing policy.
    private bool UsesX1DoorScroll(Camera camera) =>
        Engine.CurrentGame == OriginalGame.X1 && IsVerticalDoor && Style == BossDoorStyle.Standard &&
        CrossDirection == BossDoorDirection.FORWARD && MaximumScroll == 0 &&
        Engine.Player is { Physics: StrictMegaManXPhysicsProfile, NoClip: false, CrossingBossDoor: true } &&
        Origin.X + 8 >= camera.Left && camera.CanBeginX1DoorScroll;

    [XSharp.Serialization.NamedSnapshotOnly] private bool pendingX1Scroll;

    internal void OnStartPlayerCrossing()
    {
        x2StageDoor?.Target?.EnterPanelState(BossDoorState.OPEN);
        OnFullyOpen?.Invoke(this, this);
        Opened?.Invoke(this);
        if (!crossing)
            return;

        var camera = Engine.Camera;
        Engine.Player.Animating = true;
        camera.StopMoving();
        // The last opening animation tick selects OPEN. The first
        // controller visit below makes the X1 request and writes VX.
        pendingX1Scroll = UsesX1DoorScroll(camera);
        if (!pendingX1Scroll)
            LockDestination(camera);
        // X2 $01:DD65, $01:E0BD and X3 $01:E191 install speed on the
        // last opening update. Standard vertical doors leave the first
        // integration to player physics on the next pass.
        if (SinglePanel || X2VerticalPass)
            SetCrossingSpeed();
        if (StartBossBattle && Engine.Boss is IBossRoomPreparation room)
            Engine.PrepareDoorRoom(room);
        previousFocus = sampledFocus = (IsVerticalDoor ? Engine.Player.Origin.X : Engine.Player.Origin.Y).Floor();
        if (StandardX2Pass && MaximumScroll == 0)
            NativeCameraBoundsController.FindX2(Engine)?.AdvanceX2DoorBounds(
                destination.Floor(), sampledFocus.Floor(), previousFocus.Floor());
        PlayerCrossingEvent?.Invoke(this);
    }

    internal void OnPlayerCrossing(long frameCounter)
    {
        if (!crossing)
            return;
        var camera = Engine.Camera;
        // X1 $81:E798 calls $84:9FB2 before handing control to the crossing.
        // The helper advances the gameplay seed once, even without a random effect.
        if (frameCounter == 0 && Engine.CurrentGame == OriginalGame.X1)
        {
            // $81:E795 selects $06 on the same visit as the speed write.
            x1StageDoor?.Target?.EnterPanelState(BossDoorState.OPEN);
            Engine.Player.EndX1DoorHold();
            Engine.RNG.NextValue();
            if (pendingX1Scroll)
            {
                pendingX1Scroll = false;
                // An output may have changed the camera since the panel opened.
                if (UsesX1DoorScroll(camera))
                    camera.BeginX1DoorScroll(Engine.Player);
                LockDestination(camera);
                // $81:E7AB returns here even if the scroll already equals
                // the target. The next visit integrates X before testing it.
                if (camera.X1DoorScrollActive)
                {
                    SetCrossingSpeed();
                    return;
                }
            }
        }
        // X2 $01:DD7D and X3 $01:E1BC integrate once, even on equality.
        // Player physics may have run already, depending on the player profile.
        if (SinglePanel)
            Engine.Player.AdvanceRoomDoorCrossing(IsVerticalDoor);
        var scroll = IsVerticalDoor ? camera.Left : camera.Top;
        if (scroll == destination)
        {
            // X2 $81:E0EC / X3 $81:E1C8 finish the scroll before closing.
            foreach (var controller in Engine.Entities.OfType<NativeCameraBoundsController>())
                if (controller.Alive && !controller.MarkedToRemove)
                    controller.CompleteDoorScroll(IsVerticalDoor);
            if (!FloorPanel)
                Engine.Player.BeginDoorLanding();
            // The X2 scroll equality gate fixes X only. In a tall destination
            // the player can fall an entire screen while the panels close.
            if (IsVerticalDoor && !SinglePanel && Engine.CurrentGame == OriginalGame.X2 &&
                Engine.CameraConstraintsBox.Height > camera.Height)
            {
                camera.NoConstraints = false;
                camera.FocusOn = Engine.Player;
            }
            State = BossDoorState.CLOSING;
            return;
        }

        if (!SinglePanel)
            SetCrossingSpeed();
        if (camera.X1DoorScrollActive)
            return;
        var direction = CrossDirection == BossDoorDirection.FORWARD ? 1 : -1;
        var focus = sampledFocus;
        sampledFocus = (IsVerticalDoor ? Engine.Player.Origin.X : Engine.Player.Origin.Y).Floor();
        // X3 $01:E19F writes the request before $00:E379 advances the
        // limits on opening completion. The first crossing visit already
        // consumes the new two-pixel bound. Equality is still tested above.
        bool forwardRoom = RoomPanel && CrossDirection == BossDoorDirection.FORWARD;
        if (frameCounter > 0 || forwardRoom || X2VerticalPass || FloorPanel)
        {
            // The leading edge also follows whole pixels of forward motion until
            // the player reaches the center. The trailing edge advances by two.
            // $00:DE9E follows the hatch with a 128-pixel bias even
            // on the vertical axis. The first +2 limit is already live.
            var center = IsVerticalDoor ? camera.Center.X : FloorPanel ? camera.Origin.Y : camera.Center.Y;
            var advance = (previousFocus - center) * direction > 0
                ? FixedSingle.Max(0, (focus - previousFocus) * direction) : 0;
            // $00:E088 follows the current integer player position before
            // $00:E2A2 clamps it between the two effective limits. At the
            // center even the last extra pixel from $00:E3CE can be clipped.
            // X2 $00:DE9E follows the current whole pixel before the
            // previous limits clamp it at $00:E08F.
            if (forwardRoom || (StandardX2Pass && CrossDirection == BossDoorDirection.FORWARD))
                advance = FixedSingle.Min(advance, FixedSingle.Max(0, sampledFocus - center - 2));
            var step = FixedSingle.Min((destination - scroll).Abs, 2 + advance) * (destination - scroll).Signal;
            camera.SetOrigin(camera.Origin + (IsVerticalDoor ? new Vector(step, 0) : new Vector(0, step)), false);
        }
        if (StandardX2Pass && MaximumScroll == 0)
            NativeCameraBoundsController.FindX2(Engine)?.AdvanceX2DoorBounds(
                destination.Floor(), sampledFocus.Floor(), focus.Floor());
        previousFocus = focus;
    }

    private void SetCrossingSpeed()
    {
        var direction = CrossDirection == BossDoorDirection.FORWARD ? 1 : -1;
        var speed = (FloorPanel ? FixedSingle.FromSubpixels(192) : CROSSING_BOOS_DOOR_SPEED) * direction;
        Engine.Player.Velocity = IsVerticalDoor ? (speed, entryVelocity.Y) : (entryVelocity.X, speed);
        // Standard doors leave the movement to the player physics pass.
        Engine.Player.DoorMotion = SinglePanel ? Vector.NULL_VECTOR :
            IsVerticalDoor ? (speed, 0) : (0, speed);
    }

    internal void OnStartClosing()
    {
        x1StageDoor?.Target?.EnterPanelState(BossDoorState.CLOSING);
        x2StageDoor?.Target?.EnterPanelState(BossDoorState.CLOSING);
        if (SinglePanel)
            Effect.Origin = Origin + (IsVerticalDoor ? new Vector(16, 0) : new Vector(0, 16));
        if (OpenAtEntry && !passageOpen)
            Effect.Visible = true;
        PlayDoorSound(true);
        OnClose?.Invoke(this, this);
        ClosingEvent?.Invoke(this);
    }

    private void PlayDoorSound(bool closing)
    {
        // X1 $81:E77B opens. $81:E7E8 closes the second (subtype bit 80)
        // door with 41; $81:E7EF uses 40 for the first door's closing movement.
        bool final = closing && (StartBossBattle || FinalSound);
        byte command = (byte) ((SinglePanel ? 0x36 : 0x40) + (final ? 1 : 0));
        if ((SinglePanel || Engine.CurrentGame == OriginalGame.X1) && Engine.PlayNativeSound(Engine.CurrentGame, command,
            closing ? "Boss door closing" : "Boss door opening", GetType().FullName))
            return;
        Engine.PlaySound(0, final ? "Door Closing" : "Door Opening", true);
    }

    internal void OnEndClosing()
    {
        if (!crossing)
            return;
        if (PostCloseHoldFrames > 0)
        {
            // X3 $01:E23B releases the camera slots and restores horizontal
            // speed immediately. The water controller still owns input.
            if (RoomPanel)
                Engine.Player.RestoreRoomExitSpeed(entryVelocity.X);
            holdRemaining = PostCloseHoldFrames;
            return;
        }
        ReleasePlayer();
    }

    [XSharp.Serialization.NamedSnapshotOnly] private int holdRemaining;

    internal int PostCloseHoldRemaining => holdRemaining;

    internal void AdvanceHold()
    {
        if (holdRemaining > 0 && --holdRemaining == 0)
            ReleasePlayer();
    }

    private void ReleasePlayer()
    {
        // Query the active event before leaving the crossing. $39:B876
        // drops the lock now but posts $80 for the next player pass.
        bool waterRelease = RoomPanel && PostCloseHoldFrames == 255 && Engine.CurrentStage == 4 &&
            Engine.Camera.Left >= 0x1200 && Engine.CurrentX3WaterReference.HasValue;
        crossing = false;
        Engine.Player.StopBossDoorCrossing();
        if (RoomPanel)
            Engine.Player.RestoreRoomExitSpeed(entryVelocity.X, waterRelease);
        else if (IsVerticalDoor)
            Engine.Player.RestoreDoorControllerSpeed(entryVelocity);
        Engine.UnfreezeSprites();
        Engine.Camera.NoConstraints = false;
        Engine.Camera.FocusOn = Engine.Player;
        // X1 clears $1F18 before the $80:D3B1 event pass. Our final panel
        // animation runs after the trigger pass, so release the waiting
        // respawn markers here, before a battle can lock the player.
        if (Engine.CurrentGame == OriginalGame.X1)
            Engine.ReleaseX1DoorEvents();
        else if (FloorPanel)
            foreach (var region in Engine.Entities.OfType<CameraLockTrigger>())
                region.ReleaseFloorPanel(Engine.Player);
        if (StartBossBattle)
        {
            Engine.StartBossBattle();
            if (Engine.BossBattle)
                return;
        }

        // An optional encounter may be absent from this content package.
        // Only an admitted battle takes ownership of the input lock.
        var player = Engine.Player;
        player.Invincible = false;
        player.Blinking = false;
        player.InputLocked = false;
        // $01:DDCF posts $9E before the next dispatch. An optional
        // encounter may be absent, in which case X can still play.
        if (FloorPanel)
            foreach (var actor in Engine.Entities)
                if (actor is { Alive: true, MarkedToRemove: false } and IX2HatchEncounter room)
                {
                    room.OnHatchClosed(player);
                    if (player.InputLocked) break;
                }
    }
}
