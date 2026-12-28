using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 small effect $14, $01:F7AB. The floor supplies the assembly and palette.</summary>
public sealed class X3CrawfishFloorFragment : SpriteEffect
{
    [Graphics.Precache] internal new static void Precache() => Engine.PrecacheCrawfishDebris();

    public byte Selector { get; set; }
    private int remaining;
    private long initialFrame;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 4;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = nameof(X3CrawfishFloorFragment);
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction = Direction.LEFT;
        Layer = 0;
        Visible = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initialFrame = Engine.FrameCounter;
        remaining = 48;

        // $06:DAE6 and $06:DAF6. Roll both speeds only for allocated slots,
        // when the effect is initialized, in ascending physical slot order.
        System.ReadOnlySpan<short> horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
        System.ReadOnlySpan<short> vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        Velocity = (FixedSingle.FromSubpixels(horizontal[(Engine.RNG.NextValue() & 14) >> 1]),
            FixedSingle.FromSubpixels(-vertical[(Engine.RNG.NextValue() & 14) >> 1]));
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SetCurrentAnimationByName("Original", Selector - 4);
        Animating = Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == initialFrame) return;
        Visible = false;
        if (remaining == 0)
        {
            Kill();
            return;
        }
        if (--remaining == 0) return;
        if (((Engine.Player?.X3LogicCounter ?? (byte)Engine.FrameCounter) & 1) == 0)
        {
            var position = Origin.RoundToFloor() - Engine.EffectCameraLeftTop;
            Visible = position.X >= -32 && position.X < Engine.Camera.Width + 32 &&
                position.Y >= -32 && position.Y < Engine.Camera.Height + 32;
        }
        // $02:D7C2 applies gravity before stepping even on the hidden half.
        Velocity += (0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
