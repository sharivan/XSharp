using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $07:F05A and projectile 14 at $08:C26F. Each linked part runs
/// at its own projectile priority, before the base consumes the hub signal.</summary>
public sealed class DrillWaying : ContentEnemy
{
    // $07:F072 submits the fixed base to $07C0.
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;

    public static EnemyDefinition Data { get; } = new(typeof(DrillWaying),
        new(EnemyMotion.Extend, Health: 15, Damage: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    // $07:F0D1 never tests contact with X. The base passes +26 to the hub.
    public override bool OwnsPlayerCollisionPass => true;

    private enum Phase { Attach, Spin, Release, Pause, Bore, Vibrate, Detached, Return, Rest, Collapse }
    private Phase phase;
    private bool ready, showParts, shaftLocked, shaftStopped;
    private EntityReference<DrillWayingPart> hub, bit, shaft;
    private int age, remaining, step, spinFrame, shaftTicks, returnTicks;
    private FixedSingle homeY;
    [XSharp.Serialization.NamedSnapshotOnly] internal int? CeilingEdge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<DrillWayingPart>();
        Engine.CallPrecacheAction<DrillWayingEffect>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        hub = bit = shaft = null;
        CeilingEdge = null;
        age = remaining = step = spinFrame = shaftTicks = returnTicks = 0;
        ready = showParts = shaftLocked = shaftStopped = false;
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
        // A failed request enters cleanup on the following base update.
        if (!HasRoom(4)) return;
        hub = Attach(DrillWayingPart.Kind.Hub, Origin - (0, 5));
        if (hub is null) return;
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
        if (role != DrillWayingPart.Kind.Hub && !HasRoom(1)) return null;
        if (!X3ProjectileSlots.TryCreate(origin, out DrillWayingPart part)) return null;
        part.Owner = Engine.Entities.GetReferenceTo(this);
        part.Role = role;
        part.WaitingForSlotScan = role != DrillWayingPart.Kind.Hub && part.ControllerPriority < hub.Target.ControllerPriority;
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
            // $07:F159 writes +3B after the projectile pass has consumed it.
            int mask = remaining >= 32 ? 1 : remaining >= 16 ? 3 : 7;
            Visible = showParts = (remaining & mask) == 0;
            if (--remaining == 0)
            {
                // Signal 2 survives the release of the placement at $02:D917.
                hub?.Target?.FinishCollapse();
                shaft?.Target?.FinishCollapse();
                hub = shaft = null;
                RetireForProximity();
            }
            return;
        }

        if (hub?.Target is not { MarkedToRemove: false } head)
        {
            RetireForProximity();
            return;
        }
        // $07:F0F8 copies the hub facing before reading its mode.
        if (ready) Direction = head.Direction;
        if (head.Disabled)
        {
            phase = Phase.Collapse;
            remaining = 96;
            ContactDamage = 0;
            CheckTouchingEntities = false;
            return;
        }
        ready = true; // $07:F0F3, seen by the next hub dispatch.
    }

    internal bool ShowParts => showParts;

    internal void AdvanceHub(DrillWayingPart head)
    {
        if (!ready || phase == Phase.Collapse) return;
        switch (phase)
        {
            case Phase.Attach:
                // $08:C3A7 requests two slots independently. A slot already
                // passed by $00:DC59 cannot initialize until the next scan.
                bit = Attach(DrillWayingPart.Kind.Bit, head.Origin);
                shaft = Attach(DrillWayingPart.Kind.Shaft, head.Origin - (0, 59));
                phase = bit is null ? Phase.Rest : Phase.Spin;
                remaining = 8;
                return;
            case Phase.Vibrate:
                shaftLocked = true;
                return;
            case Phase.Detached:
                phase = Phase.Return;
                remaining = 48;
                head.Velocity = (0, FixedSingle.FromSubpixels(96));
                return;
            case Phase.Return:
                if (--remaining > 0) return;
                head.Origin += head.Velocity;
                int pose = (++returnTicks / 3) % 8;
                head.Pose(pose == 0 ? 1 : 20 + pose);
                if (head.Origin.Y.Floor() >= homeY.Floor())
                {
                    // $08:C41E writes only the integer word.
                    head.Origin += (0, homeY.Floor() - head.Origin.Y.Floor());
                    head.Pose(1);
                    phase = Phase.Rest;
                }
                return;
        }
    }

