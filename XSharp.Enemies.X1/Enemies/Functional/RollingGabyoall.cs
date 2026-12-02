using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $87:D119..D3AC: bounded patrol, forty-tick decision clock,
/// native RNG branching and script-driven transformations.</summary>
public sealed class RollingGabyoall : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RollingGabyoall), new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Armored, Health: 1, Damage: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    private byte mode, phase, timer;
    private bool alternate, longTransform;
    private short vx;
    private FixedSingle homeX;
    protected override void InitializeOriginalControl()
    {
        homeX = Origin.X;
        mode = 2;
        phase = 0;
        timer = 40;
        alternate = true;
        vx = Engine.Player is { } player && player.Origin.X >= Origin.X ? (short) 0xC0 : (short) -0xC0;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(3);
    }
    protected override void ThinkOriginalControl()
    {
        if (mode == 2)
        {
            if (--timer == 0)
            {
                int choice = Engine.RNG.NextValue() & 7;
                bool skip = alternate ? choice == 0 : choice >= 4;
                longTransform = alternate ? choice >= 4 : choice >= 2;
                if (skip)
                {
                    timer = 40;
                    Patrol();
                    UpdateContact();
                    return;
                }
                alternate = !alternate;
                vx = Engine.Player is { } player && player.Origin.X >= Origin.X ? (short) 0xC0 : (short) -0xC0;
                mode = 4;
                phase = 0;
                UpdateContact();
                return;
            }
            Patrol();
            UpdateContact();
            return;
        }
        if (phase == 0)
        {
            SetOriginalAnimation(alternate ? 1 : 2);
            phase = longTransform ? (byte) 6 : alternate ? (byte) 4 : (byte) 2;
            if (longTransform)
                timer = 128;
            UpdateContact();
            return;
        }
        if (phase == 6)
        {
            if (--timer == 0)
            {
                phase = 8;
                UpdateContact();
                return;
            }
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                alternate = (OriginalAnimation.Flags & 15) != 1;
                SetOriginalAnimation(alternate ? 1 : 2);
            }
            else
                AdvanceOriginalAnimation();
            Patrol();
            UpdateContact();
            return;
        }
        if ((OriginalAnimation.Flags & 128) != 0)
        {
            mode = 2;
            phase = 0;
            timer = 40;
        }
        else
        {
            Patrol();
            AdvanceOriginalAnimation();
        }
        UpdateContact();
    }
    private void Patrol()
    {
        MoveOriginal(vx, 0);
        FixedSingle delta = Origin.X - homeX;
        if (delta.Abs < 48)
            return;
        Origin = (homeX + (delta >= 0 ? 48 : -48), Origin.Y);
        vx = (short) -vx;
        Direction = Direction.Oposite();
    }
    private void UpdateContact()
    {
        ContactDamage = (OriginalAnimation.Flags & 32) != 0 ? 0 : 3;
    }

    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        int flags = OriginalAnimation.Flags;
        int pointer = (flags & 0x30) == 0x10 ? 0x86D3D9 : (flags & 0x22) == 0x22 ? 0x86D3E3 : 0x86D3DE;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}
