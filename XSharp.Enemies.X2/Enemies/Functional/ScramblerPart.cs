using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Small objects owned by Scrambler use its sheet and the $1818 pool.</summary>
internal abstract class ScramblerPart : Sprite
{
    private SnesObjectSlot slot;
    protected int Piece { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    protected int SlotIndex => slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32;

    internal virtual void Initialize(Scrambler owner, SnesObjectSlot allocated, int piece)
    {
        Piece = piece;
        slot = allocated;
        Origin = slot.ApplyFractions(owner.Origin.RoundToFloor());
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Scrambler.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected bool Outside => X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
        Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());

    protected void ShowFrame(int frame, bool draw = true)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        Visible = draw && X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics()
    {
    }
}

/// <summary>$07:F647 follows the body until release, then accelerates upward.</summary>
internal sealed class ScramblerRotor : ScramblerPart
{
    private EntityReference<Scrambler> body = null!;
    private ScramblerRotorMotion motion = null!;

    [Precache]
    internal static void Precache()
    {
    }

    internal override void Initialize(Scrambler owner, SnesObjectSlot allocated, int piece)
    {
        base.Initialize(owner, allocated, piece);
        body = Engine.Entities.GetReferenceTo(owner);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        motion = new(Origin);
        ShowFrame(motion.Animation.Frame);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        ShowFrame(motion.Animation.Frame);
    }

    protected override void OnThink()
    {
        base.OnThink();
        motion.Advance(body.Target is { Alive: true, MarkedToRemove: false } owner ? owner.Origin : null);
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        if (motion.Released && Outside)
            Kill();
        else
            ShowFrame(motion.Animation.Frame);
    }
}

[XSharp.Serialization.Serializable]
internal sealed class ScramblerRotorMotion
{
    internal bool Released { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal ScramblerAnimation Animation { get; } = new();

    internal ScramblerRotorMotion(Vector origin)
    {
        Origin = origin;
        Animation.Set(4);
    }

    internal void Advance(Vector? owner)
    {
        if (Released)
        {
            Velocity -= new Vector(0, FixedSingle.FromSubpixels(16));
            Origin += Velocity;
        }
        else if (owner is Vector position)
            Origin = position.RoundToFloor() + (Origin - Origin.RoundToFloor());
        else
            Released = true;
        Animation.Advance();
    }
}

/// <summary>$02:B440..B488 creates five type 2B parts. $06:EB38 selects frames 17..19.</summary>
internal sealed class ScramblerFragment : ScramblerPart
{
    // $06:EE38 and $06:EE48. The general X2DebrisMotion cursor does not include group 06.
    private static readonly int[] Horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
    private static readonly int[] Upward = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
    private int age;
    private Vector launch;

    [Precache]
    internal static void Precache()
    {
    }

    // $02:B7DA makes ten pieces in descending order rather than five.
    internal static int FrameFor(int piece) => 17 + (piece >= 0x80 ? (piece & 15) >> 2 : piece >> 1);
    internal static Vector Launch(Func<ushort> draw) => new(
        FixedSingle.FromSubpixels(Horizontal[(draw() & 14) >> 1]),
        FixedSingle.FromSubpixels(-Upward[(draw() & 14) >> 1]));

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        launch = Launch(Engine.RNG.NextValue);
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    private void Sync()
    {
        Velocity = launch;
        Direction = (Piece >= 0x80 ? (Piece & 1) != 0 : Piece is 1 or 5) ? Direction.RIGHT : Direction.LEFT;
        ShowFrame(FrameFor(Piece), false);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Outside)
        {
            Kill();
            return;
        }
        age++;
        Velocity += new Vector(0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
        ShowFrame(FrameFor(Piece), ((age ^ SlotIndex) & 1) != 0);
    }
}
