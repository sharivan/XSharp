using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:C606 and $07:C6A5. The custom gunner adds a three-round mortar volley.</summary>
public sealed class HeadGunnerCustomer : HeadGunnerBase
{
    public static EnemyDefinition Data { get; } = CreateDefinition(typeof(HeadGunnerCustomer),
        new(EnemyMotion.Stationary, EnemyAttack.Lob, Health: 18, Damage: 6));
    public override EnemyDefinition Definition => Data;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<HeadGunnerShot>();
    }

    protected override void FireRound(Vector target, int shotIndex)
    {
        // $06:C0C3 supplies integer muzzle offsets. Every round samples the current target.
        int x = Origin.X.Floor() + (Direction == Direction.RIGHT ? 4 : -4);
        int y = Origin.Y.Floor() - 20;
        int height = y - target.Y.Floor();
        // $07:C6F7 complements the difference, then shifts the word three times.
        // The resulting sign (before height correction) selects addition or subtraction.
        short horizontal = unchecked((short) (~(x - target.X.Floor()) << 3));
        short speed = unchecked((short) (horizontal + (horizontal < 0 ? -height : height)));
        if (SpawnRound(new Vector(x, y), new Vector(FixedSingle.FromSubpixels(speed), -5), true))
            PlayNativeSound(0x42, "Head Gunner Custom ballistic shot");
    }
}
