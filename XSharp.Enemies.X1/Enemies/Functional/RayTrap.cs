using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $87:BAAC..BBB7. This trap is armed by a tripped Ray Field,
/// then prepares a single aimed shot; it does not shoot continuously.</summary>
public sealed class RayTrap : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RayTrap), new(EnemyMotion.Stationary, EnemyAttack.Aimed, Health: 1, Damage: 1, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, timer;
    private bool armed;
    private Vector shotVelocity;
    private byte shotKind;
    private Direction shotFacing;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<RayTrapLaser>();
    }

    public void Trigger()
    {
        armed = true;
    }

    protected override void InitializeOriginalControl()
    {
        // The stationary receiver reflects. Its projectile shares the
        // graphics definition but does not inherit this response.
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.REFLECT;
        mode = 2;
        timer = 0;
        armed = false;
        shotVelocity = Vector.NULL_VECTOR;
        CollisionData = XSharp.Engine.Collision.CollisionData.SOLID;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 2:
                if (!armed)
                    AdvanceOriginalAnimation();
                else
                {
                    mode = 4;
                    timer = 32;
                    SetOriginalAnimation(1);
                }
                break;
            case 4:
                timer--;
                if (timer == 4)
                    Aim();
                if (timer == 0)
                {
                    SetOriginalAnimation(0);
                    mode = 6;
                }
                else
                    AdvanceOriginalAnimation();
                break;
            case 6:
                mode = 2;
                // $87:BB6F searches the eight hostile projectile slots.
                // A failed allocation leaves the latch set for a new charge.
                var slots = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
                    ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
                if (slots?.Pool.HasFree != false && Engine.Entities.Count < Consts.MAX_ENTITIES - 8 &&
                    Engine.Entities.TryCreate<RayTrapLaser>(out var created))
                {
                    var shot = created.Target;
                    shot.Origin = Origin;
                    shot.LaunchVelocity = shotVelocity;
                    shot.Kind = shotKind;
                    shot.Facing = shotFacing;
                    shot.Spawn();
                    if (slots != null)
                    {
                        if (!slots.TryReserveUntilDeath(shot, out var slot))
                        {
                            shot.Kill();
                            return;
                        }
                        shot.Origin = slot.ApplyFractions(Origin);
                    }
                    armed = false;
                    PlayNativeSound(0x55, "Ray Trap laser shot"); // $87BBB3, after allocation.
                }
                break;
        }
    }
    protected override Box GetHitbox()
    {
        // $87:BAAC selects the centered $86:D221 contact record.
        return new(-10, -10, 20, 20);
    }

    private void Aim()
    {
        Vector target = Engine.Player?.Origin ?? Origin;
        var data = Definition.Art.OriginalAnimation;
        // $87:BB09 calls the integer helper, then discards the low direction bit.
        // Trigonometric rounding changes sectors at native octant-ratio boundaries.
        int angle = NativeAim32.Select(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
            unchecked((ushort) target.X.Floor()), unchecked((ushort) target.Y.Floor()),
            index => (byte) data.Read(0x86BB5A + index, true)) & ~1;
        shotKind = (byte) data.Read(0x86D226 + (angle < 16 ? angle / 2 : (32 - angle) / 2), true);
        shotFacing = angle < 16 ? Direction.RIGHT : Direction.LEFT;
        short x = (short) data.Read(0x86EE37 + angle * 4, false), y = (short) data.Read(0x86EE39 + angle * 4, false);
        shotVelocity = (FixedSingle.FromSubpixels((short) (x << 3)), FixedSingle.FromSubpixels(-(short) (y << 3)));
    }
}

/// <summary>X1 enemy-projectile 1C, $83:AC6A..AD4A. Selects one original laser
/// orientation from the aim code, retaining its leading hitbox/probe and impact script.</summary>
internal sealed class RayTrapLaser : OriginalAnimatedEnemy
{
    public RayTrapLaser()
    {
    }
    public override EnemyDefinition Definition => RayTrap.Data;
    public byte Kind
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    private bool impact;
    private int index;
    private Vector probe;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        if (Kind is < 2 or > 10)
            throw new ArgumentOutOfRangeException(nameof(Kind));
        Direction = Facing;
        Health = ContactDamage = 2;
        Invincible = true;
        impact = false;
        index = 10 - Kind;
        KillOnOffscreen = false;
        Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        var data = Definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(0x86C34A + index * 2, true), y = (sbyte) data.Read(0x86C34B + index * 2, true);
        probe = (Direction == Direction.RIGHT ? -x : x, y);
        SetOriginalAnimation(Kind);
    }
    // $83:ACCB calls $84:9B03 before the terrain probe and movement,
    // including the first overlap. Enemy.OnTouching handles later visits.
    protected override void OnStartTouch(Entity entity)
    {
        if (Engine.UpdatePlayerPhysicsBeforeActors && Visible && ContactDamage > 0 &&
            entity is Player { Physics: StrictMegaManXPhysicsProfile, MountedVehicle: null,
                NoClip: false, PlayerSpawning: false } player)
            OnContactDamage(player);
        base.OnStartTouch(entity);
    }

    protected override void ThinkOriginalControl()
    {
        if (impact)
        {
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                Kill();
                return;
            }
            AdvanceOriginalAnimation();
            Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
            return;
        }
        if (CollisionAt(Origin + probe) != 0)
        {
            Origin += probe;
            impact = true;
            ContactDamage = 0;
            // State 4 stops integrating the shot but retains its stored velocity.
            SetOriginalAnimation(11);
            Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
            return;
        }
        MoveOriginal((short) (int) (LaunchVelocity.X * 256), (short) -(int) (LaunchVelocity.Y * 256));
        AdvanceOriginalAnimation();
        // $83:AD2A retires only clear flight after the moved origin fails
        // $82:80B4. Impact keeps advancing even outside this rectangle.
        Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
        if (!Visible) Kill();
    }
    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        int pointer = 0x86C31D + index * 5;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        // Entity.Hitbox mirrors this left-facing record. Only the world probe needs an explicit flip.
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}
