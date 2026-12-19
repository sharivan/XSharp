using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $81:C255..C422: hidden/proximity, opening, Iworm production and closing scripts.</summary>
public sealed class Planty : OriginalAnimatedEnemy, IEntitySnapshotListener
{
    public static EnemyDefinition Data { get; } = new(typeof(Planty), new(EnemyMotion.Stationary, EnemyAttack.Spawn, Health: 2, Damage: 3, Speed: 0, ChildType: typeof(Iworm)), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode;
    private bool entered;
    private Box body;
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
        SetBody(false);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        // The previous controller saved the contact flag but no body box.
        if (Alive && ContactDamage > 0 && body.Width == 0)
            SetBody(true);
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
                    SetBody(false);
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
                    SetBody(true);
                    PlayNativeSound(0x2F, "Planty emergence");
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
                // $81:C37E emits debris only. The next hidden entry clears the body.
                AdvanceOriginalAnimation();
                return;
        }
    }
    private void Change(byte state)
    {
        mode = state;
        entered = false;
    }

    protected override Box GetHitbox() => body;

    private void SetBody(bool active)
    {
        // Entity.Hitbox mirrors the native left-facing box around the actor.
        body = active ? ReadBox(0x86C5E3) : Box.EMPTY_BOX;
        ContactDamage = active ? Definition.Profile.Damage : 0;
        HitResponse = active ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (Alive)
            UpdatePartition();
    }

    private Box ReadBox(int address)
    {
        var data = Definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(address, true), y = (sbyte) data.Read(address + 1, true);
        int w = data.Read(address + 2, true), h = data.Read(address + 3, true);
        return new Box(0, 0, x - w, y - h, w * 2, h * 2);
    }

    private bool PlayerInRange()
    {
        if (Engine.Player is not { } player)
            return false;
        // $81:C407 substitutes a horizontally centered box. $84:9C0E
        // compares whole pixels and accepts equality on both axes.
        Box proximity = PixelOrigin + ReadBox(0x86C5E7);
        Box target = player.Hitbox.RoundOriginToFloor();
        return proximity.Left <= target.Right && proximity.Right >= target.Left &&
            proximity.Top <= target.Bottom && proximity.Bottom >= target.Top;
    }
}
