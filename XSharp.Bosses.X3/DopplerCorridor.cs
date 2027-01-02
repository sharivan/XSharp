using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.DopplerCorridorControl;
using Role = XSharp.Bosses.X3.DopplerCorridorPart.Role;

namespace XSharp.Bosses.X3;

/// <summary>Type one $30/04. The placement waits for $03:C142, then releases
/// its small slot. The approach and $64 have separate allocation outcomes.</summary>
public sealed class DopplerCorridor : Entity, IPlayerUpdateObserver, IPlayerControlSource, IMovieActorState, IX3CorridorWindow, IStageMusicEffect, ICameraShakeSource
{
    private EntityReference<Player> pilot;
    private EntityReference<DopplerCorridorSigma> body;
    private EntityReference<DopplerCorridorPart> reflection, guest, blade;
    private EntityReference<X3CapsuleDialogueHUD> dialogue;
    private X3PlayerApproachControl approach;
    private ushort slot;
    private bool savedProtection, returning, finalBeamStep;
    private int launch;
    private X3DoorMusicFade corridorFade;
    float IStageMusicEffect.StageMusicGain => corridorFade?.Gain(Engine) ?? 1;
    void IStageMusicEffect.AdvanceAudioFrame() => corridorFade?.Advance(Engine);

    private X3CorridorBeamState? beam;
    private EntityReference<X3CameraBoundsController> camera;
    private Box? previousBounds;
    public (int Left, int Right, int Top, int Bottom)? ColorWindow =>
        Control.Window is { Step: > 0 } w ? (w.Left, w.Right, w.Top, w.Bottom) : null;
    public DopplerCorridorControl Control { get; private set; } = new();
    public bool Started => pilot is not null;
    public byte WhiteSteps => Control.Window is { Step: 6 } w ? (byte)System.Math.Min(31, 240 - w.Timer) : (byte)0;
    private bool pulse;
    public bool CameraShakeActive => !Finished && Control.Action == 24;
    public Vector CameraShakeOffset => new(0, CameraShakeActive && pulse ? 3 : 0);
    public bool Finished { get; private set; }
    public bool Launched => launch != 0;
    public int BodyAddress => body?.Target?.Address ?? 0;
    public byte? CurrentMessage => Printing ? dialogue.Target.InitialMessageId : null;
    public override int ControllerPriority => 1;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    private static DopplerCorridorArt Art => DopplerCorridorArt.Get(Engine);
    private static SnesObjectPoolController Effects => Engine.UseOriginalObjectSlots
        ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
    private bool Printing => dialogue?.Target is { MarkedToRemove: false } hud &&
        (hud.Spawning || hud.DialogueSignals.Printing);
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = 0x30, subtype = 4, Started, Finished, launch, returning,
        Control.Action, Control.PartnerAction, Control.Doppler, Control.Window.Step, CurrentMessage,
        ownedSlots = slot == 0 ? null : new[] { slot }
    };

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        DopplerCorridorArt.Prepare(Engine);
        if (Art == null) return;
        Engine.PrecacheEntityAssets<DopplerCorridorSigma>();
        Engine.PrecacheEntityAssets<DopplerCorridorPart>();
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x31, 0x22);
    }

    public override bool CanSpawnFromProximity() =>
        base.CanSpawnFromProximity() && Art != null && Effects is not { Pool.HasFree: false };

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Control = new();
        approach = new();
        returning = Finished = finalBeamStep = false;
        launch = 0;
        corridorFade = null;
        if (Effects is not { } effects) return;
        if (!effects.Pool.TryAllocate(Index, out var record))
        {
            RetireForProximity();
            return;
        }
        slot = record.Address;
    }

    private void ReleaseMarker()
    {
        if (slot == 0) return;
        Effects?.Pool.Release(Index, Origin);
        slot = 0;
    }

    public bool ControlsPlayer(Player player) => pilot?.Target == player && approach.Controls(player);

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (launch == 0)
        {
            var frame = approach.Advance(player);
            if (Control.FaceLeft && (!returning || !approach.Stationary))
                player.Direction = Direction.LEFT;
            return frame;
        }

        if (launch == 9) Sound(0x10);
        var result = player.AdvanceX3CorridorBeam(this, launch++ - 1, finalBeamStep);
        finalBeamStep = false;
        return result;
    }

    // $3F:EDFB fixes the left edge when the intervention is published.
    // The original maximum is already at this same horizontal position.
    private void PinCamera()
    {
        previousBounds = Engine.CameraConstraintsBox;
        var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => !c.MarkedToRemove);
        var room = new Box(Engine.Camera.Left, Engine.Camera.Top, Engine.Camera.Width, Engine.Camera.Height);
        if (controller != null && controller.TrySetSceneBounds(room, out var saved))
        {
            previousBounds = saved;
            camera = Engine.Entities.GetReferenceTo(controller);
        }
        else Engine.CameraConstraintsBox = room;
    }

    private void Begin(Player player)
    {
        approach.Begin(Engine, this, Destination);
        if (!approach.Controls(player)) return;
        pilot = Engine.Entities.GetReferenceTo(player);
        player.HealthChangedEvent += PilotHealth;
        savedProtection = player.Invincible;
        player.Invincible = true;
        if (CameraEventSpawner.TryCreateX3Enemy(Control.Origin, out DopplerCorridorSigma actor))
        {
            body = Engine.Entities.GetReferenceTo(actor);
            actor.Scene = Engine.Entities.GetReferenceTo(this);
            actor.Spawn();
        }
        ReleaseMarker();
    }

    // A lethal hit can suspend the ordinary dispatch until the reload.
    // Drop ownership immediately so it cannot run a pending exit signal.
    private void PilotHealth(Sprite player, FixedSingle hp)
    {
        if (!Finished && hp <= 0) Kill();
    }

    public void BeforePlayerUpdate(Player player)
    {
        if (Engine.Paused || Finished || !ControlsPlayer(player)) return;
        // The preceding frame's object transfers have drained before the next actor pass.
        if (dialogue?.Target is { ResourceBusy: true } hud) hud.ResourceBusy = false;
        if (!Control.Paired) return;
        bool requestBlade = Control.RequestsBlade;
        var text = dialogue?.Target?.TextState;
        int top = Engine.Camera.Top.Floor();
        var request = Control.AdvancePartner(top, top + 151, launch == 0 && approach.Stationary,
            Printing, text?.Mouth != 0, text?.Visible ?? 0, Art.Read);
        switch (request)
        {
            case Request.Command:
                corridorFade = null;
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(OriginalGame.X3, Control.Doppler ? (byte)0x22 : (byte)0x31);
                break;
            case Request.Burst:
                if (Control.PartnerAction == 4)
                {
                    // $03:B59B runs stage $0D map program 1 once, before
                    // the first burst. Both rescuers enter through this gap.
                    ReadOnlySpan<int> maps = [0x11, 0x1D, 0x42, 0x10];
                    for (int i = 0; i < maps.Length; i++)
                        Engine.World.ForegroundLayout.SetMapLocal(new Vector(2640 + i * 16, 1544) + Consts.WORLD_OFFSET,
                            Engine.ResolveLevelMap("ForegroundTilemap", maps[i]));
                }
                for (int i = 0; i < 16; i++) Burst(player.X3LogicCounter, Control.Partner, 0, -16, 31, 63, 0);
                break;
            case Request.Dialogue:
                Speak(Control.Doppler ? (byte)1 : (byte)0, tilesQueued: !Control.Doppler);
                break;
            case Request.WalkBack:
                approach.End(this, cancelled: true);
                approach.Begin(Engine, this, ReturnTo);
                returning = true;
                break;
            case Request.Jump:
                Sound(0x11);
                break;
            case Request.Beam:
                Sound(0x10);
                break;
            case Request.Launch:
                beam = player.BeginX3CorridorBeam(this);
                if (beam.HasValue)
                {
                    launch = 1;
                    Sound(0x11);
                }
                break;
            case Request.Finish:
                Finished = beam.HasValue && Engine.FinishX3Corridor(player);
                if (!Finished) { Kill(); return; }
                finalBeamStep = true;
                break;
        }
        if (Control.PartnerVisible)
        {
            guest ??= DopplerCorridorPart.Create(Control.Doppler ? Role.Doppler : Role.Zero);
            guest?.Target?.Present(Control.Partner, Control.PartnerImage, true);
            if (requestBlade) blade = DopplerCorridorPart.Create(Role.Blade);
            blade?.Target?.AdvanceBlade(Control.Partner);
        }
        else guest?.Target?.Present(Control.Partner, 0, false);
    }

    public void AfterPlayerMotion(Player player) { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Finished) return;
        var player = Engine.Player;
        if (!Started)
        {
            if (player is { Alive: true, Dying: false, InputLocked: false, MountedVehicle: null } &&
                player.Health > 0 && !player.NoClip && !player.TakingDamage &&
                AtTrigger(player.PixelOrigin.X.Floor()))
                Begin(player);
            return;
        }
        if (!ControlsPlayer(player) || player.Health <= 0 || player.NoClip ||
            body?.Target is not { Alive: true, MarkedToRemove: false })
        {
            // A failed $02:D8A7 consumes the marker and never retries.
            if (body is not null || approach.Stationary || !ControlsPlayer(player)) Kill();
            return;
        }
        int previous = Control.Action;
        Control.AdvanceBody(approach.Stationary, Printing, Engine.X3ZeroUnavailable, player.X3LogicCounter, Art.Read);
        // $3F:EE99 starts the three-pixel shake. $3F:EED2 refreshes
        // its duration on every subsequent visit, even after departure.
        pulse = previous == 24 && !pulse;
        // $3F:ED42 sends F6/01 before posting $50, even when the
        // dialogue pool cannot accept the window.
        // $3F:EE77 repeats F6/01 on the rescue theme after the final dialogue.
        if (previous == 0 && Control.Action == 2 || previous is 16 or 20 && Control.Action == 22)
            corridorFade = new(Engine);
        if (Control.Message is byte id) Speak(id, tilesQueued: previous == 0);
        if (previous == 12 && Control.Paired) PinCamera();
        if (previous == 4 && Control.Action == 6) reflection = DopplerCorridorPart.Create(Role.Reflection);
        if (Control.Action == 6)
            reflection?.Target?.Present(Control.Reflection, Control.Image, Control.ReflectionVisible);
        else if (reflection is not null)
        {
            reflection.Target?.Kill();
            reflection = null;
        }
        body.Target.Present();
        if (previous == 22) Burst(player.X3LogicCounter, Control.Origin, -31, -31, 63, 63, 7);
        else if (previous == 24) Burst(player.X3LogicCounter, Control.Origin, -128, -128, 255, 255, 3);
    }

    private static void Sound(byte cue) => Engine.PlayNativeSound(OriginalGame.X3, cue, "Final corridor", nameof(DopplerCorridor));

    private static void Burst(int clock, Vector at, int dx, int dy, int mx, int my, int mask)
    {
        if ((clock & 15) == 0) Sound((byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26));
        if ((clock & mask) != 0) return;
        dx += Engine.RNG.NextValue() & mx;
        dy += Engine.RNG.NextValue() & my;
        Engine.EmitX3SmallExplosion(at.RoundToFloor() + (dx, dy));
    }

    private void Speak(byte id, bool tilesQueued)
    {
        var slots = Effects;
        dialogue = null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out dialogue)) return;
        var hud = dialogue.Target;
        if (slots != null && !slots.TryReserveUntilDeath(hud, out _))
            throw new InvalidOperationException("The final message slot changed during allocation.");
        hud.InitialMessageId = id;
        // $03:AFBA requests the upper window. Stopping X and landing Zero
        // queue pose tiles in $1F38 before $02:F9F5 can request the font.
        hud.SetSceneMessage(Art.Message(id), upperWindow: true);
        hud.ResourceBusy = tilesQueued;
        hud.Spawn();
    }

    protected override void OnDeath()
    {
        ReleaseMarker();
        if (!Finished && previousBounds is { } saved && camera?.Target?.TrySetSceneBounds(saved, out _) != true)
            Engine.CameraConstraintsBox = saved;
        previousBounds = null;
        camera = null;
        if (pilot?.Target is { } player)
        {
            player.HealthChangedEvent -= PilotHealth;
            if (!Finished && beam.HasValue) player.CancelX3CorridorBeam(this, beam.Value);
            approach.End(this, cancelled: true);
            if (!player.Dying && player.Health > 0) player.Invincible = savedProtection;
        }
        body?.Target?.Kill();
        reflection?.Target?.Kill();
        guest?.Target?.Kill();
        blade?.Target?.Kill();
        dialogue?.Target?.Kill();
        pilot = null;
        base.OnDeath();
    }
}
