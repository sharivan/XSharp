using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public sealed class X3FrostFragment : X3WeaponFragment
{
    [Graphics.Precache] internal new static void Precache() { }
    protected override byte? OriginalObjectQueue => 0;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(NativeSlot.Address);
    protected override string Sheet => BaseEngine.FrostShieldSheet;
    protected override int Image => X3FrostShieldData.Get(Selector).Entries[0].Frame;
}

public sealed class X3RayFragment : X3WeaponFragment
{
    [Graphics.Precache] internal new static void Precache() { }
    protected override string Sheet => BaseEngine.RaySplasherSheet;
    protected override int Image => Selector == 7 ? 24 : 25;
}

public abstract class X3WeaponFragment : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() { }

    protected abstract string Sheet { get; }
    protected abstract int Image { get; }

    // $02:FD23 uses the same motion as X2 $01:F068, including both
    // random speed tables ($06:DAE6 and $06:DAF6) and slot flicker.
    private X2CrystalHunterFragmentControl motion = new();
    private long initializedFrame;
    public override bool UpdateAfterCamera => true;
    public Direction InitialDirection { get; set; }
    public byte Selector { get; set; }
    public bool AlternateSlot { get; set; }
    public SnesObjectSlot NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;

    // $00:DB07 visits effects by physical slot. Each pending fragment
    // consumes its own draw pair there. Preserve all other queue positions.
    internal static void OrderNativeSpawns(Entity[] pending)
    {
        for (int i = 1; i < pending.Length; i++)
        {
            if (pending[i] is not X3WeaponFragment { NativeSlot.Address: not 0 } current) continue;
            int insert = i;
            for (int j = i - 1; j >= 0; j--)
            {
                if (pending[j] is not X3WeaponFragment { NativeSlot.Address: not 0 } other) continue;
                if (other.NativeSlot.Address <= current.NativeSlot.Address) break;
                pending[insert] = other;
                insert = j;
            }
            pending[insert] = current;
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var origin = NativeSlot.ApplyFractions(Origin);
        base.OnSpawn();
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        motion.Begin(origin, false, Engine.RNG.NextValue(), Engine.RNG.NextValue());
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == initializedFrame) return;
        bool alternate = NativeSlot.Address == 0 ? AlternateSlot : ((NativeSlot.Address - 0x1818) & 32) != 0;
        BeforeMotion(motion);
        motion.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), alternate);
        if (!motion.Alive) { Kill(); return; }
        Sync();
    }

    // $02:D9A8 and $D9C0 clear scratch $000C, leaving each slot's
    // +0C intact. $FDAD consumes that limit only when Y exceeds it.
    protected virtual void BeforeMotion(X2CrystalHunterFragmentControl control)
    {
        if (NativeSlot.Address == 0) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (control.TryApplyVerticalLimit(pool.ReadRetainedWord(Index, 0x0C)))
            pool.WriteRetainedWord(Index, 0x0C, 0);
    }

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        // $02:D636 hides pieces before the wider retirement boundary.
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = motion.Visible && x >= -32 && x < camera.Width.Floor() + 32
            && y >= -32 && y < camera.Height.Floor() + 32;
        SetCurrentAnimationByName(InitialAnimationName, Image);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
