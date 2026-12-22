using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $05:BB08..BBE5. Invulnerable vertical patrol around its spawn height,
/// with pre-motion boundary reversal and player-relative retention.</summary>
public sealed class WallShock : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WallShock), new(EnemyMotion.Fly, Defense: EnemyDefense.Armored, Health: 5, Damage: 2, Speed: 1.125), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    // $05:BB46 calls only the player pass. The weapon half of $06:C536 is empty.
    public override bool OwnsWeaponCollisionPass => true;
    protected override Box GetHitbox() => new((0, -1), (-12, -11), (12, 11));

    public override bool OwnsPlayerCollisionPass => true;

    private enum Phase { Aim, Patrol, Remove }
    private ushort top, bottom;
    private short velocityY;
    private Phase phase;

    // X3 $06:B42C, used by the integer direction selector at $04:D308.
    private static ReadOnlySpan<byte> OctantCodes =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        top = (ushort) (Origin.Y.Floor() - 40);
        bottom = (ushort) (Origin.Y.Floor() + 40);
        phase = Phase.Aim;
        velocityY = 0;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        if (phase == Phase.Remove)
        {
            RetireForProximity();
            return;
        }
        if (SpawnOnCameraColumn && ControllerAge == 1)
        {
            Visible = false;
            return;
        }

        // $05:BB46 submits before motion. Only the separate player-distance
        // check can retire the body, even while outside the camera window.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        var target = Engine.Player?.Origin ?? Origin;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int playerX = target.X.Floor(), playerY = target.Y.Floor();
        if (OutsidePlayerRange(x - playerX, y - playerY))
        {
            // $05:BB5D selects $05:BBE1 for the next dispatch and skips movement and animation.
            phase = Phase.Remove;
            return;
        }

        if (phase == Phase.Aim)
        {
            int angle = NativeAim32.Select((ushort) x, (ushort) y, (ushort) playerX, (ushort) playerY,
                static index => OctantCodes[index]);
            velocityY = angle is >= 8 and < 24 ? (short) -0x120 : (short) 0x120;
            phase = Phase.Patrol;
            Velocity = (0, FixedSingle.FromSubpixels(-velocityY));
        }
        else
        {
            if ((short) (y - top) < 0 || (short) (y - bottom) >= 0)
                velocityY = (short) -velocityY;
            MoveOriginal(0, velocityY);
        }
        // $04:CB31 uses the earlier submission flag and the updated position.
        // $04:CC5C accepts equality with the summed radii on both axes.
        if (Visible && ContactDamage > 0 && CheckTouchingEntities &&
            Engine.Player is { Alive: true, Dying: false, MarkedToRemove: false } player)
        {
            // Mounting disables the pilot's automatic contacts. The armor
            // receives the hit through $04:CE8F and owns its damage cooldown.
            var targetBody = player.MountedVehicle ?? player;
            if (targetBody.Alive && !targetBody.MarkedToRemove && (targetBody != player || player.CheckTouchingEntities) &&
                X3BusterControl.Intersects(Hitbox, targetBody.Hitbox))
                Hurt(targetBody, ContactDamage);
        }
        AdvanceOriginalAnimation();
    }

    private static bool OutsidePlayerRange(int dx, int dy)
    {
        // $05:BBAF compares against the player words $09DD/$09E0, independently of visibility.
        ushort x = (ushort) ((short) dx < 0 ? -(short) dx : (short) dx);
        if ((short) (x - 0x150) < 0)
            return false;
        ushort y = (ushort) dy;
        if ((short) y < 0)
            y = (ushort) ((y ^ 0x0FFF) + 1); // $05:BBD0 masks only the low twelve bits.
        return (short) (y - 0x150) >= 0;
    }
}
