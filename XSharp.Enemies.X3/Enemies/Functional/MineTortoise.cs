using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum MineTortoiseMode
{
    Decide, Drift, Chase, Return, Turn, Release, Rise, Float
}

/// <summary>X3 $07:CB66. A swimmer that sheds its shell to become a floating mine.</summary>
public sealed class MineTortoise : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MineTortoise),
        new(EnemyMotion.Swim, Health: 9, Damage: 2, Speed: 2, Range: 96), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public MineTortoiseMode Mode => mode;

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => false;

    private enum Exit { None, Offscreen, Defeated, Effects }
    private Exit exit;
    private Vector home;
    private MineTortoiseMode mode, afterTurn;
    private int age, strideAge, remaining, bubbles, angle;
    private short vx, vy;
    private sbyte dragX, dragY;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<MineTortoiseBubble>();
        Engine.CallPrecacheAction<MineTortoiseFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = strideAge = remaining = bubbles = angle = 0;
        vx = vy = dragX = dragY = 0;
        mode = afterTurn = MineTortoiseMode.Decide;
        home = Origin;
        Direction = Direction.LEFT;
        Velocity = Vector.NULL_VECTOR;
        exit = Exit.None;
        Visible = CheckTouchingEntities = true;
        HitResponse = HitResponse.ACCEPT;
        Invincible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Pose(0);
    }

    // The body translates only on its script's motion flags ($07:CC93/CCAF).
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    private void Pose(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void UpdateController()
    {
        // $07:D000. Only lethal exits roll an item and submit debris.
        // Keep the slot for the effects tick, then release it on the next pass.
        switch (exit)
        {
            case Exit.Offscreen:
                RetireForProximity();
                return;
            case Exit.Defeated:
                exit = Exit.Effects;
                Visible = false;
                X3WeaponDrops.Roll(Engine, Origin, 2);
                ExplodeShell();
                MineTortoiseFragment.Emit(this);
                return;
            case Exit.Effects:
                Break();
                return;
        }
        age++;
        Velocity = Vector.NULL_VECTOR;
        switch (mode)
        {
            case MineTortoiseMode.Decide:
                Decide();
                break;
            case MineTortoiseMode.Drift:
                Drift();
                break;
            case MineTortoiseMode.Turn:
                Turn();
                break;
            case MineTortoiseMode.Chase:
            case MineTortoiseMode.Return:
                Swim();
                break;
            default:
                UpdateMine();
                if (exit != Exit.None) return;
                break;
        }

        // $07:CD17 and $07:CE0E submit both forms, but only the swimmer
        // runs the wider camera retirement test. Contact precedes weapons.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!MineActive && KillOnOffscreen && !X3ProjectileSlots.InDrawWindow(Origin, 64))
        {
            QueueExit(Exit.Offscreen);
            return;
        }
        if (!Visible || IgnoreShots) return;
        X3EnemyContact.CheckPlayer(this, Hitbox);
        if (OwnsWeaponCollisionPass) CheckOriginalWeapons(stopAfterContact: true);
    }

    // $07:CBD2..CC5F and $07:CEC7. The native window includes both edges
    // independently on each axis. Home takes precedence over a nearby target.
    private void Decide()
    {
        if (!Within(Origin.X, home.X, 96) || !Within(Origin.Y, home.Y, 96))
        {
            remaining = 8;
            Aim(home, MineTortoiseMode.Return);
        }
        else if (Engine.Player is { } player && Within(Origin.X, player.Origin.X, 96) &&
                 Within(Origin.Y, player.Origin.Y, 96))
            Aim(player.Origin, MineTortoiseMode.Chase);
        else
        {
            mode = MineTortoiseMode.Drift;
            remaining = 90;
            Pose(0);
            Drift();
        }
        if (mode == MineTortoiseMode.Turn)
            Sink();
    }

    private static bool Within(FixedSingle current, FixedSingle target, int radius)
    {
        int distance = unchecked((short) (target.Floor() - current.Floor()));
        return distance >= -radius && distance <= radius;
    }

    // $04:D308/$04:D323 choose an octant and one of five ratio buckets.
    // The quarter wave below is $06:E18E, in native 8.8 units.
    private static short Component(int index)
    {
        ReadOnlySpan<short> quarter = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int offset = index & 15;
        short magnitude = quarter[offset > 8 ? 16 - offset : offset];
        return (short) ((index & 16) == 0 ? magnitude : -magnitude);
    }

    private static byte AngleAt(int index)
    {
        ReadOnlySpan<byte> octants = [0, 8, 16, 8, 0, 24, 16, 24];
        int sector = index >> 3;
        int step = index & 7;
        return (byte) ((octants[sector] + (sector is 1 or 2 or 4 or 7 ? -step : step)) & 31);
    }

    private void Aim(Vector target, MineTortoiseMode next)
    {
        angle = NativeAim32.Select((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            (ushort) target.X.Floor(), (ushort) target.Y.Floor(), AngleAt);
        vx = Component(angle);
        vy = Component(angle + 8);
        bool right = angle < 16;
        dragX = (sbyte) ((angle & 15) < 2 ? 0 : right ? 12 : -12);
        dragY = (sbyte) (vy < 0 ? -12 : 12);
        bubbles = 2;
        strideAge = 0;
        if ((Direction == Direction.RIGHT) == right)
        {
            mode = next;
            Pose(0);
        }
        else
        {
            afterTurn = next;
            mode = MineTortoiseMode.Turn;
            Pose(6);
        }
    }

    // $07:CC60. The decision update is already the first drift tick.
    private void Drift()
    {
        Sink();
        switch (--remaining)
        {
            case 82: EmitBubble(10, 13); break;
            case 60: EmitBubble(-16, 9); break;
            case 30: EmitBubble(-3, 13); break;
            case 0: mode = MineTortoiseMode.Decide; break;
        }
    }

    private void Sink()
    {
        Velocity = (0, FixedSingle.FromSubpixels(0x20));
        Origin += Velocity;
    }

    // $3F:9BD9 selector 2. Four six-tick poses sink, the terminal
    // flag selects the next stroke immediately without a fifth descent.
    private void Turn()
    {
        if (++strideAge == 24)
        {
            Direction = Direction == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
            mode = afterTurn;
            strideAge = 0;
            Pose(0);
            return;
        }
        Pose(6 + strideAge / 6);
        Sink();
    }

    private void Swim()
    {
        int frame = ++strideAge / 6;
        Pose(frame);
        if (frame == 0)
            return;
        if (frame == 5)
        {
            if (mode == MineTortoiseMode.Chase || --remaining == 0 || Within(Origin.X, home.X, 16))
                mode = MineTortoiseMode.Decide;
            else
                Aim(home, MineTortoiseMode.Return);
            return;
        }
        vx -= dragX;
        vy -= dragY;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        Origin += Velocity;
        if (bubbles > 0 && (Engine.FrameCounter & 1) == 0)
        {
            bubbles--;
            EmitBubble(-3, 13, true);
        }
    }

    private bool MineActive => mode is MineTortoiseMode.Release or MineTortoiseMode.Rise or MineTortoiseMode.Float;

    protected override Box GetHitbox()
    {
        return mode is MineTortoiseMode.Rise or MineTortoiseMode.Float
            ? new Box(-12, -15, 24, 24) : new Box(-17, -17, 34, 34);
    }

    protected override Box GetCollisionBox() => GetHitbox();

    private CollisionData Terrain(int dx, int dy)
    {
        var layout = Engine.World.ForegroundLayout;
        var probe = Origin.RoundToFloor() + (dx, dy) + Consts.WORLD_OFFSET;
        if (probe.X < 0 || probe.Y < 0 || probe.X >= layout.Width || probe.Y >= layout.Height)
            return CollisionData.NONE;
        return layout.GetMapFrom(probe)?.CollisionData ?? CollisionData.NONE;
    }

    private int MineReaction(Sprite attacker, FixedSingle damage) =>
        MineActive && damage > 0 && attacker is INativeWeaponAttack
        { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: var column }
        && column < X3EnemyDamageData.Receiver0E.Length ? X3EnemyDamageData.Receiver0E[column] : -1;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (!MineActive && X3EnemyDamage.TryReceiver03(attacker, damage, out var value)) return value;
        return MineReaction(attacker, damage) switch
        {
            -1 => base.GetWeaponDamage(attacker, damage),
            0x80 => 0,
            var amount => amount
        };
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots) return false;
        int reaction = MineReaction(attacker, damage);
        if (reaction is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (reaction == 0x80 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        damage = 0;
        return false;
    }

    private void QueueExit(Exit reason)
    {
        exit = reason;
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
    }

    // $07:CD27..CD75. A lethal hit checks the two upper corners before
    // replacing the swimmer in its existing slot. Forced removal still works.
    protected override bool OnBreak()
    {
        if (exit == Exit.Effects || Health != 0) return base.OnBreak();
        if (MineActive || (byte) Terrain(17, -17) >= 0x33 || (byte) Terrain(-17, -17) >= 0x33)
        {
            QueueExit(Exit.Defeated);
            return false;
        }
        HitResponse = HitResponse.IGNORE;
        Health = 16;
        ContactDamage = 0;
        Invincible = true;
        mode = MineTortoiseMode.Release;
        remaining = 30;
        Pose(11);
        return false;
    }

    protected override void OnExplode()
    {
        if (exit != Exit.Effects) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (exit != Exit.Effects) base.DropItems();
    }

    private void ExplodeShell()
    {
        Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
        // The shared helper already requested $23. Both $07:CD82 and
        // $07:CFFB explicitly request a second copy.
        PlayNativeSound(0x23, "Mine Tortoise explosion", deduplicate: false);
    }

    private void UpdateMine()
    {
        switch (mode)
        {
            case MineTortoiseMode.Release:
                ExplodeShell();
                mode = MineTortoiseMode.Rise;
                strideAge = 0;
                vx = vy = 0;
                break;
            case MineTortoiseMode.Rise:
                Pose(11 + (++strideAge / 6) % 6);
                vy += 16;
                Velocity = (0, FixedSingle.FromSubpixels(-vy));
                var hit = X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, Origin, Origin + Velocity,
                    GetCollisionBox(), 0, risingOnEqualY: true);
                Origin = hit.Position;
                if (hit.Flags != 0)
                {
                    QueueExit(Exit.Defeated);
                    return;
                }
                if (BelowSurface())
                {
                    // $07:CD99 integrates before limiting the stored speed.
                    if (vy > 256)
                    {
                        vy = 256;
                        Velocity = (0, -1);
                    }
                }
                else
                {
                    mode = MineTortoiseMode.Float;
                    strideAge = 0;
                    Pose(17);
                }
                break;
            case MineTortoiseMode.Float:
                // $06:C0ED. Increment the bob counter before choosing its quarter.
                strideAge++;
                int phase = (strideAge >> 5) & 3;
                vy = (short) (phase switch { 1 => -32, 3 => 32, _ => 0 });
                Velocity = (0, FixedSingle.FromSubpixels(-vy));
                Origin += Velocity;
                Pose(17 + (strideAge / 6) % 6);
                break;
        }

        if (remaining > 0)
            remaining--;
        else
        {
            HitResponse = HitResponse.ACCEPT;
            ContactDamage = Definition.Profile.Damage;
            Invincible = false;
        }
    }

    private bool BelowSurface()
    {
        int? surface = X3ChargedFrostShieldControl.WaterSurface(Engine.CurrentStage, Engine.Camera.Left.Floor(),
            Engine.CurrentGame == OriginalGame.X3);
        return surface.HasValue ? Origin.Y.Floor() + 4 >= surface.Value :
            Terrain(0, 4) is CollisionData.WATER or CollisionData.WATER_SURFACE;
    }

    // $07:CF4E..CFEA uses effect pool $1818, never the enemy shot pool.
    private void EmitBubble(int dx, int dy, bool wake = false)
    {
        Vector origin = Origin.RoundToFloor() + (Direction == Direction.LEFT ? dx : -dx, dy);
        int x = wake ? Component(angle + 16) : 0;
        int y = wake ? Component(angle + 24) : 512;
        MineTortoiseBubble.Emit(origin, x, y, wake ? -dragX : 0, wake, Layer);
    }
}

