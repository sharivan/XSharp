namespace XSharp.Engine.Entities.Enemies.Bosses.Bosspider;

using System;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

public enum BosspiderState
{
    INTRODUCING,
    WAITING,
    DESCENDING,
    TRAVERSING,
    VULNERABLE,
    RETREATING,
    SPAWNING,
    DYING,
    ENTERING
}

public partial class Bosspider : FortressBoss, IFSMEntity<BosspiderState>
{
    public const int ROUTE_ROWS = 8;
    public const int WAIT_FRAMES = 48;
    public const int ROUTE_PREVIEW_FRAMES = 60;
    public const int VULNERABLE_FRAMES = 24;
    public const int SPAWNING_FRAMES = 32;
    public const int SPAWN_FRAME = 16;
    public const int CONTACT_DAMAGE = 8;
    public static readonly Box HITBOX = ((0, -10), (-26, -19), (26, 19));

    public static readonly Box OPEN_HITBOX = ((0, -10), (-16, -22), (16, 22));

    private const string BridgePalette = "Bosspider.Bridge";

    [Precache]
    internal static void Precache()
    {
        // $86:AF43 loads two rows at OBJ 4. The body and brood use the
        // first row, the small slots drawing the eight bridges use OBJ 5.
        var assembly = typeof(Bosspider).Assembly;
        Engine.PrecacheIndexedObjectGroup(assembly, "Bosspider", "X1Fortress.9F.bin", maxHeight: 96);
        Engine.PrecacheObjectPalette(BridgePalette, "X1Fortress.9F.Bridge.bin", assembly);
    }

    private Vector arenaOffset;
    private int[] bridges = new int[ROUTE_ROWS];
    private EntityReference<Petitpider>[] children = new EntityReference<Petitpider>[4];
    private NativeSpriteAnimation body = new(), span = new();
    private BosspiderState resumeAfterSpawning;
    private FixedSingle travelSpeed, descentStep;
    private byte movementSoundDelay, previousMarker;
    private int enterDelay, waitLeft, previewAge;
    private bool chooseLane, skipSpawn, checkedLaunch, previewing;
    private Animation bridge;

    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => PaletteName switch
    {
        "flashingPalette" => 0,
        BridgePalette => 5,
        _ => 4
    };

