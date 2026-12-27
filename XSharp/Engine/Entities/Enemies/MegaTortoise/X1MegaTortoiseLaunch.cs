using XSharp.Engine.Demos;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.MegaTortoise;

/// <summary>$10/28 is a stationary small effect with its own lifetime.
/// The existing Mega Tortoise atlas combines the muzzle with the body.</summary>
internal sealed class X1MegaTortoiseLaunch : Sprite, IX1SmallPoolEffect, IMovieActorState
{
    private EntityReference<MegaTortoise> owner;
    private bool second;
    private int age;

    public int NativeSlot { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    // $86:DDC1 selects assembly $98, program 3 at $AF:E1AA.
    internal int Image => age switch { < 3 => 8, < 8 => 9, < 16 => 10, _ => 11 };
    internal int Cursor => 0xE1AA + 3 * (Image - 8);
    internal int Remaining => (Image switch { 8 => 3, 9 => 8, 10 => 16, _ => 20 }) - age;
    internal int Flags => age == 16 ? 128 : 0;

    internal static X1MegaTortoiseLaunch Emit(MegaTortoise body, Vector muzzle, bool second)
    {
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int index ||
            !SnesObjectPoolController.TryGetEffectPool(Engine, 0x1928, 32, 31, out _))
            return null;
        var flash = Engine.Entities.Create<X1MegaTortoiseLaunch>().Target;
        flash.owner = body;
        flash.second = second;
        flash.NativeSlot = index;
        flash.Origin = muzzle;
        Engine.RetainX1SmallEffectPosition(flash, index);
        flash.Spawn();
        flash.Direction = body.Direction;
        return flash;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = Animating = Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $82:EDE6 checks the end marker before advancing the cell.
        if (Flags != 0)
        {
            Kill();
            return;
        }
        age++;
        Visible = InX1Viewport();
        if (Visible && owner?.Target is { Alive: true, MarkedToRemove: false,
            State: MegaTortoiseState.ATTACKING, CurrentAnimation: { } pose })
        {
            int frame = age switch { < 3 => 69, < 6 => 71, < 8 => 74, < 16 => 76, _ => 84 };
            pose.CurrentFrame = frame + (second ? 36 : 0);
        }
    }

    protected override void OnDeath()
    {
        // $82:8398 leaves the old speeds untouched for the next small slot.
        if (OwnedX1ObjectPool(0x1928, 32, 31) is { } pool)
        {
            pool.WriteRetainedWord(Index, 10, 0x2810);
            pool.WriteRetainedByte(Index, 19, (byte)Remaining);
            pool.WriteRetainedWord(Index, 20, (ushort)Cursor);
            pool.WriteRetainedWord(Index, 22, (ushort)(0x8098 | Image << 8));
        }
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new { Image, Cursor, Remaining, Flags };
}
