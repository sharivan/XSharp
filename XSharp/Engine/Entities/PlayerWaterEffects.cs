using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private bool waterMarker;
    private int sprayTicks, breathTicks;

    // X1 $81:9AC2, X2 $08:C051, X3 $04:B1A8. The marker occupies
    // a full cell. Only its leading edge allocates an effect and a cue.
    private void AdvanceWaterEffects(Vector before)
    {
        if (NoClip || Static || !CheckCollisionWithWorld || Dying) return;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        var layout = Engine.World.ForegroundLayout;
        bool marker = layout.GetMapAtCell((y + 8) >> 4, x >> 4)?.CollisionData == CollisionData.WATER_SURFACE;
        if (marker && !waterMarker)
        {
            bool exiting = y < before.Y.Floor();
            if (SplashAt((y + 8) & ~15, exiting) && !exiting) sprayTicks = 32;
        }
        waterMarker = marker;

        // $81:9B23 / $08:C0DF / $04:B332. Consume both random draws only
        // after reserving the slot, even when the current burst is truncated.
        if (sprayTicks > 0 && (--sprayTicks & 3) == 0)
            for (int i = 0; i < 3; i++)
                if (!EmitWaterEffect((x, y), 2)) break;

        // X2 $08:C029 runs after the spray countdown. Compare BOTH player
        // positions to the same current line. Rising water alone makes no splash.
        if (DynamicWater?.GetSurfaceY(Origin) is int line && (y > line) != (before.Y.Floor() > line))
        {
            if (y > line) sprayTicks = 32;
            SplashAt(line, y <= line);
        }

        // $08:C12D tests the tile-water flag, independent of the moving line.
        if (layout.GetMapAtCell(y >> 4, x >> 4)?.CollisionData == CollisionData.WATER && ++breathTicks >= 60)
        {
            // ADC of the signed horizontal offset carries into the Y offset.
            int mouth = x + (Direction == Direction.RIGHT ? 7 : -7);
            if (EmitWaterEffect((mouth, y - (mouth < x && mouth >= 0 ? 5 : 6)), 3))
                breathTicks = 0;
        }

        bool SplashAt(int surfaceY, bool exiting)
        {
            if (!EmitWaterEffect((x, surfaceY), exiting ? 1 : 0)) return false;
            var game = Engine.CurrentGame;
            Engine.PlayNativeSound(game, (byte)(game == OriginalGame.X1 ? 0x2E : 0x14), "Water splash", nameof(Player));
            return true;
        }
    }

    private bool EmitWaterEffect(Vector at, int selector)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1) return false;
        var slots = !Engine.UseOriginalObjectSlots ? null : Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (slots is { Pool.HasFree: false }) return false;
        var effect = Engine.Entities.Create<X3WaterSplash>().Target;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(effect, out var slot))
            {
                effect.Kill();
                return false;
            }
            at = slot.ApplyFractions(at);
        }
        if (selector == 2)
            at += ((Random.NextValue() & 15) - 8, (Random.NextValue() & 7) + 8);
        effect.Selector = selector;
        effect.Origin = at;
        effect.Layer = Layer;
        effect.Spawn();
        return true;
    }
}
