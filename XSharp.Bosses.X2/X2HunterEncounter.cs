using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Room = XSharp.Bosses.X2.X2HunterSelection.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Roaming type three $36. The original owner also plays Agile.
/// A delegated Hunter occupies a second type-three address until departure.</summary>
public sealed class X2HunterEncounter : X2HunterBody, IPlayerControlSource, IPlayerPoseEffect, IMovieActorState
{
    private EntityReference<Player>? playerOwner;
    private EntityReference<Boss>? child;
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    private bool stationary;
    private X2PlayerWaitControl? wait;
    private bool guard;
    private bool initialized;
    private int stage;
    private Vector camera;

    public X2HunterSelection Selection { get; private set; } = new();
    public AgileControl Agile { get; private set; } = new();
    public Boss? Delegate => child?.Target;
    internal Vector RoomCamera => camera;
    protected override string Bank => X2HunterArt.Agile;
    protected override int Receiver => Agile.Receiver;
    protected override int BodyHealth => Agile.Health;
    protected override byte ResolveResponse(int row, int column) => CrystalSnailContact.Response(row, column);
    protected override bool ApplyDamage(int amount) => Agile.ReceiveAppliedDamage(amount);
    protected override Box GetHitbox() => guard ? new(-81, -22, 32, 56) : new(-10, -24, 20, 54);
    protected override Box GetCollisionBox() => new(-10, -24, 20, 54);

    private CampaignContext? Campaign => Engine.GameManager?.Context as CampaignContext;
    private X2HunterAnimation AnimationBank => X2HunterArt.Get(Engine, Bank);

    [Precache]
    internal static void Precache()
    {
        X2HunterArt.Precache(Engine);
        X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheEntityAssets<AgileAfterimage>();
        Engine.PrecacheEntityAssets<AgileBlade>();
        Engine.PrecacheEntityAssets<Serges>();
        Engine.PrecacheEntityAssets<Violen>();
        Engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-62");
    }

    internal static X2HunterEncounter? PlaceRoom(BaseEngine engine, ushort parameter, Vector origin)
    {
        if (parameter != 0 || engine.CurrentStage is < 1 or 3 or > 8 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false ||
            !X2HunterRoomData.TryRead(engine.CurrentStage, out _) || !X2HunterScene.Available ||
            engine.GameManager?.Context is not CampaignContext) return null;
        var actor = engine.Entities.Create<X2HunterEncounter>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        actor.Place(respawnable: false);
        return actor;
    }

    private bool Eligible => Engine.CurrentGame == OriginalGame.X2 && X2HunterArt.Available(Engine) &&
        Campaign is { } context && context.X2HunterRooms.AdmitsDoor(Engine.CurrentStage, context.ZeroParts);

    public override bool CanSpawnFromProximity() => base.CanSpawnFromProximity() && Eligible && Reserve();

    internal static Entity FromWater(BaseEngine engine, Vector origin)
    {
        var actor = engine.Entities.Create<X2HunterEncounter>(new { Origin = origin }).Target;
        bool admitted = engine.CurrentStage == 3 && actor.Eligible && actor.Reserve();
        actor.Spawn();
        if (!admitted) actor.Kill();
        return actor;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        stage = Engine.CurrentStage;
        initialized = guard = false;
        child = null;
        dialogue = null;
        stationary = false;
        playerOwner = null;
        wait = null;
        Selection = new();
        Agile = new();
    }

    internal void HoldPlayer()
    {
        playerOwner = Engine.Entities.GetReferenceTo(Engine.Player);
        stationary = true;
    }

    private void BeginWait()
    {
        stationary = false;
        playerOwner = Engine.Entities.GetReferenceTo(Engine.Player);
        wait = new();
    }

