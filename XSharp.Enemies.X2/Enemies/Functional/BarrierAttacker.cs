using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $03:A859. Horizontal patrol with two guards, a breakable field and a separate core.</summary>
public sealed class BarrierAttacker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BarrierAttacker),
        new(EnemyMotion.Fly, EnemyAttack.None, Health: 2, Damage: 2, Speed: 2), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartsRight = (source & 0x40) != 0,
            // $06:D2EE has four words, followed by the fragment list.
            PatrolDistance = (source & 15) switch { 0 => 128, 1 => 192, 2 => 224, 3 => 256, _ => 0 }
        }
    };
    public override EnemyDefinition Definition => Data;
    public bool StartsRight { get; set; }
    public int PatrolDistance { get; set; } = 128;
    public override bool UsesGenericController => PatrolDistance == 0;
    public override bool CanBeCrystallized => !UsesGenericController;
    public override int ControllerAge => UsesGenericController ? base.ControllerAge : age;

    internal enum Phase
    {
        StartOpening, Opening, StartPatrol, Patrolling, StartTurn, Turning, StartRecovery, Holding, Closing
    }
    internal Phase State { get; private set; }
    private BarrierAttackerAnimation animation = new();
    private int age, left, right;
    private byte timer, coreLock;
    private bool charged;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        Layer = 1; // $03:A86E sets both OBJ priority bits before the first turn.
        SetAnimationNames("Original", "Idle");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Vector.NULL_VECTOR;
        age = timer = coreLock = 0;
        charged = false;
        State = Phase.StartOpening;
        left = Origin.X.Floor() - (StartsRight ? 0 : PatrolDistance);
        right = left + PatrolDistance;
        animation.Set(0);
        if (!UsesGenericController)
        {
            KillOnOffscreen = false;
            SyncPose();
        }
    }

    protected override void DoPhysics()
    {
        // $00:D9E3 only integrates the stored velocity on patrol updates.
    }

    protected override void UpdateController()
    {
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        age++;
        if (coreLock != 0)
            coreLock--;
        switch (State)
        {
            case Phase.StartOpening:
                animation.Set(1);
                charged = true;
                State = Phase.Opening;
                break;
            case Phase.Opening:
                animation.Advance();
                if (animation.EndMarker)
                    State = Phase.StartPatrol;
                break;
            case Phase.StartPatrol:
                animation.Set(2);
                Velocity = (Direction == Direction.RIGHT ? 2 : -2, 0);
                State = charged ? Phase.Patrolling : Phase.StartRecovery;
                break;
            case Phase.Patrolling:
                animation.Advance();
                Origin += Velocity;
                if (Direction == Direction.RIGHT ? Origin.X.Floor() >= right : Origin.X.Floor() < left)
                    State = Phase.StartTurn;
                // $03:A93F tests the field after movement, overriding even a pending turn.
                if (!charged)
                    State = Phase.StartRecovery;
                break;
            case Phase.StartTurn:
                animation.Set(4);
                timer = 4;
                State = Phase.Turning;
                break;
            case Phase.Turning:
                animation.Advance();
                if (--timer == 0)
                {
                    Direction = Direction == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
                    State = Phase.StartPatrol;
                }
                break;
            case Phase.StartRecovery:
                animation.Set(3);
                timer = 30;
                State = Phase.Holding;
                break;
            case Phase.Holding:
                if (--timer == 0)
                    State = Phase.Closing;
                break;
            case Phase.Closing:
                animation.Advance();
                if (animation.EndMarker)
                    State = Phase.StartOpening;
                break;
        }
        SyncPose();
    }

    private void SyncPose()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    // $06:D29B selects four independent boxes using animation flags, not assembly frame numbers.
    // Order matters where a guard or the field overlaps the exposed core.
    private static readonly byte[] Selectors = [0x00, 0x15, 0x1A, 0x6A, 0x7A, 0x4A, 0x05, 0x8F];
    private static readonly Box[] Lower = [new(-13, 1, 12, 10), new(-13, 5, 12, 10), new(-7, 11, 12, 8), new(-7, 7, 14, 10)];
    private static readonly Box[] Upper = [new(-13, -13, 12, 14), new(-13, -17, 12, 14), new(-7, -19, 12, 8), new(-7, -18, 14, 12)];
    private static readonly Box[] Field = [Box.EMPTY_BOX, new(-14, -7, 12, 14), new(-21, -9, 16, 18), new(-26, -16, 20, 32)];
    private static readonly Box[] Core = [new(-2, -6, 14, 14), new(-13, -11, 26, 24), new(-7, -5, 14, 12)];
    private int Selector => Selectors[animation.Flags & 0x7F];
    private int FieldIndex => charged ? (Selector >> 4) & 3 : 0;
    public override int HitboxPartCount => !Alive || UsesGenericController ? 1 :
        2 + (FieldIndex != 0 ? 1 : 0) + (coreLock == 0 ? 1 : 0);

    private Box LocalPart(int index) => index switch
    {
        0 => Lower[Selector & 3],
        1 => Upper[(Selector >> 2) & 3],
        2 when FieldIndex != 0 => Field[FieldIndex],
        _ => Core[Selector >> 6]
    };

    protected override Box GetHitbox()
    {
        if (!Alive || UsesGenericController)
            return base.GetHitbox();
        Box bounds = LocalPart(0);
        for (int i = 1; i < HitboxPartCount; i++)
            bounds |= LocalPart(i);
        return bounds;
    }

    public override Box GetHitboxPart(int index)
    {
        if (!Alive || UsesGenericController)
            return base.GetHitboxPart(index);
        if ((uint) index >= HitboxPartCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        Box part = Origin + LocalPart(index);
        return Direction == DefaultDirection ? part : part.Mirror(Origin);
    }

    protected override void OnContactDamage(Player player)
    {
        if (IntersectsHitboxes(player))
            base.OnContactDamage(player);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (UsesGenericController || attacker is not Weapon && attacker is not INativeWeaponAttack)
            return base.OnTakeDamage(attacker, ref damage);

        for (int i = 0; i < HitboxPartCount; i++)
        {
            if (!attacker.IntersectsHitbox(GetHitboxPart(i)))
                continue;
            bool field = i == 2 && FieldIndex != 0;
            // Disk Boy's reviewed metadata includes the same common rows 1 and 12.
            byte? response = i < 2 ? (byte) 0x80 : DiskBoy08.NativeDamage(attacker, field ? 0x06F5D1 : 0x06F40A);
            if (response == 0x80 || field && response == null && attacker is BusterLemon { DashLemon: false })
            {
                if (attacker is Weapon weapon)
                {
                    weapon.ReflectionSoundGame = SoundGame;
                    weapon.Reflect();
                }
                damage = 0;
                return false;
            }
            if (response is byte value && value < 128)
                damage = value;
            if (!field)
                return base.OnTakeDamage(attacker, ref damage);

            // The field has a temporary one-HP receiver. Notify the weapon, preserving core HP.
            if (base.OnTakeDamage(attacker, ref damage) && damage > 0)
            {
                charged = false;
                coreLock = 16;
                PlayNativeSound(0x2C, "Barrier Attacker field break");
            }
            return false;
        }
        return false;
    }
}

