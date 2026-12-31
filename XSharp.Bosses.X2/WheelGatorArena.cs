using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.WheelGatorControl;
using Terrain = XSharp.Bosses.X2.WheelGatorArenaTerrain;

namespace XSharp.Bosses.X2;

/// <summary>Event $45. The room service starts during the door transition, before event $3C.</summary>
public sealed class WheelGatorArena : Sprite, ISceneOverlayEntity, IPlayerSolidContactSource, IPlayerUpdateObserver
{
    private EntityReference<WheelGator>? owner;
    private bool pendingWave, supporting, waitingForCamera;
    private int switchDelay;
    [XSharp.Serialization.NotSerializable] private byte? precedingImage;
    [XSharp.Serialization.NotSerializable] private bool transferBusy;
    internal bool TransferBusy
    {
        get => transferBusy || Engine.Player?.X2BusterTransferBusy == true;
        set => transferBusy = value;
    }

    public Body.Arena Control { get; private set; } = new();
    public bool WaveActive => Control.WaveActive;
    public byte Sample(int x) => Control.Sample(x);

    // The ordinary projectile pool reads the previous ring. The arena
    // then scrolls it before the body checks support or posts a pulse.
    public override int ControllerPriority => -1;

    private int Left => Origin.X.Floor() - 128;
    private int Top => Origin.Y.Floor() - 104;

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<WheelGatorArena>? StartFor(WheelGator boss)
    {
        var room = Engine.Entities.OfType<WheelGatorArena>().FirstOrDefault(a =>
            !a.MarkedToRemove && (a.owner?.Target == boss || a.Origin == boss.Origin));
        if (room == null) return null;
        room.owner = Engine.Entities.GetReferenceTo(boss);
        if (!room.Alive && !room.Spawning) room.Spawn();
        return Engine.Entities.GetReferenceTo(room);
    }

