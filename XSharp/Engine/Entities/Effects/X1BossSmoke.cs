using System;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>OBJ columns occupied by a defeated boss on a world scanline.</summary>
public interface IX1DefeatRows
{
    int TileCount(int y);
}

// X1 small effect $09/$80.
public sealed class X1BossSmoke : X1ExpandingSmoke, IX1GravityPoolEffect
{
    byte IX1GravityPoolEffect.StoredGravity => 0x78; // $81:F01A
    internal bool DriftRight { get; set; }
    private int exhaustSourceSlot = -1;
    public override bool UpdateAfterCamera => exhaustSourceSlot >= 0;
    // $80:D345 visits each small record once in increasing address order.
    // A car can still see a later puff on its final update. A new puff
    // placed before the car must wait for the next sweep.
    // The armor also allocates at $83:D80D before this sweep. A dying
    // puff must still own its slot then, even with a lower entity index.
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool InitializeInCurrentUpdate => Engine.UpdatePlayerPhysicsBeforeActors && NativeSlot > exhaustSourceSlot;

    // $83:D80D allocates before drawing direction. Failed allocation
    // must not shift the next gameplay random value.
    public static void EmitWithRandomDrift(Vector origin)
    {
        Emit(origin, -1);
    }

    // $81:CF9B. Allocation precedes both draws. The second low
    // nibble supplies the magnitude and the sign bit chooses the side.
    public static void EmitFromDamage(Vector center)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<X1BossSmoke>(out var created))
            return;
        var smoke = created.Target;
        smoke.NativeSlot = slot;
        int dy = -6 - (Engine.RNG.NextValue() & 15);
        int second = Engine.RNG.NextValue();
        smoke.DriftRight = (second & 128) == 0;
        int dx = (second & 15) * (smoke.DriftRight ? 1 : -1);
        smoke.Origin = center.RoundToFloor() + (dx, dy);
        Engine.RetainX1SmallEffectPosition(smoke, slot);
        smoke.Spawn();
    }

    public static void EmitExhaust(Vector vehicleOrigin, int vehicleSlot)
    {
        Emit(vehicleOrigin, vehicleSlot);
    }

    private static void Emit(Vector origin, int sourceSlot)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        X1BossSmoke smoke = Engine.Entities.Create<X1BossSmoke>();
        if (smoke == null)
            return;
        smoke.NativeSlot = slot;
        smoke.exhaustSourceSlot = sourceSlot;
        bool exhaust = sourceSlot >= 0;
        // $82:F5C8 samples two offsets before the vehicle moves. Unlike
        // the damaged armor, exhaust always drifts to the right.
        smoke.Origin = exhaust
            ? origin.RoundToFloor() + (17 + (Engine.RNG.NextValue() & 15), -19 + (Engine.RNG.NextValue() & 15))
            : origin;
        Engine.RetainX1SmallEffectPosition(smoke, slot);
        smoke.DriftRight = exhaust || (Engine.RNG.NextValue() & 1) == 0;
        smoke.Spawn();
    }

    // $81:F06B integrates the old velocity before testing the sign of
    // the new value. Zero ends a left drift but not a right drift.
    protected override void AdvanceSmoke(bool initial)
    {
        if (initial)
            Velocity = (FixedSingle.FromSubpixels(DriftRight ? 192 : -192), -2);
        PlaceWithoutCollision(Origin + Velocity);
        var speed = Velocity.X + FixedSingle.FromSubpixels(DriftRight ? -6 : 6);
        if (DriftRight ? speed < 0 : speed >= 0)
            Kill();
        else
        {
            Velocity = (speed, -2);
            ShowSmoke(!DriftRight);
        }
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!X1DefeatScanlines.DrawClipped(Engine, target, animation, NativeSlot))
            base.RenderAnimation(target, animation);
    }

    protected override void DoPhysics() { }
}

