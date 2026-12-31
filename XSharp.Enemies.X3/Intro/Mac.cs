using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 stage 00, $62/00. The ordinary actor runs after the player.
/// Its fixed companion is updated by the player control source, before
/// the regular actors and projectile sweep.</summary>
public sealed class Mac : Sprite, IPlayerControlSource, IStageMusicEffect
{
    internal const string Sheet = "X3.Intro.Mac", ProjectileSheet = Sheet + ".Shot";
    internal const string CapturedSheet = Sheet + ".Captured";
    private static readonly ConditionalWeakTable<BaseEngine, byte[]> Banks = new(), Heroes = new();
    private EntityReference<X3CapsuleDialogueHUD>? window;
    private EntityReference<X3MacProjectile>? shot;
    private X3MacEntranceControl approach = new();
    private X3PlayerApproachControl walk = new();
    private EntityReference<X3CameraBoundsController>? sceneCamera;
    private EntityReference<Player>? participant;
    private X3MacCaptureControl? capture;
    private int objectWork;
    private X3DoorMusicFade? departureFade;
    private bool hidHealth;
    float IStageMusicEffect.StageMusicGain => departureFade?.Gain(Engine) ?? 1;
    void IStageMusicEffect.AdvanceAudioFrame() => departureFade?.Advance(Engine);
    private bool controlling, previousInvincibility, previousVisibility;
    private Box previousBounds;
    private bool movedCamera;
    private int fallSpeed;
    private bool entering, previousBoundsPermission;
    internal X3MacEntranceControl Body => approach;
    internal X3MacCaptureControl? Fixed => capture;
    internal X3MacShotControl? Shot => shot?.Target?.Control;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;
    protected override byte? OriginalObjectQueue => 6;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache()
    {
        var assembly = typeof(Mac).Assembly;
        X3IntroArmor.Precache(Engine);
        var bank = Engine.PrecacheObjectBank("Objects/X3/Mac.bin", [Sheet, ProjectileSheet],
            127, 22, 185 + 54 + 211 + 249 + 142 + 162, 0, 128, 2, 128, assembly);
        var hero = Engine.PrecacheObjectBank("Objects/X3/CapturedX.bin", [CapturedSheet],
            0, 13, 0x3FD1E9 - X3MacCaptureControl.HeroScripts, 64, 96, 1, 128, assembly, mirrorHorizontally: true);
        Banks.AddOrUpdate(Engine, bank);
        Heroes.AddOrUpdate(Engine, hero);
        if (bank.Length != 0)
        {
            Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
            Engine.PrecacheNativeMusic(OriginalGame.X3, 0x31);
            Engine.CallPrecacheAction<Hangerter>();
        }
        Engine.PrecacheEntityAssets<X3MacCaptureEffect>();
        Engine.PrecacheEntityAssets<X3MacProjectile>();
        Engine.PrecacheEntityAssets<X3MacCaptive>();
        Engine.CallPrecacheAction<FallingCeiling>();
        Engine.CallPrecacheAction<X3ZeroPresentation>();
    }

    internal static int Read(int address, bool single)
    {
        bool mac = address >= X3MacEntranceControl.Scripts;
        int i = address - (mac ? X3MacEntranceControl.Scripts : X3MacCaptureControl.HeroScripts);
        if (!(mac ? Banks : Heroes).TryGetValue(Engine, out var bytes) || (uint)i >= bytes.Length) return 0;
        return single ? bytes[i] : bytes[i] | (bytes[i + 1] << 8);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Sheet;
        Direction = DefaultDirection = Direction.LEFT;
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null) SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        Layer = 0;
        approach = new();
        walk = new();
        sceneCamera = null;
        participant = null;
        capture = null;
        window = null;
        shot = null;
        entering = controlling = movedCamera = false;
        objectWork = fallSpeed = 0;
        departureFade = null;
        hidHealth = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    private bool Printing => window?.Target is { } hud && (hud.Spawning || hud.DialogueSignals.Printing);