    public bool ControlsPlayer(Player player) => (stationary || wait != null) && player == playerOwner?.Target && player.Alive &&
        player.Health > 0 && !player.Dying && !player.NoClip && !player.IsCaptured && !player.Shoryukening &&
        !player.TakingDamage && !player.CrossingBossDoor && !player.PlayerSpawning && !player.Teleporting;

    public PlayerControlFrame AdvancePlayerControl(Player player) => stationary
        ? new(player.Velocity, default, player.State, AnimationStart: -1)
        : X2PlayerWaitAdapter.Advance(player, wait!);
    public PlayerPoseOverlay? GetPlayerPose(Player player) =>
        wait != null && ControlsPlayer(player) ? X2PlayerWaitAdapter.SelectPose(Engine, wait) : null;

    internal bool FirstMeeting(X2Hunter hunter) => Campaign is { } c && (c.X2HunterRooms[hunter] & 32) == 0;
    internal void Recover(X2Hunter hunter)
    {
        if (Campaign is { } c) X2HunterSelection.Recover(c, stage, hunter);
    }

    internal void StartFight()
    {
        wait = null;
        playerOwner = null;
        OnStartBattle();
    }

    internal void ResumeWait()
    {
        Engine.UnfreezeSprites();
        BeginWait();
    }

    internal bool Printing => X2FortressDialogue.Open(dialogue);

    internal void Say(byte id)
    {
        if (id is 0x1A or 0x1C or 0x1E && Campaign is { } c && Selection.Body is X2Hunter hunter)
            X2HunterSelection.MarkSeen(c, stage, hunter);
        // The seen flag precedes $02:E7B4. A full scene pool leaves
        // the busy sign clear, so the next poll advances without retry.
        dialogue = X2CapsuleDialogueHUD.RequestFortressMessage(Engine, id);
    }

    private ushort? Allocate(X2Hunter hunter)
    {
        var origin = camera + new Vector(208, 0);
        if (hunter == X2Hunter.Serges)
        {
            if (!Engine.Entities.TryCreate<Serges>(out var reference, new { Origin = origin })) return null;
            var actor = reference.Target;
            if (!actor.Bind(this))
            {
                actor.Spawn();
                actor.Kill();
                return null;
            }
            child = Engine.Entities.GetReferenceTo<Boss>(actor);
            actor.Spawn();
            return actor.NativeSlot;
        }
        if (!Engine.Entities.TryCreate<Violen>(out var weaponOwner, new { Origin = origin })) return null;
        var body = weaponOwner.Target;
        if (!body.BindHunter(this))
        {
            body.Spawn();
            body.Kill();
            return null;
        }
        child = Engine.Entities.GetReferenceTo<Boss>(body);
        body.Spawn();
        return body.NativeSlot;
    }

    private bool Occupied(ushort address) => X2FortressSlots.ActorOccupied(Engine, address,
        Delegate is { MarkedToRemove: false } actor && (actor.Alive || actor.Spawning));

    protected override void OnThink()
    {
        base.OnThink();
        if (Campaign is not { } context || stage != Engine.CurrentStage ||
            Engine.Player is not { Alive: true } player) return;
        X2HunterSelection.Output step;
        if (Selection.State == Room.Initial)
        {
            if (!Eligible || !X2HunterRoomData.TryRead(stage, out var room))
            {
                Kill();
                return;
            }
            if (player.Dying || player.Health <= 0 || player.PlayerSpawning || player.Teleporting ||
                player.CrossingBossDoor || player.NoClip || !Reserve() || !TryBeginPlacedEncounter(rematch: true))
                return;
            camera = room.Camera;
            X2BossRoom.SetRoom(new Box(camera.X, camera.Y, Consts.SCREEN_WIDTH, Consts.SCREEN_HEIGHT));
            step = Selection.Begin(stage, context.X2HunterRooms, (byte)Engine.ObjectTile, room.ObjectBase);
        }
        else if (Selection.State == Room.Agile)
        {
            AdvanceAgile(player);
            return;
        }
        else
        {
            if (Selection is { State: Room.Departure, Body: X2Hunter.Agile }) Agile.DrainTrail();
            step = Selection.Advance(stage, context.X2HunterRooms, Engine.X2ObjectGraphicsBusy, Printing, Allocate, Occupied);
        }

        if (step.TakeControl) BeginWait();
        if (step.Graphics is byte graphics) Engine.NotifyX2ObjectGraphicsRequest(graphics);
        if (step.Message is byte reward) Say(reward);
        if (step.Release)
        {
            wait = null;
            playerOwner = null;
            X2BossRoom.SetRoom(X2HunterScene.ReleasedBounds(stage));
            X2HunterScene.Apply(Engine, X2HunterScene.Exit(stage));
            Engine.FinishBossEncounter(this);
        }
        if (step.Retire) Kill();
    }

