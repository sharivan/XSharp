using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X1.Rt55JClawControl.Action;

namespace XSharp.Bosses.X1;

internal sealed class Rt55JClaw : Enemy, IX1HostileProjectile, IRt55JClawScene, ICameraShakeSource, IMovieActorState
{
    private EntityReference<Rt55J> body;
    private X1HorizontalShakeControl pulse = new();
    private bool grab, throwing;
    private long initialized;
    internal Rt55JClawControl Control { get; private set; } = new();
    internal Rt55J Body => body;
    internal ushort Slot => CameraEventSlotAddress;
    public override int ControllerPriority => -2;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override byte? OriginalObjectQueue => 2;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    public Vector CameraShakeOffset => (pulse.Offset, 0);

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = (byte)Control.Phase, Control.Step, Control.Anchor, Control.CanGrab,
        Control.Horizontal, Control.Upward, timer = Control.Remaining, Control.PausedLinks,
        Control.PoseClock.Image, Control.PoseClock.Cursor, Control.PoseClock.Marker,
        Control.PoseClock.Remaining, throwing, CameraShakeOffset
    };

    internal static bool Request(Rt55J owner, bool throwing)
    {
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!slots.Pool.HasFree || !Engine.Entities.TryCreate<Rt55JClaw>(out var created))
            return false;
        var claw = created.Target;
        if (!slots.TryAdmitX1Actor(claw, owner.Control.Center + (0, 11)))
            throw new InvalidOperationException("Lost the reserved RT-55J claw record.");
        claw.body = Engine.Entities.GetReferenceTo(owner);
        claw.throwing = throwing;
        // $81:CF38 draws only after a successful first request. Both
        // directions use the same test on bits zero and three.
        claw.grab = !throwing && owner.Parameter == 0 && (Engine.RNG.NextValue() & 9) != 9;
        claw.Spawn();
        return true;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<Rt55JLink>();
        Engine.PrecacheEntityAssets<Rt55JDragDust>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Rt55J.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Body is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        initialized = Engine.FrameCounter;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.REFLECT;
        Health = 1;
        ContactDamage = throwing || grab ? 0 : 2;
        Control.Initialize(Origin, Body.Control.Right, grab, throwing);
        Origin = Control.Center;
        Direction = Body.Direction;
        for (int ordinal = 1; ordinal <= 10; ordinal++)
            if (!Rt55JLink.Request(this, ordinal))
                break;
        if (throwing)
            Body.Pin(PixelOrigin);
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (MarkedToRemove || Engine.Paused || Engine.FrameCounter == initialized)
            return;
        pulse.Advance();
        Control.Tick(this);
        if (MarkedToRemove)
            return;
        Origin = Control.Center;
        if (Control.Phase == Phase.Detached)
        {
            if (!Visible)
            {
                Kill();
                return;
            }
        }
        else
        {
            if (Visible)
                Contacts();
            if (Body is not { Alive: true, MarkedToRemove: false, Defeated: false })
            {
                if (Body is { } owner && Engine.Player?.CaptureOwner == owner)
                    Engine.Player.ReleaseCaptureIntoFall(owner);
                Control.Detach();
            }
        }
        Present();
    }

    private void Contacts()
    {
        CheckOriginalWeapons(true);
        if (Engine.Player is not { Alive: true, Dying: false, NoClip: false, IsCaptured: false } player ||
            !IntersectsHitboxes(player))
            return;
        if (Control.CanGrab && Body is { Alive: true, MarkedToRemove: false } owner)
        {
            if (!player.IsDamageImmune && !player.TakingDamage && player.TryCapture(owner))
            {
                player.ShowCapturedHurtPose(owner);
                Control.Capture();
            }
        }
        else if (!throwing)
            Hurt(player, ContactDamage);
    }

    private void Present()
    {
        if (!throwing && !Control.CanGrab)
            ContactDamage = 2;
        Velocity = Control.Velocity;
        SetCurrentAnimationByName("Original", Control.PoseClock.Image);
        Animating = false;
        Visible = InX1Viewport();
    }

    byte IRt55JClawScene.Material(int x, int y) => Rt55J.MaterialAt(x, y);
    byte IRt55JClawScene.Roll() => (byte)Engine.RNG.NextValue();
    bool IRt55JClawScene.PlayerLocked => Engine.Player is { IsCaptured: true } or { InputLocked: true };
    int IRt55JClawScene.Clock => Engine.Player?.X1LogicPhase ?? (int)Engine.FrameCounter;
    void IRt55JClawScene.PlaceCaptive(Vector position) => Body?.Pin(position);
    void IRt55JClawScene.Pull(int pixels) => Body?.Pull(pixels);

    void IRt55JClawScene.Return(bool captured)
    {
        Body?.Control.ReturnClaw(captured);
        Origin = Control.Center;
        Kill();
    }

    void IRt55JClawScene.StrikeWall(bool carrying)
    {
        pulse.Begin(16, 3, 1);
        if (carrying && Body is { } owner && Engine.Player is { } player && player.CaptureOwner == owner)
        {
            player.ReleaseCaptureIntoFall(owner);
            Hurt(player, 2);
        }
    }

    void IRt55JClawScene.DragDust()
    {
        if (Body is { } owner)
            Rt55JDragDust.Emit(owner.PixelOrigin + (Control.Right ? 16 : -16, 32));
    }

    protected override Box GetHitbox() => new(-8, -12, 16, 24);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
}

internal sealed class Rt55JDragDust : X1ExpandingSmoke
{
    public override bool InitializeInCurrentUpdate => true;
    internal static void Emit(Vector center)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<Rt55JDragDust>(out var created))
            return;
        var dust = created.Target;
        dust.NativeSlot = slot;
        dust.Origin = center;
        Engine.RetainX1SmallEffectPosition(dust, slot);
        dust.Spawn();
    }
}
