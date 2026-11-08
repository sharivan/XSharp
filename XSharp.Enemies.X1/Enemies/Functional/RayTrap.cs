using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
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
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
    public void Trigger() => armed = true;
    protected override void InitializeOriginalControl()
    {
        mode = 2; timer = 0; armed = false; shotVelocity = Vector.NULL_VECTOR;
        CollisionData = XSharp.Engine.Collision.CollisionData.SOLID;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 2:
                if (!armed) AdvanceOriginalAnimation();
                else { mode = 4; timer = 32; SetOriginalAnimation(1); }
                break;
            case 4:
                timer--;
                if (timer == 4) Aim();
                if (timer == 0) { SetOriginalAnimation(0); mode = 6; }
                else AdvanceOriginalAnimation();
                break;
            case 6:
                if (Engine.Entities.Count < Consts.MAX_ENTITIES - 8)
                { Emit(Origin, shotVelocity, 0); armed = false; }
                mode = 2; break;
        }
    }
    private void Aim()
    {
        Vector delta = (Engine.Player?.Origin ?? Origin) - Origin;
        // Original aim is a 32-direction code rounded down to an even entry.
        int angle = (int)System.Math.Round(System.Math.Atan2((double)delta.X, -(double)delta.Y) * 16 / System.Math.PI) & 31;
        angle &= ~1;
        var data = Definition.Art.OriginalAnimation;
        short x = (short)data.Read(0x86EE37 + angle * 4, false), y = (short)data.Read(0x86EE39 + angle * 4, false);
        shotVelocity = (FixedSingle.FromSubpixels((short)(x << 3)), FixedSingle.FromSubpixels(-(short)(y << 3)));
    }
}
