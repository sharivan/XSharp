using System.Linq;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using RectangleF = XSharp.Math.Geometry.RectangleF;

namespace XSharp.Engine.Entities.Objects;

public enum StationPhase
{
    Ready, Centering, Opening, Selecting, Closing, Beam, Clearing, Loading, Deploying, Releasing, WaitingForExit
}

/// <summary>X3 event 2F. The camera column and physical deck are independent.</summary>
[Entity("func_ride_armor_station")]
public sealed class RideArmorStation : Sprite
{
    private const string Sheet = nameof(RideArmorStation);
    [Property] public Vector StationCenter { get; set; }
    [Property] public int SelectorOffsetX { get; set; } = -88;
    public StationPhase Phase { get; private set; }
    public RideArmorModels Selection { get; private set; }
    public bool Disabled { get; internal set; }
    private int timer;
    private int approachAge;
    private Keys previousKeys;
    private EntityReference cameraFocus;
    private bool confirmed;
    private EntityReference<ChimeraRideArmor> vehicle, pending;
    private EntityReference<Player> user;
    private RideArmorModels Inventory => Engine.GameManager?.Context.RideArmors ?? RideArmorModels.None;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<ChimeraRideArmor>();
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 1, 112, DeckPixel);
    }

    private static int DeckPixel(int pose, int x, int y)
    {
        int dx = System.Math.Abs(x);
        if (dx > 48 || y < -8 || y >= 16) return 0;
        if (y == -8 || y == 14) return unchecked((int)0xFFAAF0FF);
        if (y < -4 && ((x + y) & 8) != 0) return unchecked((int)0xFFFFC642);
        if (dx is < 6 or > 36 && y is >= 1 and <= 8) return unchecked((int)0xFF44DDEB);
        return unchecked((int)0xFF213856);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Entity restores the authored camera anchor during PostSpawn.
        if (StationCenter != Vector.NULL_VECTOR) Origin = StationCenter;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = Static = Invincible = true;
        CollisionData = CollisionData.SOLID;
        Phase = StationPhase.Ready;
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-49, -8, 98, 24);
    protected override Box GetCollisionBox() => GetHitbox();

    // $03:D8B1 advances one row per edge, skipping unavailable models without wrapping.
    internal static RideArmorModels Navigate(RideArmorModels current, RideArmorModels available, bool down)
    {
        for (int bit = (int)current; bit is >= 1 and <= 8;)
        {
            bit = down ? bit << 1 : bit >> 1;
            if (((int)available & bit) != 0) return (RideArmorModels)bit;
        }
        return current;
    }

    private bool Supported(Sprite body)
    {
        // SpriteCollider uses the actor hitbox for solid-sprite contacts.
        var box = body.Hitbox;
        return body.Velocity.Y >= 0 && box.Right >= Origin.X - 49 && box.Left <= Origin.X + 49 &&
            (box.Bottom - Origin.Y + 8).Abs <= 1;
    }

    private void Begin(Player player, ChimeraRideArmor armor)
    {
        if (Disabled || (Inventory & RideArmorModels.Chimera) == 0 || player.NoClip || player.IsCaptured) return;
        if (armor == null)
        {
            if (player.InputLocked || player.MountedVehicle != null || !Supported(player) ||
                Engine.Entities.OfType<ChimeraRideArmor>().Any(a => a.Alive || a.Spawning)) return;
            player.BeginEncounterHold(this);
            if (!player.EncounterHeld) return;
            player.StopMoving();
        }
        else
        {
            if (armor.Overheating || !Supported(armor) || armor.Rider != player) return;
            vehicle = Engine.Entities.GetReferenceTo(armor);
            armor.HoldForStation();
        }

        user = Engine.Entities.GetReferenceTo(player);
        Selection = RideArmorModels.Chimera;
        confirmed = false;
        approachAge = 0;
        Enter(StationPhase.Centering, armor == null ? 0 : 20);
    }

    private void Enter(StationPhase phase, int delay)
    {
        Phase = phase;
        timer = delay;
    }

    private void Release()
    {
        if (cameraFocus is not null && Engine.Camera is { FocusOn: null } camera)
            camera.FocusOn = cameraFocus.Target;
        pending?.Target?.Kill();
        pending = null;
        cameraFocus = null;
        user?.Target?.EndEncounterHold(this);
        if (vehicle?.Target is { } armor) armor.StationHeld = false;
        vehicle = null;
        user = null;
        Phase = StationPhase.WaitingForExit;
    }

    protected override void OnDeath()
    {
        Release();
        base.OnDeath();
    }

    private void Play(byte cue) => Engine.PlayNativeSound(OriginalGame.X3, cue, "RideArmorStation", Sheet);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (Engine.Player is not { Alive: true, Dying: false } player || player.MarkedToRemove)
        {
            if (user is not null) Release();
            return;
        }

        var armor = player.MountedVehicle as ChimeraRideArmor;
        Sprite body = (Sprite)armor ?? player;
        if (Phase == StationPhase.Ready)
        {
            Begin(player, armor);
            return;
        }
        if (Phase == StationPhase.WaitingForExit)
        {
            // $03:D961 feeds the carry from SBC directly into ADC #$0048.
            int dx = player.Origin.X.Floor() - Origin.X.Floor();
            if (!Supported(body) && (dx <= -39 || dx > 72)) Phase = StationPhase.Ready;
            return;
        }
        if (user?.Target != player || (vehicle is null ? !player.EncounterHeld : armor == null || armor != vehicle.Target))
        {
            Release();
            return;
        }

        var keys = player.PhysicalKeys;
        var edge = keys & ~previousKeys;
        previousKeys = keys;
        switch (Phase)
        {
            case StationPhase.Centering:
                int dx = Origin.X.Floor() - body.Origin.X.Floor();
                // $03:D7CE requires a stationary integer X within one pixel.
                // Never snap or open during the last movement update.
                if (dx is <= -2 or >= 2)
                {
                    if (armor != null)
                        armor.WalkToStation(dx, approachAge);
                    else if (approachAge > 0)
                    {
                        // $04:A1C9 initializes, $04:A1E9 selects walking,
                        // then $04:A211 integrates $0178 per update.
                        int speed = approachAge == 1 ? 0 : dx > 0 ? 0x178 : -0x178;
                        player.WalkDuringEncounterHold(this, dx > 0 ? Direction.RIGHT : Direction.LEFT,
                            FixedSingle.FromSubpixels(speed));
                    }
                    approachAge++;
                    return;
                }
                if (armor == null)
                {
                    if (!player.Standing || player.Direction != Direction.RIGHT)
                    {
                        player.Direction = Direction.RIGHT;
                        player.SetStandState(Direction.RIGHT);
                    }
                }
                else if (armor.Phase == ChimeraState.Walking)
                    armor.HoldForStation();
                if (timer > 0) { timer--; return; }
                // $1E88 is the shake enable mask, not the instantaneous displacement.
                if (Engine.Entities.Any(entity => entity is ICameraShakeSource { CameraShakeActive: true } &&
                    entity.Alive && !entity.MarkedToRemove && Engine.EntityLayout(entity) == Engine.EntityLayout(this)))
                    return;
                if (Engine.Camera.FocusOn == player)
                {
                    cameraFocus = Engine.Entities.GetReferenceTo(player);
                    Engine.Camera.FocusOn = null;
                    Engine.Camera.StopMoving();
                }
                Enter(StationPhase.Opening, 52);
                break;
            case StationPhase.Opening:
                if (--timer == 0) Phase = StationPhase.Selecting;
                break;
            case StationPhase.Selecting:
                if (edge.HasShot() || edge.HasJump())
                {
                    confirmed = edge.HasShot();
                    if (confirmed) Play(0x11);
                    Enter(StationPhase.Closing, 52);
                }
                else if (edge.HasUp() || edge.HasDown())
                {
                    var next = Navigate(Selection, Inventory, !edge.HasUp());
                    if (next != Selection) Play(0x1C);
                    Selection = next;
                }
                break;
            case StationPhase.Closing:
                if (--timer != 0) return;
                if (!confirmed) { Release(); return; }
                Play(0x4D);
                Enter(StationPhase.Beam, System.Math.Max(0, (Origin.Y - Engine.Camera.LeftTop.Y - 8).Floor()));
                break;
            case StationPhase.Beam:
                if (timer < 2) Enter(StationPhase.Clearing, 30);
                else timer -= 2;
                break;
            case StationPhase.Clearing:
                if (--timer == 0) Enter(StationPhase.Loading, 120);
                break;
            case StationPhase.Loading:
                if (--timer == 0) Deploy(player, armor);
                break;
            case StationPhase.Deploying:
                if (--timer == 0) Enter(StationPhase.Releasing, 31);
                break;
            case StationPhase.Releasing:
                if (--timer == 0) Release();
                break;
        }
    }

    private void Deploy(Player player, ChimeraRideArmor armor)
    {
        var spawn = Origin + (0, -39);
        if (armor == null)
        {
            if (pending is null)
            {
                if (!Engine.Entities.TryCreate<ChimeraRideArmor>(out var created, new { Origin = spawn }))
                {
                    Release();
                    return;
                }
                pending = created;
                created.Target.Spawn();
                timer = 1;
                return;
            }
            armor = pending.Target;
            if (armor is { Spawning: true }) { timer = 1; return; }
            if (armor is not { Alive: true, MarkedToRemove: false }) { Release(); return; }
            vehicle = pending;
            pending = null;
            player.EndEncounterHold(this);
        }
        if (!armor.DeployAtStation(player, Selection, spawn))
        {
            if (armor.Rider == null) armor.Kill();
            Release();
            return;
        }
        Enter(StationPhase.Deploying, 60);
    }

    // Temporary letter display. Each row shows an unlocked module and the selected cursor.
    private static readonly string[] Symbols = { "74447", "55655", "55755", "74744" };

    public override void Render(IRenderTarget target)
    {
        base.Render(target);
        if (Phase is < StationPhase.Opening or > StationPhase.Releasing) return;
        var at = Origin.RoundToFloor() - Engine.Camera.LeftTop.RoundToFloor();
        float scale = Engine.AnimationDrawScale;
        void Fill(int x, int y, int w, int h, Color color) =>
            Engine.FillRectangle(new RectangleF(x * scale, y * scale, w * scale, h * scale), color);

        int cx = at.X.Floor(), cy = at.Y.Floor();
        if (Phase >= StationPhase.Beam)
        {
            int top = Phase == StationPhase.Beam ? timer : 0;
            if (cy - 8 > top) Fill(cx - 1, top, 2, cy - 8 - top, Color.Cyan);
            return;
        }
        int left = cx + SelectorOffsetX, middle = cy - 36;
        int height = Phase == StationPhase.Opening ? 52 - timer : Phase == StationPhase.Closing ? timer : 52;
        if (height <= 0) return;
        Fill(left, middle - height, 32, height * 2, Color.Black);
        for (int i = 0; i < 4; i++)
        {
            var bit = (RideArmorModels)(1 << i);
            int y = middle - 46 + i * 26;
            if (y < middle - height || y + 15 > middle + height || (Inventory & bit) == 0) continue;
            bool selected = bit == Selection;
            if (selected) Fill(left + 2, y - 2, 28, 19, Color.Cyan);
            for (int row = 0; row < 5; row++)
                for (int column = 0; column < 3; column++)
                    if (((Symbols[i][row] - '0') & (4 >> column)) != 0)
                        Fill(left + 11 + column * 3, y + row * 3, 3, 3, selected ? Color.Black : Color.White);
        }
    }
}
