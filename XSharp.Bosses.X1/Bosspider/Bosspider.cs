namespace XSharp.Engine.Entities.Enemies.Bosses.Bosspider;

using System;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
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
    DYING
}

public class Bosspider : Boss, IFSMEntity<BosspiderState>
{
    public override bool UsesSigmaBossMusic => true;

    public const int ROUTE_ROWS = 8;
    public const int WAIT_FRAMES = 48;
    public const int ROUTE_PREVIEW_FRAMES = 60;
    public const int VULNERABLE_FRAMES = 24;
    public const int SPAWNING_FRAMES = 32;
    public const int SPAWN_FRAME = 16;
    public const int CONTACT_DAMAGE = 8;
    public static readonly Box HITBOX = ((0, -10), (-26, -19), (26, 19));

    public static readonly Box OPEN_HITBOX = ((0, -10), (-16, -22), (16, 22));

    private static readonly Color[] PALETTE =
    [
        Color.Transparent,
        Color.FromBgra(0xFF2838B0), Color.FromBgra(0xFF287858),
        Color.FromBgra(0xFF303030), Color.FromBgra(0xFF38B8A0),
        Color.FromBgra(0xFF5078E0), Color.FromBgra(0xFF686868),
        Color.FromBgra(0xFF7020B0), Color.FromBgra(0xFF888888),
        Color.FromBgra(0xFF98C0F8), Color.FromBgra(0xFFA830E0),
        Color.FromBgra(0xFFB0B0B0), Color.FromBgra(0xFFD080F0),
        Color.FromBgra(0xFFF02810), Color.FromBgra(0xFFF0F0F0),
        Color.FromBgra(0xFFF880F8)
    ];

    [Precache]
    internal static void Precache()
    {
        var palette = Engine.PrecachePalette("BosspiderPalette", PALETTE);
        var sheet = Engine.CreateSpriteSheet("Bosspider", true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(Bosspider).Assembly, "Sprites.Enemies.Bosses.X1.Bosspider.png");

        var sequence = sheet.AddFrameSquence("Closed");
        sequence.OriginOffset = (32, 37);
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, 0, 137, 4, 65, 74, 1, true);