public sealed class MineTortoiseFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:CF04 issues selectors 5, 5, 6, 6 directly, without random flips.
    internal static void Emit(MineTortoise body) => EmitPieces<MineTortoiseFragment>(body, [23, 23, 24, 24]);
}

/// <summary>Non-damaging X3 effect $0C. Uses the existing Frost bubble sheet.</summary>
public sealed class MineTortoiseBubble : SpriteEffect
{
    private SnesObjectSlot slot;
    private int vx, vy, drag, lift;
    private long initializedFrame;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X3FrostBubble>();
    }

    internal static void Emit(Vector origin, int speedX, int speedY, int dragX, bool wake, int layer)
    {
        // Reject dry locations before spending an effect slot. The native
        // dispatcher checks the water map after the first integration.
        var first = origin + new Vector(FixedSingle.FromSubpixels(speedX - dragX),
            FixedSingle.FromSubpixels(-speedY - (wake ? 16 : 0)));
        if (!InWater(first) || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool : null;
        if (pool is { HasFree: false })
            return;
        MineTortoiseBubble bubble = Engine.Entities.Create<MineTortoiseBubble>();
        if (pool != null && !pool.TryAllocate(bubble.Index, out bubble.slot))
            throw new InvalidOperationException("Mine Tortoise bubble allocation changed.");
        bubble.Origin = bubble.slot.ApplyFractions(origin);
        bubble.Layer = layer;
        bubble.vx = speedX;
        bubble.vy = speedY;
        bubble.drag = dragX;
        bubble.lift = wake ? 16 : 0;
        bubble.Spawn();
    }

    private static bool InWater(Vector origin)
    {
        var layout = Engine.World.ForegroundLayout;
        var probe = origin.RoundToFloor() + (0, -3) + Consts.WORLD_OFFSET;
        return probe.X >= 0 && probe.Y >= 0 && probe.X < layout.Width && probe.Y < layout.Height &&
            layout.GetMapFrom(probe)?.CollisionData is CollisionData.WATER or CollisionData.WATER_SURFACE;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X3 Frost Bubble";
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Advance();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
            Advance();
    }

    // $01:F696 integrates before applying the velocity limits.
    private void Advance()
    {
        vx -= drag;
        vy += lift;
        Origin += new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        if (vy >= 512)
        {
            lift = 0;
            if (vy >= 768) vy = 512;
        }
        if ((vx & 0xFFF0) == 0)
            vx = drag = 0;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        var camera = Engine.Camera;
        if (!InWater(Origin) || Origin.X < camera.Left - 32 || Origin.X >= camera.Right + 32 ||
            Origin.Y < camera.Top - 32 || Origin.Y >= camera.Bottom + 32)
            Kill();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnDeath()
    {
        if (slot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        slot = default;
        base.OnDeath();
    }
}
