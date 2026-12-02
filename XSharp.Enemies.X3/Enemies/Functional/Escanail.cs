using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $05:B7AC..B9C7. Wall traversal with 120-tick waits,
/// one-pixel descent, quarter-pixel ascent and shell-loss platform behavior.</summary>
public sealed class Escanail : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Escanail), new(EnemyMotion.Fly, Health: 63, Damage: 1, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    private byte phase, timer;
    private bool shellLost;
    private short vy;
    protected override void InitializeOriginalControl()
    {
        phase = 0;
        timer = 120;
        vy = 0;
        shellLost = false;
        Direction = (Subtype & 0xF0) != 0 ? Direction.RIGHT : Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(4);
    }
    protected override void ThinkOriginalControl()
    {
        switch (phase)
        {
            case 0:
                if (--timer == 0)
                {
                    SelectTransition();
                    phase = 2;
                    vy = -0x100;
                }
                break;
            case 2:
                MoveOriginal(0, vy);
                if (AtWallEnd())
                {
                    SelectTransition();
                    phase = 4;
                    timer = 120;
                }
                break;
            case 4:
                if (--timer == 0)
                {
                    SelectTransition();
                    phase = 6;
                    vy = 0x40;
                }
                break;
            case 6:
                MoveOriginal(0, vy);
                if (AtWallEnd())
                {
                    vy = 0;
                    timer = 120;
                    SelectTransition();
                    phase = 0;
                }
                break;
        }
        AdvanceOriginalAnimation();
    }
    private bool AtWallEnd()
    {
        int y = phase == 2 ? 26 : -41;
        bool reverse = (Subtype & 0xF0) != 0;
        return (CollisionAt(Origin + (reverse ? 8 : -8, y)) & 127) != 0 ||
            (CollisionAt(Origin + (reverse ? -5 : 5, y)) & 127) == 0;
    }
    private void SelectTransition()
    {
        int selector = phase switch
        {
            0 => 5,
            2 => 0,
            4 => 1,
            _ => 4
        };
        SetOriginalAnimation(selector + (shellLost ? 2 : 0));
    }
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (shellLost || Health < 56)
            return;
        shellLost = true;
        ContactDamage = 0;
        CollisionData = CollisionData.SOLID;
        SetOriginalAnimation(phase switch
        {
            0 => 6,
            2 => 7,
            4 => 2,
            6 => 3,
            _ => 2
        });
        // The native routine emits detached shell/debris here; its body becomes a rideable platform.
    }
    protected override bool OnBreak()
    {
        if (!shellLost)
            return base.OnBreak();
        Health = 1;
        Invincible = true;
        return false;
    }
    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        int pointer = shellLost ? 0x06BD01 : 0x06BCF7;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return new Box(x - width, y - height, width * 2, height * 2);
    }
    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}