// The SNES fetches up to 34 eight-pixel OBJ columns from the end
// of the list. Smoke precedes the bursts, player and boss in OAM.
// Within each effect queue a lower slot loses columns first.
internal static class X1DefeatScanlines
{
    // Offsets are relative to X's origin. The helmet replaces existing
    // pieces, while the other upgrades add 8x8 objects to the idle pose.
    internal static int IdleColumns(int y, ArmorLoadout equipment)
    {
        int columns = y switch
        {
            >= -24 and < -16 => 1,
            >= -16 and < -8 => 2,
            >= -8 and < 0 or >= 8 and < 16 => 4,
            >= 0 and < 8 => 3,
            _ => 0
        };
        if (columns == 0) return 0;
        if (equipment.Arms?.Game == OriginalGame.X1 && y is >= -4 and < 4)
            columns += 2;
        if (equipment.Body?.Game == OriginalGame.X1)
        {
            if (y is >= -10 and < -2) columns++;
            if (y is >= -9 and < -1) columns++;
            if (y is >= -2 and < 6) columns++;
        }
        if (equipment.Legs?.Game == OriginalGame.X1 && y >= 0)
            columns += y < 8 ? 2 : 4;
        return columns;
    }

    internal static bool DrawClipped(BaseEngine engine, IRenderTarget target, Animation animation, int slot,
        SpriteSheet.Frame burstFrame = null, Palette? palette = null)
    {
        if (!engine.UseOriginalObjectSlots || engine.Boss is not IX1DefeatRows body ||
            engine.Boss is not { Visible: true, Exploding: true, UseX1DefeatSequence: true })
            return false;
        var box = burstFrame?.BoundingBox ?? animation.CurrentFrameBoundingBox;
        int top = animation.DrawOrigin.Y.Floor() + box.Top.Floor();
        int cellWidth = box.Width.Floor();
        Span<int> available = stackalloc int[box.Height.Floor()];
        for (int y = 0; y < available.Length; y++)
            available[y] = 34 - body.TileCount(top + y);
        foreach (var actor in engine.AliveEntities)
        {
            if (actor is not Sprite { Visible: true, MarkedToRemove: false } sprite) continue;
            if (sprite is X1SmallExplosionEffect burst)
            {
                if (burstFrame == null || burst.SubmittedSlot > slot)
                    burst.SubtractTileColumns(top, available);
            }
            else if (sprite is Player { X1StandPresentation.Image: <= 2 } player)
            {
                // The idle pieces precede the boss but follow the effects.
                // Even a distant player consumes OBJ columns.
                int offset = top - player.PixelOrigin.Y.Floor();
                var equipment = engine.PlayerArmorEquipment;
                for (int y = 0; y < available.Length; y++)
                    available[y] -= IdleColumns(offset + y, equipment);
            }
            else if (burstFrame == null && sprite is X1BossSmoke puff && puff.NativeSlot > slot)
            {
                int offset = top - puff.PixelOrigin.Y.Floor();
                if (offset >= 8 || offset + available.Length <= -8) continue;
                for (int y = 0; y < available.Length; y++)
                    available[y] -= puff.Image switch
                    {
                        3 => (uint)(offset + y + 4) < 8 ? 1 : 0,
                        31 => ((uint)(offset + y + 8) < 8 ? 1 : 0) + ((uint)(offset + y + 7) < 8 ? 1 : 0),
                        _ => (uint)(offset + y + 8) < 16 ? 2 : 0
                    };
            }
        }
        bool clipped = false;
        for (int y = 0; y < available.Length; y++)
        {
            available[y] = System.Math.Clamp(available[y] * 8, 0, cellWidth);
            clipped |= available[y] < cellWidth;
        }
        if (!clipped) return false;
        for (int y = 0; y < available.Length;)
        {
            int first = y, width = available[y++];
            while (y < available.Length && available[y] == width) y++;
            if (width > 0)
                animation.Render(target, burstFrame, presentationPalette: palette,
                    region: new Box(animation.Mirrored ? cellWidth - width : 0, first, width, y - first));
        }
        return true;
    }
}
