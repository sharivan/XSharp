using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:F05A and projectile 14 at $08:C26F. The owner advances
/// the three linked parts in slot order so that each moves only once per tick.</summary>
public sealed class DrillWaying : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DrillWaying),
        new(EnemyMotion.Extend, Health: 15, Damage: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;

    private enum Phase { Attach, Spin, Release, Pause, Bore, Vibrate, Detached, Return, Rest, Collapse }
    private Phase phase;
    private EntityReference<DrillWayingPart> hub, bit, shaft;
    private int age, remaining, step, spinFrame, shaftTicks, returnTicks;
    private FixedSingle homeY;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<DrillWayingPart>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        hub = bit = shaft = null;
        age = remaining = step = spinFrame = shaftTicks = returnTicks = 0;
        phase = Phase.Attach;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Velocity = Vector.NULL_VECTOR;
        // The base keeps +30 set. The moving hub takes weapon damage instead.
        HitResponse = HitResponse.IGNORE;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // $07:F184 probes four slots, releasing all temporary marks on return.
        if (!HasRoom(4))
        {
            StartCollapse(1);
            return;
        }
        hub = Attach(DrillWayingPart.Kind.Hub, Origin - (0, 5));
        if (hub is null)
        {
            StartCollapse(1);
            return;
        }
        homeY = hub.Target.Origin.Y;
        Origin += (0, 8);
    }

    private bool HasRoom(int count)
    {
        // $07:F184 unwinds the temporary marks without changing the slots.
        // Imported occupants can exist even without a live managed projectile.
        if (SnesObjectPoolController.X3EnemyProjectiles(Engine) is { } slots)
            return slots.Pool.FreeCount >= count;
        return Engine.Entities.Count <= Consts.MAX_ENTITIES - count &&
            Engine.Entities.OfType<IEnemyProjectile>().Count(p =>
                p is Entity { MarkedToRemove: false } e && (e.Alive || e.Spawning)) <= 8 - count;
    }

    private EntityReference<DrillWayingPart> Attach(DrillWayingPart.Kind role, Vector origin)
    {
        if (!X3ProjectileSlots.TryCreate(origin, out DrillWayingPart part)) return null;
        part.Owner = Engine.Entities.GetReferenceTo(this);
        part.Role = role;
        part.Spawn();
        return Engine.Entities.GetReferenceTo(part);
    }

    protected override Box GetHitbox() => new(-13, -9, 26, 18);
    protected override void DoPhysics() { }

    protected override void UpdateController()
    {
        age++;
        if (phase == Phase.Collapse)
        {
            // $07:F159 selects the draw mask before decrementing the timer.
            int mask = remaining >= 32 ? 1 : remaining >= 16 ? 3 : 7;
            Visible = (remaining & mask) == 0;
            if (hub?.Target is { } center) center.Visible = Visible;
            if (shaft?.Target is { } column) column.Visible = Visible;
            if (--remaining == 0) Kill();
            return;
        }

        if (hub?.Target is not { MarkedToRemove: false, Disabled: false } head)
        {
            StartCollapse(96);
            return;
        }
        if (!head.Alive) return;

        if (phase == Phase.Attach)
        {
            // $08:C3A7, C61E and C65C. Allocation follows the body handshake.
            if (!head.HasNativeSlot && !HasRoom(2))
            {
                StartCollapse(1);
                return;
            }
            bit = Attach(DrillWayingPart.Kind.Bit, head.Origin);
            shaft = Attach(DrillWayingPart.Kind.Shaft, head.Origin - (0, 59));
            // $08:C3A7 advances without retrying either allocation. A missing
            // bit cannot signal a release. A bit without a shaft can still bore.
            phase = bit is null ? Phase.Rest : Phase.Spin;
            remaining = 8;
            return;
        }
        if (phase == Phase.Rest) return;
        if (phase == Phase.Detached)
        {
            // $08:C3ED stores the velocity even during the initial hold.
            bit?.Target?.Kill();
            bit = null;
            phase = Phase.Return;
            remaining = 48;
            head.Velocity = (0, FixedSingle.FromSubpixels(96));
            return;
        }
        if (phase == Phase.Return)
        {
            if (remaining > 0 && --remaining != 0) return;
            head.Origin += head.Velocity;
            // Script 07, eight three-tick poses.
            int pose = (++returnTicks / 3) % 8;
            head.Pose(pose == 0 ? 1 : 20 + pose);
            if (head.Origin.Y.Floor() >= homeY.Floor())
            {
                // $08:C41B stores +08 only, leaving the last fraction at +07.
                if (!head.HasNativeSlot)
                    head.Origin = (head.Origin.X, homeY);
                else
                    head.Origin += (0, homeY.Floor() - head.Origin.Y.Floor());
                head.Pose(1);
                phase = Phase.Rest;
            }
            return;
        }

        var post = shaft?.Target;
        if (bit?.Target is not { MarkedToRemove: false } tip ||
            shaft is not null && post is not { MarkedToRemove: false })
        {
            StartCollapse(1);
            return;
        }
        if (!tip.Alive || post is { Alive: false }) return;
        // Script 03 cycles frames 2..4 every update except during the pause.
        if (phase != Phase.Pause)
        {
            spinFrame = (spinFrame + 1) % 3;
            tip.Pose(2 + spinFrame);
        }
        switch (phase)
        {
            case Phase.Spin:
                if (spinFrame != 2) return; // Script flag 80.
                tip.Origin -= (0, 2);
                if (--remaining == 0) phase = Phase.Release;
                return;
            case Phase.Release:
                phase = Phase.Pause;
                return;
            case Phase.Pause:
                phase = Phase.Bore;
                step = 4;
                return;
            case Phase.Bore:
                AdvanceBit(tip, head);
                post?.Extend(++shaftTicks);
                return;
            case Phase.Vibrate:
                if (--remaining == 0)
                {
                    if (!tip.HasNativeSlot)
                    {
                        tip.Kill();
                        bit = null;
                    }
                    else
                    {
                        // $08:C51F sets mode 4. $08:C349 releases next pass.
                        tip.Visible = tip.CheckTouchingEntities = false;
                    }
                    phase = Phase.Detached;
                    return;
                }
                tip.Origin += (0, (tip.Origin.Y.Floor() & 2) == 0 ? 2 : -2);
                FollowBit(tip, head);
                PlayNativeSound(0x45, "Drill Waying vibration");
                return;
        }
    }

    private static void FollowBit(DrillWayingPart tip, DrillWayingPart head)
    {
        // $08:C71E writes only the integer Y of the hub.
        if (!head.HasNativeSlot)
            head.Origin = tip.Origin + (0, 16);
        else
            head.Origin += (0, tip.Origin.Y.Floor() + 16 - head.Origin.Y.Floor());
    }

    private void AdvanceBit(DrillWayingPart tip, DrillWayingPart head)
    {
        // $08:C4A7 and C71E move the hub before testing the bit's upper edge.
        tip.Origin -= (0, step);
        FollowBit(tip, head);
        if (step == 4)
        {
            var probe = tip.Origin + (0, -7) + Consts.WORLD_OFFSET;
            var tile = Engine.World.ForegroundLayout.GetMapFrom(probe);
            if (((byte) (tile?.CollisionData ?? CollisionData.NONE) & 0x7F) == 0) return;
            step = 2;
            remaining = 7;
            return;
        }
        if (--remaining != 0) return;
        if ((tip.Origin.Y.Floor() & 2) != 0) tip.Origin -= (0, 2);
        remaining = 48;
        phase = Phase.Vibrate;
    }

    private void StartCollapse(int duration)
    {
        phase = Phase.Collapse;
        remaining = duration;
        ContactDamage = 0;
        bit?.Target?.Kill();
        bit = null;
        if (shaft?.Target is { } post) post.CollisionData = CollisionData.NONE;
        if (hub?.Target is { } head)
        {
            head.HitResponse = HitResponse.IGNORE;
            head.ContactDamage = 0;
        }
    }

    protected override void OnDeath()
    {
        bit?.Target?.Kill();
        shaft?.Target?.Kill();
        hub?.Target?.Kill();
        bit = shaft = hub = null;
        base.OnDeath();
    }
}

