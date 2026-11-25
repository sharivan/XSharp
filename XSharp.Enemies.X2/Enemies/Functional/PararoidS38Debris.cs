using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Silent type-2B fragments emitted by $01:C9D9 with supplied velocities.</summary>
internal sealed class PararoidS38Debris : Sprite
{
    private const string Sheet = "Pararoid S-38 Debris";
    private readonly X2DebrisMotion motion = new();
    private SnesObjectSlot slot;
    internal ushort NativeSlotAddress => slot.Address;
    internal X2DebrisMotion Motion => motion;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);

    [Precache]
    internal static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(PararoidS38Debris).Assembly,
            "Sprites.Enemies.X2.pararoid-debris.png");
        var sequence = sheet.AddFrameSquence("Original");
        // Existing sheet regions match native group 14 poses 2F,30,31 at SNES color precision.
        sequence.AddFrame(4, 4, 97, 138, 8, 8, 1, true);
        sequence.AddFrame(10, 10, 105, 131, 16, 16);
        sequence.AddFrame(7, 8, 125, 132, 16, 16);
        sheet.ReleaseCurrentTexture();
    }

    internal void Initialize(SnesObjectSlot nativeSlot, Vector origin, byte subtype, short horizontal, short upward,
        Direction facing)
    {
        slot = nativeSlot;
        Direction = facing;
        motion.InitializePararoid(slot.ApplyFractions(origin), subtype, horizontal, upward);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
        Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!motion.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), gravity: 64))
        {
            Kill();
            return;
        }
        Sync();
        Visible = motion.RequestsDraw(slot.Address, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = (FixedSingle.FromSubpixels(motion.VelocityX), FixedSingle.FromSubpixels(-motion.VelocityY));
        SetCurrentAnimationByName("Original", motion.Animation.Frame - 47);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}
