using System.Linq;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public enum StationPhase
{
    Ready, Centering, Opening, Selecting, Closing, Beam, Clearing, Loading, Deploying, Releasing, WaitingForExit,
    PreparingWindow
}

/// <summary>X3 event 2F. The camera column and physical deck are independent.</summary>
[Entity("func_ride_armor_station")]
public sealed class RideArmorStation : Sprite, ISceneOverlayEntity
{
    private const string Sheet = nameof(RideArmorStation);
    [Property] public Vector StationCenter { get; set; }
    [Property] public int SelectorOffsetX { get; set; } = -88;
    public StationPhase Phase { get; private set; }
    public RideArmorModels Selection { get; private set; }
    public bool Disabled { get; internal set; }
    private int timer;
    private int approachAge;
    private int cursorAge;
    private byte releaseClock;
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
        // $03:D6DA seeds $34 from the occupied chassis until the window opens.
        Selection = (Engine.Player?.MountedVehicle as ChimeraRideArmor)?.Model ?? RideArmorModels.Chimera;
        cursorAge = 0;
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

        // Effect $11 advances while hidden. A row change restarts its script.
        cursorAge = (cursorAge + 1) & 15;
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
                // $03:D7EB skips both checks on foot. A mounted pilot
                // waits one more visit after the countdown reaches zero.
                if (armor != null)
                {
                    if (timer > 0) { timer--; return; }
                    if (Engine.Entities.Any(entity => entity is ICameraShakeSource { CameraShakeActive: true } &&
                        entity.Alive && !entity.MarkedToRemove && Engine.EntityLayout(entity) == Engine.EntityLayout(this)))
                        return;
                }
                if (Engine.Camera.FocusOn == player)
                {
                    cameraFocus = Engine.Entities.GetReferenceTo(player);
                    Engine.Camera.FocusOn = null;
                    Engine.Camera.StopMoving();
                }
                Phase = StationPhase.PreparingWindow;
                break;
            case StationPhase.PreparingWindow:
                // $03:D87B clears row zero on every opening. The inventory
                // controls navigation only after the 52 opening updates.
                Selection = RideArmorModels.Chimera;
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
                    if (next != Selection)
                    {
                        Play(0x1C);
                        Selection = next;
                        cursorAge = 1;
                    }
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
                // $03:DA02 and $03:DA0F precede the 120-tick load.
                if (--timer == 0) Enter(StationPhase.Loading, 122);
                break;
            case StationPhase.Loading:
                if (--timer == 0) Deploy(player, armor);
                break;
            case StationPhase.Deploying:
                if (--timer == 0)
                {
                    releaseClock = player.X3LogicCounter;
                    Enter(StationPhase.Releasing, 31);
                }
                break;
            case StationPhase.Releasing:
                // $03:DA7B waits for the signed timer to become negative.
                if (--timer < 0) Release();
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

    // $03:D88C and $03:DB86 write inclusive left/right pairs for each scanline.
    // The rows are identical across each active band, so one rectangle suffices.
    internal static (int Left, int Top, int Width, int Height) Window(
        StationPhase phase, int timer, int offset, int deckY)
    {
        if (phase is StationPhase.Opening or StationPhase.Selecting or StationPhase.Closing)
        {
            int radius = phase switch
            {
                StationPhase.Opening => 52 - timer,
                StationPhase.Closing => timer - 2,
                _ => 51
            };
            return radius < 0 ? default : (offset, deckY - 28 - radius, 33, radius * 2 + 1);
        }

        if (phase == StationPhase.Clearing && timer == 30) return (-1, 0, 3, deckY);
        if (phase == StationPhase.Beam)
            return timer >= deckY ? default : (-1, timer, 3, deckY - timer);
        int halfWidth = phase switch
        {
            StationPhase.Clearing => 31 - timer,
            StationPhase.Loading or StationPhase.Deploying => 31,
            StationPhase.Releasing => timer,
            _ => -1
        };
        return halfWidth < 0 ? default : (-halfWidth, 0, 2 * halfWidth + 1, deckY + 1);
    }

    // $03:DB11 sets CGWSEL=$90, CGADSUB=$7F. Inside the window the main
    // color is clipped to black, so fixed color addition is not halved.
    internal static Color BeamColor(byte clock, bool expanding)
    {
        int green = expanding ? 24 | (clock & 7) : 24;
        return new Color(198, green << 3 | green >> 2, 0);
    }

    // The SNES color window also covers OBJ pixels, including the newly deployed armor.
    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (!Visible || Phase is < StationPhase.Opening or > StationPhase.Releasing) return;

        var at = Origin.RoundToFloor();
        var top = Engine.Camera.LeftTop.Y.Floor();
        var band = Window(Phase, timer, SelectorOffsetX, at.Y.Floor() - top - 8);
        if (band.Width > 0 && band.Height > 0)
        {
            var color = Phase < StationPhase.Beam ? Color.Black :
                BeamColor(Phase == StationPhase.Releasing ? releaseClock : Engine.Player.X3LogicCounter,
                    Phase > StationPhase.Beam && !(Phase == StationPhase.Clearing && timer == 30));
            Engine.FillRectangle(new Box(at.X + band.Left, top + band.Top, band.Width, band.Height), color);
        }

        // $02:F481 gates the five OBJ effects on station byte $3A.
        if (Phase != StationPhase.Selecting) return;
        var frames = SpriteSheet.GetFrameSequence("StationSelector");
        for (int i = 0; i < Engine.RideArmorRows.Length; i++)
        {
            var model = (RideArmorModels)(1 << i);
            if ((Inventory & model) == 0) continue;
            var row = Engine.RideArmorRows[i];
            var point = at + (SelectorOffsetX + 16, row.Y);
            CurrentAnimation.Render(target, frames[row.Icon], point);
            if (model == Selection)
                CurrentAnimation.Render(target, frames[row.Cursor[cursorAge]], point);
        }
    }
}