    // $82:DCB7 clears the palette bits for a surviving hit. $DCCC
    // restores them on the next miss. The +$3F timer never hides the body.
    protected override bool UsesSingleHitFlash => false;

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health > 0) PaletteName = "flashingPalette";
    }

    protected override void AdvanceInvincibility()
    {
        // A pellet can connect before PostThink. $82:DCB7 leaves +$3F at
        // 24 on that pass. Only a later pass decrements the counter.
        if (PaletteName != "flashingPalette")
            base.AdvanceInvincibility();
    }

    protected override bool OnPreThink()
    {
        if (PaletteName == "flashingPalette") PaletteName = SpriteSheetName;
        return base.OnPreThink();
    }

    public BosspiderState State
    {
        get => GetState<BosspiderState>();
        set => SetState(value);
    }

    // USA ROM $86:D6A2. The thresholds are tested before each new route.
    public static FixedSingle GetTravelSpeed(int health)
    {
        return health >= 16 ? 4 : health >= 8 ? 5 : 6;
    }

    // USA ROM $82:DD38..DD98. A bridge joins lane n with lane n + 1.
    public static int SelectBridge(int previous, int random)
    {
        int candidate = random & (previous < 0 ? 3 : 1);
        if (candidate == 3)
            candidate = 0;
        return previous switch
        {
            0 => candidate == 0 ? 1 : 2,
            1 => candidate == 0 ? 2 : 0,
            _ => candidate
        };
    }

    public static int GetLaneX(int lane)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(lane);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(lane, 3);
        return 56 + lane * 48;
    }

    public static int GetBridgeY(int row)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, ROUTE_ROWS);
        return 299 + row * 16;
    }

    protected override void OnCreateResources()
    {
        if (ResourcesCreated) return;
        base.OnCreateResources();
        bridge = Animations.Create("Original", Vector.NULL_VECTOR, 1, 1, startOn: false);
        bridge.Name = "Bridge";
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = "Bosspider";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        CheckCollisionWithWorld = false;
        ContactDamage = CONTACT_DAMAGE;
        InvincibilityFrames = VULNERABLE_FRAMES;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";

        SetupStateArray<BosspiderState>();
        RegisterState(BosspiderState.INTRODUCING, OnIntroducing, -1);
        RegisterState(BosspiderState.ENTERING, OnEntering, -1);
        RegisterState(BosspiderState.WAITING, OnWaiting, -1);
        RegisterState(BosspiderState.DESCENDING, OnDescending, -1);
        RegisterState(BosspiderState.TRAVERSING, OnTraversing, -1);
        RegisterState(BosspiderState.VULNERABLE, OnVulnerable, -1);
        RegisterState(BosspiderState.RETREATING, OnRetreating, -1);
        RegisterState(BosspiderState.SPAWNING, OnSpawning, -1);
        RegisterState(BosspiderState.DYING, OnDefeat, -1);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        // Event $63 is on the rightmost lane, 32 pixels above the viewport.
        arenaOffset = (Origin.X - Origin.X % Consts.SCENE_SIZE, Origin.Y - 224);
        Array.Clear(children);
        ResetDestruction();
        Array.Clear(bridges);
        Velocity = Vector.NULL_VECTOR;
        HitResponse = HitResponse.REFLECT;
        previewing = skipSpawn = checkedLaunch = chooseLane = false;
        previousMarker = 0;
        movementSoundDelay = 4;
        enterDelay = previewAge = 0;
        waitLeft = WAIT_FRAMES;
        travelSpeed = 4;
        descentStep = FixedSingle.FromSubpixels(0x280);
        body.Select(0);
        Visible = Animating = false;
        State = BosspiderState.INTRODUCING;
    }

    // The original moves before probing the bridge, the floor and the child
    // trigger. A generic post-think displacement would apply the new axis early.
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => HITBOX;

    private void Present()
    {
        if (CurrentAnimation != null)
            CurrentAnimation.CurrentFrame = body.Frame;
    }

    protected override void OnHealthFilled() => enterDelay = 3;

    private void OnIntroducing(EntityState state, long frame)
    {
        if (frame == 60)
            StartHealthFilling();
        // $82:DC03 sees full HP on the next alternate visit after the final increment.
        if (enterDelay == 0 || --enterDelay != 0) return;
        body.Select(0);
        Present();
        Visible = true;
        State = BosspiderState.ENTERING;
        OnStartBattle();
    }

    private void OnEntering(EntityState state, long frame)
    {
        if (frame == 16)
        {
            Velocity = Vector.NULL_VECTOR;
            State = BosspiderState.WAITING;
            return;
        }
        Velocity = (0, descentStep);
        Origin += Velocity;
        body.Tick();
        Present();
    }

    private void OnWaiting(EntityState state, long frame)
    {
        if (chooseLane)
        {
            chooseLane = false;
            Origin = (arenaOffset.X + GetLaneX(3 - (Engine.RNG.NextValue() & 3)), Origin.Y);
            travelSpeed = descentStep = GetTravelSpeed((int)Health);
            checkedLaunch = false;
            waitLeft = WAIT_FRAMES;
            return;
        }

        if (Origin.Y < arenaOffset.Y + 256)
        {
            Velocity = (0, descentStep);
            Origin += Velocity;
            body.Tick();
            Present();
            return;
        }

        Velocity = Vector.NULL_VECTOR;
        if (!checkedLaunch)
        {
            checkedLaunch = true;
            if (!skipSpawn && (Engine.RNG.NextValue() & 3) == 0)
            {
                skipSpawn = true;
                BeginSpawning(BosspiderState.RETREATING);
                return;
            }
            skipSpawn = false;
        }

        if (waitLeft > 0)
        {
            if (--waitLeft == 0)
                body.Select(0);
            else
                body.Tick();
            Present();
            return;
        }

        if (!previewing)
        {
            // $82:DD31 includes a ninth allocation at row $FF. It still
            // advances the RNG, but its Y word is outside the arena.
            int previous = -1;
            for (int row = ROUTE_ROWS - 1; row >= 0; row--)
                bridges[row] = previous = SelectBridge(previous, Engine.RNG.NextValue());
            Engine.RNG.NextValue();
            span.Select(7);
            previewAge = 0;
            previewing = true;
            return;
        }

        if (++previewAge <= 4)
            span.Tick();
        else if (previewAge == 5)
            SetBridgeMaps(true);
        else if (previewAge > ROUTE_PREVIEW_FRAMES)
            State = BosspiderState.DESCENDING;
    }

    private Vector BridgeCenter(int row) =>
        arenaOffset + (GetLaneX(bridges[row]) + 24, GetBridgeY(row));

    // $82:E2C6 and E2FE replace the two ends and both middle cells once the
    // marker animation has run. Local writes keep the rest of the stage intact.
    private void SetBridgeMaps(bool connected)
    {
        if (Engine.CurrentGame != Content.OriginalGame.X1 || Engine.CurrentStage != 9)
            return;

        var layout = Engine.World.ForegroundLayout;
        var left = Engine.ResolveLevelMap("ForegroundTilemap", connected ? 0xA6 : 0xA5);
        var middle = Engine.ResolveLevelMap("ForegroundTilemap", connected ? 0xA7 : 0);
        var right = Engine.ResolveLevelMap("ForegroundTilemap", connected ? 0xA8 : 0xA5);
        for (int row = 0; row < bridges.Length; row++)
        {
            var center = BridgeCenter(row) + Consts.WORLD_OFFSET;
            layout.SetMapLocal(center + (-32, 0), left);
            layout.SetMapLocal(center + (-16, 0), middle);
            layout.SetMapLocal(center, middle);
            layout.SetMapLocal(center + (16, 0), right);
        }
    }

    // $82:E0EF looks 16 pixels up and eight behind horizontal motion.
    // The bridge is sampled in 16-pixel cells. A second visit to the
    // same end does not cause a turn and fractions survive a turn.
    private byte ProbeBridge()
    {
        var point = Origin - arenaOffset;
        int x = point.X.Floor() + (Velocity.X < 0 ? 8 : Velocity.X > 0 ? -8 : 0);
        if (Engine.CurrentGame == Content.OriginalGame.X1 && Engine.CurrentStage == 9)
        {
            var address = arenaOffset + (x, point.Y.Floor() - 16) + Consts.WORLD_OFFSET;
            return (byte)(Engine.World.ForegroundLayout.GetMapFrom(address)?.CollisionData ?? 0);
        }
        // Isolated actors outside the fortress have no room tilemap.
        int row = ((point.Y.Floor() - 16) >> 4) - (GetBridgeY(0) >> 4);
        if ((uint)row >= ROUTE_ROWS) return 0;
        int col = (x >> 4) - (GetLaneX(bridges[row]) >> 4);
        return col switch { 0 => 0x14, 1 or 2 => 0x15, 3 => 0x16, _ => 0 };
    }

    private void OnDescending(EntityState state, long frame) => Travel(true);
    private void OnTraversing(EntityState state, long frame) => Travel(false);

    private void Travel(bool down)
    {
        UpdateMovementSound();
        if (down)
            Velocity = (0, descentStep);
        Origin += Velocity;
        body.Tick();
        if (down && Origin.Y >= arenaOffset.Y + 432)
        {
            Velocity = Vector.NULL_VECTOR;
            body.Select(9);
            State = BosspiderState.VULNERABLE;
        }
        else
        {
            byte marker = ProbeBridge();
            if (marker != previousMarker && marker is 0x14 or 0x16)
            {
                if (down)
                {
                    Velocity = (marker == 0x14 ? travelSpeed : -travelSpeed, 0);
                    State = BosspiderState.TRAVERSING;
                }
                else
                {
                    descentStep = travelSpeed;
                    Velocity = (0, descentStep);
                    State = BosspiderState.DESCENDING;
                }
            }
            previousMarker = marker;
            var player = Engine.Player;
            if (player != null && Origin.Y - arenaOffset.Y < 378 &&
                System.Math.Abs(player.Origin.Y.Floor() - Origin.Y.Floor()) < 32 && FreeChildSlot() >= 0)
                BeginSpawning(State);
        }
        Present();
    }

    private void OnVulnerable(EntityState state, long frame)
    {
        // $82:DF4F tests the previous marker before ticking the new image.
        if (frame >= VULNERABLE_FRAMES)
        {
            HitResponse = HitResponse.REFLECT;
            State = BosspiderState.RETREATING;
            body.Select(0);
            if (previewing)
            {
                SetBridgeMaps(false);
                span.Select(8);
            }
        }
        else
        {
            HitResponse = HitResponse.ACCEPT;
            if ((body.Flags & 0x80) != 0) body.Select(1);
        }
        body.Tick();
        Present();
    }

    private void UpdateMovementSound()
    {
        // $82:DDB8..DDC6 and DE00..DE0C share $2F, including across route direction changes.
        if (movementSoundDelay == 0)
        {
            PlayNativeSound(0x43, "Bosspider movement");
            movementSoundDelay = 4;
        }
        movementSoundDelay--;
    }

    private void OnRetreating(EntityState state, long frame)
    {
        if (previewing)
        {
            if ((span.Flags & 0x80) == 0) span.Tick();
            else previewing = false;
        }

        if (Origin.Y < arenaOffset.Y + 224)
        {
            Velocity = Vector.NULL_VECTOR;
            chooseLane = true;
            State = BosspiderState.WAITING;
        }
        else
        {
            Velocity = (0, -3);
            Origin += Velocity;
        }
        body.Tick();
        Present();
    }

    private int FreeChildSlot()
    {
        for (int slot = 0; slot < children.Length; slot++)
        {
            Petitpider child = children[slot];
            if (child == null || child.MarkedToRemove || !(child.Alive || child.Spawning))
                return slot;
        }
        return -1;
    }

    private Vector savedVelocity;

    private void BeginSpawning(BosspiderState resume)
    {
        resumeAfterSpawning = resume;
        savedVelocity = Velocity;
        Velocity = Vector.NULL_VECTOR;
        State = BosspiderState.SPAWNING;
    }

    private void OnSpawning(EntityState state, long frame)
    {
        if (frame + 1 == SPAWN_FRAME)
        {
            // The tuple cursor counts down from the end of the table.
            for (int i = children.Length - 1; i >= 0; i--)
            {
                int slot = FreeChildSlot();
                if (slot < 0) break;
                Petitpider child = Engine.Entities.Create<Petitpider>(new
                {
                    Shooter = this,
                    Variant = Petitpider.GetSpawnVariant(i),
                    Origin = Origin + Petitpider.GetSpawnOffset(i),
                    InitialVelocity = Petitpider.GetSpawnVelocity(i)
                });
                if (child == null) break;
                children[slot] = Engine.Entities.GetReferenceTo(child);
                child.Spawn();
            }
        }
        else if (frame + 1 == SPAWNING_FRAMES)
        {
            State = resumeAfterSpawning;
            Velocity = savedVelocity;
            body.Select(0);
            Present();
        }
    }

    public override void Render(IRenderTarget target)
    {
        if (Alive && Visible && !MarkedToRemove && previewing && !Exploding && bridge != null &&
            (State == BosspiderState.RETREATING || previewAge < 5))
        {
            string bodyPalette = PaletteName;
            try
            {
                PaletteName = BridgePalette;
                bridge.CurrentFrame = span.Frame;
                for (int row = 0; row < bridges.Length; row++)
                {
                    bridge.Offset = BridgeCenter(row) - PixelOrigin;
                    bridge.Render(target);
                }
            }
            finally
            {
                PaletteName = bodyPalette;
            }
        }

        base.Render(target);
    }
}