/// <summary>Sprite $51, selectors 0 through 4 at $2F:C43B. Every loop returns to its first entry.</summary>
[XSharp.Serialization.Serializable]
internal sealed class BarrierAttackerAnimation : X2AnimationCursor
{
    private static readonly X2AnimationScript[] Scripts =
    [
        new(0xC451, [new(16, 0, 0), new(16, 0x80, 0)], 0),
        new(0xC459,
        [
            new(16, 0, 0), new(8, 1, 1), new(5, 2, 3), new(2, 2, 4),
            new(3, 2, 5), new(3, 3, 6), new(3, 3, 7), new(2, 3, 2),
            new(2, 3, 12), new(2, 3, 2), new(2, 3, 12), new(2, 3, 2),
            new(2, 4, 13), new(2, 4, 2), new(2, 4, 13), new(2, 0x84, 13)
        ], 0),
        new(0xC48B, [new(1, 4, 2), new(1, 4, 15), new(1, 4, 3), new(1, 0x84, 16)], 0),
        new(0xC499,
        [
            new(16, 5, 2), new(6, 6, 1), new(18, 0, 0), new(2, 0, 8),
            new(4, 0, 9), new(6, 0, 10), new(8, 0, 11), new(8, 0x80, 11)
        ], 0),
        new(0xC4B3, [new(1, 7, 17), new(1, 0x87, 18)], 0)
    ];

    protected override X2AnimationScript Script(byte id) => Scripts[id];
}
