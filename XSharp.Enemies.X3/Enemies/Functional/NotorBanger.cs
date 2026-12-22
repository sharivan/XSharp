using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:879F..8AA2: three-shot cannon sequence, near/far launch
/// variants and optional jump/recovery sequence.</summary>
public sealed class NotorBanger : OriginalAnimatedEnemy, IX3LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX3LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(NotorBanger),
        new(EnemyMotion.Hop, EnemyAttack.Lob, Health: 9, Damage: 2), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            JumpsAfterVolley = (source & 1) != 0,
            WaitOffscreenInSameObjectSet = (source & 0x80) != 0
        }
    };

    public bool JumpsAfterVolley
    {
        get => GetConfigurationValue(nameof(JumpsAfterVolley), false);
        set => SetConfigurationValue(nameof(JumpsAfterVolley), value);
    }

    public bool WaitOffscreenInSameObjectSet
    {
        get => GetConfigurationValue(nameof(WaitOffscreenInSameObjectSet), false);
        set => SetConfigurationValue(nameof(WaitOffscreenInSameObjectSet), value);
    }

    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<NotorBangerShot>();
        Engine.CallPrecacheAction<NotorBangerFragment>();
        Engine.CallPrecacheAction<X3MovementTrail>();
    }

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;
    private enum Exit { None, Offscreen, Defeated, Effects }
    private Exit exit;
    private byte dropRow;
    private int spawnObjectSet;
    private bool supported, waitingOffscreen;
    public override bool Landed => supported && !NoClip;
    private byte mode, jumpPhase, timer, shots, distanceKind, muzzleIndex;
    private bool fired;
    private short vx, vy;
    protected override void InitializeOriginalControl()
    {
        mode = jumpPhase = distanceKind = shots = muzzleIndex = 0;
        spawnObjectSet = Engine.ObjectTile;
        supported = waitingOffscreen = false;
        exit = Exit.None;
        dropRow = 2;
        timer = 30;
        fired = false;
        vx = vy = 0;
        FaceAndMeasurePlayer();
        SetOriginalAnimation(0);
    }
    // $02:E13F faces right for a tie. Both targeting helpers use integer position words.
    private short? FaceAndMeasurePlayer()
    {
        if (Engine.Player is not { } player)
            return null;
        short dx = unchecked((short) (player.Origin.X.Floor() - Origin.X.Floor()));
        Direction = dx < 0 ? Direction.LEFT : Direction.RIGHT;
        return dx;
    }

    protected override void ThinkOriginalControl()
    {
        // $07:8802 submits the old position before action, weapon and player checks.
        switch (exit)
        {
            case Exit.Offscreen:
                RetireForProximity();
                return;
            case Exit.Defeated:
                exit = Exit.Effects;
                Visible = false;
                X3WeaponDrops.Roll(Engine, Origin, dropRow);
                NotorBangerFragment.Emit(this);
                Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
                return;
            case Exit.Effects:
                Break();
                return;
        }
        if (SpawnOnCameraColumn && FrameCounter == 0)
        {
            Visible = false;
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen)
        {
            // $07:882E suspends bit-7 placements while $1F18 matches the
            // object graphics set captured at spawn. No timers advance.
            if (!waitingOffscreen)
            {
                waitingOffscreen = CheckTouchingEntities;
                CheckTouchingEntities = false;
            }
            if (!WaitOffscreenInSameObjectSet || spawnObjectSet != Engine.ObjectTile)
                exit = Exit.Offscreen;
            return;
        }
        if (waitingOffscreen)
        {
            CheckTouchingEntities = true;
            waitingOffscreen = false;
        }

        switch (mode)
        {
            case 0:
                short? dx = FaceAndMeasurePlayer();
                if (--timer == 0)
                {
                    // $07:8861 calls $02:DA99 with radius 64. Only the left edge is inclusive.
                    distanceKind = dx is >= -64 and < 64 ? (byte) 1 : (byte) 0;
                    mode = 2;
                    SetOriginalAnimation(distanceKind + 1);
                }
                HoldGround();
                break;
            case 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    mode = 4;
                    shots = 3;
                    fired = false;
                    SetOriginalAnimation(distanceKind + 8);
                }
                HoldGround();
                break;
            case 4:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    if (shots == 0)
                    {
                        mode = 6;
                        fired = false;
                        SetOriginalAnimation(distanceKind + 3);
                    }
                    else if (fired)
                    {
                        fired = false;
                        shots--;
                    }
                }
                else if ((OriginalAnimation.Flags & 64) != 0 && !fired)
                {
                    fired = true;
                    FireNativeShot();
                    break; // $07:88A8 returns through the launch helper, bypassing $07:89D4.
                }
                HoldGround();
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    if (JumpsAfterVolley)
                    {
                        mode = 8;
                        jumpPhase = 0;
                    }
                    else
                        ResetIdle(90);
                }
                HoldGround();
                break;
            case 8:
                Jump();
                break;
        }
        if (Visible && OwnsWeaponCollisionPass) CheckOriginalWeapons();
        if (exit != Exit.None || MarkedToRemove) return;
        if (Visible) X3EnemyContact.CheckPlayer(this, Hitbox);
        AdvanceOriginalAnimation();
    }

    // Event 08 loads receiver 03 from $06:E2B5 through $02:E15C.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver03(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        if (Health > 0 || damage <= 0) return;
        exit = Exit.Defeated;
        CheckTouchingEntities = false;
        dropRow = X3WeaponDrops.SelectRow(attacker, 2);
    }

    protected override bool OnBreak() => exit != Exit.Defeated && base.OnBreak();

    protected override void OnExplode()
    {
        if (exit != Exit.Effects) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (exit != Exit.Effects) base.DropItems();
    }

    // $06:BCDD has a second box for terrain. Its eight-pixel inset keeps
    // the side samples clear of the floor and ceiling on approach.
    protected override Box GetCollisionBox() => Shape(Definition, 0x06BCE2);

    private byte ProbeTerrain(Vector delta)
    {
        var box = GetCollisionBox();
        int inset = Definition.Art.OriginalAnimation.Read(0x06BCE6, true);
        var result = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, Origin, Origin + delta,
            box, inset, risingOnEqualY: delta.Y < 0);
        byte flags = result.Flags;
        if ((flags & 3) != 0)
        {
            // $04:C0F7 runs the vertical probe even after correcting X.
            result = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout,
                new Vector(result.Position.X, Origin.Y), result.Position, box, inset, risingOnEqualY: delta.Y < 0);
            flags |= result.Flags;
        }
        Origin = result.Position;
        supported = (flags & 4) != 0;
        return flags;
    }

    private void HoldGround()
    {
        // $07:89D4 probes at rest. Losing support changes state without
        // applying gravity until the next update.
        ProbeTerrain(Vector.NULL_VECTOR);
        if (!supported)
        {
            vx = 0;
            vy = 0;
            mode = 8;
            jumpPhase = 4;
            SetOriginalAnimation(6);
        }
    }
    private void Jump()
    {
        switch (jumpPhase)
        {
            case 0:
                FaceAndMeasurePlayer();
                vx = (short) (Direction.GetHorizontalSignal() * 0x200);
                vy = 0x400;
                supported = false;
                Velocity = (FixedSingle.FromSubpixels(vx), -4);
                jumpPhase = 2;
                SetOriginalAnimation(5);
                return;
            case 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    jumpPhase = 4;
                    SetOriginalAnimation(6);
                    return;
                }
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                    ResetIdle(30);
                return;
        }
        vy -= 0x40;
        byte flags = ProbeTerrain((FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy)));
        if (supported)
        {
            vx = vy = 0;
            jumpPhase = 6;
            SetOriginalAnimation(7);
        }
        else if ((flags & 8) != 0)
            vy = 0;
        else if ((flags & 3) != 0)
            vx = 0;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    }
    private void ResetIdle(byte delay)
    {
        mode = 0;
        timer = delay;
        SetOriginalAnimation(0);
    }
    private void FireNativeShot()
    {
        PlayNativeSound(0x58, "Notor Banger shot", deduplicate: false); // $0788A1.
        var data = Definition.Art.OriginalAnimation;
        int index = ((Direction == Direction.RIGHT ? 2 : 0) + distanceKind) * 4;
        // $07:8A3D writes +39 only after the independent smoke allocation.
        // $07:89F9 still attempts the cannon shot when the effect pool is full.
        if (X3MovementTrail.Emit(this, (short) data.Read(0x06BCE7 + index, false),
            (short) data.Read(0x06BCE9 + index, false), stationary: true))
            muzzleIndex = (byte) index;
        if (Engine.UseOriginalObjectSlots) index = muzzleIndex;
        var muzzle = Origin + ((short) data.Read(0x06BCE7 + index, false), (short) data.Read(0x06BCE9 + index, false));
        if (!X3ProjectileSlots.TryCreate(muzzle, out NotorBangerShot shot)) return;
        shot.LaunchX = (short) data.Read(0x06D13D + index, false);
        shot.LaunchY = (short) data.Read(0x06D13F + index, false);
        shot.Facing = Direction;
        shot.Spawn();
    }
    protected override Box GetHitbox()
    {
        return Shape(Definition, 0x06BCDD);
    }

    internal static Box Shape(EnemyDefinition definition, int pointer)
    {
        var data = definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}

