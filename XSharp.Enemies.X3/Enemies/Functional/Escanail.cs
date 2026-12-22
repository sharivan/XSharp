using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $05:B7AC..B9C7. Wall traversal with 120-tick waits,
/// one-pixel descent, quarter-pixel ascent and shell-loss platform behavior.</summary>
public sealed class Escanail : OriginalAnimatedEnemy
{
    // $05:B7C8
    public override bool IgnoresTriadThunderField => true;

    public static EnemyDefinition Data { get; } = new(typeof(Escanail), new(EnemyMotion.Fly, Health: 63, Damage: 1, Speed: 0), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, ReversedWall = (variant & 0xF0) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    public bool ReversedWall { get; set; }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<EscanailShellPiece>();
    }

    private byte phase, timer, hurtTicks;
    private bool shellLost;
    private short vy;
    protected override void InitializeOriginalControl()
    {
        phase = hurtTicks = 0;
        timer = 120;
        SetSpeed(0);
        shellLost = false;
        Direction = ReversedWall ? Direction.RIGHT : Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(4);
    }

    private void SetSpeed(short speed)
    {
        vy = speed;
        Velocity = (0, FixedSingle.FromSubpixels(-vy));
    }

    protected override void ThinkOriginalControl()
    {
        if (hurtTicks != 0)
        {
            hurtTicks--;
            return;
        }

        switch (phase)
        {
            case 0:
                if (--timer == 0)
                {
                    SelectTransition();
                    phase = 2;
                    SetSpeed(-0x100);
                }
                break;
            case 2:
                MoveOriginal(0, vy);
                if (AtWallEnd())
                {
                    // $05:B8AC clears acceleration only. The down speed survives this wait.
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
                    SetSpeed(0x40);
                }
                break;
            case 6:
                MoveOriginal(0, vy);
                if (AtWallEnd())
                {
                    SetSpeed(0);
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
        return (CollisionAt(Origin + (ReversedWall ? 8 : -8, y)) & 127) != 0 ||
            (CollisionAt(Origin + (ReversedWall ? -5 : 5, y)) & 127) == 0;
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

    private static bool NativeColumn(Sprite attacker, out byte column)
    {
        if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true } attack &&
            attack.NativeWeaponIndex < X3EnemyDamageData.Receiver02.Length)
        {
            column = attack.NativeWeaponIndex;
            return true;
        }
        column = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || !NativeColumn(attacker, out byte column))
            return base.GetWeaponDamage(attacker, damage);

        // $06:E2BA starts on receiver 02. $05:B985 switches to 01 ($06:E641).
        return shellLost ? 0 : X3EnemyDamageData.Receiver02[column];
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (hurtTicks != 0)
            return false;
        if (!shellLost || !NativeColumn(attacker, out byte column) || column != 4)
            return base.OnTakeDamage(attacker, ref damage);

        // Receiver 01's only nonzero response is reflection at column 04.
        HitResponse previous = HitResponse;
        HitResponse = HitResponse.REFLECT;
        try
        {
            return base.OnTakeDamage(attacker, ref damage);
        }
        finally { HitResponse = previous; }
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0 || Health <= 0)
            return;

        // $04:CF91 loads 16 for ordinary hits. $02:DE16 resumes on underflow.
        if (NativeColumn(attacker, out byte column) && column is not (4 or 14 or 23))
            hurtTicks = 17;

        // $04:CF9F sets HP bit 7 before $05:B96A compares against $38 and
        // branches on N. Tagged $B8 skips detachment, tagged $B7 falls through.
        if (shellLost || Health >= 56)
            return;
        shellLost = true;
        ContactDamage = 0;
        CollisionData = CollisionData.SOLID;
        EscanailShellPiece.Emit(this);
        SetOriginalAnimation(phase switch
        {
            0 => 6,
            2 => 7,
            4 => 2,
            6 => 3,
            _ => 2
        });
        hurtTicks = 2; // $05:B983 replaces the ordinary timer with 1.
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
        // Entity.Hitbox and Sprite.CollisionBox each apply the direction mirror.
        return new Box(x - width, y - height, width * 2, height * 2);
    }
    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}
