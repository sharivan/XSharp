using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>Stage-zero small objects. $14 owns the bikes, the vehicle
/// crossing the partner and the traffic. $10 owns the separate plumes.
/// $0A/01 displays READY after the landing without spawning X again.</summary>
internal sealed class X2IntroBike : Sprite
{
    internal const string RiderSheet = "X2.IntroXRide";
    internal const string ArmorSheet = "X2.IntroXArmor";
    internal const string BikeSheet = "X2.IntroXBike";
    internal const string PartnerSheet = "X2.IntroGreenBike";
    private const string TrafficSheet = "X2.IntroFlyby";
    internal enum Actor { Rider, Partner, Crossing, Flyby, Exhaust, RearPlume, FrontPlume, Smoke, Landing }
    private EntityReference<X2ActorDispatcher> dispatcher = null!;
    private EntityReference<X2IntroBike>? linked;
    private SnesObjectSlot slot;
    private bool retiring;
    private int interval;
    private byte queue;
    internal Actor Role { get; private set; }
    internal int State { get; private set; }
    internal int Pose { get; private set; }
    internal int Ticks { get; private set; }
    internal int Timer { get; private set; }
    internal ushort Address => slot.Address;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    protected override byte? OriginalObjectQueue => queue;

    [Precache]
    internal static void Precache()
    {
        RideChaserPilot.Precache(Engine);
        var fallback = typeof(X2IntroBike).Assembly;
        // The rider cells face left in the bank, but are drawn by Player
        // (default right), independently of the left-facing bike sprite.
        Engine.PrecacheObjectBank("Objects/X2/IntroXRide.bin", [RiderSheet], 0, 7, 0, 64, 64, 1, 96, fallback,
            mirrorHorizontally: true);
        Engine.PrecacheObjectBank("Objects/X2/IntroXArmor.bin", [ArmorSheet], 0, 16, 0, 64, 64, 1, 96, fallback,
            mirrorHorizontally: true);
        Engine.PrecacheObjectBank("Objects/X2/IntroXBike.bin", [BikeSheet], 156, 14, 0, 0, 64, 1, 96, fallback);
        Engine.PrecacheObjectBank("Objects/X2/IntroGreenBike.bin", [PartnerSheet], 54, 14, 0, 0, 64, 1, 96, fallback);
        Engine.PrecacheObjectBank("Objects/X2/IntroFlyby.bin", [TrafficSheet], 39, 10, 0, 0, 64, 1, 96, fallback);
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<X2IntroRoad>();
    }

