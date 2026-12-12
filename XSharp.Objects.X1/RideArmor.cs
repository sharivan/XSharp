using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>The optional X1 vehicle, independent of hostile actors and ROM loading.
/// Original global vehicle controller: $83:8000. Armor Soldier owns its separate AI.</summary>
public sealed class RideArmor : OriginalObjectSprite, IPlayerVehicle, IPlayerUpdateObserver, INativeWeaponAttack, IWeaponAttackIdentity
{
    public static OriginalObjectDefinition Data { get; } = new(typeof(RideArmor));
    public override OriginalObjectDefinition Definition => Data;
    public static OriginalObjectAnimationData AnimationData { get; } = OriginalObjectAnimationData.Load(typeof(RideArmor));
    public RideArmorControl Control { get; private set; } = new();
    public bool NativeEventPlacement
    {
        get; set;
    }
    public Player Rider => rider;
    public XSharp.Engine.Content.OriginalGame WeaponGame => XSharp.Engine.Content.OriginalGame.X1;
    public byte NativeWeaponIndex => (byte) Control.PunchKind;
    public WeaponAttackIdentity AttackIdentity => new("ride_armor", Control.PunchKind == 0x1A ? "dash_punch" : "punch");
    private EntityReference<Player> rider;
    private EntityReference<RideArmorRider> riderSprite;
    private Keys held, pressed;
    private RideArmorState previousState;
    // Retained for old XSharp save-state field compatibility; hits now use the victim's immunity.
    private List<EntityReference<Enemy>> struck = [];

    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
        Engine.CallPrecacheAction<RideArmorRider>();
        var green = NativeRideArmorData.GreenPalette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
        Engine.PrecachePalette(Data.Key + ".Green", green);
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (NativeEventPlacement)
        {
            // $83:C5FD places the body on the far side, facing the approaching player.
            bool fromRight = Engine.Player != null && Engine.Player.Origin.X >= Origin.X;
            Direction = fromRight ? Direction.RIGHT : Direction.LEFT;
            Origin += (fromRight ? -32 : 32, -16);
        }
        Control = new();
        Control.Reset(Direction.GetHorizontalSignal());
        Health = 16;
        held = pressed = Keys.NONE;
        rider = null;
        riderSprite = null;
        struck.Clear();
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = true;
        KillOnOffscreen = false;
        if (Engine.CurrentStage == 8)
            PaletteName = Data.Key + ".Green";
    }
    protected override void OnPostSpawn()
    {
        // Entity restores authored init parameters after OnSpawn; retain the native event displacement.
        Vector origin = Origin;
        Direction facing = Direction;
        base.OnPostSpawn();
        Origin = origin;
        Direction = facing;
    }
    public bool TryMount(Player player)
    {
        var storedVelocity = player.Velocity;
        if (Rider != null || Control.Overheating || Control.Destroyed || !player.MountVehicle(this))
            return false;
        // $83:8747 replaces integer position only. Mounted player physics is suspended.
        player.Velocity = storedVelocity;
        rider = Engine.Entities.GetReferenceTo(player);
        Control.Mount();
        RideArmorRider head = Engine.Entities.Create<RideArmorRider>(new
        {
            Owner = this
        });
        riderSprite = head;
        head.Spawn();
        SynchronizeRider();
        return true;
    }
    public void ReadRiderInput(Player player, Keys input, Keys edge)
    {
        if (Rider != player)
            return;
        held = input;
        pressed = edge;
    }
    public void RiderDetached(Player player)
    {
        if (Rider != player)
            return;
        rider = null;
        Control.Detach();
        held = pressed = Keys.NONE;
        RideArmorRider head = riderSprite;
        head?.Kill();
        riderSprite = null;
        Invincible = true;
    }
    /// <summary>Transfers the neutral vehicle to the original occupied-enemy controller.</summary>
    public bool ConsumeForEnemy()
    {
        if (Rider != null || Control.Overheating || MarkedToRemove || !Alive)
            return false;
        Kill();
        return true;
    }
    void IPlayerUpdateObserver.BeforePlayerUpdate(Player player)
    {
        if (Engine.UpdatePlayerPhysicsBeforeActors && !Engine.Paused && !Engine.FreezingSprites)
            CheckBoarding(player);
    }

    void IPlayerUpdateObserver.AfterPlayerMotion(Player player) { }

    private void CheckBoarding(Player player)
    {
        if (Rider != null || Control.State != RideArmorState.Empty || !Landed || !player.Alive)
            return;

        // $83:8152 runs before the player. $84:9C0E compares integer centers
        // and includes contact at the sum of the two half extents.
        var center = Origin.RoundToFloor() + (Direction == Direction.LEFT ? 16 : -16, 0);
        var entry = new Box(center, (-8, -6), (8, 6));
        var target = player.Hitbox.RoundOriginToFloor();
        if (target.Right >= entry.Left && target.Left <= entry.Right &&
            target.Bottom >= entry.Top && target.Top <= entry.Bottom)
            TryMount(player);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused)
            return;
        if (Engine.Camera is { } camera)
        {
            // $838948 rejects the fixed slot outside the camera's 128-pixel margin.
            Vector delta = Origin - camera.LeftTop;
            // $8387F3 also removes it when its top passes below the visible floor.
            // Detachment in OnDeath lets normal player abyss/death control resume.
            if (delta.X < -128 || delta.X >= 384 || delta.Y < -128 || delta.Y >= 256)
            {
                Kill();
                return;
            }
        }
        // Event handoff and fixed-slot initialization precede the first floor probe.
        if (NativeEventPlacement && Control.State == RideArmorState.Empty && FrameCounter == 2)
        {
            var terrain = WorldCollider;
            var before = terrain.Box.Origin;
            if (terrain.AdjustOnTheFloor())
                Origin += terrain.Box.Origin - before;
        }
        if (!Engine.UpdatePlayerPhysicsBeforeActors && Engine.Player is { } player)
            CheckBoarding(player);
        previousState = Control.State;
        Control.Step(held, pressed, Landed, BlockedUp, BlockedLeft || BlockedRight);
        pressed = Keys.NONE;
        foreach (byte command in Control.SoundCommands)
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, command, "Ride Armor " + Control.State,
                GetType().FullName, deduplicate: false);
        // $80:D229 updates the fixed vehicle before the player at $80:D22C.
        // The rider consumes a selector written by THIS update's vehicle entry.
        RideArmorRider head = riderSprite;
        if (Rider != null && head is { Alive: true })
            head.Advance(Control.RiderSelector);
        if (Control.State != previousState)
            struck.Clear();
        if (Control.EjectThisFrame && Rider is { } exiting)
        {
            exiting.Origin = Origin;
            exiting.DismountVehicle((FixedSingle.FromSubpixels(Control.Facing * Control.ExitHorizontalSpeed),
                -FixedSingle.FromSubpixels(RideArmorControl.JumpSpeed)));
        }
        if (Control.Destroyed)
        {
            Engine.SpawnExplosion(Origin);
            Kill();
            return;
        }
        Direction = Control.Facing < 0 ? Direction.LEFT : Direction.RIGHT;
        SetCurrentAnimationByName("Original", Control.Animation.Frame);
        Animating = false;
        Invincible = Rider == null || Control.DamageCooldown > 0 || Control.Overheating;
        InvisibleOnNextFrame = Control.OverheatPulse || Control.DamageCooldown > 0 && (Control.DamageCooldown & 1) != 0;
        Velocity = (FixedSingle.FromSubpixels(Control.VelocityX), FixedSingle.FromSubpixels(-Control.VelocityY));
        if (Rider != null && Control.PunchActive)
            Punch();
    }
    private void Punch()
    {
        int index = (Control.Animation.Flags & 48) >> 4;
        var box = NativeRideArmorData.PlayerPunchBox(index, Origin, Control.Facing);
        foreach (var enemy in Engine.Entities.OfType<Enemy>().ToArray())
        {
            if (!enemy.Alive || enemy.MarkedToRemove || !box.IsOverlaping(enemy.Hitbox))
                continue;
            Hurt(enemy, Control.PunchKind == 0x1A ? NativeRideArmorData.DashPunchDamage : NativeRideArmorData.PunchDamage);
        }
        var layout = Engine.World.ForegroundLayout;
        for (int y = box.Top.Floor(); y <= box.Bottom.Floor(); y += 8)
            for (int x = box.Left.Floor(); x <= box.Right.Floor(); x += 8)
                if (layout.GetMapFrom((x, y))?.CollisionData == XSharp.Engine.Collision.CollisionData.BREAKABLE)
                    layout.SetMap((x & ~15, y & ~15), null);
    }
    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);
        if (Rider != null && entity is Enemy enemy && enemy.ContactDamage > 0)
            enemy.Hurt(this, enemy.ContactDamage);
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return Rider != null && Control.DamageCooldown == 0 && !Control.Overheating && base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 9, "Ride Armor damage", GetType().FullName, deduplicate: false);
        Control.TakeDamage(damage.Ceil(), attacker.Origin.X < Origin.X ? 1 : -1);
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override bool OnBreak()
    {
        return false; // Zero HP starts the native overheat timer; it is not immediate death.
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(RideArmorControl.Gravity);
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        return Velocity;
    }

    protected override void DoPhysics()
    {
        if (Control.MoveThisFrame)
            base.DoPhysics();
    }
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    protected override Box GetHitbox()
    {
        return new((0, 3), (-15, -32), (15, 32)); // $86:BB42.
    }

    // $86:BB42 +5..+9: probe center (0,1), half extents (15,32), side inset 10.
    protected override Box GetCollisionBox()
    {
        return new((0, 1), (-15, -32), (15, 32));
    }

    protected override FixedSingle GetCollisionBoxHeadHeight()
    {
        return 10;
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return 10;
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        SynchronizeRider();
    }
    private void SynchronizeRider()
    {
        if (Rider is { } player)
        {
            // $838747 copies only integer coordinates. X retains his previous subpixels and stored velocities.
            player.Origin = (Origin.X.Floor() + (player.Origin.X - player.Origin.X.Floor()),
                Origin.Y.Floor() + (player.Origin.Y - player.Origin.Y.Floor()));
            player.Direction = Direction;
        }
        RideArmorRider head = riderSprite;
        if (head != null)
        {
            head.Origin = Origin;
            head.Direction = Direction;
            head.InvisibleOnNextFrame = InvisibleOnNextFrame;
        }
    }
    protected override void OnDeath()
    {
        Rider?.DismountVehicle((0, -FixedSingle.FromSubpixels(RideArmorControl.JumpSpeed)));
        base.OnDeath();
    }
}

