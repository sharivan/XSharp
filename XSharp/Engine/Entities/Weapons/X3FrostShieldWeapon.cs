using System;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3FrostShieldWeapon : X3SpecialWeapon, INativeWeaponAttack, IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache() => Engine.PrecacheFrostShieldArt();

    private X3FrostShieldControl normal = new();
    private bool previousAirDash;
    private X3ChargedFrostShieldControl charge = new();
    [XSharp.Serialization.NotSerializable]
    private Vector? sampledPlayerOrigin;
    private long initializedFrame;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public bool Charged { get; set; }
    public bool Detached { get; set; }
    internal X3FrostShieldControl.State Flight => !Charged && normal.Alive ? normal.Snapshot : default;
    internal ushort FlightBox => normal.HitboxAddress;
    internal int InterceptedSlot => charge.InterceptedSlot;
    // A failed attachment overwrites the routine after the late scan.
    [field: XSharp.Serialization.NotSerializable]
    internal byte DispatchRoutine { get; private set; }
    // $01:BC0F sets +$30 before trying to allocate the child.
    // Cancelling an already formed shield leaves it unchanged.
    internal byte? DryReceiverLock => Charged && !Detached ? charge.ReceiverLock : null;
    internal (byte Flags, bool Queued) AnimationCue => (normal.AnimationCueFlags, normal.SoundRequested.HasValue);
    internal byte? GraphicsRequest => !Charged && normal.Alive ? normal.GraphicsRequested : null;

    // Pending weapon allocations have no initialized animation script yet.
    internal (byte Routine, byte Phase, int Timer, byte Image, byte Remaining)? TraceController
    {
        get
        {
            if (Charged)
                return charge.Alive ? (charge.Routine, charge.Phase, charge.Timer, charge.Image, charge.Remaining) : null;
            if (!normal.Alive) return null;
            var state = normal.Snapshot;
            return (state.Routine, state.Phase, state.Timer, normal.Image, state.Remaining);
        }
    }
    internal override bool DelaysWeaponPassUntilAfterItems => Charged && !Detached;
    protected override byte? OriginalObjectQueue => 0;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(NativeSlot.Address, Charged);
    public Direction InitialDirection { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => !Charged ? (byte)0x0D : Detached ? (byte)0x21 : (byte)0x16;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.FrostShieldWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    public bool HoldsFiringPose(Player player) => Charged && !Detached && charge.Alive && charge.Routine != 10 &&
        charge.Phase <= 6 && CanUseArm(player, BaseEngine.FrostShieldWeaponId);

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.FrostShieldSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X3;
        if (Charged)
        {
            previousAirDash = false;
            charge = new();
            var retained = WeaponSlots is { Pool.UsesNativeSlots: true } slots
                ? slots.RetainedVelocity(this) : Vector.NULL_VECTOR;
            charge.Begin(Origin, Direction == Direction.RIGHT, Detached, retained,
                WeaponSlots?.Pool.ReadRetainedByte(Index, 0x30) ?? 0);
            // $01:BB0F advances the held animation during allocation, unlike the child.
            if (!Detached)
            {
                var input = ShieldInput(PlayerOwner);
                charge.Step(input, Resolve);
                if (!input.ReleaseArm) PlayerOwner.AdvanceX3FrostArm(false);
            }
        }
        else
        {
            (Origin, Direction) = PlayerOwner.X3WeaponLaunch(Origin, Direction);
            normal.Begin(Origin, Direction == Direction.RIGHT, Material(), PlayerOwner.FrostGraphicsResident,
                WeaponSlots?.Pool.ReadRetainedByte(Index, 0x3A) ?? 0);
        }
        PlayerOwner.FrostGraphicsResident = !Charged;
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    protected override void OnDeath()
    {
        // $02:D933 only clears the lifecycle bytes. A carried shield
        // updates its attachment point without writing either speed word.
        if (Alive && WeaponSlots is { Pool.UsesNativeSlots: true } slots && slots.Pool.TryGetOwnedSlot(Index, out _))
        {
            slots.Pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            slots.Pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        base.OnDeath();
    }

    private byte Material()
    {
        var layout = Engine.World.ForegroundLayout;
        var p = Origin + Consts.WORLD_OFFSET;
        return p.X < 0 || p.Y < 0 || p.X >= layout.Width || p.Y >= layout.Height ? (byte)0 :
            (byte)((int)(layout.GetMapFrom(p)?.CollisionData ?? CollisionData.NONE) & 127);
    }

    private X3FrostShieldControl.Terrain Resolve(Vector requested, Box box)
    {
        if (!Charged)
        {
            // $01:A73A/$01:A801/$01:A888 and the grounded phases all
            // call $04:C0F7. Probe about the mirrored terrain center so
            // that center-only slopes and both corners use the same pivot.
            var center = box.Center;
            var result = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout,
                Origin + center, requested - Origin, box - center, normal.TerrainInset);
            if (!result.NeedsCollider) return new(result.Position - center, result.Flags);
        }
        else if (Detached)
        {
            // $01:BCB0 probes after movement.
            var result = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, Origin, requested, box, X3FrostShieldData.Charged[23]);
            if (!result.NeedsCollider) return new(result.Position, result.Flags);
        }
        var collider = WorldCollider;
        Velocity = Charged ? charge.Velocity : normal.Velocity;
        Origin += Move(collider, requested - Origin, true, false);
        return new(Origin, (byte)((collider.BlockedLeft ? 1 : 0) | (collider.BlockedRight ? 2 : 0) |
            (collider.Landed ? 4 : 0) | (collider.BlockedUp ? 8 : 0)));
    }

    private X3ChargedFrostShieldControl.Input ShieldInput(Player player)
    {
        var camera = Engine.Camera;
        int x = camera.Left.Floor();
        int? water = Engine.CurrentX3WaterReference;
        // $01:BD2A waits on $0A82. Shared across the parent and detached ice.
        bool hold = charge.Routine == 10 && charge.Phase == 0 && HasIceFragments();
        // $09CC gates the dry trail and its acceleration together. Its
        // imported phase can differ from the host tick used for spawn order.
        sampledPlayerOrigin = player.ArmAttachmentOrigin;
        return new(sampledPlayerOrigin.Value, player.FrostShieldGunPose(ref previousAirDash), player.X3ArmFacing == Direction.RIGHT,
            player.X3LogicCounter, x, camera.Top.Floor(), water, hold,
            camera.Width.Floor(), camera.Height.Floor()) { ReleaseArm = ArmControlReleased(player) };
    }

    private bool HasIceFragments()
    {
        foreach (var entity in Engine.Entities)
            if (entity is X3FrostFragment shard && !shard.MarkedToRemove && (shard.Alive || shard.Spawning))
                return true;
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false } player) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        var camera = Engine.Camera;
        int x = camera.Left.Floor(), y = camera.Top.Floor();
        int w = camera.Width.Floor(), h = camera.Height.Floor();
        if (Charged)
        {
            DispatchRoutine = charge.Routine;
            var input = ShieldInput(player);
            // The late increment occurs before the socket lookup. Losing
            // the socket still preserves this tick of the firing timer.
            bool attached = !Detached && !input.ReleaseArm && charge.Routine is 2 or 6 && charge.Phase < 8;
            if (charge.Phase == 4 && charge.Visible && !input.ReleaseArm)
                Intercept(input);
            else charge.Step(input, Resolve);
            if (attached) player.AdvanceX3FrostArm(charge.ChildRequested);
            if (charge.ChildRequested)
            {
                // $01:BD43 copies the parent pixels. $01:8B99 replaces them
                // when the current pose has a gun. SpawnInSlot supplies the
                // child's own fractions in both cases.
                var launch = X3BusterControl.TryGunOrigin(input.Player, input.Image, input.Right, out var gun)
                    ? gun : charge.Origin.RoundToFloor();
                Engine.SpawnFrostShield(player, true, true, input.Right ? Direction.RIGHT : Direction.LEFT, launch);
            }
        }
        else
        {
            byte pad = (byte)((player.Keys.HasFlag(Keys.UP) ? 8 : 0) | (player.Keys.HasFlag(Keys.DOWN) ? 4 : 0));
            var emission = normal.Origin;
            normal.Step(new(x, y, Material(), pad, player.X3LogicCounter, w, h), Resolve);
            if (normal.BubbleRequested) Engine.EmitFrostBubble(emission, Direction, Layer);
        }
        if (Charged ? charge.ReflectionRequested : normal.ReflectionRequested)
            Engine.EmitX3WeaponImpact(Charged ? charge.ReflectionOrigin : normal.ReflectionOrigin, Layer);
        if (Charged && charge.FragmentImage is byte selector)
            Engine.EmitFrostFragments(charge.Origin, Direction, Layer, selector);
        else if (!Charged && normal.DebrisRequested)
            Engine.EmitFrostFragments(normal.Origin, Direction, Layer, 4);
        if ((Charged ? charge.SoundRequested : normal.SoundRequested) is byte cue)
            Engine.PlayNativeSound(OriginalGame.X3, cue, "Frost Shield", GetType().FullName);
        Sync();
        if (Charged && charge.TrailRequested) Engine.EmitFrostTrail(this);
        if (!(Charged ? charge.Alive : normal.Alive)) Kill();
    }

    private void Intercept(X3ChargedFrostShieldControl.Input input)
    {
        // $04:CC0E walks $1318..$1517 in slot order. Native dispatchers
        // expose that order via ControllerPriority. Keep ties in creation order.
        Span<int> shots = stackalloc int[8];
        int count = 0;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, MarkedToRemove: false } shot || shot is not IEnemyProjectile)
                continue;
            int at = count;
            while (at > 0 && Engine.Entities[shots[at - 1]].ControllerPriority > shot.ControllerPriority)
            {
                if (at < shots.Length) shots[at] = shots[at - 1];
                at--;
            }
            if (at == shots.Length) continue;
            shots[at] = shot.Index;
            if (count < shots.Length) count++;
        }

        Span<X3ChargedFrostShieldControl.ProjectileSlot> slots = stackalloc X3ChargedFrostShieldControl.ProjectileSlot[count];
        for (int i = 0; i < count; i++)
        {
            var shot = (Enemy)Engine.Entities[shots[i]];
            var bounds = shot.Hitbox;
            // +28 is independent of HitResponse, which governs incoming weapon damage.
            var projectile = (IEnemyProjectile)shot;
            byte response = projectile.ShieldResponse ?? (byte)System.Math.Clamp(shot.ContactDamage.Floor(), 0, 255);
            slots[i] = new(bounds.Width > 0 && bounds.Height > 0 ? bounds : null, response,
                projectile.ExcludeFromShieldScan);
        }
        charge.Step(input, Resolve, slots);
        if (charge.InterceptedSlot >= 0)
        {
            var intercepted = Engine.Entities[shots[charge.InterceptedSlot]];
            ((IEnemyProjectile)intercepted).OnShieldIntercepted();
            intercepted.Kill();
        }
    }

    private void Sync()
    {
        if (Charged) PublishWeaponRecord(charge.SlotHitbox, unchecked((byte)charge.Timer));
        else PublishWeaponRecord(normal.HitboxAddress, normal.SlotCounter);
        WeaponSlots?.Pool.WriteRetainedByte(Index, 0x30, Charged ? charge.ReceiverLock : normal.Snapshot.Disabled);
        Origin = Charged ? charge.Origin : normal.Origin;
        Velocity = Charged ? charge.Velocity : normal.Velocity;
        if (Charged) Direction = charge.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Charged ? charge.Visible : normal.Visible;
        Damage = (Charged ? charge.CanDamage : normal.CanDamage) ? BaseDamage : 0;
        SetCurrentAnimationByName("Original", Charged ? charge.Image : normal.Image);
        Animating = false;
    }

    // The controllers already mirror their offsets. Entity applies facing
    // once more, so return local geometry in the default direction.
    private Box LocalBox(Box box) => Direction == DefaultDirection ? box : box.Mirror(Vector.NULL_VECTOR);
    protected override Box GetHitbox() => LocalBox(Charged ? charge.Hitbox : normal.Hitbox);
    protected override Box GetCollisionBox() => Charged ? GetHitbox() : LocalBox(normal.TerrainBox);
    public override bool CanHit(Enemy enemy) => Damage > 0 &&
        // The rotor's own $04:EBB0 receiver runs before the owner reads
        // its mode. Other shots are still handled by the late slot scan.
        (!(Charged && !Detached && charge.Phase == 4 && enemy is IEnemyProjectile) ||
            enemy is INativeProjectileContact { ProjectileGame: OriginalGame.X3, NativeProjectileId: 3 }
                and IX3WeaponTarget { ActiveForTargeting: true }) &&
        X3BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (Charged)
        {
            charge.Contact(!enemy.Invincible && damage >= enemy.Health,
                X3BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin));
            if (!charge.CanDamage) Damage = 0;
            return;
        }

        // NotifyHit precedes HP subtraction. $04:D781 records both
        // integer contact coordinates before the next weapon dispatch.
        normal.Contact(!enemy.Invincible && damage >= enemy.Health,
            X3BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin));
        if (!normal.CanDamage) Damage = 0;
    }
    public override void Reflect()
    {
        if (Charged) charge.Reflect(Origin); else normal.Reflect(Origin);
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void DoPhysics()
    {
        if (Charged && charge.HoldArmRequested && charge.Routine != 10 && PlayerOwner != null && sampledPlayerOrigin is Vector sampled)
        {
            var integrated = PlayerOwner.ArmAttachmentOrigin;
            charge.TranslateAttachment(integrated.RoundToFloor() - sampled.RoundToFloor());
            sampledPlayerOrigin = null;
            Origin = charge.Origin;
        }
    }
}