    internal bool AdvanceBit(DrillWayingPart tip)
    {
        // $08:C448 reads hub mode after the bit has run its movement.
        if (hub?.Target is not { MarkedToRemove: false } head)
            return false;
        if (phase != Phase.Pause)
        {
            spinFrame = (spinFrame + 1) % 3;
            tip.Pose(2 + spinFrame);
        }
        switch (phase)
        {
            case Phase.Spin:
                if (spinFrame != 2) break;
                tip.Origin -= (0, 2);
                if (--remaining == 0) phase = Phase.Release;
                break;
            case Phase.Release:
                // $08:C6DC queues cue 13 only after reserving effect 21.
                if (DrillWayingEffect.Emit(tip, ceiling: false))
                    PlayNativeSound(0x13, "Drill Waying release");
                phase = Phase.Pause;
                break;
            case Phase.Pause:
                phase = Phase.Bore;
                step = 4;
                break;
            case Phase.Bore:
                Bore(tip, head);
                break;
            case Phase.Vibrate:
                if (--remaining == 0)
                {
                    phase = Phase.Detached;
                    return false;
                }
                tip.Origin += (0, (tip.Origin.Y.Floor() & 2) == 0 ? 2 : -2);
                FollowBit(tip, head);
                PlayNativeSound(0x45, "Drill Waying vibration");
                break;
        }
        tip.Direction = head.Direction;
        return !head.Disabled;
    }

    internal bool AdvanceShaft(DrillWayingPart post)
    {
        if (hub?.Target is not { MarkedToRemove: false } head) return false;
        // $08:C56A starts the script at the first integer displacement.
        if (!shaftStopped && (shaftTicks != 0 || head.Origin.Y.Floor() - 59 != post.Origin.Y.Floor()))
        {
            post.Extend(++shaftTicks, shaftLocked);
            shaftStopped = shaftLocked;
        }
        post.Direction = head.Direction;
        return !head.Disabled;
    }

    private static void FollowBit(DrillWayingPart tip, DrillWayingPart head)
    {
        // $08:C71E writes only the integer Y of the hub.
        head.Origin += (0, tip.Origin.Y.Floor() + 16 - head.Origin.Y.Floor());
    }

