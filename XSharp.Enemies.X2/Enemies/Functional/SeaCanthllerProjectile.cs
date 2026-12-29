using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>A Sea Canthller projectile with its own native sprite and projectile-pool slot.</summary>
internal sealed class SeaCanthllerProjectile : Enemy, INativeProjectileContact
{
    public void OnWeaponDisplacement(Vector delta) => motion?.Displace(delta);
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => Volley ? (byte) 0x13 : (byte) 0x12;
    private enum Phase
    {
        Flying, Burst, Expanded, Remove
    }
    private readonly SeaCanthllerProjectileMotion motion = new();
    private SnesObjectSlot slot;
    private Phase phase;
    private int burstTimer;
    private bool canHitDuringBurst;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool setupVisit;

    internal EntityReference<SeaCanthllerEncounter> Encounter { get; set; } = null!;
    internal bool Volley
    {
        get; set;
    }
    internal int Subtype
    {
        get; set;
    }
    internal Vector LaunchVelocity
    {
        get; set;
    }
    internal void AssignNativeSlot(SnesObjectSlot value)
    {
        slot = value;
    }

    public override int ControllerPriority => slot.Address == 0 ? -100 : -100 + (slot.Address - 0x1318) / 64;
    public override OriginalGame SoundGame => OriginalGame.X2;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = SeaCanthller.Data.Key;
        PaletteName = SeaCanthller.Data.Key;
        DefaultDirection = Direction.RIGHT;
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = Volley ? 2 : 3;
        ContactDamage = Volley ? 1 : 4;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        motion.Initialize(Volley, Subtype, slot.ApplyFractions(Origin), LaunchVelocity);
        Synchronize();
        Visible = false;
        setupVisit = true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // Completing the spawn and dispatching this slot share one visit.
        // Neither initializer falls through to the flying routine.
        if (setupVisit)
        {
            setupVisit = false;
            return;
        }

        switch (phase)
        {
            case Phase.Remove:
                Kill();
                return;
            case Phase.Burst:
                Explode();
                return;
            case Phase.Expanded:
                if (--burstTimer == 0)
                    Kill();
                else if (canHitDuringBurst)
                    CheckPlayerContact();
                return;
        }

        int x = PixelOrigin.X.Floor() - Engine.Camera.Left.Floor();
        int y = PixelOrigin.Y.Floor() - Engine.Camera.Top.Floor();
        if (x is < -64 or >= 320 || y is < -64 or >= 288)
        {
            phase = Phase.Remove;
            return;
        }
        if (!motion.TickLifetime())
        {
            Explode();
            return;
        }

        // Projectile 12 integrates before the terrain check. Projectile 13
        // checks its current tile and then advances along its Cx4 heading.
        if (!Volley)
            motion.MoveBubble();
        if ((byte) (Engine.World.ForegroundLayout.GetMapFrom(motion.Origin + Consts.WORLD_OFFSET)?.CollisionData ?? 0) >= 0x33)
        {
            Origin = motion.Origin;
            if (Volley)
                Explode();
            else
                phase = Phase.Burst;
            return;
        }
        bool wasVisible = Visible;
        if (Volley)
            motion.MoveVolley(Engine.Player?.Origin ?? Origin);
        else
            motion.AdvanceBubbleAnimation();

        Synchronize();
        if (wasVisible && CheckPlayerContact())
        {
            if (Volley)
                Explode();
            else
                phase = Phase.Burst;
        }
    }

    private bool CheckPlayerContact()
    {
        if (Engine.Player is not { Alive: true } player ||
            !Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
            return false;
        var health = player.Health;
        Hurt(player, ContactDamage);
        return player.Health < health;
    }

    private void Synchronize()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        if (Volley)
        {
            // The two upper heading bits select $06:E02A's sprite flip flags.
            Direction = ((motion.Heading ^ (motion.Heading >> 1)) & 64) == 0 ? Direction.LEFT : Direction.RIGHT;
            UpsideDown = (motion.Heading & 128) != 0;
        }
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
        int x = PixelOrigin.X.Floor() - Engine.Camera.Left.Floor();
        int y = PixelOrigin.Y.Floor() - Engine.Camera.Top.Floor();
        Visible = x is >= -32 and < 288 && y is >= -16 and < 240;
    }

    private void Explode()
    {
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
        canHitDuringBurst = Visible;
        Visible = false;
        HitResponse = HitResponse.IGNORE;
        phase = Volley ? Phase.Remove : Phase.Expanded;
        burstTimer = 20; // $01:D146
    }

    protected override bool OnBreak()
    {
        if (phase == Phase.Flying)
        {
            if (Volley)
                Explode();
            else
                phase = Phase.Burst;
        }
        return false;
    }

    protected override void OnDeath()
    {
        X2EnemyFactories.EnsureDispatcher(Engine).ReleaseSeaCanthllerProjectile(this, motion.Velocity);
        if (Volley)
            Encounter.Target?.ReleaseVolley();
        base.OnDeath();
    }

    protected override Box GetHitbox()
    {
        (int x, int y) = phase == Phase.Expanded ? (12, 12) : Volley ? (6, 6) : (5, 6);
        return ((0, 0), (-x, -y), (x, y));
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void DoPhysics()
    {
    }
}
