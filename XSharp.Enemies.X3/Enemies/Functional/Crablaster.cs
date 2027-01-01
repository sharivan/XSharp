using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:B68F..B9C4. The ring is a separate damage receiver.</summary>
public sealed class Crablaster : OriginalAnimatedEnemy, IX3WeaponTarget, IMovieActorState, IX3DrillReceiver, IX3TaskActor
{
    X3TaskActor IX3TaskActor.Visit => new(0x11, (byte)(pendingDeath || retiring ? 4 : 2),
        phase == Phase.Volley ? timer : 0, Stage: pendingDeath ? dropRow : (byte)stage)
    {
        PatrolShifted = shifted,
        PatrolSteps = (byte)steps,
        // A queued defeat still has the patrol result from this visit.
        DischargeTicks = !retiring && phase == Phase.Discharge && DrillTicks == 0 ? (byte)timer : null,
        PatrolPause = retiring || DrillTicks != 0 ? null :
            phase == Phase.Rest ? (byte)rest : phase == Phase.Walk ? (byte)0 : null
    };

    object IMovieActorState.DescribeMovieActor() => new
    {
        action = ActionCode, submitted, AttackTicks, ShellBroken, CeilingMounted,
        animationFrame = OriginalAnimation.Frame, animationRemaining = AnimationTicks,
        animationFlags = OriginalAnimation.Flags, animationScript = OriginalAnimation.ScriptAddress
    };

    private bool submitted;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && !retiring && !pendingDeath && DrillTicks == 0;

