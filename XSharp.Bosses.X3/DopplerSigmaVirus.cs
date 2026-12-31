using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>$05:9F77. The rotation and scale worker runs before the
/// first dynamic event request. An occupied event pool keeps this
/// record alive and retries on the next pass.</summary>
[XSharp.Serialization.Serializable]
public sealed class DopplerVirusControl
{
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Phase { get; private set; }
    public int Timer { get; private set; }
    public int Scale { get; private set; }
    public int Angle { get; private set; }
    public bool Active { get; private set; }
    public int Worker { get; private set; }
    public int Transfer { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool Ready => Action == 2 && Step == 0 && Phase == 4 && Timer == 0;

    public Vector Center { get; private set; }

    // $05:A0DC returns the contact request before the next player pass.
    // Keep +05,+08 separate from $0884,$0886: the camera can have moved.
    public bool Advance(bool allocated, Vector camera, Vector player, int clock,
        Box? playerBox = null, bool protectedPlayer = false)
    {
        Transfer = Worker = 0;
        if (Action == 0)
        {
            switch (Step)
            {
                case 0:
                    Step = 2;
                    break;
                case 2:
                    X = 128;
                    Y = 72;
                    Center = camera + (X, Y);
                    Active = true;
                    Timer = 126;
                    Transfer = 0xA2;
                    Step = 4;
                    break;
                case 4:
                    if (--Timer == 0)
                    {
                        Transfer = 0xA4;
                        Step = 6;
                    }
                    break;
                case 6:
                    Worker = 16;
                    Action = 2;
                    Step = 0;
                    break;
            }
            return false;
        }

        if (Action != 2) return false;
        Worker = 16;
        if (Step == 0)
        {
            switch (Phase)
            {
                case 0:
                    Angle = (Angle + 3) & 127;
                    if (++Scale == 112) Phase = 2;
                    break;
                case 2:
                    Angle += 3;
                    if (Angle >= 128)
                    {
                        Angle = 0;
                        Phase = 4;
                        Timer = 120;
                    }
                    break;
                case 4:
                    if (Timer > 0) Timer--;
                    else if (allocated)
                    {
                        Step = 2;
                        Phase = 0;
                    }
                    break;
            }
            return false;
        }

        bool contact = false;
        switch (Phase)
        {
            case 0:
                if ((camera.Y.Floor() >> 8) < 8) Phase = 2;
                break;
            case 2:
                if (!protectedPlayer)
                {
                    if (playerBox is Box target && X3BusterControl.Intersects(
                        new Box(Center, (-24, -24), (24, 24)), target))
                    {
                        Phase = 4;
                        contact = true;
                    }
                    else
                    {
                        X = (X + (X >= (player.X.Floor() & 255) ? -1 : 1)) & 255;
                        if (Y < 128) Y += ((player.Y.Floor() + 8) & 255) < Y ? -1 : 1;
                    }
                }
                Shrink(clock);
                break;
            case 4:
                Y = (Y - 2) & 255;
                if (Y < 32) Phase = 2;
                Shrink(clock);
                break;
            case 6:
                X += System.Math.Sign(16 - X);
                if (Y > 32)
                {
                    Y--;
                    break; // $05:A1AE returns before testing $09CC.
                }
                if (Y < 32) Y++;
                if ((clock & 3) == 0 && Scale > 0) Scale--;
                break;
        }
        Center = camera + (X, Y);
        if (camera.Y.Floor() == 0x600)
        {
            Action = 4;
            Active = false;
        }
        else if (camera.Y.Floor() < 0x680) Phase = 6;
        return contact;
    }

    private void Shrink(int clock)
    {
        if ((Scale & 128) != 0)
        {
            Scale = 0;
            Phase = 6;
        }
        else if ((clock & 15) == 0 && Scale > 0) Scale--;
    }
}

public sealed class DopplerSigmaVirus : Enemy, IMovieActorState, ISceneOverlayEntity
{
    public DopplerVirusControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x60, Control.Action, Control.Step, Control.Phase, Control.Active, Control.Timer,
        Control.Scale, Control.Angle, Control.Worker, Control.Transfer, Control.X, Control.Y, Control.Center
    };

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        Engine.PrepareX3Virus();
        Engine.PrecacheEntityAssets<DopplerSigmaAscent>();
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        // $05:A066 only prepares the first buffer. $05:A27C enables
        // high-priority BG3 on the following visit.
        if (!Alive || MarkedToRemove || !Control.Active || Control.Action != 2 ||
            Control is { Step: 0, Phase: 0, Scale: 0 }) return;
        Engine.DrawX3Virus(Control.Center, (byte)Control.Angle, (byte)Control.Scale);
    }

    internal static bool TryEnter()
    {
        if (!CameraEventSpawner.TryCreateX3Enemy(Vector.NULL_VECTOR, out DopplerSigmaVirus actor)) return false;
        actor.Spawn();
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Visible = Animating = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(64);
        ContactDamage = 2;
        Control = new();
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (Control.Action == 4 || Engine.Player is not { Alive: true, Dying: false } player)
        {
            Kill();
            return;
        }

        var camera = Engine.WorldCameraLeftTop.RoundToFloor();
        bool contact = Control.Advance(Control.Ready && DopplerSigmaAscent.TryEnter(), camera, player.PixelOrigin,
            player.X3LogicCounter, Engine.X3VirusAvailable && player.CheckTouchingEntities ? player.Hitbox : null,
            player.IsDamageImmune || player.TakingDamage);
        if (Control.Active) PlaceWithoutCollision(Control.Center);
        if (contact)
        {
            PlayNativeSound(0x0D, "Virus contact");
            // $04:D1CA is the same falling/grounded wait as Snow Rider.
            // Only the independent damage band can end it with a recoil.
            if (Engine.X3RiseAvailable && Engine.Entities.OfType<DopplerSigmaSurface>().FirstOrDefault(
                s => s.Alive && !s.MarkedToRemove && !s.SolidBand && s.Control.Action == 2) is { } band)
                player.BeginIceWait(band);
        }
    }
}

