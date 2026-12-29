using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X1;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Item $11. Its first visit includes gravity and a terrain
/// probe. Final contact installs four foreground maps at the actual landing.</summary>
public sealed class X1CaveBlock : Sprite, IX1StageObject, ICameraShakeSource, IMovieActorState
{
    public const string Sheet = "X1 Cave barrier";
    private X1HorizontalShakeControl pulse = new();
    private byte airborne;
    private short upward;
    private long initialized;
    private byte queue;
    public override int ControllerPriority => -1;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => queue;
    public override byte? OriginalObjectPalette => 6;
    public override byte? OriginalObjectPriority => 2;
    public Vector CameraShakeOffset => (0, pulse.Offset);
    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = 1, upward, image = 0, remaining = 4, cursor = 0xAD2E, flags = 128, queue
    };

    internal static bool Request(Vector origin)
    {
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16);
        if (!slots.Pool.HasFree || !Engine.Entities.TryCreate<X1CaveBlock>(out var reference))
            return false;
        var actor = reference.Target;
        if (!slots.TryAdmitX1Actor(actor, origin))
            throw new InvalidOperationException("Lost the reserved cave block record.");
        if (slots.Pool.UsesNativeSlots)
            actor.queue = slots.Pool.ReadRetainedByte(actor.Index, 0x12);
        actor.Spawn();
        return true;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheX1ObjectGroup(typeof(X1CaveBlock).Assembly, Sheet, "X1Cave.14.bin");
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        SetCurrentAnimationByName("Original", 0);
        Animating = false;
        airborne = 0;
        upward = 0;
        Advance();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initialized)
            return;
        pulse.Advance();
        Advance();
    }

    private void Advance()
    {
        var previous = PixelOrigin;
        upward = unchecked((short)(upward - 64));
        Origin += (0, FixedSingle.FromSubpixels(-upward));
        var terrain = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            upward, 64, airborne, false, new(0, 0, 15, 15, 0), p => X1CaveRock.Material((p.X, p.Y)));
        Origin = terrain.Origin;
        airborne = terrain.Airborne;
        if ((terrain.Contact & 4) != 0)
        {
            pulse.Begin(16, 3, 1);
            Engine.PlayNativeSound(OriginalGame.X1, 0x1A, "Cave barrier", GetType().FullName);
            if (upward >= -512)
            {
                Edit(PixelOrigin - (8, 8), 0);
                Kill();
                return;
            }
            upward = (short)(-upward >> 2);
        }
        Velocity = (0, FixedSingle.FromSubpixels(-upward));
        Visible = InX1Viewport();
    }

    // $84:BBCF and $84:BBDF..BC3E. Program zero is relative. The
    // six opening programs address different pairs on the last rows.
    internal static void Edit(Vector origin, int program)
    {
        var (a, b, c, d) = program switch
        {
            0 => (0x316, 0x317, 0x318, 0x319),
            6 or 5 => (0x48, 0x48, 0x48, 0x48),
            4 => (0x48, 0x4C, 0x48, 0x48),
            3 => (0x48, 0x48, 0x6E, 0x48),
            2 => (0x48, 0x48, 0x68, 0x70),
            1 => (0x43, 0x44, 0x55, 0x55),
            _ => throw new ArgumentOutOfRangeException(nameof(program))
        };
        X1CaveRock.Replace(origin, a);
        X1CaveRock.Replace(origin + (16, 0), b);
        X1CaveRock.Replace(origin + (0, 16), c);
        X1CaveRock.Replace(origin + (16, 16), d);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;
}
