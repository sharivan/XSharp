using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $81:C255..C422: hidden/proximity, opening, Iworm production and closing scripts.</summary>
public sealed class Planty : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Planty), new(EnemyMotion.Stationary, EnemyAttack.Spawn, Health: 2, Damage: 3, Speed: 0, ChildType: typeof(Iworm)), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode;
    private bool entered;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        mode = 0;
        entered = false;
        Invincible = true;
        ContactDamage = 0;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 0:
                if (!entered)
                {
                    entered = true;
                    Invincible = true;
                    ContactDamage = 0;
                    SetOriginalAnimation(0);
                    return;
                }
                if (PlayerInRange())
                {
                    Invincible = false;
                    Change(2);
                }
                return;
            case 2:
                if (!entered)
                {
                    entered = true;
                    SetOriginalAnimation(0);
                    return;
                }
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    Change(4);
                    return;
                }
                if ((OriginalAnimation.Flags & 2) != 0)
                {
                    PlayNativeSound(0x2F, "Planty emergence");
                    ContactDamage = 3;
                }
                AdvanceOriginalAnimation();
                return;
            case 4:
                if (!entered)
                {
                    entered = true;
                    SetOriginalAnimation(1);
                    return;
                }
                if (Engine.Player is { } player)
                    Direction = (ushort) player.Origin.X.Floor() >= (ushort) Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
                if ((OriginalAnimation.Flags & 1) != 0 && Engine.Entities.Count < Consts.MAX_ENTITIES - 8)
                {
                    Iworm worm = Engine.Entities.Create<Iworm>();
                    worm.Origin = Origin + (0, -6);
                    worm.ParentPlant = Engine.Entities.GetReferenceTo(this);
                    worm.Spawn();
                }
                if ((OriginalAnimation.Flags & 128) != 0 && !PlayerInRange())
                    Change(6);
                AdvanceOriginalAnimation();
                return;
            case 6:
                if (!entered)
                {
                    entered = true;
                    SetOriginalAnimation(4);
                    return;
                }
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    Change(0);
                    return;
                }
                if ((OriginalAnimation.Flags & 2) != 0)
                    ContactDamage = 0;
                AdvanceOriginalAnimation();
                return;
        }
    }
    private void Change(byte state)
    {
        mode = state;
        entered = false;
    }
    private bool PlayerInRange()
    {
        if (Engine.Player is not { } player)
            return false;
        var d = Definition.Art.OriginalAnimation;
        int x = (sbyte) d.Read(0x86C5E7, true), y = (sbyte) d.Read(0x86C5E8, true);
        int w = d.Read(0x86C5E9, true), h = d.Read(0x86C5EA, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return (Origin + new Box(x - w, y - h, w * 2, h * 2)).IsOverlaping(player.Hitbox);
    }
}
