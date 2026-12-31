using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 $39:BCDF. The camera column admits this event while the
/// panel is still open. Its first dispatch belongs to the ordinary stage pass.</summary>
public sealed class MaohStage : X3IntroMarker, IMaohStage, IPlayerControlSource, IPlayerUpdateObserver, IMovieActorState
{
    private EntityReference<ParallaxPlane> plane;
    private X3PlayerApproachControl walk = new();
    private EntityReference<MaohPartner> guest;
    private int leadIn;
    private bool suspended, lockEntrance, entranceClosed;
    public bool RoomReady => plane?.Target?.ReadyToRise ?? true;
    public bool UsesBossPlane => plane?.Target?.ControlsBackground ?? false;

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "event", dispatch = 0x10, leadIn, suspended, walk.Stationary, RoomReady, UsesBossPlane
    };

    // $00:B1FC has three list grants per request. $00:B5CC uploads up to
    // 1024 bytes per grant and needs one last visit to release each slot.
    // The first object job overlaps the fade and is already complete.
    private static int TransferTime(int bytes) => 3 + (bytes + 1023) / 1024 + 1;
    internal static int RoomDelay(int reset) =>
        reset + 1 + TransferTime(8192) + TransferTime(6304) + TransferTime(4096) + 1;

    [Precache(PerLevel = true)]
    internal static void Precache() => Engine.PrecacheEntityAssets<MaohPartner>();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        walk = new();
        guest = null;
        leadIn = 0;
        plane = null;
        suspended = lockEntrance = entranceClosed = false;
        if (Engine.Boss is not IMaohBattle) return;
        var background = Engine.Entities.OfType<ParallaxPlane>().SingleOrDefault(p => p.BackgroundRisePixels > 0);
        if (background == null) return;
        plane = Engine.Entities.GetReferenceTo(background);
        background.StartDelay = RoomDelay(background.BackgroundSwitchFrame);
        suspended = background.Enabled;
        if (suspended) background.Disable();
    }

    private void ResumePlane()
    {
        if (suspended) plane?.Target?.Enable();
        suspended = false;
    }

    public void BeginApproach()
    {
        var player = Engine.Player;
        // The panel held the raw input flag. Pass ownership to the scene
        // so the terminal dispatch can release only its own lock.
        player.InputLocked = false;
        walk.Begin(Engine, this, 0x1B00);
        if (!walk.Controls(player))
        {
            ResumePlane();
            return;
        }
        player.Invincible = true;
        leadIn = 2;
    }

    public bool ControlsPlayer(Player player) => walk.Controls(player);

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (leadIn == 0) return walk.Advance(player);
        // Release the old motion, then enter $04:D1CA. $04:D24B requests
        // action $66 only after these two stationary player visits.
        ResumePlane();
        leadIn--;
        return new(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, ResetMovement: true);
    }

    public void EndApproach()
    {
        walk.End(this);
        lockEntrance = true;
    }

    // $02:E8C5 writes the near edge on the first attack visit, one
    // update after the meter fills. The limit at the far edge stays put.
    private static void CloseEntrance()
    {
        const int left = 0x1A80;
        if (Engine.NoCameraConstraints || Engine.Camera.NoConstraints) return;
        var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => c.Alive);
        if (controller != null && controller.EffectiveBounds.MinX == left && controller.RequestedBounds.MinX == left) return;
        if (controller != null && controller.TryTransferScene(
            controller.EffectiveBounds with { MinX = left }, controller.RequestedBounds with { MinX = left })) return;
        var bounds = Engine.CameraConstraintsBox;
        Engine.CameraConstraintsBox = new Box(left, bounds.Top, bounds.Right - left, bounds.Height);
    }

    public void BeginDeparture()
    {
        guest = MaohPartner.Create();
        // Optional packages without the companion cannot run a text window.
        if (guest is null) (Engine.Boss as IMaohBattle)?.CompleteDeparture();
    }

    // $00:D980 runs the fixed record before the regular player pass. Only
    // $03:AFB6, one visit after the last upward step, dispatches victory.
    public void BeforePlayerUpdate(Player player)
    {
        if (Engine.Paused) return;
        if (lockEntrance)
        {
            lockEntrance = false;
            entranceClosed = true;
            CloseEntrance();
        }
        if (guest is null) return;
        var partner = guest.Target;
        if (player.Dying || player.Health <= 0)
        {
            partner?.Kill();
            guest = null;
            return;
        }
        if (partner is { MarkedToRemove: false } && !partner.Advance(player)) return;
        partner?.Kill();
        guest = null;
        (Engine.Boss as IMaohBattle)?.CompleteDeparture();
    }

    public void AfterPlayerMotion(Player player) { }

    // Crossing X=$1B00 to the left republishes the door region. The
    // fight owns the near edge after that request, including on defeat.
    public override bool UpdateAfterCamera => true;
    protected override void OnThink()
    {
        base.OnThink();
        if (entranceClosed) CloseEntrance();
    }

    protected override void OnDeath()
    {
        guest?.Target?.Kill();
        guest = null;
        walk.End(this, cancelled: true);
        ResumePlane();
        base.OnDeath();
    }
}