internal sealed class RideArmorRider : OriginalObjectSprite
{
    public RideArmorRider()
    {
    }
    public static OriginalObjectDefinition Data { get; } = new(typeof(RideArmorRider));
    public override OriginalObjectDefinition Definition => Data;
    private static readonly OriginalObjectAnimationData animations = OriginalObjectAnimationData.Load(typeof(RideArmorRider));
    private OriginalObjectAnimation clock = new();
    private byte selector = 255;
    private EntityReference<RideArmor> owner;
    public RideArmor Owner
    {
        get => owner; set => owner = Engine.Entities.GetReferenceTo(value);
    }
    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        CheckTouchingEntities = false;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        selector = 255;
        Advance(Owner?.Control.RiderSelector ?? 0);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Owner is { } body)
        {
            // Native player OAM is behind the fixed vehicle's parts. Draw the
            // complete rider first so the cockpit also masks elbows/fist windup.
            Layer = body.Layer;
            Priority = body.Priority;
        }
    }
    public void Advance(byte next)
    {
        if (next != selector)
        {
            selector = next;
            clock.Set(next, animations);
        }
        // $81:8E75 sets the animation if needed, then ALWAYS advances it.
        clock.Advance(animations);
        SetCurrentAnimationByName("Original", clock.Frame);
        Animating = false;
    }
    protected override void OnThink()
    {
        if (Owner is not { Alive: true })
            Kill();
    }
}
