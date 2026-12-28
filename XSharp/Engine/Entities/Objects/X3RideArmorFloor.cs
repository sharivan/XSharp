using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Volt Catfish $3A. The map itself supports X. Only the vehicle
/// record is tested by $01:CD1D and the first top response arms both waves.</summary>
public sealed class X3RideArmorFloor : Sprite
{
    private bool initialized;
    private int countdown;
    private bool releasing;

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Static = Invincible = true;
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        initialized = releasing = false;
        countdown = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (!initialized)
        {
            initialized = true;
            return;
        }
        if (releasing)
        {
            // $01:CD18 calls $02:D928 without rearming the placement.
            Kill();
            return;
        }
        if (countdown == 0)
        {
            if (VehicleOnTop()) countdown = 32;
            return;
        }

        // $01:CD36 tests the high nibble boundary before decrementing.
        if (countdown is 32 or 16)
        {
            int dx = countdown == 32 ? 8 : 24;
            ClearColumn(-dx);
            ClearColumn(dx);
            if (countdown == 16)
            {
                releasing = true;
                return;
            }
        }
        countdown--;
    }

    private bool VehicleOnTop()
    {
        foreach (var entity in Engine.Entities)
        {
            if (entity is not ChimeraRideArmor { Alive: true, MarkedToRemove: false, NoClip: false,
                CheckCollisionWithSolidSprites: true, Phase: not (ChimeraState.Suspended or ChimeraState.Exploding) } armor ||
                armor.Health <= 0 || !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(armor))) continue;

            // $04:BF72 advances the descriptor pointer by five. In the open
            // vehicle this selects the full body instead of the boarding sensor.
            var box = armor.CollisionBox;
            int x = armor.Origin.X.Floor(), y = armor.Origin.Y.Floor();
            var hit = X3CapsuleCollisionControl.Intersect(
                (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), new(0, 0, 32, 18),
                (ushort)x, (ushort)y, new((short)(box.Center.X.Floor() - x), (short)(box.Center.Y.Floor() - y),
                    (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2)));
            if (!hit.Touching) continue;
            var step = X3CapsuleCollisionControl.Resolve(hit, suppressCrush: true);
            var side = step.PlayerFlags switch
            {
                1 => Direction.RIGHT, 2 => Direction.LEFT, 4 => Direction.DOWN, 8 => Direction.UP, _ => Direction.NONE
            };
            armor.ApplySolidContact(this, side, step.DeltaX, step.DeltaY);
            return step.Rider;
        }
        return false;
    }

    private void ClearColumn(int dx)
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        Engine.EmitX3SmallExplosion((x + dx, y), nameof(X3RideArmorFloor));
        Engine.EmitX3SmallExplosion((x + dx, y + 16), nameof(X3RideArmorFloor));

        // $01:CD66 adds to the low X byte only. Patch 0 at $05:EB83
        // replaces two maps even if both effect allocations failed.
        var point = new Vector((x & ~255) | ((x + dx) & 255), y - 8) + Consts.WORLD_OFFSET;
        var empty = Engine.ResolveLevelMap("ForegroundTilemap", 0);
        var layout = Engine.World.ForegroundLayout;
        layout.SetMapLocal(point, empty);
        layout.SetMapLocal(point + (0, 16), empty);
    }
}