    public static EnemyDefinition Data { get; } = new(typeof(Crablaster),
        new(EnemyMotion.Patrol, EnemyAttack.Aimed, Health: 12, Damage: 2), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new { Origin = origin, CeilingMounted = (variant & 128) != 0 }
    };
    public override EnemyDefinition Definition => Data;
    // $02:D669 packs selector 6 after the player's group and selector 4.
    // The projectile pool precedes the body pool within either queue.
    protected override byte? OriginalObjectQueue => 6;
    protected override int? ObjectSubmissionIndex => 0x10000 + CameraEventSlotAddress;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)6;
    // $07:B714 calls $04:CB74 after the action, outside the drill stun dispatch.
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    public override bool OwnsPlayerCollisionPass =>
        Engine.UpdatePlayerPhysicsBeforeActors && Engine.PlayerProfile.SourceGame == OriginalGame.X3;
    public bool CeilingMounted { get; set; }

    // $07:B8D3, $07:B8F6 and $07:B913 all subtract X when bit 6 is
    // set. The walking displacement and both terrain probes share a sign.
    private int PatrolSign => -Direction.GetHorizontalSignal();

    private enum Phase { Walk, Rest, Volley, Discharge, BreakShell }
    private Phase phase;
    private int timer, stage, steps, rest, releaseTicks;
    public int AnimationTicks => OriginalAnimation.Remaining;
    public int AttackTicks => timer;
    // $07:B74F / $07:B753 replace the active action on entry to routine 04.
    public int ActionCode => pendingDeath ? 0 : retiring ? 2 : (int)phase * 2;
    internal ushort BodyPage => CameraEventSlotAddress;
    internal bool ExtendedDischarge => stage == 3;
    private bool shifted, pendingDeath, retiring;
    internal bool Retiring => retiring;
    protected override bool AutomaticallyRetireOffscreen => false;
    private byte dropRow;
    public bool ShellBroken { get; private set; }
    public int DrillTicks { get; private set; }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<CrablasterShot>();
        Engine.CallPrecacheAction<CrablasterShellPiece>();
    }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        UpsideDown = CeilingMounted;
        submitted = false;
        ShellBroken = shifted = pendingDeath = retiring = false;
        dropRow = 0;
        steps = stage = DrillTicks = releaseTicks = 0;
        phase = Phase.Volley;
        timer = 48;
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        // A newly streamed placement occupies a slot before routine 00 runs.
        // $07:B6A1 initializes the volley timer and returns at $07:B6DE.
        // Only routine 02 ($07:B714) advances the timer and accepts shots.
        if (SpawnOnCameraColumn && ControllerAge == 1)
        {
            if (CameraEventSlotAddress != 0) Visible = false;
            return;
        }
        if (SpawnOnCameraColumn && CameraEventSlotAddress != 0 && ControllerAge == 2)
            Visible = true;
        if (pendingDeath)
        {
            pendingDeath = false;
            Break();
            return;
        }
        if (releaseTicks > 0 && --releaseTicks == 0)
            EndDischarge(false);
        // $07:B6F2 releases the first drill stun early when entering phase 08.
        if (DrillTicks > 0)
        {
            DrillTicks = phase == Phase.BreakShell ? 0 : DrillTicks - 1;
            // $07:B6F6 uses the shared hurt path, including its wider lifetime.
            if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 64, out submitted))
            {
                retiring = true;
                DrillTicks = 0;
            }
            return;
        }
        // $07:B714 -> $02:D636 runs after the drill dispatch has ended.
        // The out-of-range branch enters 04/02 for one update before release.
        if (retiring)
        {
            RetireForProximity();
            return;
        }
        if (X3EnemyVisibility.BeginRetirement(this, Engine.Camera, 32, out submitted))
        {
            retiring = true;
            return;
        }
        AdvanceOriginalAnimation();
        switch (phase)
        {
            case Phase.Volley:
                if (--timer != 0) break;
                if (stage == 0)
                {
                    Fire(Origin);
                    stage = 1;
                    timer = 48;
                }
                else
                {
                    stage = 0;
                    phase = Phase.Walk;
                }
                break;
            case Phase.BreakShell:
                ShellBroken = true;
                CrablasterShellPiece.Emit(this);
                SetOriginalAnimation(1);
                phase = Phase.Discharge;
                timer = 4;
                stage = 0;
                break;
            case Phase.Discharge:
                if (--timer != 0) break;
                if (stage == 0)
                {
                    stage = 1;
                    timer = 29;
                }
                else if (stage == 1)
                {
                    // $07:B85A sets +3B after the request even if $07:B989
                    // found no free slot. $07:B729 then skips both contacts.
                    SpawnShot(0);
                    HitResponse = HitResponse.IGNORE;
                    ContactDamage = 0;
                    stage = 4;
                    timer = 29;
                }
                // $07:B86A..B888 keeps the ring attached through patrol. At a
                // turn, hold its alternate script before resuming the walk.
                else if (stage == 2)
                {
                    stage = 3;
                    timer = 144;
                }
                else if (stage == 3)
                {
                    stage = 4;
                    timer = 29;
                }
                else
                {
                    stage = 2;
                    rest = 1;
                    phase = Phase.Walk;
                }
                break;
            case Phase.Walk:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    steps++;
                    phase = Phase.Rest;
                    rest = 9;
                    SetOriginalAnimation(ShellBroken ? 1 : 0);
                }
                else if (!shifted && (OriginalAnimation.Flags & 15) != 0)
                {
                    Origin += (PatrolSign * (OriginalAnimation.Flags & 15), 0);
                    shifted = true;
                }
                if (OriginalAnimation.Remaining == 1) shifted = false;
                break;
            case Phase.Rest:
                if (--rest != 0) break;
                int x = 24 * PatrolSign, y = UpsideDown ? -1 : 1;
                // $07:B786 reads raw map bytes via $04:BE4F, with different
                // masks for clearance and support, even for solid tiles.
                if (steps < 7 && (CollisionAt(Origin + (x, 9 * y)) & 3) == 0 &&
                    (CollisionAt(Origin + (x, 17 * y)) & 7) != 0)
                    BeginWalk();
                else
                {
                    Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    steps = 0;
                    timer = 1;
                    phase = ShellBroken ? Phase.Discharge : Phase.Volley;
                }
                break;
        }
        if (submitted && !IgnoreShots && OwnsWeaponCollisionPass)
            CheckFirstX3Weapon();

        // $07:B733 and $B73F leave before $B745 on a lethal hit or a
        // shell-break request. A surviving hit can still touch the player
        // on this pass. Only later $0A visits skip both collision scans.
        if (submitted && OwnsPlayerCollisionPass && !pendingDeath && phase != Phase.BreakShell)
            X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    private void BeginWalk()
    {
        phase = Phase.Walk;
        shifted = false;
        SetOriginalAnimation(ShellBroken ? 13 : 2);
    }

    internal void EndDischarge(bool destroyed)
    {
        // $04:F19C, F1E3: a broken discharge waits for DEC $36 to become negative.
        if (destroyed)
        {
            releaseTicks = 0x30 + 1;
            return;
        }
        HitResponse = HitResponse.ACCEPT;
        ContactDamage = Data.Profile.Damage;
        steps = 6;
        rest = 1;
        stage = 0;
    }

    protected override void Fire(Vector target)
    {
        SpawnShot(-1);
        SpawnShot(1);
    }

    private void SpawnShot(int side)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8) return;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(Engine);
        if (pool is { Pool.HasFree: false }) return;
        CrablasterShot shot = Engine.Entities.Create<CrablasterShot>();
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Side = side;
        shot.Origin = side == 0 ? Origin : Origin + (side * 16, UpsideDown ? 10 : -10);
        if (pool != null)
            shot.ReserveSlot(pool);
        shot.Spawn();
        if (side != 0) PlayNativeSound(0x38, "Crablaster spark shot");
    }

    protected override void OnContactDamage(Player player)
    {
        // Routine 0A dispatches $02:DDF6 instead of the contact pass.
        if (DrillTicks == 0 && !retiring && !pendingDeath) base.OnContactDamage(player);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        // $07:B733 and $07:B73F both branch before $07:B743 clears the palette.
        if (Health <= 0 || !ShellBroken && Health < 5)
            ClearHitFlash();
        if (Health <= 0)
        {
            // $07:B74F queues routine 04. $07:B7CB runs on the next update.
            pendingDeath = true;
            ContactDamage = 0;
            // Sprite.ApplyHurt already rejects further hits at zero HP.
            if (attacker is INativeWeaponAttack
                { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } hit)
                dropRow = hit.NativeWeaponIndex switch
                {
                    13 or 22 or 33 => 7,
                    7 or 16 => 8,
                    _ => 5
                };
            return;
        }
        if (attacker is X3TornadoFangWeapon && DrillTicks == 0) DrillTicks = 16;
        if (!ShellBroken && Health < 5) phase = Phase.BreakShell;
    }

    protected override bool OnBreak() => !pendingDeath && base.OnBreak();

    protected override void OnExplode()
    {
        // $07:B7CB emits four $2B pieces before $04:D6B9 claims the
        // first free small slot for $02/05. A full pool still gets the cue.
        CrablasterShellPiece.Emit(this, destroyed: true);
        if (Engine.CurrentGame == OriginalGame.X3)
            Engine.EmitX3SmallExplosion(ExplosionOrigin, GetType().FullName);
        else
            base.OnExplode();
    }

    protected override void DropItems()
    {
        if (dropRow == 0)
        {
            base.DropItems();
            return;
        }
        // $04:D5E5 subtracts weights at $06:B473 + 8 * row from a random byte.
        int roll = Engine.RNG.NextValue() & 255;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        switch (dropRow)
        {
            case 5 when roll >= 226: Engine.DropX3AmmoRecover(Origin, large: true); break;
            case 5 when roll >= 178: Engine.DropX3AmmoRecover(Origin, large: false); break;
            case 7 when roll >= 128: Engine.DropBigHealthRecover(Origin, Consts.ITEM_DURATION_FRAMES); break;
            case 7: Engine.DropSmallHealthRecover(Origin, Consts.ITEM_DURATION_FRAMES); break;
            case 8 when roll >= 128: Engine.DropX3AmmoRecover(Origin, large: true); break;
            case 8: Engine.DropX3AmmoRecover(Origin, large: false); break;
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }
}

