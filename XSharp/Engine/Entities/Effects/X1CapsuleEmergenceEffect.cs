using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>$87:CF38 places a fixed copy of image 13 in front of the
/// rising shell. The earlier OBJ wins first, then BG1 covers that OBJ.</summary>
internal sealed class X1CapsuleEmergenceEffect : Sprite, IX1SmallPoolEffect
{
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public int NativeSlot { get; internal set; } = -1;
    public override bool UpdateAfterCamera => NativeSlot >= 0 && Engine.UseOriginalObjectSlots;
    public override bool InitializeInCurrentUpdate => true;
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPriority => 0;
    public override byte? OriginalObjectPalette => 4;
    private long initializedFrame;
    private int age;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = MirrorAnimationFromDirection = false;
    }

    protected override void OnCreated()
    {
        base.OnCreated();
        SpriteSheetName = PaletteName = X1CapsulePresentation.BodyKey;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        age = 0;
        Invincible = true;
        SetCurrentAnimationByName("Original", 13);
        Visible = Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        // $80:F4A7 checks the previous end marker before $82:808F.
        // The 48th move still submits the last cell of the plate.
        if (++age > 48)
        {
            Visible = false;
            Kill();
            return;
        }
        var camera = Engine.Camera;
        if (camera == null)
        {
            Visible = true;
            return;
        }
        var relative = PixelOrigin - camera.LeftTop.RoundToFloor();
        Visible = relative.X >= -96 && relative.X < camera.Width + 96 &&
            relative.Y >= -80 && relative.Y < camera.Height + 80;
    }

    protected override void OnDeath()
    {
        if (NativeSlot >= 0 && Engine.UseOriginalObjectSlots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
            if (pool.TryGetOwnedSlot(Index, out _))
            {
                pool.WriteRetainedWord(Index, 10, 0x1D10);
                pool.WriteRetainedByte(Index, 17, 8);
                pool.WriteRetainedByte(Index, 18, 0);
                pool.WriteRetainedByte(Index, 19, age >= 48 ? (byte)255 : (byte)(48 - age));
                pool.WriteRetainedWord(Index, 20, age >= 48 ? (ushort)0xB720 : (ushort)0xB71D);
                pool.WriteRetainedWord(Index, 22, 0x8D26);
                pool.WriteRetainedByte(Index, 24, 0);
            }
        }
        base.OnDeath();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
