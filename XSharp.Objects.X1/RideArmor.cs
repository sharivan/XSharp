using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Levels;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>The optional X1 vehicle, independent of hostile actors and ROM loading.
/// Original global vehicle controller: $83:8000. Armor Soldier owns its separate AI.</summary>
public sealed partial class RideArmor : OriginalObjectSprite, ILiftVehicle, IPlayerUpdateObserver, ICameraShakeSource, INativeWeaponAttack, IWeaponAttackIdentity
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
    bool IPlayerVehicle.UsesX1PilotAction => true;
    // $83:861C clears $0C13. $83:8673..86DE supplies no new timer.
    public int DismountInvincibilityFrames => 0;
    public XSharp.Engine.Content.OriginalGame WeaponGame => XSharp.Engine.Content.OriginalGame.X1;
    public byte NativeWeaponIndex => (byte) Control.PunchKind;
    public WeaponAttackIdentity AttackIdentity => new("ride_armor", Control.PunchKind == 0x1A ? "dash_punch" : "punch");
    private EntityReference<VerticalLift> lift;
    private EntityReference<Player> rider;
    private EntityReference<RideArmorRider> riderSprite;
    private Keys held, pressed;
    private RideArmorState previousState;
    private SteppedShakeControl landingShake = new();
    public Vector CameraShakeOffset => (0, landingShake.Offset);
    // Retained for old XSharp save-state field compatibility; hits now use the victim's immunity.
    private List<EntityReference<Enemy>> struck = [];

    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
        Engine.CallPrecacheAction<RideArmorRider>();
        Engine.CallPrecacheAction<RideArmorDust>();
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
            // $83:C637 frees the temporary soldier record. Its subpixels
            // remain in the enemy pool when the vehicle takes over at $0E18.
            if (CameraEventSlotAddress != 0)
                SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15).ReleaseX1RideArmorPlacement(this);

            // $83:C610 compares integer words. CPX's carry survives TSB
            // and feeds ADC at $C61D on the right (including equality).
            bool fromRight = Engine.Player != null && Engine.Player.Origin.X.Floor() >= Origin.X.Floor();
            Direction = fromRight ? Direction.RIGHT : Direction.LEFT;
            Origin = PixelOrigin + (fromRight ? -31 : 32, -16);
        }
        landingShake = new();
        lift = null;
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
        if (WaitingForOpenPose)
            CurrentAnimation = null;
    }

    // The placement event and fixed-slot setup precede $83:8129. That
    // first empty dispatch selects pose 9 and returns before $83:813F.
    private bool WaitingForOpenPose =>
        NativeEventPlacement && Control.State == RideArmorState.Empty && FrameCounter <= 2;

    bool ILiftVehicle.AcceptsLiftContact => !Control.Overheating && !Control.Destroyed;

    void ILiftVehicle.OnLiftContact(VerticalLift source)
    {
        lift = Engine.Entities.GetReferenceTo(source);
        SynchronizeRider();
    }

    private Direction LiftContact => !NoClip && CheckCollisionWithSolidSprites && !Control.Overheating
        ? lift?.Target?.GetVehicleContact(this) ?? Direction.NONE : Direction.NONE;

    public override bool Landed => Velocity.Y >= 0 && LiftContact == Direction.DOWN || base.Landed;
    public override bool BlockedUp => LiftContact == Direction.UP || base.BlockedUp;
    public override bool BlockedLeft => LiftContact == Direction.LEFT || base.BlockedLeft;
    public override bool BlockedRight => LiftContact == Direction.RIGHT || base.BlockedRight;

    public bool TryMount(Player player)
    {
        if (AttachRider(player) is not { } head)
            return false;
        Control.Mount();
        head.Spawn();
        SynchronizeRider();
        return true;
    }

    private RideArmorRider AttachRider(Player player)
    {
        var storedVelocity = player.Velocity;
        if (Rider != null || Control.Overheating || Control.Destroyed || !player.MountVehicle(this))
            return null;
        // $83:8747 replaces integer position only. Mounted player physics is suspended.
        player.Velocity = storedVelocity;
        rider = Engine.Entities.GetReferenceTo(player);
        RideArmorRider head = Engine.Entities.Create<RideArmorRider>(new
        {
            Owner = this
        });
        riderSprite = head;
        return head;
    }
    bool IPlayerVehicle.AllowsWeaponSwitch => true;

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
        if (!Engine.UpdatePlayerPhysicsBeforeActors || Engine.Paused || Engine.FreezingSprites)
            return;
        // $80:D229 precedes the player. Release on the dismount entry tick
        // so the player's first airborne sweep retains both fractional bytes.
        if (Rider == player && Control.State == RideArmorState.Dismount)
            LaunchRider(player, beforePlayerUpdate: true);
        else
            CheckBoarding(player);
    }

    void IPlayerUpdateObserver.AfterPlayerMotion(Player player) { }

    private void LaunchRider(Player player, bool beforePlayerUpdate = false)
    {
        Vector velocity = (FixedSingle.FromSubpixels(Control.Facing * Control.ExitHorizontalSpeed),
            -FixedSingle.FromSubpixels(RideArmorControl.JumpSpeed));
        if (beforePlayerUpdate)
            player.DismountVehicleBeforeUpdate(velocity);
        else
            player.DismountVehicle(velocity);
    }

    private void CheckBoarding(Player player)
    {
        if (Rider != null || Control.State != RideArmorState.Empty || WaitingForOpenPose || !Landed || !player.Alive)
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
            // $83:87F3 tests the lower stage lock ($1E5C + 224), not the
            // scrolling viewport. Unconfigured levels retain a viewport floor.
            var floor = Engine.MaxCameraPos.Y;
            if (floor < camera.Bottom)
                floor = camera.Bottom;
            if (delta.X < -128 || delta.X >= 384 || delta.Y < -128 || delta.Y >= 352 || Origin.Y - 32 >= floor)
            {
                Kill();
                return;
            }
        }
        if (WaitingForOpenPose)
        {
            if (FrameCounter < 2)
                return;
            var terrain = WorldCollider;
            var before = terrain.Box.Origin;
            if (terrain.AdjustOnTheFloor())
                Origin += terrain.Box.Origin - before;
        }
        if (!Engine.UpdatePlayerPhysicsBeforeActors && Engine.Player is { } player)
            CheckBoarding(player);
        // Jump hands off to Fall without a movement pass. The native contact
        // byte is clear until Fall performs its own first terrain probe.
        bool startingFall = previousState == RideArmorState.Jump && Control.State == RideArmorState.Fall;
        previousState = Control.State;
        bool supported = Landed || GroundTravel && TryRoofSupport(Origin, out var support) && support == Origin;
        // An empty falling body must actually sweep into the floor to
        // latch support. Adjacency at the end of an unobstructed step is early.
        bool fallingFreely = !Control.Mounted && Control.State == RideArmorState.Fall && LiftContact != Direction.DOWN &&
            Velocity.Y > 0 && RequestedPhysicsOrigin.Y == Origin.Y;
        bool boardingContact = Control.BoardingContact;
        Control.Step(held, pressed, !startingFall && !fallingFreely && supported, BlockedUp, BlockedLeft || BlockedRight);
        pressed = Keys.NONE;
        if (landingShake.Offset != 0)
            Engine.Camera?.CarryVerticalShake(landingShake.Offset);
        // $83:82D9 requests the camera pulse and two dust particles on Land entry.
        if (Control.LandingThisFrame || previousState == RideArmorState.Fall &&
            Control.State == RideArmorState.Dismount && !Control.Mounted)
            landingShake.Begin(10, 2, 1);
        EmitVehicleEffects();
        landingShake.Advance();
        foreach (byte command in Control.SoundCommands)
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, command, "Ride Armor " + Control.State,
                GetType().FullName, deduplicate: false);
        // $80:D229 updates the fixed vehicle before the player at $80:D22C.
        // The rider consumes a selector written by THIS update's vehicle entry.
        RideArmorRider head = riderSprite;
        // OnSpawn already consumes the $83:8181 request on contact, even
        // if the pending sprite was admitted before the body ran.
        if (Rider != null && head is { Alive: true } && !boardingContact)
        {
            if (Control.RiderPoseRequested)
                head.SelectPose(Control.RiderSelector);
            head.Advance(Control.RiderSelector);
        }
        if (Control.State != previousState)
            struck.Clear();
        if (Control.EjectThisFrame && Rider is { } exiting)
        {
            exiting.Origin = Origin;
            LaunchRider(exiting);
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
        if (!Engine.UpdatePlayerPhysicsBeforeActors && Rider != null && entity is Enemy enemy && enemy.ContactDamage > 0)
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
        // Ground movement preserves the last stored fall speed in the slot.
        return (FixedSingle.FromSubpixels(Control.MovementX),
            GroundTravel && Control.DamageCooldown == 0 ? 0 : Velocity.Y);
    }

    private bool GroundTravel => Control.State is RideArmorState.Land or RideArmorState.Walk
        or RideArmorState.Dash or RideArmorState.DashPunch;

    protected override void DoPhysics()
    {
        if (Control.MoveThisFrame)
            base.DoPhysics();
        else if (previousState == RideArmorState.Fall && Control.State == RideArmorState.Land &&
            TryRoofSupport(Origin, out var support))
            Origin = support;
    }
    // A stationary landing can settle on a solid edge under either foot.
    // The terrain box ends at +33 and rests one pixel above the surface.
    private bool TryRoofSupport(Vector position, out Vector support)
    {
        support = position;
        int bottom = position.Y.Floor() + 34;
        int depth = bottom & 15;
        if (depth > 6)
            return false;
        var layout = Engine.World.ForegroundLayout;
        int x = position.X.Floor();
        if (layout.GetMapFrom((x - 15, bottom))?.CollisionData.IsSolidBlock() != true &&
            layout.GetMapFrom((x + 15, bottom))?.CollisionData.IsSolidBlock() != true)
            return false;
        support -= (0, depth);
        return true;
    }

    protected override void OnBeforeMove(ref Vector origin)
    {
        base.OnBeforeMove(ref origin);
        if (!CheckCollisionWithWorld || NoClip || Velocity.Y < 0)
            return;

        // Use the center sample for slopes and retain the incoming fraction.
        // A grounded step can reach down four pixels. Airborne contact must
        // already have reached the surface.
        bool grounded = GroundTravel && Control.DamageCooldown == 0;
        var y = Origin.Y + (grounded ? 0 : Velocity.Y);
        int bottom = y.Floor() + 34;
        int x = origin.X.Floor();
        var map = Engine.World.ForegroundLayout.GetMapFrom((x, bottom));
        if (map == null || !SnesSlopeSurface.TryGetHeight(map.CollisionData, x & 15, out int height))
            return;
        int correction = height - (bottom & 15);
        if (correction >= -6 && correction <= (grounded ? 3 : 0))
            origin = (origin.X, y + correction);
        else if (grounded && TryRoofSupport((origin.X, y), out var support))
            origin = support;
    }

    // $84:935D ignores slopes on the side pass. The foot can overlap a
    // sloped corner while ascending, before the center has cleared the wall.
    protected override CollisionFlags GetHorizontalCollisionIgnoreFlags(SpriteCollider collider)
        => collider == worldCollider ? CollisionFlags.SLOPE : base.GetHorizontalCollisionIgnoreFlags(collider);

    protected override bool TryGetSlopeMotion(SpriteCollider collider, FixedSingle dx, out Vector motion)
    {
        if (collider == worldCollider && Velocity.Y < 0)
        {
            motion = (dx, 0);
            return true;
        }
        return base.TryGetSlopeMotion(collider, dx, out motion);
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
        // The native vehicle receives contact damage at its destination.
        // OnTouching runs before movement and skips the initial overlap.
        if (Engine.UpdatePlayerPhysicsBeforeActors && Rider != null && !Invincible && !MarkedToRemove)
        {
            var body = Hitbox;
            foreach (var entity in Engine.Entities)
            {
                if (entity is not Enemy enemy || !enemy.Alive || enemy.MarkedToRemove ||
                    enemy.ContactDamage <= 0 || !body.IsOverlaping(enemy.Hitbox))
                    continue;
                enemy.Hurt(this, enemy.ContactDamage);
                if (Control.DamageCooldown > 0 || Control.Overheating)
                    break;
            }
        }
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

internal sealed partial class RideArmorRider : OriginalObjectSprite
{
    public RideArmorRider()
    {
    }
    // $80:D22C runs the occupied player in the same update as admission.
    public override bool InitializeInCurrentUpdate => true;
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
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // The fixed rider sheet stays blue. A weapon selection changes
        // OBJ1 even with no visible armor parts, so draw through X's palette.
        var gear = Engine.PlayerArmorEquipment;
        if (!Engine.Editing && animation.Visible && Owner?.Rider is { Alive: true } pilot &&
            pilot.MountedVehicle == Owner &&
            (Engine.SelectedSpecialWeapon != null || gear.Helmet != null || gear.Arms != null || gear.Body != null) &&
            pilot.TryRenderRideArmorPilot(target, OriginalGame.X1, clock.Frame, animation.DrawOrigin, Direction))
            return;
        base.RenderAnimation(target, animation);
    }

    internal void SelectPose(byte next)
    {
        selector = next;
        clock.Set(next, animations);
    }
    public void Advance(byte next)
    {
        if (next != selector)
            SelectPose(next);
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

/// <summary>Vehicle dust ($09/00) uses the shared 24-update smoke sequence.</summary>
public sealed partial class RideArmorDust : X1ExpandingSmoke
{
    protected override byte? OriginalObjectQueue => 0xFF;
    public override bool InitializeInCurrentUpdate => true;

    public static void EmitPair(Sprite armor)
    {
        int x = armor.Origin.X.Floor(), y = armor.Origin.Y.Floor();
        // $83:CDEA suppresses dust in mud. $83:CD6C allocates before drawing
        // each independent horizontal offset, right first and then left.
        if (InMud(armor.Origin.RoundToFloor()))
            return;
        for (int sign = 1; sign >= -1; sign -= 2)
        {
            if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
                return;
            int offset = 8 + (armor.Random.NextValue() & 7);
            if (!TryEmit(armor, (x + sign * offset, y + 32), slot))
                return;
        }
    }
}