// $07:898A requests selectors 0C..0F directly. Assembly 04 maps them to frames 13..16.
public sealed class NotorBangerFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void Emit(NotorBanger body) => EmitPieces<NotorBangerFragment>(body, [13, 14, 15, 16]);
}

/// <summary>Native enemy-projectile 02 ($04:EA85..EB25), using the four original launch vectors.</summary>
internal sealed class NotorBangerShot : OriginalAnimatedEnemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 2;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public NotorBangerShot()
    {
    }
    public override EnemyDefinition Definition => NotorBanger.Data;
    public short LaunchX
    {
        get; set;
    }
    public short LaunchY
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    private short vy;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private bool retiring, pendingExplosion, submitted;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void InitializeOriginalControl()
    {
        Health = 1;
        ContactDamage = 2;
        vy = LaunchY;
        retiring = pendingExplosion = submitted = false;
        if (CameraEventSlotAddress != 0)
            Velocity = (FixedSingle.FromSubpixels(LaunchX), FixedSingle.FromSubpixels(-LaunchY));
        KillOnOffscreen = false;
        Direction = Facing;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(11);
    }
    protected override void ThinkOriginalControl()
    {
        // $04:EAE6 tests the projectile origin before gravity. An out-of-range
        // projectile takes the silent $04:EB17 -> $02:D933 path on the next tick.
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (pendingExplosion)
        {
            // $04:EB17 queues the blast on the first death pass and frees on the second.
            Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
            retiring = true;
            return;
        }
        bool native = CameraEventSlotAddress != 0;
        bool inRange = native ? X3ProjectileSlots.InDrawWindow(Origin, 64) : X3WeaponArea.Contains(Origin, Engine.Camera, 64);
        if (!inRange)
        {
            retiring = true;
            Visible = CheckTouchingEntities = false;
            return;
        }
        vy -= 0x40;
        Velocity = (FixedSingle.FromSubpixels(LaunchX), FixedSingle.FromSubpixels(-vy));
        var terrain = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, Origin, Origin + Velocity,
            GetCollisionBox(), 0, risingOnEqualY: vy > 0);
        Origin = terrain.Position;
        if (terrain.Flags != 0)
        {
            Impact();
            return;
        }

        // $04:EAE6 checks +0E from the previous submission in both contact
        // routines. $02:D636 only writes the new draw flag after both passes.
        if (submitted)
        {
            if (OwnsWeaponCollisionPass) CheckOriginalWeapons();
            if (pendingExplosion || MarkedToRemove) return;
            X3EnemyContact.CheckPlayer(this, Hitbox);
            if (pendingExplosion || MarkedToRemove) return;
        }
        submitted = Visible = X3ProjectileSlots.InDrawWindow(Origin);
    }
    protected override Box GetHitbox()
    {
        return NotorBanger.Shape(Definition, 0x06D133);
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle)) Impact();
    }

    protected override bool OnBreak()
    {
        if (CameraEventSlotAddress == 0) return base.OnBreak();
        Impact();
        return false;
    }

    private void Impact()
    {
        if (CameraEventSlotAddress == 0)
        {
            OnExplode();
            Kill();
            return;
        }
        pendingExplosion = true;
        HitResponse = HitResponse.IGNORE;
        Visible = CheckTouchingEntities = false;
    }

    protected override void DropItems() { }
}
