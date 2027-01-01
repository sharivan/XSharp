using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public class PenguinIce : Enemy, IX1HostileProjectile
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<ChillPenguin>();
    }
    #endregion

    internal bool Slotted => CameraEventSlotAddress is >= 0x1428 and < 0x1628;
    bool IX1HostileProjectile.FinishMotionBeforeEnemies => Slotted;
    public override int ControllerPriority => Slotted ? AxeMax.AxeMaxTrunkBase.ProjectilePriority(this) : base.ControllerPriority;
    protected override bool AutomaticallyRetireOffscreen => !Slotted && base.AutomaticallyRetireOffscreen;
    public override byte? OriginalObjectPalette => Slotted ? (byte)5 : base.OriginalObjectPalette;

    private FixedSingle speed;
    private bool bumped;
    internal int Phase => Bump ? bumped ? 4 : 2 : 6;
    private EntityReference<ChillPenguin> shooter;

    public ChillPenguin Shooter
    {
        get => shooter;
        internal set => shooter = Engine.Entities.GetReferenceTo(value);
    }

    public bool Bump
    {
        get;
        internal set;
    } = false;

    public bool Exploding
    {
        get;
        private set;
    }

    public PenguinIce()
    {
        SpriteSheetName = "ChillPenguin";
        ContactDamage = 2;

        SetAnimationNames("Ice");
    }

    protected override Box GetHitbox()
    {
        return PENGUIN_ICE_HITBOX;
    }

    public void Explode()
    {
        if (Exploding)
            return;

        Exploding = true;
        if (!PlayNativeSound(0x78, "Penguin ice projectile break"))
            Engine.PlaySound(4, "Ice"); // $81:BB90.

        SpawnFragments(Origin, Shooter);
        Kill();
    }

    internal static bool UsesIceSlots => Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1;

    internal static int? FreeIceSlot()
    {
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int slot ||
            !SnesObjectPoolController.TryGetEffectPool(Engine, 0x1928, 32, 31, out _))
            return null;
        return slot;
    }

    internal static void ReserveIceSlot(Entity actor, int slot, ChillPenguin shooter, int subtype)
    {
        Engine.RetainX1SmallEffectPosition(actor, slot);
        // $81:BF8F writes these even if the scan has already passed the
        // new fragment. Its sheet and attributes wait for the first visit.
        var pool = actor.OwnedX1ObjectPool(0x1928, 32, 31);
        pool.WriteRetainedWord(actor.Index, 0x0A, (ushort)(8 | subtype << 8));
        pool.WriteRetainedWord(actor.Index, 0x0C, shooter.CameraEventSlotAddress);
    }

    internal static void SpawnFragments(Vector origin, ChillPenguin shooter, int parentSlot = -1)
    {
        bool native = UsesIceSlots;
        for (int i = 0; i < 4; i++)
        {
            // $81:BF94 terminates the whole burst on a failed allocation,
            // before either of the two random draws for that subtype.
            int slot = -1;
            if (native)
            {
                if (FreeIceSlot() is not int free) break;
                slot = free;
            }
            PenguinIceExplosionEffect fragment = Engine.Entities.Create<PenguinIceExplosionEffect>();
            if (fragment == null) break;
            fragment.InitialVelocity = FragmentVelocity(Engine.RNG, i);
            fragment.Origin = origin + ((i & 1) == 0 ? 8 : -8, i < 2 ? 4 : -4);
            if (native)
            {
                fragment.NativeSlot = slot;
                fragment.Owner = shooter;
                fragment.Subtype = 4 - i;
                fragment.LaterInSweep = slot > parentSlot;
                ReserveIceSlot(fragment, slot, shooter, fragment.Subtype);
                fragment.Velocity = fragment.InitialVelocity;
            }
            fragment.Spawn();
        }
    }

    // $81:BF99 emits subtypes 4..1, lower pair first. Native Y is positive up.
    internal static Vector FragmentVelocity(RNG rng, int index)
    {
        int x = (rng.NextAccumulatorValue() & 0x1FF) + 0x80;
        int y = rng.NextAccumulatorValue() & (index < 2 ? 0x3FF : 0x1FF);
        return ((FixedSingle) (((index & 1) == 0 ? x : -x) / 256.0), (FixedSingle) (-y / 256.0));
    }

    public override FixedSingle GetGravity()
    {
        return Bump ? base.GetGravity() : 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Health = 3;
        Direction = Shooter.Direction;
        if (!Slotted)
            Origin = Shooter.Origin + (Shooter.Direction == Shooter.DefaultDirection ? -PENGUIN_SHOT_ORIGIN_OFFSET.X : PENGUIN_SHOT_ORIGIN_OFFSET.X, PENGUIN_SHOT_ORIGIN_OFFSET.Y);
        HitResponse = HitResponse.REFLECT;

        Exploding = false;
        bumped = false;
        trajectoryPending = Engine.UpdatePlayerPhysicsBeforeActors;
        if (!trajectoryPending)
            ChooseTrajectory();
        SetCurrentAnimationByName("Ice");
    }

    private bool trajectoryPending;

    private void ChooseTrajectory()
    {
        // $81:BC33 initializes the actor after player effects have drawn
        // their random values. Spawn registration runs before that pass.
        trajectoryPending = false;
        // $81:BC08 writes the list at dispatch, before it can be inherited
        // by another projectile. The allocator has already cleared the
        // address by the time the death callback retains the other fields.
        if (Slotted)
            OwnedX1ObjectPool(0x1428, 64, 8)?.WriteRetainedByte(Index, 0x12, 2);
        Bump = (Engine.RNG.NextValue() & 15) >= 10;
        Velocity = (0, Bump ? -PENGUIN_ICE_SPEED2_Y : 0);
        speed = Bump ? PENGUIN_ICE_SPEED2_X : PENGUIN_ICE_SPEED;
    }

    protected override void DoPhysics()
    {
        if (FrameCounter > 1)
        {
            base.DoPhysics();
            // $81:BBB0 checks for sculpture contact after displacement.
            if (!Exploding && !MarkedToRemove && Shooter?.IceTouchesSculpture(this) == true)
                Break();
        }
    }

    protected override void OnLanded()
    {
        base.OnLanded();

        if (!bumped)
        {
            Velocity = (Velocity.X, (FixedSingle) (-395 / 256.0));
            bumped = true;
        }
        else
        {
            if (Slotted) Bump = false;
            Velocity = Velocity.XVector;
        }
    }

    protected override void OnBlockedLeft()
    {
        base.OnBlockedLeft();

        Explode();
    }

    protected override void OnBlockedRight()
    {
        base.OnBlockedRight();

        Explode();
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);

        Explode();
    }

    protected override void OnThink()
    {
        if (trajectoryPending)
            ChooseTrajectory();
        base.OnThink();

        Velocity = (Direction == Direction.RIGHT ? speed : -speed, Velocity.Y);
    }

    protected override void OnBroke()
    {
        Explode();
    }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);

        if (entity is PenguinSculpture)
            Break();
    }
}
