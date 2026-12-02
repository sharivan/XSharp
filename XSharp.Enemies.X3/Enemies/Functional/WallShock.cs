using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $05:BB14..BBE5. Invulnerable vertical patrol around its spawn height,
/// with native pre-motion boundary reversal and camera-window retention.</summary>
public sealed class WallShock : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WallShock), new(EnemyMotion.Fly, Defense: EnemyDefense.Armored, Health: 5, Damage: 2, Speed: 1.125), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private ushort top, bottom;
    private short velocityY;
    private bool started;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        top = (ushort) (Origin.Y.Floor() - 40);
        bottom = (ushort) (Origin.Y.Floor() + 40);
        started = false;
        velocityY = 0;
        Invincible = true;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        ushort x = Abs16(Origin.X.Floor() - Engine.Camera.Left.Floor());
        if ((short) (x - 0x150) >= 0)
        {
            ushort y = (ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor());
            if ((short) y < 0)
                y = (ushort) ((y ^ 0x0FFF) + 1); // $05:BBD0 uses a 12-bit mask rather than FFFF.
            if ((short) (y - 0x150) >= 0)
            {
                Kill();
                return;
            }
        }
        if (!started)
        {
            var player = Engine.Player;
            bool down = player is not null && (player.Origin.Y > Origin.Y || player.Origin.Y == Origin.Y && player.Origin.X >= Origin.X);
            velocityY = down ? (short) -0x120 : (short) 0x120;
            started = true;
            Velocity = (0, FixedSingle.FromSubpixels(-velocityY));
        }
        else
        {
            ushort y = (ushort) Origin.Y.Floor();
            if ((short) (y - top) < 0 || (short) (y - bottom) >= 0)
                velocityY = (short) -velocityY;
            MoveOriginal(0, velocityY);
        }
        AdvanceOriginalAnimation();
    }
    private static ushort Abs16(int value)
    {
        return (ushort) ((short) value < 0 ? -(short) value : (short) value);
    }
}
