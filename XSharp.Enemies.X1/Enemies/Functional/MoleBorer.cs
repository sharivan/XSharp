using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal enum MoleBorerPhase : byte
{
    Waiting = 0,
    Walking = 2,
    Falling = 4,
    Breaking = 6,
    BreakingInAir = 8
}

/// <summary>X1 $83:BF44. The drill uses an adapted frontal shield and the host owns terrain edits.</summary>
public sealed class MoleBorer : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MoleBorer),
        new(EnemyMotion.Patrol, Defense: EnemyDefense.FrontalShield, Health: 60, Damage: 2, Speed: 1.25),
        nativeAnimation: true);
    public override EnemyDefinition Definition => Data;

    private const short WalkSpeed = 0x140;
    private const byte Acceleration = 0x40;
    private short upward;
    private byte below, side, airborne, recovery;
    internal MoleBorerPhase Phase { get; private set; }
    internal byte BreakupTicks { get; private set; }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = Direction.RIGHT;
        Phase = MoleBorerPhase.Waiting;
        upward = 0;
        BreakupTicks = below = side = airborne = recovery = 0;
        Visible = true;
        Invincible = false;
        Velocity = (FixedSingle.FromSubpixels(WalkSpeed), 0);
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        if (recovery != 0)
            recovery--;
        switch (Phase)
        {
            case MoleBorerPhase.Waiting:
                // $BFDC initializes a positive speed but $C00E only samples vertical separation.
                if (Engine.Player is { } player &&
                    System.Math.Abs(player.Origin.Y.Floor() - Origin.Y.Floor()) < 32)
                    Phase = MoleBorerPhase.Walking;
                return;

            case MoleBorerPhase.Walking:
                bool newFrame = OriginalAnimation.Remaining == 1;
                AdvanceOriginalAnimation();
                if (newFrame && OriginalAnimation.Frame == 3)
                    PlayNativeSound(0x42, "Mole Borer footstep");
                // $82823E integrates X alone, even if a previous fall left a stored Y speed.
                if (MoveBody(WalkSpeed) == 0)
                {
                    Phase = MoleBorerPhase.Falling;
                    airborne = 4;
                    upward = 0;
                    Velocity = Vector.NULL_VECTOR;
                }
                break;

            case MoleBorerPhase.Falling:
                if (MoveBody(0) != 0)
                {
                    Phase = MoleBorerPhase.Walking;
                    airborne = 0;
                    Velocity = (FixedSingle.FromSubpixels(WalkSpeed), FixedSingle.FromSubpixels(-upward));
                }
                break;

            case MoleBorerPhase.BreakingInAir:
                if ((MoveBody(0) & 4) != 0)
                    Phase = MoleBorerPhase.Breaking;
                goto case MoleBorerPhase.Breaking;

            case MoleBorerPhase.Breaking:
                if (--BreakupTicks == 0)
                    Break();
                else
                {
                    Visible = (BreakupTicks & 1) != 0;
                    if ((Engine.FrameCounter & 3) == 0)
                        Burst();
                }
                return;
        }
        if (below == 0x3F)
            Health = 0;
    }

    private byte MoveBody(short horizontal)
    {
        var previous = Origin;
        bool falling = Phase is MoleBorerPhase.Falling or MoleBorerPhase.BreakingInAir;
        if (falling)
            upward = unchecked((short) (upward - Acceleration));
        Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
        var target = previous + (Velocity.X, falling ? Velocity.Y : 0);
        var terrain = X1EnemyTerrain.Resolve(target, unchecked((ushort) previous.X.Floor()),
            unchecked((ushort) previous.Y.Floor()), upward, Acceleration, airborne, true,
            new(0, 5, 27, 14, 3), point => CollisionAt(new Vector(point.X, point.Y)), below, side);
        below = terrain.Below;
        side = terrain.Side;
        airborne = terrain.Airborne;
        Origin = terrain.Origin;
        return terrain.Contact;
    }

    protected override Box GetHitbox() => new(-27, -9, 54, 28);

    // $83:BF4F selects receiver row 9 at $86:F06D for the vulnerable body.
    private static ReadOnlySpan<byte> Resistance =>
        [1, 2, 3, 3, 32, 2, 2, 1, 1, 1, 3, 1, 1, 1, 1, 1, 2, 0, 2, 4, 2, 2, 2, 2, 1, 1, 1, 127, 1, 1];

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack
            ? Resistance[attack.NativeWeaponIndex] : base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return BreakupTicks == 0 && recovery == 0 && base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (damage <= 0)
            return;
        if (Phase == MoleBorerPhase.Waiting)
            Phase = MoleBorerPhase.Walking;
        recovery = 6;
    }

    protected override bool OnBreak()
    {
        // Explicit host removal of a healthy actor still uses the ordinary lifecycle.
        if (Health > 0)
            return base.OnBreak();
        if (Phase is MoleBorerPhase.Breaking or MoleBorerPhase.BreakingInAir)
            return BreakupTicks == 0;
        Phase = Phase == MoleBorerPhase.Falling ? MoleBorerPhase.BreakingInAir : MoleBorerPhase.Breaking;
        BreakupTicks = 180;
        ContactDamage = 0;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        PlayBreakup();
        return false;
    }

    private void Burst()
    {
        // $84:A4C6 rolls the cue and both offsets before trying to allocate the visual.
        byte command = (byte) (0x93 + (Engine.RNG.NextValue() & 3));
        int x = Origin.X.Floor() - 32 + (Engine.RNG.NextValue() & 63);
        int y = Origin.Y.Floor() - 32 + (Engine.RNG.NextValue() & 63);
        PlayNativeSound(command, "Mole Borer destruction burst");
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(new Vector(x, y), ExplosionEffectSound.NONE);
    }

    protected override void OnExplode()
    {
        if (Phase is not (MoleBorerPhase.Breaking or MoleBorerPhase.BreakingInAir))
            PlayBreakup();
    }

    private void PlayBreakup()
    {
        bool played = PlayNativeSound(0x21, "Mole Borer mechanical breakup");
        if (Engine.Entities.Count < Consts.MAX_ENTITIES)
            Engine.SpawnExplosion(Origin, played ? ExplosionEffectSound.NONE : ExplosionEffectSound.ENEMY_DIE_3);
    }

    // $83:C0D0 retires the slot directly after the last countdown tick.
    protected override void DropItems()
    {
    }
}
