using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.DopplerHatchControl;

namespace XSharp.Bosses.X3;

/// <summary>X3 type 0 / $06, upward panel. Camera admission remains
/// live while the scene is held, including the two enemy placements.</summary>
public sealed class DopplerHatch : Sprite, IX3StageObject, IPlayerControlSource, IMovieActorState, IStageMusicEffect
{
    private const string Sheet = "X3.DopplerHatch";
    private static byte[] script;
    private EntityReference<Player> pilot;
    private X3PlayerWaitControl wait;
    private FixedSingle retained;
    private bool frozen, protect;
    private PlayerState pose;
    [XSharp.Serialization.NamedSnapshotOnly] private X3DoorMusicFade doorFade;

    float IStageMusicEffect.StageMusicGain => doorFade?.Gain(Engine) ?? 1;
    void IStageMusicEffect.AdvanceAudioFrame() => doorFade?.Advance(Engine);

    internal X3DoorMusicFade? TakeDoorFade()
    {
        var fade = doorFade;
        doorFade = null;
        return fade;
    }

    public DopplerHatchControl Control { get; private set; } = new();
    public override int ControllerPriority => -1;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 7;
    protected override byte? OriginalObjectQueue => 4;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "item", dispatch = 6, subtype = 0x82, phase = (int)Control.Phase,
        Control.Image, Control.Remaining, Control.Flags, Control.Submitted, Control.Held,
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        script = Engine.PrecacheObjectBank("Objects/X3/DopplerHatch.bin", [Sheet], 11, 9,
            ScriptLength, 0, 32, 1, 64);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    private static bool HasArt => script is { Length: ScriptLength };
    private static int Read(int address, bool single)
    {
        int offset = address - Scripts;
        return single ? script[offset] : script[offset] | script[offset + 1] << 8;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (!HasArt) return;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        wait = new();
        doorFade = null;
        pilot = null;
        frozen = false;
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    public bool ControlsPlayer(Player player) => pilot?.Target == player &&
        player is { Alive: true, Dying: false, IsCaptured: false } &&
        (Control.Held || Control.Phase == Stage.Support);

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (Control.Phase == Stage.Support) return wait.AdvanceHatch(player, PixelOrigin.Y.Floor() - 8);
        Vector lift = (0, DopplerHatchControl.Step);
        // Action $18 holds the incoming image throughout the lift. The
        // hatch controls Y in its item pass, independent of that cell.
        player.CurrentAnimation?.Stop();
        return new(lift, Vector.NULL_VECTOR, pose, AnimationStart: -1);
    }

    private bool Accept(Player player)
    {
        if (Control.Phase != Stage.Waiting || Engine.FreezingSprites || player.InputLocked ||
            player.NoClip || player.IsCaptured || player.CrossingBossDoor || player.PlayerSpawning ||
            player.TakingDamage || player.Teleporting || player.MountedVehicle != null ||
            !Touches(PixelOrigin, player.Hitbox) || !player.TryLockSceneInput(this)) return false;

        pilot = Engine.Entities.GetReferenceTo(player);
        retained = player.Velocity.Y;
        pose = player.State;
        protect = player.Invincible;
        player.Invincible = true;
        Engine.FreezeSprites(player, this);
        frozen = true;
        return true;
    }

    private void RequestCamera()
    {
        var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => c.Alive);
        var bounds = controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
        var request = new Box(bounds.Left, DopplerHatchControl.Top, bounds.Width, Engine.Camera.Height);
        if (controller?.TrySetSceneBounds(request, out _) != true)
            Engine.CameraConstraintsBox = request;
    }

    private void Close()
    {
        var layout = Engine.World.ForegroundLayout;
        var anchor = PixelOrigin + Consts.WORLD_OFFSET;
        // $01:DFD5..E027 uses the stage-specific second row only.
        for (int i = 0; i < 3; i++)
            layout.SetMapLocal(anchor + ((i - 1) * 16, 0), Engine.ResolveLevelMap("ForegroundTilemap", i + 1));
    }

    private void ResumeActors()
    {
        if (!frozen) return;
        frozen = false;
        if (pilot?.Target is { } player)
        {
            player.Velocity = (0, retained);
        }
        Engine.UnfreezeSprites();
    }

    private void Release()
    {
        ResumeActors();
        if (pilot?.Target is { } player)
        {
            player.ReleaseSceneInput(this);
            player.Invincible = protect;
        }
        pilot = null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true, Dying: false } player ||
            pilot is not null && (pilot.Target != player || player.NoClip))
        {
            Release();
            Kill();
            return;
        }
        if (Control.Phase <= Stage.Waiting)
        {
            var relative = PixelOrigin - Engine.WorldCameraLeftTop.RoundToFloor();
            if ((ushort)(relative.X.Floor() + 64) >= 384 || (ushort)(relative.Y.Floor() + 64) >= 352)
            {
                RetireForProximity();
                return;
            }
        }
        var signal = Control.Advance(Accept(player), Engine.Camera.Top.Floor(),
            wait.Snapshot.Phase == X3PlayerWaitControl.Phase.Grounded, HasArt ? Read : null);
        switch (signal)
        {
            case Signal.Lock:
                // $01:DD73 and $DD79 precede the opening cue. F1 clears
                // active effect voices, leaving the stage fade running.
                doorFade = new(Engine);
                Engine.StopNativeEffectVoices();
                Engine.PlayNativeSound(OriginalGame.X3, 0x36, "Hatch entry", nameof(DopplerHatch));
                break;
            case Signal.RequestCamera:
                RequestCamera();
                break;
            case Signal.Move:
            case Signal.Close:
                // $01:DDCF integrates the Y word in the item pass. It
                // bypasses the ordinary sweep through the foreground.
                player.Origin += (0, DopplerHatchControl.Step);
                if (signal == Signal.Close)
                    Engine.PlayNativeSound(OriginalGame.X3, 0x37, "Hatch closure", nameof(DopplerHatch));
                break;
            case Signal.Patch:
                Close();
                ResumeActors();
                break;
            case Signal.Release:
                Release();
                // The next player visit already belongs to action $66.
                // Do not admit a jump in between the two scene owners.
                Engine.Entities.OfType<DopplerSigma>().FirstOrDefault(s => s.Alive)?.BeginHatchWalk(player);
                Unplace();
                Kill();
                return;
        }

        Visible = Control.Submitted;
        if (Visible) SetCurrentAnimationByName("Original", Control.Image - 9);
    }

    protected override void OnDeath()
    {
        Release();
        base.OnDeath();
    }
}
