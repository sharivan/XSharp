using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Type zero event $16, $03:BB98. The door, stage record and
/// ordinary enemies run independently. The hanger is the completion
/// signal even after the linked fighter leaves the enemy pool.</summary>
public sealed class X3RescueScene : X3IntroMarker, IX3RoomDoorLock, IPlayerControlSource
{
    internal enum Stage { Wait, CreateX, Door, FirstLoad, SecondLoad, Delay, Fight, Rescue, Finish }
    private EntityReference<Player>? participant;
    private EntityReference<X3MacArena>? enemy;
    private EntityReference<Hangerter>? hanger;
    private EntityReference<X3CapsuleDialogueHUD>? message;
    private EntityReference<X3RescuePilot>? pilot, hook;
    private X3PlayerApproachControl walk = new();
    private X3PlayerWaitControl? wait;
    private bool released, finished;
    private int grants;
    internal Stage Phase { get; private set; }
    internal X3MacRescueControl? Fixed { get; private set; }
    internal int Timer { get; private set; }
    internal Vector Anchor => Origin.RoundToFloor() + (144, -119);
    internal X3MacArena? Fighter => enemy?.Target;
    internal Hangerter? Holder => hanger?.Target;
    protected override bool UsesStageObjectSlot => true;
    public bool BlocksRoomDoor => Phase >= Stage.FirstLoad && !finished;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => -2;

    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Mac>();
        Engine.CallPrecacheAction<Hangerter>();
        Engine.CallPrecacheAction<X3MacArena>();
        Engine.PrecacheEntityAssets<X3RescuePilot>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Phase = Stage.Wait;
        KillOnOffscreen = false;
        Timer = grants = 0;
        finished = released = false;
        participant = null;
        enemy = null;
        hanger = null;
        pilot = hook = null;
        Fixed = null;
        wait = null;
        walk = new();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.Paused || Engine.Camera == null || Engine.Player is not { Alive: true } player)
            return;
        if (player.Dying || (participant is not null && participant.Target != player))
        {
            Kill();
            return;
        }
        if (Phase == Stage.Wait)
        {
            if (!player.CanPlayX3Intro || !player.PlayingX3Zero || !X3ZeroPresentation.Ready ||
                Engine.Editing || player.NoClip || player.MountedVehicle != null)
                return;
            hook ??= X3RescuePilot.Create(this, X3RescuePilot.Role.Hook);
            hook?.Target?.Present();
            // $03:BBDC requires the active crossing as well as the entry
            // strip. Keep it local to the admitted placement's origin.
            if (player.CrossingBossDoor && player.Origin.X.Floor() >= Origin.X.Floor() - 18 &&
                player.Origin.Y.Floor() < Origin.Y.Floor() + 25)
            {
                participant = Engine.Entities.GetReferenceTo(player);
                Phase = Stage.CreateX;
            }
            return;
        }
        if (Phase < Stage.Fight) hook?.Target?.Present();
        if (Phase is >= Stage.Door and < Stage.Rescue)
        {
            Fixed!.Advance(Engine.WorldCameraLeftTop, Engine.World.ForegroundLayout, false,
                false, false, RestorePilot, Mac.Read, X3ZeroPresentation.Read);
            pilot?.Target?.Present();
        }
        switch (Phase)
        {
            case Stage.CreateX:
                Fixed = new();
                Fixed.Start(Anchor + (0, 32), Mac.Read);
                pilot = X3RescuePilot.Create(this, X3RescuePilot.Role.Captive);
                Phase = Stage.Door;
                break;
            case Stage.Door:
                if (player.CrossingBossDoor || !player.TryLockSceneInput(this)) return;
                wait = new();
                // Available-loader path. Count the grant after this pass.
                grants = 3;
                Phase = Stage.FirstLoad;
                break;
            case Stage.FirstLoad:
                if (--grants != 0) break;
                grants = 6;
                Phase = Stage.SecondLoad;
                break;
            case Stage.SecondLoad:
                if (--grants != 0) break;
                Timer = 60;
                Phase = Stage.Delay;
                break;
            case Stage.Delay:
                if (--Timer == 0) SpawnPair();
                break;
            case Stage.Fight:
                if (!released && Fighter is not { Alive: true, MarkedToRemove: false } &&
                    Fighter is not { Spawning: true }) AllowMovement();
                if (Holder is { Alive: true, MarkedToRemove: false } or { Spawning: true }) break;
                walk.Begin(Engine, this, Engine.WorldCameraLeftTop.X.Floor() + 80);
                if (!walk.Controls(player)) break;
                Fixed!.Wake();
                Phase = Stage.Rescue;
                break;
            case Stage.Rescue:
                pilot?.Target?.Present();
                if (Fixed!.Retired) Phase = Stage.Finish;
                break;
            case Stage.Finish:
                // $03:BCE3 sees the now-free fixed slot on the next pass.
                walk.End(this);
                finished = true;
                Unplace();
                Kill();
                break;
        }
    }

    private void SpawnPair()
    {
        hook?.Target?.Kill();
        hook = null;
        Phase = Stage.Fight;
        if (CameraEventSpawner.TryCreateX3Enemy(Engine.WorldCameraLeftTop + (176, 80), out X3MacArena body))
        {
            enemy = Engine.Entities.GetReferenceTo(body);
            body.Start(this);
        }
        if (CameraEventSpawner.TryCreateX3Enemy(Anchor, out Hangerter link))
        {
            hanger = Engine.Entities.GetReferenceTo(link);
            link.IsLinked = true;
            link.LinkedActor = enemy;
            link.Spawn();
        }
        if (enemy is null) AllowMovement();
    }

    internal void AllowMovement()
    {
        if (released) return;
        released = true;
        participant?.Target?.ReleaseSceneInput(this);
        wait?.RequestRelease();
    }

    private bool RestorePilot(ref Vector position) =>
        participant?.Target?.TryRestoreX3IntroPilot(this, ref position) == true;

    public bool ControlsPlayer(Player player) => !finished && player == participant?.Target &&
        player is { Alive: true, Dying: false, CrossingBossDoor: false } &&
        (wait?.Active == true || walk.Controls(player));

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (wait?.Active == true) return wait.AdvancePlayer(player);
        if (Fixed == null) return walk.Advance(player);
        var hud = message?.Target;
        // The transformation on $03:ADD3 occupied the transfer list
        // seen by $02:F9F5. Its next sweep may request the font.
        if (hud != null) hud.ResourceBusy = false;
        var voice = hud?.DialogueSignals ?? default;
        Fixed.Advance(Engine.WorldCameraLeftTop, Engine.World.ForegroundLayout, walk.Stationary && player.Landed,
            hud?.Spawning == true || voice.Printing, voice is { Visible: true, Mouth: 0 },
            RestorePilot, Mac.Read, X3ZeroPresentation.Read);
        if (Fixed.Speak)
        {
            message = Mac.Speak(0x3B);
            if (message?.Target is { } incoming) incoming.ResourceBusy = true;
            pilot?.Target?.Kill();
            pilot = X3RescuePilot.Create(this, X3RescuePilot.Role.Partner);
        }
        if (!Fixed.Zero) return walk.Advance(player);
        if (Fixed.Retired) player.TryFinishX3Intro(this);
        return new(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, false, Fixed.Speak ? 0 : -1);
    }

    protected override void OnDeath()
    {
        if (!finished)
        {
            if (Phase is Stage.Rescue or Stage.Finish)
                participant?.Target?.CancelX3Intro(this);
            Fighter?.Kill();
            Holder?.Kill();
        }
        walk.End(this, cancelled: true);
        participant?.Target?.ReleaseSceneInput(this);
        wait?.Cancel();
        hook?.Target?.Kill();
        pilot?.Target?.Kill();
        message?.Target?.Kill();
        participant = null;
        base.OnDeath();
    }
}
