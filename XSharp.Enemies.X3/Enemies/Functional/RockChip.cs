using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Warning chip $14, distinct from the impact shatter effect $2B.</summary>
public sealed class RockChip : SpriteEffect
{
    private int pose, remaining;
    private long initialized;

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(RollingRock source, Vector position, int pose)
    {
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES ||
            !Engine.Entities.TryCreate<RockChip>(out var reference)) return;
        var chip = reference.Target;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(chip, out var slot))
                throw new InvalidOperationException("Rock chip slot changed during allocation.");
            position = slot.ApplyFractions(position);
        }
        chip.Origin = position;
        chip.Layer = source.Layer;
        chip.pose = pose;
        chip.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = nameof(GansekiCarrierRock);
        SetAnimationNames("Original");
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        remaining = 48;
        Visible = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        // $01:F7B7 consumes both draws only after a successful allocation.
        ReadOnlySpan<short> horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
        ReadOnlySpan<short> vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        Velocity = (FixedSingle.FromSubpixels(horizontal[(Engine.RNG.NextValue() & 14) >> 1]),
            FixedSingle.FromSubpixels(-vertical[(Engine.RNG.NextValue() & 14) >> 1]));
        Direction = pose < 2 ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = pose < 2;
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initialized == Engine.FrameCounter) return;
        if (remaining == 0)
        {
            Kill();
            return;
        }
        if (--remaining == 0)
        {
            Visible = false;
            return;
        }
        byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte) Engine.FrameCounter);
        Visible = (clock & 1) == 0 && X3ProjectileSlots.InDrawWindow(Origin);
        Velocity += (0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