    internal static EntityReference<X3CapsuleDialogueHUD>? Speak(byte id)
    {
        if (!Banks.TryGetValue(Engine, out var bank) || bank.Length == 0) return null;
        var program = id switch
        {
            0x34 => bank.AsSpan(185, 54),
            0x31 => bank.AsSpan(239, 211),
            0x32 => bank.AsSpan(450, 249),
            0x33 => bank.AsSpan(699, 142),
            0x3B => bank.AsSpan(841, 162),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };
        var window = Engine.Entities.Create<X3CapsuleDialogueHUD>();
        var hud = window.Target;
        hud.InitialMessageId = id;
        hud.SetSceneMessage(program);
        hud.Spawn();
        return window;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true } player || player.Dying) return;
        if (!controlling)
        {
            if (!Banks.TryGetValue(Engine, out var bank) || bank.Length == 0 ||
                !Heroes.TryGetValue(Engine, out var hero) || hero.Length == 0) return;
            if (!player.CanPlayX3Intro || !X3ZeroPresentation.Ready || player.MountedVehicle != null) return;
            walk.Begin(Engine, this, X3MacEntranceControl.WalkGoal);
            if (!walk.Controls(player)) return;
            participant = Engine.Entities.GetReferenceTo(player);
            controlling = true;
            previousInvincibility = player.Invincible;
            previousVisibility = player.Visible;
            previousBoundsPermission = player.CanGoOutOfCameraBounds;
            player.Invincible = true;
            approach.Start(Origin, Read);
            Origin = approach.Origin;
            return;
        }
        if (approach.Phase == X3MacEntranceControl.Stage.Enter ||
            approach is { Phase: X3MacEntranceControl.Stage.Aim, Timer: 1 })
            PinCamera();
        var voice = window?.Target?.DialogueSignals ?? default;
        bool departing = approach.Phase == X3MacEntranceControl.Stage.Depart;
        approach.Advance(Printing, voice is { Visible: true, Mouth: 0 }, true,
            capture?.Wake == true, capture is not { Completed: true }, Read);
        Origin = approach.Origin;
        Visible = approach.Submitted && X3MacShotControl.InView(Origin, Engine.WorldCameraLeftTop);
        if (Visible && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", approach.Pose);
        if (approach.StartMessage) window = Speak(0x34);
        if (approach.Launch && X3ProjectileSlots.TryCreate(Origin + new Vector(-24, 4), out X3MacProjectile projectile))
        {
            shot = Engine.Entities.GetReferenceTo(projectile);
            projectile.Launch(this);
            capture = new();
            var held = Engine.Entities.Create<X3MacCaptive>().Target;
            held.Start(this);
        }
        if (departing && approach.Phase == X3MacEntranceControl.Stage.WaitForRelease)
        {
            // The departure sends F6/01 and F1 as Mac leaves the display.
            departureFade = new(Engine);
            Engine.StopNativeEffectVoices();
        }
        if (!approach.Completed) return;
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(OriginalGame.X3, 0x31);
        Release(false);
        Unplace();
        Kill();
    }

    private void PinCamera()
    {
        if (!movedCamera)
        {
            previousBounds = Engine.CameraConstraintsBox;
            var camera = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => !c.MarkedToRemove);
            if (camera != null) sceneCamera = Engine.Entities.GetReferenceTo(camera);
        }
        var bounds = new Box(0x1120, previousBounds.Top, Engine.Camera.Width, previousBounds.Height);
        if (sceneCamera?.Target is { } controller && controller.TrySetSceneBounds(bounds, out var saved))
        {
            if (!movedCamera) previousBounds = saved;
        }
        else Engine.CameraConstraintsBox = bounds;
        movedCamera = true;
    }

    private void RestoreHealthMeter()
    {
        if (hidHealth && Engine.HP is { } meter) meter.Visible = true;
        hidHealth = false;
    }

    private void Release(bool cancelled)
    {
        RestoreHealthMeter();
        if (movedCamera)
        {
            // $08:B967 restores only the far horizontal edge on success.
            var bounds = cancelled ? previousBounds : new Box(0x1120, previousBounds.Top,
                previousBounds.Right - 0x1120, previousBounds.Height);
            if (sceneCamera?.Target?.TrySetSceneBounds(bounds, out _) != true)
                Engine.CameraConstraintsBox = bounds;
            sceneCamera = null;
            movedCamera = false;
        }
        if (!controlling) return;
        if (participant?.Target is { } player)
        {
            if (cancelled && entering) player.CancelX3Intro(this);
            player.CanGoOutOfCameraBounds = previousBoundsPermission;
            player.Visible = previousVisibility;
            player.Invincible = previousInvincibility;
        }
        walk.End(this, cancelled: true);
        participant = null;
        controlling = false;
    }

    protected override void OnDeath()
    {
        Release(true);
        base.OnDeath();
    }

    bool IPlayerControlSource.ControlsPlayer(Player player) =>
        controlling && !approach.Completed && Engine.Player == player && walk.Controls(player);

    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player)
    {
        if (capture == null) return walk.Advance(player);
        bool hadBeam = capture.ShowBeam, wasBound = capture.Bound;
        capture.Advance(player.Origin, Engine.WorldCameraLeftTop, Shot, Printing, objectWork > 0, player.Landed, Read);
        if (capture.RetireShot) X3MacCaptureEffect.Request(this, X3MacCaptureEffect.Role.Shock);
        if (!hadBeam && capture.ShowBeam) X3MacCaptureEffect.Request(this, X3MacCaptureEffect.Role.Holder);
        if (!wasBound && capture.Bound && Engine.HP is { Visible: true } meter)
        {
            hidHealth = true;
            meter.Visible = false;
        }
        if (capture.StartMessage) window = Speak(0x31);
        if (window?.Target is { } hud) hud.ResourceBusy = capture.RequestsTiles;
        if (capture.OpenCeiling)
        {
            var panel = Engine.Entities.Create<FallingCeiling>(new { Origin = new Vector(0x1170, 0x0606), Scripted = true });
            panel.Target.Spawn();
        }
        if (capture.StartEntry)
        {
            RestoreHealthMeter();
            entering = player.TryEnterX3IntroZero(this, (0x1170, 0x05E0));
            if (!entering)
            {
                Release(true);
                Kill();
                return new(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, true);
            }
            // $04:B59D performs one 16-pixel step when the new
            // centre is more than a tile above the top of the camera.
            if (player.Origin.Y.Floor() + 16 < Engine.WorldCameraLeftTop.Y.Floor())
                player.Origin += (0, 16);
            player.Direction = Direction.RIGHT;
            player.CanGoOutOfCameraBounds = true;
            Engine.Entities.Create<X3ZeroPresentation>().Target.Start(player);
        }
        // With the full display dispatcher, the $90 transfer ($81)
        // takes precedence for 17 visits. The $40 job then uses three.
        if (capture.LoadObjects) objectWork = 17 + 3;
        if (capture.LoadBackground) Engine.RequestX3MacCharacters();
        if (objectWork > 0) objectWork--;
        player.Visible = entering;
        if (!entering)
            return new(player.Velocity, Vector.NULL_VECTOR, PlayerState.STAND, false, -1);

        if (capture.StartEntry || !player.Landed)
        {
            // The scripted fall integrates $40 before limiting the stored
            // speed to $580. A terminal step therefore moves $5C0.
            var distance = capture.StartEntry ? 0 : fallSpeed + 64;
            fallSpeed = System.Math.Min(distance, 0x580);
            var speed = new Vector(0, FixedSingle.FromSubpixels(fallSpeed));
            var motion = new Vector(0, FixedSingle.FromSubpixels(distance));
            return new(speed, motion, PlayerState.FALL, capture.StartEntry, capture.StartEntry ? 0 : -1)
                { ProbeFromSupport = !capture.StartEntry };
        }
        var heldVelocity = capture.Completed ? Vector.NULL_VECTOR : new Vector(0, FixedSingle.FromSubpixels(fallSpeed));
        return new(heldVelocity, Vector.NULL_VECTOR, PlayerState.STAND, false, capture.Completed ? 0 : -1);
    }
}