    private void Bore(DrillWayingPart tip, DrillWayingPart head)
    {
        // $08:C4A7 and C71E move the hub before testing the bit's upper edge.
        tip.Origin -= (0, step);
        FollowBit(tip, head);
        if (step == 4)
        {
            var probe = tip.Origin + (0, -7) + Consts.WORLD_OFFSET;
            var tile = Engine.World.ForegroundLayout.GetMapFrom(probe);
            if (((byte) (tile?.CollisionData ?? CollisionData.NONE) & 0x7F) == 0) return;
            // The seven remaining 2px steps embed the drill in the
            // ceiling. Keep that motion and mask only the buried pixels.
            if (tile.CollisionData.IsSolidBlock())
                CeilingEdge = (Functions.GetMapBoundingBoxFromPos(probe).Bottom - Consts.WORLD_OFFSET.Y).Floor();
            DrillWayingEffect.Emit(tip, ceiling: true);
            step = 2;
            remaining = 7;
            return;
        }
        if (--remaining != 0) return;
        if ((tip.Origin.Y.Floor() & 2) != 0) tip.Origin -= (0, 2);
        remaining = 48;
        phase = Phase.Vibrate;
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

    // $08:C2AD/$C2D5/$C2FE. Hub before both extensions, then the
    // projectile scan order within the shared bit and shaft queue.
    protected override byte? OriginalObjectQueue => Role == Kind.Hub ? (byte)6 : (byte)8;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    public EntityReference<DrillWaying> Owner { get; set; }
    public bool Disabled { get; private set; }
    public override EnemyDefinition Definition => DrillWaying.Data;
    public override bool UsesGenericController => false;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x14;
    public override int ControllerPriority => CameraEventSlotAddress == 0 ? -100 + (int)Role :
        SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    internal bool WaitingForSlotScan { get; set; }
    public bool ExcludeFromShieldScan => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Role == Kind.Hub && Engine.DispatchPlayerBeforeActors;
    private int extent, burstIndex;
    private bool retiring, finishCollapse;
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
        retiring = finishCollapse = false;
        Visible = !WaitingForSlotScan;
        extent = burstIndex = 0;
        blocked = wall = Direction.NONE;
        if (Role != Kind.Hub)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
        }
        if (Role == Kind.Shaft) CollisionData = CollisionData.SOLID;
        Pose(Role switch { Kind.Hub => 1, Kind.Bit => 2, _ => 32 });
    }

    internal void FinishCollapse() => finishCollapse = true;

    internal int BuriedRows(int top, int height) => Owner?.Target?.CeilingEdge is int edge
        ? System.Math.Clamp(edge - top, 0, height) : 0;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        var frame = animation.CurrentFrameBoundingBox;
        int skip = Engine.Editing ? 0 : BuriedRows((animation.DrawOrigin.Y + frame.Top).Floor(), frame.Height.Floor());
        if (skip == 0) base.RenderAnimation(target, animation);
        else if (skip < frame.Height)
            animation.RenderRegion(target, new Box(0, skip, frame.Width, frame.Height - skip));
    }

    protected override void UpdateController()
    {
        if (retiring)
        {
            Kill();
            return;
        }
        if (finishCollapse)
        {
            // $08:C349 frees the hub immediately. $08:C609 selects mode
            // four only after one last burst, then frees the shaft next pass.
            if (Role == Kind.Hub) Kill();
            else
            {
                Burst();
                Retire();
            }
            return;
        }
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        Direction = owner.Direction;
        if (WaitingForSlotScan)
        {
            WaitingForSlotScan = false;
            return;
        }
        Visible = true;
        switch (Role)
        {
            case Kind.Hub:
                UpdateHub(owner);
                break;
            case Kind.Bit:
                if (!owner.AdvanceBit(this)) Retire();
                break;
            case Kind.Shaft:
                if (Disabled)
                {
                    Burst();
                    Visible = owner.ShowParts;
                    return;
                }
                // $08:C526 checks contact before extension and before
                // testing for a disabled hub at $08:C549.
                var shaft = ShaftRectangle();
                ResolvePlayer(shaft);
                ResolveVehicle(shaft);
                if (!owner.AdvanceShaft(this))
                {
                    Disabled = true;
                    CollisionData = CollisionData.NONE;
                }
                break;
        }
    }

    // $02:D5DA with A=$40 compares both axes against $180. The extra
    // 32 lines below the 224-line viewport are included on the Y axis.
    private bool InHubWindow()
    {
        var camera = Engine.Camera;
        return camera == null || X3WeaponArea.Contains(Origin, Engine.WorldCameraLeftTop,
            camera.Width.Floor(), camera.Height.Floor() + 32, 64);
    }

    private void UpdateHub(DrillWaying owner)
    {
        // $08:C367 submits before the return step. $04:CB31 and $04:CB74
        // read that flag but use the updated position for both contacts.
        Visible = InHubWindow();
        if (Disabled)
        {
            Visible &= owner.ShowParts;
            return;
        }
        owner.AdvanceHub(this);
        if (Visible) X3EnemyContact.CheckPlayer(this, Hitbox);
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() >= Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
        if (Visible && OwnsWeaponCollisionPass) CheckFirstX3Weapon();
    }

    private void Retire()
    {
        Visible = CheckTouchingEntities = false;
        retiring = true;
    }

    private void Burst()
    {
        // $08:C5D9, $06:D38D and $06:D39F. +39 indexes the next record
        // during travel and the retained one after the hub signals a stop.
        ReadOnlySpan<int> tops = [56, 48, 40, 32, 24, 16, 8, 0, 0];
        ReadOnlySpan<int> spreads = [7, 15, 23, 31, 39, 47, 55, 63, 0];
        int spread = spreads[burstIndex];
        EmitX3DestructionBurst(0, tops[burstIndex], 16, spread + (spread >> 1), 7);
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

    internal void Extend(int ticks, bool locked)
    {
        // $3F:9D1C script 06. First two frames last two ticks each.
        ReadOnlySpan<int> frames = [32, 14, 15, 16, 17, 18, 19, 20, 29, 30, 31];
        int elapsed = ticks % 40;
        Pose(frames[elapsed < 4 ? elapsed / 2 : 1 + elapsed / 4]);
        // $08:C5A0 advances the collision record separately from the art.
        extent = System.Math.Clamp(ticks / 4 - 1, 0, 8);
        burstIndex = locked ? extent : System.Math.Min(ticks / 4, 8);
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