/// <summary>X3 USA $04:F02E..F23C. Side zero denotes the attached discharge.</summary>
public sealed class CrablasterShot : OriginalAnimatedEnemy, INativeProjectileContact, IMovieActorState, IX3TaskActor
{
    // The active spark counts down +$3C before the separate 48-tick
    // blink phase. A terrain stop leaves routine four for one more pass.
    X3TaskActor IX3TaskActor.Visit => new(9, (byte)(retiring ? 4 : 0),
        Side != 0 && drillTicks == 0 && !retiring && lifetime > 48 ? lifetime - 48 : 0,
        Owner?.Target?.BodyPage ?? 0, (byte)(Side == 0 ? 4 : (Side > 0 ? 1 : 0) + (UpsideDown ? 2 : 0)));
    object IMovieActorState.DescribeMovieActor() => new
    {
        variant = Side == 0 ? 1 : 0,
        animationFrame = OriginalAnimation.Frame, animationRemaining = AnimationTicks,
        animationFlags = OriginalAnimation.Flags, animationScript = OriginalAnimation.ScriptAddress
    };

    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 9;
    public bool ExcludeFromShieldScan => Side == 0;
    public override bool OwnsWeaponCollisionPass => Side == 0 && Engine.DispatchPlayerBeforeActors;
    public override bool OwnsPlayerCollisionPass => Side != 0 && SlotAddress != 0;
    public bool DefersPlayerRecoil => OwnsPlayerCollisionPass;
    public override EnemyDefinition Definition => Crablaster.Data;
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => SlotAddress;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)6;
    public EntityReference<Crablaster> Owner { get; set; }
    public int Side { get; set; }
    // $00:DC59 visits $1318 before $00:DCC0 visits the owner.
    internal ushort SlotAddress { get; set; }

    public override void Spawn()
    {
        base.Spawn();
        // $07:B951 and $07:B9AA copy both orientation bits on allocation.
        // The next projectile pass may run after the owner has turned.
        if (Owner?.Target is not { } body) return;
        SpawnFacedToPlayer = false;
        Direction = body.Direction;
        UpsideDown = body.UpsideDown;
    }

    internal void ReserveSlot(SnesObjectPoolController pool)
    {
        pool.ReserveX3Projectile(this);
        // Retain the original controller field for older snapshots.
        SlotAddress = CameraEventSlotAddress;
        // Both allocations reserve a record without a draw request.
        if (SlotAddress != 0) Visible = false;
    }

    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(SlotAddress);
    private int lifetime, drillTicks;
    private long initializedFrame;
    private bool retiring;
    [XSharp.Serialization.NamedSnapshotOnly] private bool sparkSubmitted;
    [XSharp.Serialization.NamedSnapshotOnly] private long? lastSparkDraw;
    [XSharp.Serialization.NamedSnapshotOnly] private bool interceptedAfterDraw;

    // $04:F114 precedes the late $04:CC0E scan. An early intercept,
    // a blink or a clipped spark has no current submission to preserve.
    void IEnemyProjectile.OnShieldIntercepted() =>
        interceptedAfterDraw = Side != 0 && SlotAddress != 0 && Visible && lastSparkDraw == SimulationFrame;

    protected override bool RetainSubmittedImage => interceptedAfterDraw && lastSparkDraw == SimulationFrame;
    protected override bool AutomaticallyRetireOffscreen => SlotAddress == 0;
    public int AnimationTicks => OriginalAnimation.Remaining;

    [Precache]
    internal static void Precache()
    {
        // Spawned only by the already precached body.
    }

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ContactDamage = 3;
        // Only the attached discharge calls $04:CB74. The lateral sparks
        // still participate in the dedicated Frost Shield projectile scan.
        HitResponse = Side == 0 ? HitResponse.ACCEPT : HitResponse.IGNORE;
        Health = Side == 0 ? 8 : 3;
        drillTicks = 0;
        initializedFrame = Engine.FrameCounter;
        retiring = false;
        sparkSubmitted = interceptedAfterDraw = false;
        lastSparkDraw = null;
        // Sprite.OnSpawn resets visibility. Both $04:F058 (spark) and
        // $04:F094 (ring) leave +0E clear until the following dispatch.
        if (SlotAddress != 0) Visible = false;
        lifetime = 144;
        Velocity = Side == 0 ? Vector.NULL_VECTOR :
            new Vector(FixedSingle.FromSubpixels(Side * 361), FixedSingle.FromSubpixels(UpsideDown ? 361 : -361));
        SetOriginalAnimation(Side == 0 ? 14 : 3);
    }

    protected override void ThinkOriginalControl()
    {
        // $04:F040 initializes the reserved record. Movement starts on
        // the following dispatch and $04:F1E3 releases a retiring record.
        if (retiring) { Kill(); return; }
        if (SlotAddress != 0 && ControllerAge == 1 && Engine.FrameCounter == initializedFrame) return;
        if (Side == 0 && (Owner.Target is not { Alive: true, MarkedToRemove: false } body ||
            (SlotAddress != 0 && body.Retiring)))
        {
            Retire();
            return;
        }
        if (drillTicks > 0)
        {
            drillTicks--;
            return;
        }
        if (Side == 0)
        {
            // $04:F154 copies +08 and +05 only, retaining the slot fractions.
            Origin = Owner.Target.PixelOrigin + (Origin - PixelOrigin);
            // $04:F166 checks the discharge independently after tracking the parent.
            if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
            if (MarkedToRemove) return;
        }
        else
        {
            if (--lifetime == 0)
            {
                Retire();
                return;
            }
            Origin += Velocity;
            // $04:F100 and $04:F1A9 probe the spark center after moving.
            if ((CollisionAt(Origin) & 0x0F) != 0)
            {
                Retire();
                return;
            }
            // $04:F100..F118 checks the moved spark after terrain and before
            // writing +0E. The last 48 updates ($04:F1A9) omit player contact.
            if (OwnsPlayerCollisionPass && lifetime >= 48 && sparkSubmitted)
                X3EnemyContact.CheckPlayer(this, Hitbox);

            // $04:F114 and $04:F1DE submit through $02:D636. Leaving the
            // draw window hides the image while the spark keeps moving.
            bool draw = lifetime >= 48 || lifetime % (lifetime >= 32 ? 2 : lifetime >= 16 ? 4 : 8) == 0;
            if (SlotAddress != 0)
            {
                sparkSubmitted = draw && X3ProjectileSlots.InDrawWindow(Origin);
                if (sparkSubmitted) lastSparkDraw = SimulationFrame;
                if (Visible != sparkSubmitted) Visible = sparkSubmitted;
            }
            else if (lifetime < 48)
                Visible = draw;
        }
        AdvanceOriginalAnimation();
        // $04:F17A suppresses this draw and restarts the loop on clock 3.
        if (Side == 0)
        {
            byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter);
            // $04:F17F uses the same $02:D636 clipping as the sparks.
            // A clipped submission leaves the current animation running.
            bool restart = (clock & 3) == 3;
            Visible = !restart && (SlotAddress == 0 || X3ProjectileSlots.InDrawWindow(Origin));
            // $04:F184 selects script 0F only while the parent's +38 is 03.
            if (restart) SetOriginalAnimation(Owner.Target.ExtendedDischarge ? 15 : 14);
        }
    }

    private void Retire()
    {
        if (SlotAddress == 0) { Kill(); return; }
        retiring = true;
        Visible = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override Box GetHitbox() => Side == 0 ? new(-33, -17, 66, 34) : new(-8, -8, 16, 16);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (Side == 0 && X3EnemyDamage.TryReceiver02(attacker, damage, out var value))
            return value;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Side == 0 && attacker is X3TornadoFangWeapon && drillTicks == 0 && damage > 0)
            drillTicks = 16;
    }

    protected override void DropItems()
    {
        // The projectile pool never rolls the body drop table.
    }

    protected override void OnDeath()
    {
        if (Side == 0 && Owner?.Target is { Alive: true, MarkedToRemove: false } body)
            body.EndDischarge(Health == 0);
        base.OnDeath();
    }
}