        sequence = sheet.AddFrameSquence("Open");
        sequence.OriginOffset = (32, 37);
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, 0, 137, 4, 65, 74, 1, true);

        sequence = sheet.AddFrameSquence("PetitpiderFlying");
        sequence.OriginOffset = (12, 10);
        sequence.Hitbox = Petitpider.HITBOX;
        sequence.AddFrame(0, 0, 26, 62, 25, 18, 4, true);
        sequence.AddFrame(0, 0, 51, 62, 25, 18, 4);

        sequence = sheet.AddFrameSquence("PetitpiderLanding");
        sequence.OriginOffset = (12, 10);
        sequence.Hitbox = Petitpider.HITBOX;
        sequence.AddFrame(0, 0, 26, 62, 25, 18, 8);

        sequence = sheet.AddFrameSquence("PetitpiderWalking");
        sequence.OriginOffset = (12, 10);
        sequence.Hitbox = Petitpider.HITBOX;
        sequence.AddFrame(0, 0, 26, 62, 25, 18, 4, true);
        sequence.AddFrame(0, 0, 51, 62, 25, 18, 4);

        sequence = sheet.AddFrameSquence("PetitpiderClimbing");
        sequence.OriginOffset = (12, 10);
        sequence.Hitbox = Petitpider.HITBOX;
        sequence.AddFrame(0, 0, 80, 62, 25, 18, 4, true);
        sequence.AddFrame(0, 0, 106, 62, 25, 18, 4);

        sequence = sheet.AddFrameSquence("Eye");
        sequence.OriginOffset = (8, 5);
        sequence.Hitbox = HITBOX;
        sequence.AddFrame(0, 0, 52, 5, 16, 9, 1, true);
        sequence.AddFrame(0, 0, 72, 5, 16, 9, 1);
        sequence.AddFrame(0, 0, 92, 5, 16, 9, 1);
        sequence.AddFrame(0, 0, 112, 5, 16, 9, 1);
        sheet.ReleaseCurrentTexture();
    }

    private Vector arenaOffset;
    private int[] bridges = new int[ROUTE_ROWS];
    private EntityReference<Petitpider>[] children = new EntityReference<Petitpider>[4];
    private int nextRow;
    private FixedSingle targetX;
    private bool previewing;
    private bool skipSpawn;
    private FixedSingle travelSpeed;
    private byte movementSoundDelay;
    private Animation eye;
    private BosspiderState resumeAfterSpawning;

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
        if (ResourcesCreated)
            return;
        base.OnCreateResources();
        eye = Animations.Create("Eye", (1, -5), 1, 1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "Bosspider";
        PaletteName = "BosspiderPalette";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        CheckCollisionWithWorld = false;
        ContactDamage = CONTACT_DAMAGE;
        InvincibilityFrames = VULNERABLE_FRAMES;
        SetAnimationNames("Closed", "Open");

        SetupStateArray<BosspiderState>();
        RegisterState(BosspiderState.INTRODUCING, OnIntroducing, "Closed");
        RegisterState(BosspiderState.WAITING, OnWaiting, "Closed");
        RegisterState(BosspiderState.DESCENDING, OnDescending, "Closed");
        RegisterState(BosspiderState.TRAVERSING, OnTraversing, "Closed");
        RegisterState(BosspiderState.VULNERABLE, OnVulnerable, "Open");
        RegisterState(BosspiderState.RETREATING, OnRetreating, "Closed");
        RegisterState(BosspiderState.SPAWNING, OnSpawning, "Closed");
        RegisterState(BosspiderState.DYING, "Closed");
    }

    protected override void OnSpawn()
    {
        PaletteName = "BosspiderPalette";
        base.OnSpawn();
        CheckCollisionWithWorld = false;
        // The ROM event is at the rightmost lane (room left + 200), not the room center.
        // The Sigma I arena occupies one horizontally aligned 256-pixel scene.
        arenaOffset = (Origin.X - Origin.X % Consts.SCENE_SIZE, Origin.Y - 224);
        Array.Clear(children);
        Array.Clear(bridges);
        Velocity = Vector.NULL_VECTOR;
        HitResponse = HitResponse.REFLECT;
        previewing = false;
        skipSpawn = false;
        movementSoundDelay = 4; // $82:DBDF..DBE1; only descent/traversal decrement this counter.
        State = BosspiderState.INTRODUCING;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return State == BosspiderState.VULNERABLE ? OPEN_HITBOX : HITBOX;
    }

    private void OnIntroducing(EntityState state, long frame)
    {
        if (frame == 60)
            StartHealthFilling();
    }

    protected override void OnStartBattle()
    {
        base.OnStartBattle();
        State = BosspiderState.WAITING;
    }

    private void OnWaiting(EntityState state, long frame)
    {
        Velocity = Vector.NULL_VECTOR;
        if (!previewing && frame >= WAIT_FRAMES)
        {
            if (!skipSpawn && !HasChildren() && (Engine.RNG.NextValue() & 3) == 0)
            {
                skipSpawn = true;
                BeginSpawning(BosspiderState.WAITING);
                return;
            }

            skipSpawn = false;
            int lane = 3 - (Engine.RNG.NextValue() & 3);
            travelSpeed = GetTravelSpeed((int) Health);
            int previous = -1;
            for (int row = ROUTE_ROWS - 1; row >= 0; row--)
            {
                previous = SelectBridge(previous, Engine.RNG.NextValue());
                bridges[row] = previous;
            }

            Origin = arenaOffset + (GetLaneX(lane), 224);
            nextRow = 0;
            previewing = true;
        }
        else if (previewing && frame >= WAIT_FRAMES + ROUTE_PREVIEW_FRAMES)
        {
            State = BosspiderState.DESCENDING;
        }
    }

    private void OnDescending(EntityState state, long frame)
    {
        UpdateMovementSound();
        var speed = travelSpeed;
        FixedSingle relativeY = Origin.Y - arenaOffset.Y;
        if (TrySpawnDuringTravel(BosspiderState.DESCENDING))
            return;
        if (nextRow < ROUTE_ROWS && relativeY >= GetBridgeY(nextRow))
        {
            int bridge = bridges[nextRow];
            nextRow++;
            var left = arenaOffset.X + GetLaneX(bridge);
            var right = left + 48;
            if (Origin.X == left || Origin.X == right)
            {
                targetX = Origin.X == left ? right : left;
                Origin = (Origin.X, arenaOffset.Y + GetBridgeY(nextRow - 1));
                Velocity = (Origin.X < targetX ? speed : -speed, 0);
                State = BosspiderState.TRAVERSING;
                return;
            }
        }

        if (relativeY >= 432)
        {
            Origin = (Origin.X, arenaOffset.Y + 432);
            Velocity = Vector.NULL_VECTOR;
            HitResponse = HitResponse.ACCEPT;
            State = BosspiderState.VULNERABLE;
            return;
        }

        Velocity = (0, speed);
    }

    private void OnTraversing(EntityState state, long frame)
    {
        UpdateMovementSound();
        if (TrySpawnDuringTravel(BosspiderState.TRAVERSING))
            return;
        if (Velocity.X > 0 ? Origin.X >= targetX : Origin.X <= targetX)
        {
            Origin = (targetX, Origin.Y);
            Velocity = (0, travelSpeed);
            State = BosspiderState.DESCENDING;
        }
    }

    private void OnVulnerable(EntityState state, long frame)
    {
        if (frame >= VULNERABLE_FRAMES)
        {
            HitResponse = HitResponse.REFLECT;
            Velocity = (0, -3);
            State = BosspiderState.RETREATING;
        }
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
        if (Origin.Y <= arenaOffset.Y + 224)
        {
            Origin = (Origin.X, arenaOffset.Y + 224);
            Velocity = Vector.NULL_VECTOR;
            previewing = false;
            State = BosspiderState.WAITING;
        }
    }

    private bool TrySpawnDuringTravel(BosspiderState resume)
    {
        var player = Engine.Player;
        if (player == null || Origin.Y - arenaOffset.Y >= 378 || (player.Origin.Y - Origin.Y).Abs >= 32 || HasChildren())
            return false;
        BeginSpawning(resume);
        return true;
    }

    private bool HasChildren()
    {
        foreach (var reference in children)
        {
            Petitpider child = reference;
            if (child != null && child.Alive && !child.MarkedToRemove)
                return true;
        }

        return false;
    }

    private void BeginSpawning(BosspiderState resume)
    {
        resumeAfterSpawning = resume;
        Velocity = Vector.NULL_VECTOR;
        State = BosspiderState.SPAWNING;
    }

    private void OnSpawning(EntityState state, long frame)
    {
        if (frame == SPAWN_FRAME)
        {
            for (int i = 0; i < children.Length; i++)
            {
                Petitpider child = Engine.Entities.Create<Petitpider>(new
                {
                    Shooter = this,
                    Variant = Petitpider.GetSpawnVariant(i),
                    Origin = Origin + Petitpider.GetSpawnOffset(i),
                    InitialVelocity = Petitpider.GetSpawnVelocity(i)
                });
                children[i] = Engine.Entities.GetReferenceTo(child);
                child.Spawn();
            }
        }
        else if (frame >= SPAWNING_FRAMES)
        {
            State = resumeAfterSpawning;
            if (State == BosspiderState.TRAVERSING)
                Velocity = (Origin.X < targetX ? travelSpeed : -travelSpeed, 0);
            else if (State == BosspiderState.DESCENDING)
                Velocity = (0, travelSpeed);
        }
    }

    protected override void OnDying()
    {
        State = BosspiderState.DYING;
        Velocity = Vector.NULL_VECTOR;
        previewing = false;
        HitResponse = HitResponse.IGNORE;
        foreach (var reference in children)
        {
            Petitpider child = reference;
            child?.Kill();
        }

        base.OnDying();
    }

    public override void Render(IRenderTarget target)
    {
        if (Alive && Visible && previewing && !Exploding)
        {
            for (int row = 0; row < bridges.Length; row++)
            {
                var left = arenaOffset + (GetLaneX(bridges[row]), GetBridgeY(row));
                Engine.DrawLine(left, left + (48, 0), 2, Color.FromBgra(0xFF98C0F8));
            }
        }

        base.Render(target);
        if (Alive && !MarkedToRemove && Visible && !InvisibleOnNextFrame && eye != null)
        {
            eye.CurrentFrame = State == BosspiderState.VULNERABLE ? 3 : 0;
            eye.Render(target);
        }
    }
}