[XSharp.Serialization.Serializable]
public sealed class DopplerAscentControl
{
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int Top { get; private set; }
    public int Bottom { get; private set; }
    public Vector Background { get; private set; }

    public bool Advance(int cameraX, int playerX, int top, int bottom)
    {
        if (Action == 0)
        {
            Action = 2;
            Timer = 248;
            Top = top;
            Bottom = bottom;
            return false;
        }
        if (Action != 2) return false;
        switch (Step)
        {
            case 0:
                if (--Timer > 0) Background = (cameraX, Background.Y + 1);
                else Step = 2;
                break;
            case 2:
                Background = (cameraX, Background.Y);
                Top = (top - 1) & 65535;
                Bottom = (bottom - 1) & 65535;
                if (Bottom == 0x0600) Step = 4;
                return true;
            case 4:
                Background = (cameraX, Background.Y);
                if (playerX >= 0x0900) Action = 4;
                break;
        }
        return false;
    }
}

/// <summary>The type 2 / $20 event has no map placement. Its update
/// order and slot lifetime are independent of enemy $60.</summary>
public sealed class DopplerSigmaAscent : Sprite, IMovieActorState, IBackgroundScrollSource
{
    public DopplerAscentControl Control { get; private set; } = new();
    // $1D48 writes after the room rectangle at $1D38. Dynamic allocation
    // and an earlier vacancy in the event pool can reverse their order.
    public override int ControllerPriority => Control.Step == 2 ? 1 : 0;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public bool ControlsBackground => Alive && !MarkedToRemove;
    public Vector BackgroundCameraPosition => Control.Background;
    public bool RepeatHorizontally => false;
    public bool UpperBackgroundOverActors => true;
    public bool TryDrawBackground(int layer) => Engine.DrawX3Rise(layer, Control.Background);
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "events", dispatch = 0x20, Control.Action, Control.Step, Control.Timer,
        Control.Top, Control.Bottom, Control.Background
    };

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        Engine.PrepareX3Rise();
        Engine.PrecacheEntityAssets<DopplerSigmaSurface>();
    }

    internal static bool TryEnter()
    {
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.X3StageControllers(Engine) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<DopplerSigmaAscent>(out var reference))
            return false;
        var actor = reference.Target;
        if (slots != null && !slots.TryReserveUntilDeath(actor, out _))
            throw new InvalidOperationException("Event allocation changed during the enemy sweep.");
        actor.Origin = (1920, 2624);
        actor.Spawn();
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Visible = Animating = false;
        CanGoOutOfMapBounds = true;
        Control = new();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        if (Control.Action == 4 || Engine.Player is not { Alive: true, Dying: false } player)
        {
            Kill();
            return;
        }
        if (Control.Action == 0 && Engine.Entities.OfType<DopplerSigmaAscent>().Any(a =>
            a != this && a.Alive && !a.MarkedToRemove && a.Control.Action == 2))
        {
            Kill();
            return;
        }
        if (Control.Action == 0) DopplerSigmaSurface.Request();
        var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault(c => c.Alive);
        var current = controller?.RequestedSceneBounds ?? Engine.CameraConstraintsBox;
        int top = current.Top.Floor();
        int bottom = current.Bottom.Floor() - Engine.Camera.Height.Floor();
        // $03:DDEC refreshes the room's requested limits while X stands on
        // the floor. $39:C15B..C16A decrements the effective pair instead,
        // then writes both pairs. A free camera leaves that clock to $20.
        if (Control.Step == 2)
        {
            bool follows = controller != null && !Engine.NoCameraConstraints &&
                !Engine.Camera.NoConstraints && Engine.Camera.FocusOn == player;
            top = follows ? controller.EffectiveBounds.MinY : Control.Top;
            bottom = follows ? controller.EffectiveBounds.MaxY : Control.Bottom;
        }
        if (Control.Advance(Engine.Camera.Left.Floor(), player.PixelOrigin.X.Floor(), top, bottom) &&
            controller?.TrySetVerticalSceneBounds(Control.Top, Control.Bottom) != true)
            Engine.CameraConstraintsBox = new Box(current.Left, Control.Top, current.Width,
                Control.Bottom - Control.Top + Engine.Camera.Height);
    }
}