/// <summary>The hub alone receives player shots. The bit and shaft use the
/// same assembly, remain linked to the base and never travel horizontally.</summary>
public sealed class DrillWayingPart : ContentEnemy, INativeProjectileContact, IPlayerSolidContactSource
{
    public enum Kind { Hub, Bit, Shaft }
    public Kind Role { get; set; }
    public EntityReference<DrillWaying> Owner { get; set; }
    public bool Disabled { get; private set; }
    public override EnemyDefinition Definition => DrillWaying.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x14;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    internal bool HasNativeSlot => CameraEventSlotAddress != 0;
    public bool ExcludeFromShieldScan => true;
    private int extent, nextExtent;
    private Direction blocked, wall;
    private bool SolidShaft => Role == Kind.Shaft && CollisionData == CollisionData.SOLID && Alive && !MarkedToRemove;

    [Precache]
    internal static void Precache()
    {
        // The owner already provides all assembly frames.
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
        SpawnFacedToPlayer = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Disabled = false;
        extent = nextExtent = 0;
        blocked = wall = Direction.NONE;
        if (Role != Kind.Hub)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
        }
        if (Role == Kind.Shaft) CollisionData = CollisionData.SOLID;
        Pose(Role switch { Kind.Hub => 1, Kind.Bit => 2, _ => 32 });
    }

    protected override void UpdateController()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        Direction = owner.Direction;
        if (!SolidShaft) return;
        // $08:C526 probes the previous descriptor before $08:C59F advances it.
        var shaft = ShaftRectangle();
        ResolvePlayer(shaft);
        ResolveVehicle(shaft);
        extent = nextExtent;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        SolidShaft && player == Engine.Player ? new(blocked, wall) : default;

    public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (SolidShaft) solids.Add(this);
    }

    private void ResolvePlayer(X3CapsuleCollisionControl.Rectangle shaft)
    {
        blocked = wall = Direction.NONE;
        if (Engine.Player is not { Alive: true, Dying: false, IsCaptured: false, NoClip: false,
            CheckCollisionWithSolidSprites: true, MountedVehicle: null, PlayerSpawning: false, MarkedToRemove: false } player ||
            player.Health <= 0) return;

        // $04:DD5A selects vertical correction by horizontal depth, then
        // independently checks the corrected feet against the top edge.
        var hit = X3EnemyContact.Intersect(this, shaft, player, player.Hitbox);
        if (!hit.Touching) return;
        int dy = 0;
        if (hit.DepthX >= 8)
        {
            if (hit.SignedY < 0)
            {
                blocked = Direction.DOWN;
                dy = 1 - System.Math.Min((int)hit.DepthY, 5);
            }
            else
            {
                blocked = Direction.UP;
                if (hit.DepthY < 6) dy = hit.DepthY;
            }
        }
        int top = Origin.Y.Floor() + shaft.Y - shaft.HalfHeight;
        int distance = unchecked((sbyte)(player.Hitbox.Bottom.Floor() + dy - top));
        int dx = 0;
        if (System.Math.Abs(distance) >= 5)
        {
            int push = System.Math.Min((int)hit.DepthX, 5) - 1;
            dx = hit.SignedX < 0 ? -push : push;
            // $04:DDF0 tests bit 6 of the shaft's +11. When clear and
            // pushing right, X still contains $09D8 (low contact bits $08).
            blocked |= Direction == Direction.RIGHT ? Direction.LEFT :
                hit.SignedX < 0 ? Direction.RIGHT : Direction.UP;
        }
        if (dx != 0 || dy != 0) player.Origin += (dx, dy);

        // $04:CA30 re-tests both axes, even when there was no side push.
        var side = X3EnemyContact.Intersect(this, shaft, player, player.Hitbox);
        if (side.Touching) wall = side.SignedX < 0 ? Direction.RIGHT : Direction.LEFT;
    }

    private void ResolveVehicle(X3CapsuleCollisionControl.Rectangle shaft)
    {
        // $04:BF72 uses the armor's second record, including while empty.
        foreach (var entity in Engine.Entities)
        {
            if (entity is not ChimeraRideArmor { Alive: true, MarkedToRemove: false, NoClip: false,
                CheckCollisionWithSolidSprites: true, Phase: not (ChimeraState.Suspended or ChimeraState.Exploding) } armor ||
                armor.Health <= 0) continue;
            var hit = X3EnemyContact.Intersect(this, shaft, armor, armor.CollisionBox);
            var step = X3CapsuleCollisionControl.Resolve(hit, suppressCrush: true);
            armor.ApplySolidContact(this, X3EnemyContact.BlockingSide(step.PlayerFlags), step.DeltaX, step.DeltaY);
            if (hit.Touching) return;
        }
    }

    protected override void DoPhysics() { }

    internal void Pose(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    internal void Extend(int ticks)
    {
        // $3F:9D1C script 06. First two frames last two ticks each.
        ReadOnlySpan<int> frames = [32, 14, 15, 16, 17, 18, 19, 20, 29, 30, 31];
        int elapsed = ticks % 40;
        Pose(frames[elapsed < 4 ? elapsed / 2 : 1 + elapsed / 4]);
        // $08:C5A0 advances the collision record separately from the art.
        nextExtent = System.Math.Clamp(ticks / 4 - 1, 0, 8);
    }

    private X3CapsuleCollisionControl.Rectangle ShaftRectangle()
    {
        // $06:D2EF points at nine verified shaft boxes.
        ReadOnlySpan<int> centers = [59, 48, 41, 32, 25, 16, 9, 0, -7];
        ReadOnlySpan<int> halves = [8, 16, 26, 34, 42, 50, 58, 66, 74];
        return new(0, (short)centers[extent], 7, (byte)halves[extent]);
    }

    protected override Box GetHitbox()
    {
        if (Role != Kind.Shaft) return new(-9, -4, 18, 8);
        var shaft = ShaftRectangle();
        return new(-shaft.HalfWidth, shaft.Y - shaft.HalfHeight, 2 * shaft.HalfWidth, 2 * shaft.HalfHeight);
    }

    protected override Box GetCollisionBox() => GetHitbox();

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return Role == Kind.Hub && X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnBreak()
    {
        if (Role == Kind.Hub)
        {
            Disabled = true;
            ContactDamage = 0;
            HitResponse = HitResponse.IGNORE;
        }
        // The base retires all three slots together after its blink timer.
        return false;
    }
}
