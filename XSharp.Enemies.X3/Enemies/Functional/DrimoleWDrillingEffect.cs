using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stationary wall impact ($16) and detached drill chips ($20) from assembly 15.</summary>
public sealed class DrimoleWDrillingEffect : SpriteEffect
{
    private EntityReference<DrimoleWShot> owner;
    private Direction facing;
    private bool chip, releasing;
    private long initializedFrame;

    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(DrimoleWShot drill, bool chip)
    {
        // $08:BFDF and $08:C026 request a small record before any RNG draw.
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count >= Consts.MAX_ENTITIES ||
            !Engine.Entities.TryCreate<DrimoleWDrillingEffect>(out var reference)) return;

        var effect = reference.Target;
        SnesObjectSlot slot = default;
        if (slots != null && !slots.TryReserveUntilDeath(effect, out slot))
            throw new InvalidOperationException("Drimole-W effect slot changed during allocation.");

        effect.chip = chip;
        if (!chip) effect.owner = Engine.Entities.GetReferenceTo(drill);
        effect.facing = drill.Direction;
        int offset = chip ? 0 : 22 * drill.Direction.GetHorizontalSignal();
        effect.Origin = slot.ApplyFractions(drill.PixelOrigin + (offset, 0));
        effect.Layer = drill.Layer;
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = DrimoleW.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = facing;
        KillOnOffscreen = CheckCollisionWithSolidSprites = Visible = releasing = false;
        // $3F:8E92 scripts 08 and 0F each hold one frame.
        SetCurrentAnimationByName("Original", chip ? 18 : 23);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // $02:F831 calls $04:BE35 with a 16-bit accumulator. The high byte
        // of the returned value differs from the stored seed's high byte.
        if (chip)
            Velocity = (FixedSingle.FromSubpixels(-384 * facing.GetHorizontalSignal()),
                FixedSingle.FromSubpixels(-(Engine.RNG.NextAccumulatorValue() & 0x3FF)));
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (!chip)
        {
            // $02:F717 reads the drill's +3B flag, without following its motion.
            if (owner?.Target is not { Alive: true, MarkedToRemove: false, Drilling: true })
                Kill();
            else
                Visible = X3ProjectileSlots.InDrawWindow(Origin);
            return;
        }
        if (releasing)
        {
            Kill();
            return;
        }
        // $02:F855 moves every tick, but submits and tests culling on even ticks only.
        Velocity += (0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
        Visible = (Engine.FrameCounter & 1) == 0;
        if (Visible && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            Visible = false;
            releasing = true;
        }
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
