using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Native hanging, damage zones, surviving head and release/three-hop cycle.</summary>
public sealed class HangedReploid : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(HangedReploid), new(EnemyMotion.Stationary, EnemyAttack.None,
        EnemyDefense.Normal, Health: 1, Damage: 2, Speed: 0, Range: 64, Period: 150, Active: 80, JumpSpeed: 0, ShotSpeed: 2), nativeAnimation: true);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassTwo, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    protected override byte? OriginalObjectQueue => ObjectSubmissionIndex.HasValue ? (byte)4 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X2ActorDispatcher.CameraEnemyAddress(this);
    public override bool ReflectCrystalHunter => true; // $01:BDF5 selects row2, response80.
    public override bool UsesGenericController => false;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<HangedReploidControl>();
        Engine.PrecacheEntityAssets<HangedReploidSupport>();
        Engine.PrecacheEntityAssets<HangedReploidProjectile>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }

    // The small slot has an independent lifetime and does not inherit
    // movement through Entity.Parent. Recover the reference after a snapshot.
    [NotSerializable] private HangedReploidSupport? support;
    private HangedReploidSupport? Support => support ??= HangedReploidSupport.Find(this);
    [NotSerializable] private HangedReploidControl? control;
    private HangedReploidControl? Control => control ??= Engine.Entities.OfType<HangedReploidControl>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    public bool Released
    {
        get; private set;
    }
    public bool HeadOnly => Control?.Motion.HeadOnly == true;
    public bool BodyOnly => Control?.Motion.BodyOnly == true;
    // Initialization counts toward the actor's age, before its first motion step.
    public override int ControllerAge => (int) FrameCounter;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        Released = false;
        control = null;
        support = null;
        base.OnSpawn();
        Direction = Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        X2EnemyFactories.EnsureDispatcher(Engine);
        Velocity = Vector.NULL_VECTOR;
        Animating = false;
        SetCurrentAnimationByName("Original", EnsureControl().Motion.Animation.Frame);
    }
    private HangedReploidControl EnsureControl()
    {
        if (Control is { } current)
            return current;
        control = Engine.Entities.Create<HangedReploidControl>().Target;
        control.Initialize(this, Released);
        control.Spawn();
        return control;
    }
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void UpdateController()
    {
        // The first actor update runs initialization. The live dispatcher
        // enters $01:BE4F on the following update, before the first sway.
        if (FrameCounter == 0)
        {
            X2EnemyFactories.EnsureDispatcher(Engine).InitializeReploidAttributes(this);
            Visible = false;
            return;
        }
        var owner = EnsureControl();
        if (owner.Defeat == HangedReploidDefeat.CameraRetirement)
        {
            RetireForProximity();
            return;
        }
        if (owner.Defeat != HangedReploidDefeat.None)
        {
            AdvanceDefeat(owner);
            return;
        }
        var motion = owner.Motion;
        // A growing stored shot may already have been overlapping the
        // support on its non-damaging setup update.
        if (!Released && motion.State is 6 or 8)
            CheckStoredShots();
        bool wasSwaying = motion is { State: 2, Step: 0 };
        bool wasLinked = motion.HoldsSupport;
        bool headSetup = motion is { State: 8, Step: 0 };
        if (motion.State == 0)
            support = HangedReploidSupport.TryAttach(this);
        byte previousHealth = motion.Health;
        byte cue = motion.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? motion.Origin.X.Floor() + 128,
            point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE,
            checkHangingShots: CheckHangingShots, supportAvailable: motion.State != 0 || support != null);
        if (wasSwaying)
            Support?.FollowSway(motion.Origin.X.Floor());
        // $01:C0A3 frees the headless body's slot before its explosion.
        // On the surviving head, $01:C0F0 runs the setup burst first and
        // only then polls for another hit at $01:C0F3.
        bool unlink = wasLinked && !motion.HoldsSupport;
        if (unlink && !headSetup)
            Support?.Kill();
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        Released = motion.Released;
        // A support hit leaves the intact body at zero HP until its next visit.
        // The normal stored-shot hit may already have published this marker.
        if (motion.Health != previousHealth && (motion.Health > 0 || (Released && Health != 0)))
            InitializeHealth(motion.Health);
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
        // $01:BE37 tests the narrow window after the action and animation.
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (Released && motion.Step != 0)
            CheckStoredShots();
        if (cue != 0)
            PlayNativeSound(cue, cue == 8 ? "Hanged Reploid jump" : "Hanged Reploid landing");
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (motion.Events.HasFlag(HangedReploidEvents.Explosion))
            dispatcher.SpawnExplosion(motion.ExplosionOrigin);
        if (unlink && headSetup)
            Support?.Kill();
        if (motion.HeadCleanupPending && motion.Events.HasFlag(HangedReploidEvents.Explosion))
        {
            // $01:C192/$01:C25F roll immediately. $01:C294 removes the actor
            // on the next visit without another explosion, draw or scatter.
            DropRowZero();
            ContactDamage = 0;
            InitializeHealth(0);
        }
        if (motion.Events.HasFlag(HangedReploidEvents.Fragments))
            dispatcher.QueueHangedReploidFragments(Origin, Direction);
        if (motion.Events.HasFlag(HangedReploidEvents.Shot))
            dispatcher.SpawnHangedReploidProjectile(Origin, Direction);
        if (motion.Events.HasFlag(HangedReploidEvents.Destroy))
        {
            // The branch already requested its native explosion. Do not run the
            // generic Break path and produce a second explosion/drop transaction.
            Health = 0;
            Break();
        }
        else if (KillOnOffscreen && X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(),
                     Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            // $01:BE35 checks after the current action and animation. $01:BE3B
            // unlinks the support now but leaves the body for $01:C294.
            Support?.Kill();
            owner.Defeat = HangedReploidDefeat.CameraRetirement;
            Visible = CheckTouchingEntities = false;
        }
    }
    [NotSerializable] private bool checkingStoredShots;

    private void CheckHangingShots(Vector position)
    {
        Origin = position;
        CheckStoredShots();
    }

    private void CheckStoredShots()
    {
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Weapon shot || shot is not (X2StoredBuster or X2PurpleBuster) ||
                !shot.Alive || shot.MarkedToRemove || !shot.CanHit(this))
                continue;
            checkingStoredShots = true;
            try { shot.Hit(this); }
            finally { checkingStoredShots = false; }
            if (Health <= 0)
                break;
        }
    }

    protected override bool OnBreak()
    {
        // A depleted support schedules release. Only the intact body on a
        // later visit can enter its defeat dispatcher.
        if (checkingStoredShots && Control?.Motion is { State: 2, Step: 0 })
            return false;
        if (!Released || Control is not { } owner || owner.Defeat == HangedReploidDefeat.Finished)
            return base.OnBreak();
        if (owner.Defeat == HangedReploidDefeat.None)
        {
            owner.Defeat = HangedReploidDefeat.Explode;
            ContactDamage = 0;
            // $01:BF50 retains the motion words. The death dispatcher skips movement.
            if (Health != 0)
                Health = 0;
        }
        return false;
    }

    private void AdvanceDefeat(HangedReploidControl owner)
    {
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        if (owner.Defeat == HangedReploidDefeat.Explode)
        {
            // $01:C27B calls $08:E0F0 and then $08:DFF5, row zero.
            Support?.Kill();
            owner.Defeat = HangedReploidDefeat.Scatter;
            Visible = false;
            dispatcher.SpawnExplosion(Origin);
            DropRowZero();
            return;
        }

        // $01:C291 starts the fragment counter at seven for an intact actor.
        dispatcher.QueueHangedReploidFragments(Origin, Direction, intact: true);
        owner.Defeat = HangedReploidDefeat.Finished;
        Break();
    }

    private void DropRowZero()
    {
        int kind = SelectRowZeroDrop((byte) Engine.RNG.NextValue());
        X2RowZeroDrop.SpawnItem(Engine, PixelOrigin, kind);
    }

    internal static int SelectRowZeroDrop(byte value) => X2RowZeroDrop.Select(value);

    protected override void DropItems()
    {
        if (Control is null or { Defeat: HangedReploidDefeat.None, Motion.HeadCleanupPending: false })
            base.DropItems();
    }

    protected override void OnDeath()
    {
        Support?.Kill();
        base.OnDeath();
    }

    protected override void OnExplode()
    {
        Support?.Kill();
        if (Control is null or { Defeat: HangedReploidDefeat.None } && Control?.Motion.Events.HasFlag(HangedReploidEvents.Destroy) != true)
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (attacker is (X2StoredBuster or X2PurpleBuster) && !checkingStoredShots)
            return false;
        var motion = EnsureControl().Motion;
        if (motion.HeadCleanupPending)
            return false;
        var zone = SelectHitZone(attacker.Hitbox, Origin, motion.State, motion.Step);
        if (!Released && attacker is Weapon && zone == HangedReploidHitZone.None)
            return false;
        bool accepted = base.OnTakeDamage(attacker, ref damage);
        // $01:C2A5 leaves +$27 at $80 on depletion. The last support
        // or intact body draw still uses the actor's original palette.
        if (accepted && damage > 0 && damage >= Health && (Released || zone == HangedReploidHitZone.Support))
            ClearHitFlash();
        if (accepted && !Released && damage > 0 && attacker is Weapon)
        {
            motion.QueueHit(zone);
            // $08:DB28 leaves the shot's +$30 clear. Commit the support HP
            // through ApplyHurt so the existing OnHurt can confirm depletion
            // for the next receiver before another weapon update.
            if (motion is { State: 2, Step: 0 } && zone == HangedReploidHitZone.Support &&
                attacker is X2StoredBuster shot && damage >= Health && SnesObjectPoolController.HasX2PlayerWeaponSlot(shot))
                return true;
            damage = 0;
            return false;
        }
        return accepted;
    }
    public override FixedSingle GetGravity()
    {
        return Released ? FixedSingle.FromSubpixels(64) : 0;
    }

    internal static readonly Box SupportBox = new(-6, -49, 12, 30);
    internal static readonly Box HeadBox = new(-5, -18, 10, 10);
    internal static readonly Box BodyBox = new(-5, -8, 10, 24);
    internal static HangedReploidHitZone SelectHitZone(Box weapon, Vector origin, byte state, byte step)
    {
        bool Touch(Box box) => weapon.RoundOriginToFloor().IsOverlaping((origin + box).RoundOriginToFloor());
        if (state == 0 || state == 2 && step == 0)
            return Touch(SupportBox) ? HangedReploidHitZone.Support : Touch(HeadBox) ? HangedReploidHitZone.Head
                : Touch(BodyBox) ? HangedReploidHitZone.Body : HangedReploidHitZone.None;
        if (state == 8)
        {
            // $08:D865 counts equality at both integer edges. Steps six and
            // eight poll the head before $01:C0F3 tests the support.
            bool head = X2BusterControl.Intersects(weapon, origin + HeadBox);
            if (head && HangedReploidMotion.PollsHeadFirst(state, step))
                return HangedReploidHitZone.Head;
            if (step < 10 && X2BusterControl.Intersects(weapon, origin + SupportBox))
                return HangedReploidHitZone.Support;
            return head ? HangedReploidHitZone.Head : HangedReploidHitZone.None;
        }
        return state == 6 && Touch(BodyBox) ? HangedReploidHitZone.Body : HangedReploidHitZone.None;
    }
    protected override void OnContactDamage(Player player)
    {
        Box contact = HeadOnly ? HeadBox : Released ? new(-5, -16, 10, 32) : BodyOnly ? BodyBox : new(-5, -16, 10, 32);
        if ((Origin + contact).RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            base.OnContactDamage(player);
    }
    protected override Box GetHitbox()
    {
        return Released ? new(-5, -16, 10, 32) : BodyOnly ? BodyBox
        : HeadOnly && Control!.Motion.Step >= 10 ? HeadBox : new(-6, -49, 12, 65);
    }

    protected override void DoPhysics()
    {
    }
}