    public override bool CanSpawnFromProximity() => false;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Animating = Visible = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        NoClip = Static = true;
        pendingWave = supporting = false;
        switchDelay = 0;
        Control = new();
        waitingForCamera = AheadOfCamera;
        if (!waitingForCamera) Control.Advance();
    }

    // Opening the panel registers the pair. Event $45 gets its first
    // service only when the camera actually passes its placement column.
    private bool AheadOfCamera => Engine.Player is { CrossingBossDoor: true } &&
        Engine.Camera.Right.Floor() <= Origin.X.Floor();

    protected override bool OnPreThink()
    {
        // The transfer queue opens every pass, including in a host
        // without the early player motion phase.
        TransferBusy = false;
        return base.OnPreThink();
    }

    // $08:C9B8. An X2 cell change posts the graphics list before the
    // projectile pool. A repeated entry with the same image hits the
    // player's pose cache and leaves the transfer cursor untouched.
    void IPlayerUpdateObserver.BeforePlayerUpdate(Player player)
    {
        precedingImage = player.X2TransferImage;
    }

    void IPlayerUpdateObserver.AfterPlayerMotion(Player player)
    {
        TransferBusy = player.X2TransferImage is byte image && image != precedingImage;
    }

    internal Body.Input Prepare(Body body, Body.Input input) =>
        input with { WaveActive = WaveActive, WaveSample = Sample(body.X), DrillBusy = input.DrillBusy || TransferBusy };

    internal void Handle(Body body, Body.Result result)
    {
        if ((result.Signals & Body.Signal.StartWave) != 0)
            pendingWave = true;
        if ((result.Signals & Body.Signal.DrillWall) == 0) return;

        // $03:C0E1 writes 40 pixels ahead of the center, not at the collision probe.
        int x = body.X + (body.FacingRight ? 40 : -40);
        // Use the same world-to-layout conversion as the wall probe. On
        // the last pixel of a row a raw world Y addresses the next cell.
        Vector position = new Vector(x, body.Y) + Consts.WORLD_OFFSET;
        var layout = Engine.World.ForegroundLayout;
        var current = layout.GetMapFrom(position);
        if (current == null) return;
        int id = Terrain.WallReplacement(Engine.CurrentLevel, x - Left, body.Y - Top,
            body.FacingRight, current.CollisionData);
        if (id < 0) return;
        var replacement = Engine.ResolveLevelMap("ForegroundTilemap", id);
        if (replacement != null) layout.SetMapLocal(position, replacement);
    }

    protected override void OnThink()
    {
        base.OnThink();
        supporting = false;
        var player = Engine.Player;
        var boss = owner?.Target;
        if (owner is not null && boss is not { MarkedToRemove: false })
            return;
        if (waitingForCamera)
        {
            if (AheadOfCamera) return;
            waitingForCamera = false;
            Control.Advance();
            return;
        }

        // $08:BECC decrements before $05:863D checks the edge. The fourth
        // visit can therefore suppress movement again, even on a side swap.
        if (switchDelay > 0) switchDelay--;
        bool suppress = switchDelay == 0 && player != null &&
            (player.PressedLWeaponSwitch || player.PressedRWeaponSwitch);
        if (suppress) switchDelay = 4;
        Control.Advance(pendingWave, suppress);
        pendingWave = false;

        // A lethal shot in the earlier pool does not cancel this visit.
        // The death sequence suspends the pool on the next player update.
        if (player is not { Alive: true } || player.NoClip || player.IsCaptured ||
            player.PlayerSpawning || boss?.Control.Captured == true) return;
        // $05:87C3 keeps sampling the low Y byte while X beams out.
        // It can still correct the preceding page before the player exits.
        if (LandingY(player.Origin, player.Teleporting && player.VictoryTimer > 0) is not int floor) return;
        supporting = true;
        player.Origin += new Vector(0, floor - player.Origin.Y.Floor());
    }

    internal int? TryDoorLanding(Vector position)
    {
        int? y = LandingY(position);
        supporting = y.HasValue;
        return y;
    }

    internal int? LandingY(Vector position) => LandingY(position, false);

    private int? LandingY(Vector position, bool departing)
    {
        int x = position.X.Floor(), y = position.Y.Floor();
        if ((uint)(x - Left) >= 256 || !departing && (uint)(y - Top) >= 256 || !Terrain.Supports(Sample(x), y))
            return null;
        return Control.AdjustPlayerY(x, y, false);
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        supporting && !player.IsCaptured && !player.NoClip ? new(Direction.DOWN) : default;

    internal void ReleaseOwner() => owner = null;

    internal void Clear()
    {
        pendingWave = supporting = false;
        TransferBusy = false;
        if ((Alive || Spawning) && !MarkedToRemove) Kill();
    }

    public void RenderSceneOverlay(IRenderTarget target) => RenderSceneOverlay(target, Engine.ForegroundPalette);

    public void RenderSceneOverlay(IRenderTarget target, Palette foreground)
    {
        if (!Alive || MarkedToRemove || waitingForCamera) return;
        Span<byte> samples = stackalloc byte[112];
        for (int i = 0; i < samples.Length; i++) samples[i] = Sample(Left + 16 + i * 2);
        if (Engine.DrawGatorOil((Left, Top), samples, foreground)) return;

        // Hosts without the scenery plane still use the visible edge.
        int left = Left + 16, end = Left + 240, top = Top;
        var dark = foreground?.GetColor(2) ?? new Color(72, 8, 8, 255);
        var light = foreground?.GetColor(1) ?? new Color(88, 0, 0, 255);
        while (left < end)
        {
            int surface = Terrain.Surface(Sample(left));
            int right = left + 2;
            while (right < end && Terrain.Surface(Sample(right)) == surface) right += 2;
            int edge = surface - 16;
            Engine.FillRectangle(new Box(left, top + edge, right - left, 224 - edge), dark);
            Engine.FillRectangle(new Box(left, top + edge, right - left, 1), light);
            left = right;
        }
    }
}
