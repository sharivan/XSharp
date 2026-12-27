using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

internal sealed partial class Tubamail
{
    private enum FallStep : byte { Setup, Accelerate = 2, Coast = 4 }
    [NamedSnapshotOnly] private FallStep fallStep;

    [NamedSnapshotOnly] private bool retiring;

    private static bool NativeX2 => Engine.CurrentGame == OriginalGame.X2;
    public override bool OwnsWeaponCollisionPass => NativeX2 && Engine.PlayerBuster.SourceGame == OriginalGame.X2;
    public override bool ReflectCrystalHunter => NativeX2;
    internal object? FallingState => !falling ? null :
        new { routine = retiring ? 4 : 6, step = (byte)fallStep, remaining = timer };

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (NativeX2 && damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } attack &&
            RoadRider.WeaponDamage(attack.NativeWeaponIndex) is int amount)
            return amount; // $08:F8B2 selects resistance row two.
        return base.GetWeaponDamage(attacker, damage);
    }

    // $08:FA04..FB02. The setup visit already runs the common tail.
    // The final movement also submits before routine four releases the slot.
    private void AdvanceFall()
    {
        if (retiring)
        {
            Kill();
            return;
        }

        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        bool flash = false; // $08:FA16 only restores the original palette.
        if (fallStep == FallStep.Setup && timer == 0)
        {
            if (vx == 0)
            {
                vx = (short)(Direction.GetHorizontalSignal() * 0x1C0);
                vy = 0;
            }
            Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
            timer = 20;
            fallStep = FallStep.Accelerate;
        }
        else
        {
            // $08:FA85 tests the old speed before applying acceleration.
            // A restored fall can already have a nonzero countdown.
            int facing = Direction.GetHorizontalSignal();
            fallStep = vx * facing >= 0x480 ? FallStep.Coast : FallStep.Accelerate;
            if (fallStep == FallStep.Accelerate) vx += (short)(facing * 64);
            vy -= 8;
            Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
            var before = PixelOrigin;
            Origin += Velocity;
            if (--timer == 0 || CorrectFallContact(before))
            {
                base.OnBroke();
                retiring = true;
            }
            flash = (dispatcher.CurrentLogicCounter & 2) != 0; // $08:FA72 clears the palette bits.
        }

        PaletteName = flash && Engine.GetPaletteByName("flashingPalette") != null ? "flashingPalette" : Definition.Key;
        if ((dispatcher.CurrentLogicCounter & 3) == 0)
            PlayNativeSound(0x23, "Tubamail falling destruction pulse");
        if (dispatcher.ReserveCannonDriverAmbient() is { } trail)
        {
            // $06:D915. Only a successful small-slot search consumes a draw.
            ReadOnlySpan<int> offsets = [4, 8, -6, -8, 0, -2, 6, 1];
            trail.Emit(PixelOrigin + (0, offsets[(Engine.RNG.NextValue() & 14) >> 1]), Direction);
        }
    }

    // $08:CD5E with the signed center and radii at $06:D905. The
    // falling controller only travels down and checks bits zero to two.
    private bool CorrectFallContact(Vector before)
    {
        int Material(int x, int y) => CollisionAt((x, y)) & 63;
        int direction = Direction.GetHorizontalSignal();
        int cx = Origin.X.Floor() + direction, cy = Origin.Y.Floor();
        int side = cx + direction * 10;
        bool wall = before.X != Origin.X.Floor() &&
            (Material(side, cy) >= 51 || Material(side, cy - 7) >= 51 || Material(side, cy + 7) >= 51);
        if (wall)
        {
            int correction = direction < 0 ? 16 - (side & 15) : -(side & 15) - 1;
            cx += correction;
            Origin += (correction, 0);
        }

        int bottom = cy + 7;
        ReadOnlySpan<int> probes = [0, -10, 10];
        foreach (int dx in probes)
        {
            int value = Material(cx + dx, bottom);
            int height = value is 62 or 63 ? 2 : 0;
            if (value is >= 1 and <= 12)
            {
                if (dx != 0 || !SnesSlopeSurface.TryGetHeight((CollisionData)value, cx & 15, out height)
                    || (bottom & 15) < height) continue;
            }
            else if (value != (int)CollisionData.TOP_LADDER && value < 51) continue;
            Origin += (0, height - (bottom & 15) - 1);
            return true;
        }
        return wall;
    }

    protected override void DropItems()
    {
        if (!NativeX2)
        {
            base.DropItems();
            return;
        }
        // $08:DFF5, drop row two at $06:B0A6. This precedes the final smoke.
        byte roll = (byte)Engine.RNG.NextValue();
        if (roll >= 190) Item.DropX2Health(Engine, PixelOrigin, large: roll >= 232);
    }
}