    private void Echoes()
    {
        if (AgileAfterimage.Launch(this, 2)) AgileAfterimage.Launch(this, 1);
    }

    private void Scan(bool guardPass)
    {
        guard = guardPass;
        PlaceWithoutCollision(Position(Agile.X256, Agile.Y256));
        Direction = Agile.FacingRight ? Direction.RIGHT : Direction.LEFT;
        if (!ScanWeapons()) ScanPlayer(Engine.Player);
        guard = false;
    }

    private void AdvanceAgile(Player player)
    {
        if (!initialized)
        {
            Agile.Enter(camera.X.Floor(), camera.Y.Floor(), FirstMeeting(X2Hunter.Agile), AnimationBank);
            ShowBody(Agile.X256, Agile.Y256, 0, 0, false, Agile.Cursor.Pose, 0);
            Echoes();
            initialized = true;
            return;
        }
        var previous = Agile.State;
        var step = Agile.Advance(new(player.Origin.X.Floor(), player.Origin.Y.Floor(), unchecked((int)ILogicClockSource.GetTick(this)),
            static () => (byte)Engine.RNG.NextValue(), MaterialAt)
        {
            PlayerDead = player.Dying || player.Health <= 0,
            MessageOpen = Printing,
            WasVisible = InView(),
            Dust = (x, y) => IX2DashDustEmitter.Emit(this, new Vector(x, y), Agile.FacingRight),
            Scan = Scan
        }, AnimationBank);
        if (previous == AgileControl.Phase.Fill) DisplayHealth();
        if (step.Message is byte text) Say(text);
        if (step.StartFight) StartFight();
        if (step.LowBlade is bool low) AgileBlade.Launch(this, low);
        if (step.DashCue) Engine.PlayNativeSound(SoundGame, 0x71, "Agile", GetType().FullName, "Overlay-62");
        if (step.Recover) Recover(X2Hunter.Agile);
        if (step.Freeze)
        {
            HoldPlayer();
            FreezeX2Defeat();
        }
        if (step.Release) ResumeWait();
        if (step.Echoes) Echoes();
        if (step.Done)
        {
            HealthHUD.Visible = Visible = false;
            Selection.FinishAgile();
        }
        else ShowBody(Agile.X256, Agile.Y256, Agile.Horizontal, Agile.Upward, Agile.FacingRight, Agile.Cursor.Pose, Agile.Flash);
    }

    protected override void OnDeath()
    {
        if (Engine.Boss == this && Engine.Player is { Alive: true, Dying: false } && Engine.BossBattle)
            Engine.FinishBossEncounter(this);
        if (Delegate is { Alive: true, MarkedToRemove: false } actor) actor.Kill();
        dialogue?.Target?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x36, role = 0, stage, NativeSlot,
        room = Selection.State.ToString(), body = Selection.Body?.ToString(), Selection.ChildAddress,
        wait = wait?.Snapshot, stationary, Printing,
        action = Agile.Action.ToString(), phase = Agile.State.ToString(), Agile.Step,
        Agile.Timer, Agile.Receiver, Agile.Flash, Agile.Cursor
    };
}