    internal static X2IntroBike? TrySpawn(X2ActorDispatcher owner, Actor role, Vector origin = default,
        Vector velocity = default, X2IntroBike? link = null)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        X2IntroBike actor = Engine.Entities.Create<X2IntroBike>();
        if (!pool.TryAllocate(actor.Index, out actor.slot))
            throw new InvalidOperationException("Small object allocation changed during the opening.");
        actor.dispatcher = Engine.Entities.GetReferenceTo(owner);
        actor.linked = link == null ? null : Engine.Entities.GetReferenceTo(link);
        actor.Role = role;
        actor.SpriteSheetName = actor.PaletteName = role switch
        {
            Actor.Rider or Actor.RearPlume or Actor.FrontPlume => BikeSheet,
            Actor.Partner or Actor.Smoke => PartnerSheet,
            Actor.Landing => "Ready",
            _ => TrafficSheet
        };
        actor.Origin = actor.slot.ApplyFractions(origin.RoundToFloor());
        actor.Spawn();
        if (role == Actor.Exhaust) actor.Velocity = (velocity.X - FixedSingle.HALF, 0);
        return actor;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null)
            SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        retiring = false;
        State = Timer = Pose = Ticks = interval = queue = 0;
        Velocity = Vector.NULL_VECTOR;
        Direction = Role is Actor.Rider or Actor.Partner or Actor.Exhaust or Actor.RearPlume or Actor.FrontPlume
            ? Direction.RIGHT : Direction.LEFT;
        Animating = false;
        Visible = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Advance(true);
        // The first small-object pass selects +$12 after insertion.
        // $00:D88C submits X before the hull ($04) and partner ($08).
        if (queue != 0) RefreshObjectOrder();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Advance(false);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    public override void Render(IRenderTarget target)
    {
        if (Role != Actor.Landing) base.Render(target);
        else if (Visible) ReadyHUD.RenderStageSequence(Engine, Timer);
    }

    private void Advance(bool first)
    {
        if (retiring || dispatcher?.Target is not { Alive: true, MarkedToRemove: false } driver)
        {
            Kill();
            return;
        }
        var camera = Engine.Camera.EventScroll;
        bool draw = true;
        switch (Role)
        {
            case Actor.Rider: AdvanceBike(driver, first); break;
            case Actor.Partner: AdvancePartner(driver, camera, first); break;
            case Actor.Crossing: AdvanceCrossing(camera, first); break;
            case Actor.Flyby: AdvanceTraffic(camera, first); break;
            case Actor.Landing:
                if (first) Timer = ReadyHUD.StageSequenceLength;
                if (--Timer == 0) { Kill(); return; }
                Origin = camera + (128, 112);
                Visible = ReadyHUD.StageSequenceVisible(Timer);
                return;
            default:
                draw = AdvanceEffect(first);
                if (MarkedToRemove) return;
                break;
        }
        if (SpriteSheet?.GetFrameSequence("Original") != null) SetCurrentAnimationByName("Original", Pose);
        Animating = false;
        Visible = draw && CurrentAnimation != null && X2ActorCulling.IsInsideDrawWindow(
            Origin.X.Floor(), Origin.Y.Floor(), camera.X.Floor(), camera.Y.Floor());
    }

    private void AdvanceBike(X2ActorDispatcher driver, bool first)
    {
        queue = 4;
        if (first) Ticks = 16;
        bool braking = driver.BikeBraking;
        if (driver.PublishBike(Engine.Player.Origin))
        {
            // $F6B8 publishes before the last +12 and before retirement.
            Engine.PlayNativeSound(OriginalGame.X2, 0x29, "Vehicle Breakup", GetType().FullName);
            BreakBike(false);
            Origin += Velocity;
            retiring = true;
            return;
        }
        Origin = slot.ApplyFractions(driver.BikeOrigin);
        if (!braking && driver.BikeBraking)
        {
            TrySpawn(driver, Actor.RearPlume, link: this);
            TrySpawn(driver, Actor.FrontPlume, link: this);
            State = 6;
            Ticks = 8;
        }
        if (braking && --Ticks == 0)
        {
            Pose = System.Math.Min(2, Pose + 1);
            Ticks = 8;
        }
        if (driver.BikeDetached)
        {
            State = 2;
            Velocity = (12, 0);
        }
    }

    private void AdvancePartner(X2ActorDispatcher driver, Vector camera, bool first)
    {
        queue = 8;
        if (first) Ticks = 2;
        var player = Engine.Player.Origin;
        switch (State)
        {
            case 0:
                Origin = slot.ApplyFractions((camera.X.Floor() - 48, player.Y.Floor() - 10));
                if (player.X.Floor() >= 0x600)
                {
                    State = 2;
                    Velocity = (8, 0);
                }
                break;
            case 2:
                if (player.X.Floor() + 32 < Origin.X.Floor())
                {
                    State = 4;
                    var child = TrySpawn(driver, Actor.Crossing, Origin, link: this);
                    if (child != null) linked = Engine.Entities.GetReferenceTo(child);
                }
                Origin += Velocity;
                break;
            case 4:
                // Parent runs first and tests the crossing's prior position.
                if (linked?.Target is not { Alive: true } crossing || crossing.Origin.X.Floor() < Origin.X.Floor())
                {
                    State = 6;
                    driver.SpawnExplosion(Origin);
                    Timer = interval = 12;
                    Velocity = (5, 0);
                }
                Origin += Velocity;
                break;
            case 6:
                if (camera.X.Floor() + 96 >= Origin.X.Floor())
                {
                    State = 8;
                    Timer = 30;
                    break;
                }
                if (--Timer == 0)
                {
                    Timer = interval;
                    if (interval > 1) interval--;
                }
                Origin += Velocity;
                if ((driver.CurrentLogicCounter & 3) == 0 && TrySpawn(driver, Actor.Smoke) is { } effect)
                    effect.Origin = effect.slot.ApplyFractions(Nearby());
                break;
            case 8:
                if (--Timer == 0)
                {
                    retiring = true;
                    BreakBike(true);
                    break;
                }
                int tick = driver.CurrentLogicCounter;
                if ((tick & 3) == 0 && CanAllocate)
                {
                    if ((tick & 15) == 0) driver.SpawnExplosion(Nearby());
                    else driver.SpawnSilentExplosion(Nearby());
                }
                Origin += Velocity;
                break;
        }
        if (--Ticks == 0)
        {
            Pose ^= 1;
            Ticks = Pose == 0 ? 2 : 1;
        }
    }

    private Vector Nearby() => Origin.RoundToFloor() + ((Engine.RNG.NextValue() & 31) - 16, (Engine.RNG.NextValue() & 31) - 16);
    private static bool CanAllocate => Engine.Entities.Count < Consts.MAX_ENTITIES &&
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.HasFree;

    private void BreakBike(bool partner)
    {
        if (partner)
        {
            // $F863 replaces Y with the random table index before DEY.
            // Index zero or pool exhaustion ends this burst.
            int index;
            do
            {
                if (!CanAllocate) return;
                index = Engine.RNG.NextValue() & 7;
                Fragment((byte)(0x1A + (index < 4 ? index >> 1 : index - 2)));
            }
            while (index != 0);
            return;
        }
        for (int part = 0x24; part >= 0x22 && CanAllocate; part--) Fragment((byte)part);
        for (int i = 0; i < 16 && CanAllocate; i++) Fragment((byte)(0x20 + (Engine.RNG.NextValue() & 1)));
    }

    private void Fragment(byte subtype)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        X2EnemyDebris fragment = Engine.Entities.Create<X2EnemyDebris>();
        if (!pool.TryAllocate(fragment.Index, out var reserved))
            throw new InvalidOperationException("Small object allocation changed during a bike burst.");
        fragment.AssignNativeSlot(reserved);
        fragment.ConfigureIntro(Origin, subtype);
        fragment.Spawn();
    }

    private void AdvanceCrossing(Vector camera, bool first)
    {
        if (first)
        {
            queue = 4;
            Pose = 5;
            Ticks = 16;
            Origin = slot.ApplyFractions((camera.X.Floor() + 304, Origin.Y.Floor()));
            Velocity = (-4, 0);
        }
        switch (State)
        {
            case 0:
                if (linked?.Target is not { Alive: true } partner || partner.Origin.X.Floor() >= Origin.X.Floor()) State = 2;
                Origin += Velocity;
                break;
            case 2:
                State = 4;
                break;
            default:
                if (!Visible) retiring = true;
                Origin += Velocity;
                break;
        }
    }

    private void AdvanceTraffic(Vector camera, bool first)
    {
        if (first)
        {
            // $F9B6/$F9D4 run in the small-object pass, not at allocation.
            int kind = Engine.RNG.NextValue() & 3;
            Pose = kind + 3;
            Ticks = 16;
            queue = kind switch { 0 => 6, 3 => 2, _ => 4 };
            Origin = slot.ApplyFractions((camera.X.Floor() + 304, 592 + (Engine.RNG.NextValue() & 63)));
            Velocity = (-4 * (kind + 1), 0);
            if (kind == 3) Engine.PlayNativeSound(OriginalGame.X2, 0x2F, "Passing vehicle", GetType().FullName);
        }
        if (camera.X.Floor() >= Origin.X.Floor()) retiring = true;
        Origin += Velocity;
    }

    private bool AdvanceEffect(bool first)
    {
        if (first)
        {
            Pose = Role switch { Actor.RearPlume => 6, Actor.FrontPlume => 3, Actor.Smoke => 8, _ => 0 };
            Ticks = Role == Actor.FrontPlume ? 2 : 1;
            if (Role == Actor.Smoke) queue = 6;
            return false;
        }
        if (Role is Actor.RearPlume or Actor.FrontPlume)
        {
            if (linked?.Target is not { Alive: true, MarkedToRemove: false } bike)
            {
                Kill();
                return false;
            }
            Origin = slot.ApplyFractions(bike.Origin.RoundToFloor());
            if (--Ticks == 0)
            {
                int start = Role == Actor.RearPlume ? 6 : 3;
                Pose = start + (Pose - start + 1) % 3;
                Ticks = Role == Actor.FrontPlume ? 2 : 1;
            }
            return true;
        }
        if (Role == Actor.Exhaust)
        {
            Origin += Velocity;
            Pose = Pose == 2 ? 7 : Pose + 1;
            if (Pose <= 9) return true;
        }
        else
        {
            if (--Ticks > 0) return true;
            Ticks = 2;
            if (Pose < 13) { Pose++; return true; }
        }
        Kill();
        return false;
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
