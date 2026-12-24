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

/// <summary>X3 USA $07:8580..879E. Rolling motion, finite walking timer,
/// script-driven blade deployment and receiver 06.</summary>
public sealed class Blady : OriginalAnimatedEnemy, IX3WeaponTarget
{
    // $07:859A overwrites the sprite-record health with 16.
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Blady),
        new(EnemyMotion.Patrol, Health: 16, Damage: 2, Speed: 1), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<BladyDust>();
        Engine.CallPrecacheAction<BladyFragment>();
    }

    private short vx, vy, desiredX;
    private ushort remaining;
    private bool deploying, deploymentRequested, deployed;
    private byte gravity, dropRow;
    private enum Exit { None, Defeat, Collision, Release, Offscreen }
    private Exit exit;
    private bool submitted, supported;
    private int drillTicks;
    public override bool IgnoresTriadThunderField => gravity != 0;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => !Engine.UseOriginalObjectSlots;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && exit == Exit.None && drillTicks == 0;
    public override bool Landed => supported && CheckCollisionWithWorld && !NoClip;
    internal bool DustGrounded => gravity == 0;
    public BladyNativeState NativeState => new(vx, vy, remaining, deploying, deployed, OriginalAnimation.Frame);
    protected override void InitializeOriginalControl()
    {
        exit = Exit.None;
        submitted = supported = false;
        drillTicks = dropRow = 0;
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
        vx = desiredX = (short) (Direction.GetHorizontalSignal() * 0x100);
        vy = 0;
        gravity = 0;
        remaining = 480;
        deploying = deploymentRequested = deployed = false;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(1);
        Velocity = (FixedSingle.FromSubpixels(vx), 0);
    }
    protected override void ThinkOriginalControl()
    {
        switch (exit)
        {
            case Exit.Offscreen:
                RetireForProximity();
                return;
            case Exit.Defeat:
            case Exit.Collision:
                // $07:86DC emits the blast before requesting any pieces.
                Visible = false;
                Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
                BladyFragment.Emit(this, deployed || deploying || deploymentRequested);
                if (exit == Exit.Defeat) X3WeaponDrops.Roll(Engine, Origin, dropRow);
                exit = Exit.Release;
                return;
            case Exit.Release:
                Break();
                return;
        }
        if (drillTicks > 0)
        {
            if (X3EnemyDamage.AdvanceDrillStun(this, ref drillTicks, out submitted))
                exit = Exit.Offscreen;
            return;
        }
        if (SpawnOnCameraColumn && FrameCounter == 0)
        {
            Visible = false;
            return;
        }
        if (deploying)
        {
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                deploying = false;
                deployed = true;
                deploymentRequested = false;
                desiredX = (short) (Direction.GetHorizontalSignal() * 0x200);
                vx = 0;
                Velocity = (0, Velocity.Y);
                BladyDust.Emit(this);
                SetOriginalAnimation(4);
            }
            else if ((OriginalAnimation.Flags & 32) != 0)
                Origin -= (0, 1); // $07:86A6: make room for the expanded contact shape.
        }
        else
        {
            if (vx != desiredX)
                vx += (short) (desiredX < 0 ? -0x20 : 0x20);
            vy = unchecked((short) (vy - gravity));
            Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
            // $07:8640 integrates before the timer check. $04:C0F7 uses
            // the second descriptor, with side insets 6 and 8 respectively.
            if (--remaining == 0)
            {
                Origin += Velocity;
                exit = Exit.Collision;
            }
            else
            {
                var terrain = CheckCollisionWithWorld && !NoClip
                    ? X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin, Velocity,
                        GetCollisionBox(), deployed ? 8 : 6, gravity == 0 ? 4 : 0)
                    : new X3ProjectileTerrain(Origin + Velocity, 0, false);
                Origin = terrain.Position;
                supported = (terrain.Flags & 4) != 0;
                if ((terrain.Flags & 3) != 0)
                    exit = Exit.Collision;
                else if (supported)
                {
                    vy = 0;
                    Velocity = (Velocity.X, 0);
                    gravity = 0;
                }
                else
                    gravity = 0x40;
            }
            // $07:8675..869D defers the weapon-triggered transformation until grounded.
            if (exit == Exit.None && !deployed && deploymentRequested && Landed)
            {
                deploying = true;
                PlayNativeSound(0x44, "Blady blade deployment", deduplicate: false);
                SetOriginalAnimation(2);
            }
        }
        AdvanceOriginalAnimation();

        // $07:860B reads the prior submission at the current position. A
        // lethal hit branches around both player contact and resubmission.
        if (submitted)
        {
            if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
            if (exit == Exit.Defeat || MarkedToRemove) return;
            X3EnemyContact.CheckPlayer(this, Hitbox);
        }
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (SpawnOnCameraColumn) Visible = submitted;
        if (Engine.UseOriginalObjectSlots && KillOnOffscreen && !submitted)
        {
            exit = Exit.Offscreen;
            Visible = false;
        }
        if (exit != Exit.None)
        {
            CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
        }
    }

    public override BombReaction ParasiticBombReaction => BombReaction.Roll;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || attacker is not INativeWeaponAttack
            { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var column } ||
            column >= X3EnemyDamageData.Receiver06.Length)
            return base.GetWeaponDamage(attacker, damage);

        // Response 86 links the attack at $04:D00E without an HP debit.
        byte value = X3EnemyDamageData.Receiver06[column];
        return value == 0x86 ? 0 : value;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        drillTicks == 0 && (exit is Exit.None or Exit.Collision) && base.OnTakeDamage(attacker, ref damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0) return;
        if (Health <= 0)
        {
            exit = Exit.Defeat;
            HitResponse = HitResponse.IGNORE;
            CheckTouchingEntities = false;
            dropRow = X3WeaponDrops.SelectRow(attacker, 2);
            return;
        }

        // $07:8613 stores the surviving hit. $07:8675 latches only
        // column 00 and waits for the next grounded movement update.
        if (!deployed && (attacker is BusterLemon { IsDashBuster: false } ||
            attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
                WeaponGame: OriginalGame.X3, NativeWeaponIndex: 0 }))
            deploymentRequested = true;
        if (X3EnemyDamage.IsDrill(attacker)) drillTicks = 17;
    }

    protected override bool OnBreak() => exit is Exit.None or Exit.Release && base.OnBreak();

    protected override void OnExplode()
    {
        if (exit != Exit.Release) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (exit != Exit.Release) base.DropItems();
    }

    protected override Box GetHitbox()
    {
        return deployed ? new(-21, -22, 42, 44) : new(-13, -13, 26, 26);
    }

    protected override Box GetCollisionBox()
    {
        // $06:BCA8 uses radius 21 for damage and 22 for terrain.
        return deployed ? new(-22, -22, 44, 44) : GetHitbox();
    }
}

public sealed class BladyFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:8717 requests selectors 6 and 9 only after the blades are armed.
    // The last two selector 8 requests toggle the horizontal orientation.
    internal static void Emit(Blady body, bool blades)
    {
        if (blades) EmitPieces<BladyFragment>(body, [10, 13]);
        EmitPieces<BladyFragment>(body, [12, 11]);
        EmitPieces<BladyFragment>(body, [12, 12], mirror: true);
    }
}

public readonly record struct BladyNativeState(short VelocityX, short VelocityY, ushort RemainingWalkTicks,
    bool Deploying, bool Deployed, byte Frame);
