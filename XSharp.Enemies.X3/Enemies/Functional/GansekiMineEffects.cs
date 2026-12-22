using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public sealed class GansekiMineFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:CAAC requests scripts 04..06 directly. $07:CB3F instead
    // rolls four orientations and uses the selectors at $06:A70B.
    internal static void Bounce(GansekiMine mine) =>
        EmitPieces<GansekiMineFragment>(mine, [8, 9, 10]);

    internal static void Destroyed(GansekiMine mine) =>
        EmitPieces<GansekiMineFragment>(mine, [11, 12, 13, 13], randomOrientation: true);
}

/// <summary>X3 effect 21. The wall plume rises independently of the bouncing mine.</summary>
public sealed class GansekiMineSmoke : SpriteEffect
{
    private int age;
    private long initializedFrame;
    private bool releasing;
    private Direction facing;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(GansekiMine mine, bool left)
    {
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES ||
            !Engine.Entities.TryCreate<GansekiMineSmoke>(out var reference)) return;
        var smoke = reference.Target;
        SnesObjectSlot slot = default;
        if (slots != null && !slots.TryReserveUntilDeath(smoke, out slot))
            throw new InvalidOperationException("Ganseki Mine smoke slot changed during allocation.");
        // $07:CA60 selects the displacement before reversing the spin.
        smoke.Origin = slot.ApplyFractions(mine.PixelOrigin + (left ? -13 : 18, 0));
        smoke.Layer = mine.Layer;
        smoke.facing = mine.Direction;
        smoke.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = GansekiMine.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = releasing = false;
        SetCurrentAnimationByName("Original", 4);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = (0, -0.5);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (releasing)
        {
            Kill();
            return;
        }
        // $02:F89A advances selector 03 after submission. Entering
        // its flagged last pose schedules the release for the next pass.
        Origin += Velocity;
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (Visible)
        {
            age++;
            SetCurrentAnimationByName("Original", 4 + age / 12);
            Animating = false;
        }
        releasing = !Visible || age == 36;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
