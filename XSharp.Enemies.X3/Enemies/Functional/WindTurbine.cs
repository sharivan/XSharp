using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:E1A9..E321. A proximity-activated updraft device,
/// not a gun. Original fixed coordinates are adapted to the engine placement;
/// blade/dust helpers, native combat tables and destruction map edits remain pending.</summary>
public sealed class WindTurbine : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(WindTurbine),
        new(EnemyMotion.Stationary, Health: 32, Damage: 1, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;

    public bool WindActive
    {
        get; private set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        WindActive = false;
        Visible = false;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        var player = Engine.Player;
        if (player is not { Alive: true })
            return;
        // $07:E1BB and $07:E2D4 compare the integer coordinate words.
        // Discard each subpixel byte before taking the distance.
        int distanceX = System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor());
        if (!WindActive)
        {
            if (distanceX >= 160)
                return;
            WindActive = true;
            Visible = true;
            Invincible = false;
            CheckTouchingEntities = true;
            return; // Initialization does not execute the running updraft controller.
        }
        // $07:E2D4..E308 directly subtracts six integer Y pixels. It leaves
        // native vertical speed unchanged; replacing this with a jump is incorrect.
        bool lifting = player.Origin.Y.Floor() <= Origin.Y.Floor() && distanceX < 32;
        player.SetUpdraft(this, lifting);
        if (lifting)
            player.Origin += new Vector(0, -6);
    }
}
