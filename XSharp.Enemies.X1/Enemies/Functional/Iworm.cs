using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Original enemy-projectile 05, X1 USA $81:ABFC..AE1D. Emerges from Planty,
/// jumps, resets vertical speed on descent and then crawls; the rare variant uses alternate scripts and a life drop.</summary>
public class Iworm : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Iworm), new(EnemyMotion.Patrol, Health: 2, Damage: 1, Speed: 0.5), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public EntityReference<Planty> ParentPlant
    {
        get; set;
    }
    private byte mode, timer, spinTimer, variant;
    private bool entered;
    private short vx, vy;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    // $81:AC33 selects $86:C0B2. Entity.Hitbox applies the facing mirror.
    // Terrain sweeps still use ContentEnemy.GetCollisionBox independently.
    protected override Box GetHitbox() => new(-9, -8, 14, 14);

    // State entry writes the native speeds and returns without integrating them.
    private void StoreMotion(short horizontal, short upward)
    {
        vx = horizontal;
        vy = upward;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    }

    protected override void InitializeOriginalControl()
    {
        mode = 0;
        entered = false;
        vx = 0;
        vy = 0;
        LifeUpDropOdd = 0;
        variant = (Engine.RNG.NextValue() & 255) == 10 ? (byte) 3 : (byte) 0;
        if (variant != 0)
        {
            SmallHealthDropOdd = BigHealthDropOdd = SmallAmmoDropOdd = BigAmmoDropOdd = NothingDropOdd = 0;
            LifeUpDropOdd = 100;
        }
        SetOriginalAnimation(2 + variant);
    }
    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 0:
                if (!entered)
                {
                    entered = true;
                    timer = 33;
                    spinTimer = 8;
                    Invincible = true;
                    StoreMotion(0, 0x20);
                    SetOriginalAnimation(2 + variant);
                    return;
                }
                Planty parent = ParentPlant;
                if (parent is not { Alive: true } || parent.MarkedToRemove || parent.Health <= 0)
                {
                    Change(4);
                    vx = 0;
                    Invincible = false;
                    return;
                }
                if (--timer == 0)
                {
                    Origin += (0, -8);
                    Change(2);
                    Invincible = false;
                }
                Spin();
                MoveOriginal(0, vy);
                return;
            case 2:
                if (!entered)
                {
                    entered = true;
                    StoreMotion(PlayerOnRight() ? (short) 0x200 : (short) -0x200, 0x300);
                    timer = spinTimer = 8;
                    SetOriginalAnimation(2 + variant);
                    return;
                }
                if (timer != 0)
                    timer--;
                vy = (short) (vy - 0x40);
                MoveOriginal(vx, vy);
                if (vy < 0)
                    Change(4);
                Spin();
                return;
            case 4:
                if (!entered)
                {
                    entered = true;
                    StoreMotion(vx, 0);
                    SetOriginalAnimation(2 + variant);
                    return;
                }
                if (Landed)
                {
                    Change(6);
                    return;
                }
                vy = (short) (vy - 0x40);
                MoveOriginal(vx, vy);
                Spin();
                return;
            case 6:
                if (!entered)
                {
                    entered = true;
                    bool right = PlayerOnRight();
                    StoreMotion(right ? (short) 0x80 : (short) -0x80, 0);
                    Direction = right ? Direction.RIGHT : Direction.LEFT;
                    SetOriginalAnimation(3 + variant);
                    return;
                }
                if (!Landed)
                {
                    Change(4);
                    spinTimer = 8;
                    return;
                }
                if (BlockedLeft || BlockedRight)
                {
                    vx = (short) -vx;
                    Direction = Direction.Oposite();
                }
                MoveOriginal(vx, 0);
                AdvanceOriginalAnimation();
                return;
        }
    }
    private bool PlayerOnRight()
    {
        return Engine.Player is { } player && (ushort) player.Origin.X.Floor() >= (ushort) Origin.X.Floor();
    }

    private void Change(byte state)
    {
        mode = state;
        entered = false;
    }
    private void Spin()
    {
        if (--spinTimer == 0)
        {
            spinTimer = 8;
            Direction = Direction.Oposite();
        }
    }
}
