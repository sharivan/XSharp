using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// X1 $87:A3C8 creates a stationary small $10/$0C. The effect keeps the
// assembly and script but has no parent after the integer position copy.
public sealed class BattonBoneTrail : SpriteEffect, IX1SmallPoolEffect, IMovieActorState
{
    private NativeSpriteAnimation script = new();
    private byte attributes;
    private long initializedFrame;
    public int NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPalette => (byte)((attributes >> 1) & 7);
    public override byte? OriginalObjectPriority => (byte)((attributes >> 4) & 3);

    object IMovieActorState.DescribeMovieActor() => new
    {
        image = script.Frame, script.Remaining, cursor = script.ScriptAddress, script.Flags
    };

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = BattonBone.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = HasGravity = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = Visible = false;
        var data = BattonBone.Data.Art.OriginalAnimation;
        script.Set(data.Table, 3, data.Read);
        initializedFrame = Engine.FrameCounter;
        SetCurrentAnimationByName("Original", script.Frame);
        attributes = X1ObjectSlotResources.InitializeBattonTrail(this);
        Direction = (attributes & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
        Layer = (attributes >> 4) & 1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        if ((script.Flags & 128) != 0)
        {
            Kill();
            return;
        }
        var data = BattonBone.Data.Art.OriginalAnimation;
        script.Advance(data.Table & 0xFF0000, data.Read);
        SetCurrentAnimationByName("Original", script.Frame);
        Animating = false;
        Visible = InX1Viewport();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
