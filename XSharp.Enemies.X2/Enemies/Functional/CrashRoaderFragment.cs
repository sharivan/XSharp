using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Small-object group 37. Each Roader part loops a single assembly frame.</summary>
internal sealed class CrashRoaderFragment : Sprite
{
    // $06:EE38/EE48. The horizontal and upward components consume separate draws.
    private static readonly short[] Horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
    private static readonly short[] Upward = [768, 1024, 1408, 640, 896, 1152, 1280, 512];

    private SnesObjectSlot slot;
    private byte frame;
    private Direction facing;
    private int age;
    public override bool InitializeInCurrentUpdate => true;
    public override byte? OriginalObjectPalette => CrashRoader.DriveBank;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);

    [Precache]
    internal static void Precache()
    {
        // The owner has already prepared its full assembly sequence.
    }

    internal static void Emit(Func<byte, bool> allocate)
    {
        // $2A:DE98..DED8 walks the four descriptors at $06:EDD4 backwards.
        for (byte part = 8; part >= 5; part--)
            if (!allocate(part))
                break;
    }

    internal static bool TrySpawn(Vector origin, Direction direction, byte frame)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var fragment = Engine.Entities.Create<CrashRoaderFragment>().Target;
        if (!pool.TryAllocate(fragment.Index, out var slot))
            throw new InvalidOperationException("Crash Roader fragment slot became unavailable.");
        fragment.slot = slot;
        fragment.frame = frame;
        fragment.facing = direction;
        fragment.Origin = slot.ApplyFractions(origin.RoundToFloor());
        fragment.Spawn();
        return true;
    }

    internal static Vector Launch(Func<ushort> draw)
    {
        int horizontal = Horizontal[(draw() & 14) >> 1];
        int upward = Upward[(draw() & 14) >> 1];
        return (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CrashRoader.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = CrashRoader.DrivePalette;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        age = 0;
        Velocity = Launch(Engine.RNG.NextValue);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Direction = facing;
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        int left = Engine.Camera.Left.Floor(), top = Engine.Camera.Top.Floor();
        if (X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(), left, top))
        {
            Kill();
            return;
        }
        Velocity += (0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
        age++;
        Visible = (age & 1) != (((slot.Address - 0x1818) >> 5) & 1)
            && X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(), left, top);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics()
    {
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
