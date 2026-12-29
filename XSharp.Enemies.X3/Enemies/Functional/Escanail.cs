using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $05:B7AC..B9C7. Wall traversal with 120-tick waits,
/// one-pixel descent, quarter-pixel ascent and shell-loss platform behavior.</summary>
public sealed class Escanail : OriginalAnimatedEnemy, IX3WeaponTarget, IPlayerSolidContactSource
{
    // $05:B7C4 keeps the head and the exposed platform behind
    // the fixed player group, including the ride and dismount.
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;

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

    private byte phase, timer;
    private int hurtTicks;
    private bool shellLost, submitted, weaponInhibited;
    private Direction contact;
    private enum Exit { None, Offscreen, Defeated, Release }
    private Exit exit;

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && CanReceiveWeapon;
    private bool CanReceiveWeapon => exit == Exit.None && !weaponInhibited && hurtTicks == 0;

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(contact) : default;

    void IPlayerSolidContactSource.AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (shellLost && player == Engine.Player) solids.Add(this);
    }

    protected override void InitializeOriginalControl()
    {
        phase = 0;
        hurtTicks = 0;
        submitted = weaponInhibited = false;
        contact = Direction.NONE;
        exit = Exit.None;
        timer = 120;
        SetSpeed(0);
        shellLost = false;
        Direction = ReversedWall ? Direction.RIGHT : Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(4);
    }

    private void SetSpeed(short speed)
    {
        Velocity = (0, FixedSingle.FromSubpixels(-speed));
    }

    protected override void ThinkOriginalControl()
    {
        contact = Direction.NONE;
        if (exit == Exit.Offscreen)
        {
            RetireForProximity();
            return;
        }
        if (exit == Exit.Defeated)
        {
            exit = Exit.Release;
            Break();
            return;
        }
        if (SpawnOnCameraColumn && FrameCounter == 0)
        {
            Visible = false;
            return;
        }

        if (hurtTicks != 0)
        {
            // $05:B80B restores mode 02 and one HP if the shared stun
            // handler selects mode 04. Even during stun the platform is solid.
            if (X3EnemyDamage.AdvanceDrillStun(this, ref hurtTicks, out submitted))
            {
                hurtTicks = 0;
                Health = 1;
                CheckTouchingEntities = true;
            }
            Visible = submitted;
            if (shellLost) ResolvePlatform();
            return;
        }

        // $05:B837 submits before motion. A body outside the inner margin
        // keeps moving up to the separate 64-pixel lifetime boundary.
        if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 64, out submitted))
        {
            exit = Exit.Offscreen;
            return;
        }
        Visible = submitted;
        var rider = shellLost ? ResolvePlatform() : null;
        var previous = PixelOrigin;
        AdvancePatrol();
        if (rider != null) rider.Origin += PixelOrigin - previous;
        if (submitted)
        {
            if (!shellLost) X3EnemyContact.CheckPlayer(this, Hitbox);
            if (OwnsWeaponCollisionPass && CanReceiveWeapon) CheckFirstX3Weapon();
            if (exit != Exit.None || MarkedToRemove) return;
        }
        AdvanceOriginalAnimation();
    }

    private Player ResolvePlatform() => X3EnemyContact.ResolvePlatform(this,
        new((short)(16 * Direction.GetHorizontalSignal()), 0, 16, 5), out contact);

    private void AdvancePatrol()
    {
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
                Origin += Velocity;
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
                Origin += Velocity;
                if (AtWallEnd())
                {
                    SetSpeed(0);
                    timer = 120;
                    SelectTransition();
                    phase = 0;
                }
                break;
        }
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
        byte response = shellLost ? X3EnemyDamageData.Receiver01[column] : X3EnemyDamageData.Receiver02[column];
        return response >= 0x80 ? 0 : response;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!CanReceiveWeapon) return false;
        if (shellLost && NativeColumn(attacker, out byte column))
        {
            if (attacker is Weapon weapon)
            {
                if (X3EnemyDamageData.Receiver01[column] == 0x80)
                {
                    weapon.ReflectionSoundGame = OriginalGame.X3;
                    weapon.Reflect();
                }
                else NotifyBlockedWeapon(weapon);
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0 || shellLost) return;
        if (Health <= 0)
        {
            exit = Exit.Defeated;
            HitResponse = HitResponse.IGNORE;
            CheckTouchingEntities = false;
            return;
        }

        // $04:CF77 skips the mode 0A write for ordinary buster shots.
        bool stun = NativeColumn(attacker, out byte column) && column is 4 or 14 or 23;
        if (Health >= 56)
        {
            if (stun) hurtTicks = column == 4 ? 69 : 17;
            return;
        }

        // $05:B96A compares the tagged HP byte. $B8 keeps the shell and
        // $B7 sheds it. +30 becomes 1 but only mode 0A counts it down.
        shellLost = true;
        weaponInhibited = !stun;
        hurtTicks = stun ? 2 : 0;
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
    }

    // $05:B889 releases the record directly without effects or a drop roll.
    protected override void OnExplode() { }
    protected override void DropItems() { }

    protected override bool OnBreak()
    {
        if (exit == Exit.Defeated) return false;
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
