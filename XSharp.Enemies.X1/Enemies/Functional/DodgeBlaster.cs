using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Direct adaptation of X1 USA $82:99D8..9B7C. Native wall attachment,
/// approach gate, vertical tracking/dodge and shot preparation; projectile/combat are engine services.</summary>
public sealed class DodgeBlaster : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DodgeBlaster), new(EnemyMotion.Stationary, EnemyAttack.Horizontal, Health: 3, Damage: 2, Speed: 0, ShotSpeed: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, dodgeTimer, shotTimer;
    private bool dodging, playerBelow;
    private short velocityY;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    protected override void InitializeOriginalControl()
    {
        mode = 2; dodging = false; velocityY = 0x80;
        Direction = (Subtype & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT;
        SetOriginalAnimation(0);
        short probe = Direction == Direction.RIGHT ? (short)-0x800 : (short)0x800;
        for (int attempt = 0; attempt < 8; attempt++)
        {
            MoveOriginal(probe, 0);
            if (BlockedLeft || BlockedRight) { Velocity = Vector.NULL_VECTOR; return; }
        }
        Kill(); // No attachment wall was found in the original eight 8-pixel probes.
    }
    protected override void ThinkOriginalControl()
    {
        var player = Engine.Player;
        if (player is null) return;
        if (mode == 2)
        {
            // $9A37 intentionally compares the low byte and its signed CMP result.
            int px = player.Origin.X.Floor() & 255, x = Origin.X.Floor() & 255;
            int delta = (byte)(px - x);
            if (px < x || (sbyte)(delta - 128) < 0) mode = 4;
            return;
        }
        if (mode == 6)
        {
            Track(player.Origin.Y.Floor()); AdvanceOriginalAnimation();
            if (--shotTimer != 0) return;
            Emit(Origin + (Direction.GetHorizontalSignal() * 12, 0), (Direction.GetHorizontalSignal() * Data.Profile.ShotSpeed, 0), 0);
            mode = 4; SetOriginalAnimation(0); return;
        }
        if (dodging)
        {
            if (ProbeAhead() < 0x34)
            {
                playerBelow = !playerBelow; velocityY = (short)-velocityY;
            }
            MoveOriginal(0, velocityY); AdvanceOriginalAnimation();
            if (--dodgeTimer == 0) { dodging = false; SetOriginalAnimation(0); }
            return;
        }
        if (player.Shooting && (player.Origin.Y - Origin.Y).Abs < 32)
        {
            playerBelow = Origin.Y < player.Origin.Y;
            dodging = true; dodgeTimer = 16;
            velocityY = playerBelow ? (short)0x200 : (short)-0x200;
            SetOriginalAnimation(playerBelow ? 3 : 2); return;
        }
        Track(player.Origin.Y.Floor());
        if ((Origin.Y - player.Origin.Y).Abs < 4)
        {
            mode = 6; shotTimer = 48; SetOriginalAnimation(1);
        }
    }
    private byte ProbeAhead() => CollisionAt(Origin +
        (Direction == Direction.RIGHT ? -16 : 16, velocityY < 0 ? 16 : -16));
    private void Track(int playerY)
    {
        velocityY = playerY >= Origin.Y.Floor() ? (short)-0x80 : (short)0x80;
        if (ProbeAhead() >= 0x34) MoveOriginal(0, velocityY);
    }
}
