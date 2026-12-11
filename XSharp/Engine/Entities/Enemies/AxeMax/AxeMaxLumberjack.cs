using System.Linq;
using XSharp.Gameplay.X1;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.AxeMax;

public enum AxeMaxLumberjackState
{
    IDLE = 0,
    LAUGHING = 1,
    THROWING = 2
}

public class AxeMaxLumberjack : Enemy, IFSMEntity<AxeMaxLumberjackState>
{
    #region StaticFields
    public static readonly FixedSingle HP = 8;
    public static readonly FixedSingle CONTACT_DAMAGE = 3;

    public static readonly Box HITBOX = ((-6, 0), (-12, -16), (12, 16));
    public static readonly Box COLLISION_BOX = ((-6, 0), (-12, -16), (12, 16));
    public static readonly FixedSingle COLLISION_BOX_LEGS_HEIGHT = 5;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<AxeMax>();
    }
    #endregion

    private EntityReference<AxeMax> axeMax;
    private long initializedFrame;
    public X1AxeMaxCycle OriginalControl { get; } = new();

    public AxeMax AxeMax
    {
        get => axeMax;
        internal set => axeMax = value;
    }

    public AxeMaxLumberjackState State
    {
        get => GetState<AxeMaxLumberjackState>();
        set { if (value == AxeMaxLumberjackState.THROWING) OriginalControl.BeginThrow(); SetState(value); }
    }

    public bool Throwing => State == AxeMaxLumberjackState.THROWING;

    public AxeMaxLumberjack()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        PaletteName = "axeMaxPalette";
        SpriteSheetName = "AxeMax";
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;

        SetAnimationNames("Idle", "Laughing", "Throwing");

        SetupStateArray<AxeMaxLumberjackState>();
        RegisterState(AxeMaxLumberjackState.IDLE, OnOriginalThink, "Idle");
        RegisterState(AxeMaxLumberjackState.LAUGHING, OnOriginalThink, "Laughing");
        RegisterState(AxeMaxLumberjackState.THROWING, OnOriginalThink, "Throwing");
    }

    private void OnOriginalThink(EntityState state, long frameCounter)
    {
        if (Engine.FrameCounter != initializedFrame && OriginalControl.Advance(
            AxeMax.TrunkBase.IsReady, AxeMax.TrunkBase.TrunkPile.Count > 0, AxeMax.TrunkBase.ThrowTrunk))
            AxeMax.TrunkBase.NativeRegeneration.DelayAfterThrow();
        SetState(OriginalControl.Throwing ? AxeMaxLumberjackState.THROWING :
            OriginalControl.Subphase == 4 ? AxeMaxLumberjackState.LAUGHING : AxeMaxLumberjackState.IDLE);
        string sequence = State == AxeMaxLumberjackState.THROWING ? "Throwing" : State == AxeMaxLumberjackState.LAUGHING ? "Laughing" : "Idle";
        SetCurrentAnimationByName(sequence, OriginalControl.Animation.Frame);
        Animating = false;
        if (OwnsWeaponCollisionPass)
            foreach (var shot in Engine.Entities.OfType<Weapon>().ToArray())
            {
                if (!shot.Alive || shot.MarkedToRemove || shot.Shooter != Engine.Player || !shot.CanHit(this)) continue;
                var health = Health;
                shot.Hit(this);
                if (Health != health || MarkedToRemove || IsCrystallized) break;
            }
    }

    public override bool OwnsWeaponCollisionPass => Engine?.UpdatePlayerPhysicsBeforeActors == true;
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: Content.OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return Players.X1EnemyDamageData.Standard[attack.NativeWeaponIndex];
        return base.GetWeaponDamage(attacker, damage);
    }
    protected override void DropItems() { } // Native D046..D058 explodes without invoking item selection.
    protected override void OnDeath()
    {
        OriginalControl.BodyDied();
        base.OnDeath();
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    protected override Box GetCollisionBox()
    {
        return COLLISION_BOX;
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return COLLISION_BOX_LEGS_HEIGHT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        KillOnOffscreen = false;
        Direction = AxeMax.Direction;
        Health = HP;
        ContactDamage = CONTACT_DAMAGE;

        OriginalControl.Initialize(AxeMax.TrunkCount);
        initializedFrame = Engine.FrameCounter;

        State = AxeMaxLumberjackState.IDLE;
        Animating = false;
    }

    internal void MakeLaughing()
    {
        OriginalControl.LaughRequested = true;
    }
}
