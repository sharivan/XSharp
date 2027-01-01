using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 event 1B. A sentry or surface patrol deploys a single linked tip.</summary>
public sealed class BarWaying : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BarWaying),
        new(EnemyMotion.Extend, Health: 21, Damage: 2, Speed: 1, Range: 112, Period: 16), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            UsesNativePlacement = true,
            Sentry = (source & 15) == 2,
            UnsupportedPlacement = (source & 15) is not (0 or 2),
            CeilingMounted = (source & 128) != 0,
            StartsRight = (source & 64) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => UnsupportedPlacement;
    public override int ControllerAge => motion?.Age ?? base.ControllerAge;
    public bool UnsupportedPlacement { get; set; }
    public bool Sentry { get; set; }
    public bool CeilingMounted { get; set; }
    public bool StartsRight { get; set; }
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool UsesNativePlacement { get; set; }

    public override bool OwnsWeaponCollisionPass => UsesNativePlacement && !UnsupportedPlacement;
    public override bool ReflectCrystalHunter => true;

    [XSharp.Serialization.NamedSnapshotOnly] private byte remaining;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal bool Dying { get; private set; }
    private BarWayingMotion motion;
    private EntityReference<BarWayingExtension>? tip;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<BarWayingExtension>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Dying = false;
        remaining = 0;
        tip = null;
        motion = null!;
        if (UnsupportedPlacement)
            return;
        motion = new(Origin, Sentry, CeilingMounted);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!UnsupportedPlacement)
            Sync();
    }

    protected override void UpdateController()
    {
        if (Dying)
        {
            // $04:96FE. Only an undeployed body supplies the bursts.
            if (--remaining == 0)
                Break();
            else
                Flash(this, tip is null, 0, 8, 16);
            return;
        }
        motion.Advance(Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor() + 256,
            Engine.RNG.NextValue, SolidAt, Extend);
        if (tip?.Target?.Motion is { Linked: true } && motion.Link())
        {
            // $04:96EB transfers contact to the tip and adds six HP once.
            ContactDamage = 0;
            Health += 6;
        }
        Sync();
        // $04:9549 scans the body after the deployment action selected
        // the current descriptor. The separate tip only tests the player.
        if (OwnsWeaponCollisionPass) X2RoomEnemy.FirstX2Weapon(this)?.Hit(this);
    }

    protected override bool OnBreak()
    {
        if (!OwnsWeaponCollisionPass || Health != 0) return base.OnBreak();
        if (Dying) return remaining == 0;
        // $04:9561 can still retire the source on the lethal visit.
        if (Engine.Player is { } player && System.Math.Abs(player.Origin.X.Floor() - Origin.X.Floor()) >= 384)
        {
            Kill();
            return false;
        }
        Dying = true;
        remaining = 60;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
        KillOnOffscreen = false;
        return false;
    }

    internal static void Flash(Sprite source, bool emit, int offset, int horizontal, int vertical)
    {
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        byte clock = dispatcher.CurrentLogicCounter;
        source.Visible = (clock & 1) == 0;
        if (!emit || (clock & 7) != 0) return;
        // $08:E10B consumes the sound draw first, even with no free slots.
        if ((clock & 15) == 0)
            Engine.PlayNativeSound(OriginalGame.X2, (byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26),
                "Bar Waying destruction", source.GetType().FullName);
        int x = Engine.RNG.NextValue() & horizontal;
        int y = offset + (Engine.RNG.NextValue() & vertical);
        dispatcher.SpawnSilentExplosion(source.PixelOrigin + (x, y));
    }

    protected override void OnExplode()
    {
        if (!Dying) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (!Dying) base.DropItems();
        else if ((Engine.RNG.NextValue() & 255) == 255) // $06:B0DE, row nine
            Item.DropX2Health(Engine, PixelOrigin, large: false);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $04:94E4 selects row three ($06:F4C8).
        if (damage > 0 && attacker is INativeWeaponAttack
            { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true, NativeWeaponIndex: < 38 } weapon)
            return RideroidG.WeaponDamage(weapon.NativeWeaponIndex, false) ?? 0;
        return base.GetWeaponDamage(attacker, damage);
    }

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = CeilingMounted;
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    private bool Extend()
    {
        var slots = UsesNativePlacement && Engine.UseOriginalObjectSlots ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if (slots is { HasFreeEnemySlot: false } || !Engine.Entities.TryCreate<BarWayingExtension>(out var link))
            return false;
        var child = link.Target;
        SnesObjectSlot slot = default;
        if (slots != null && !slots.AllocateLinkedEnemy(child, out slot))
            throw new InvalidOperationException("The checked Bar Waying tip slot became unavailable.");
        child.Initialize(this, slot);
        tip = link;
        child.Spawn();
        return true;
    }

    internal static bool SolidAt(Vector point)
    {
        var tile = Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET);
        return tile != null && tile.CollisionData.IsSolidBlock();
    }

    protected override Box GetHitbox()
    {
        if (tip?.Target?.Motion is not { } extension)
            return new(-9, -16, 18, 32);
        // $06:C541. Sprite flips the local rectangle for ceiling placement.
        int height = extension.Extension switch { < 28 => 32, < 60 => 64, _ => 96 };
        return new(-12, 16 - height, 24, height);
    }

    protected override void OnDeath()
    {
        if (tip?.Target is { MarkedToRemove: false, Destroying: false } child)
            child.Kill();
        tip = null;
        base.OnDeath();
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}

/// <summary>Internal deployment only. A placed event cannot initialize an unattached tip.</summary>
internal sealed class BarWayingExtension : ContentEnemy
{
    public override EnemyDefinition Definition => BarWaying.Data;
    public override bool UsesGenericController => false;
    [XSharp.Serialization.NamedSnapshotOnly] private byte remaining;
    internal bool Destroying => remaining != 0;
    private EntityReference<BarWaying> body;
    internal BarWayingTipMotion Motion { get; private set; }

    [Precache]
    internal static void Precache() { } // Shares the body sheet.

    [XSharp.Serialization.NamedSnapshotOnly] private ushort slotAddress;
    public override int ControllerPriority => slotAddress == 0 ? 0 : 100 + (slotAddress - 0xD18) / 64;
    public override bool OwnsWeaponCollisionPass => true;

    // $00:D3D7 packs the body (queue $0800, selector six) before the
    // extension ($00:D3EE, queue $0840). Draw the shaft behind the cap.
    protected override int GetSpawnPriority(IReadOnlyList<Sprite> sprites)
    {
        if (body?.Target is { } parent)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] == parent) return i;
        return base.GetSpawnPriority(sprites);
    }

    internal void Initialize(BarWaying parent, SnesObjectSlot slot)
    {
        body = Engine.Entities.GetReferenceTo(parent);
        slotAddress = slot.Address;
        var anchor = slotAddress == 0 ? parent.Origin : slot.ApplyFractions(parent.PixelOrigin);
        Motion = new(anchor, parent.CeilingMounted, parent.UsesNativePlacement);
        Origin = Motion.Origin;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void UpdateController()
    {
        if (Destroying)
        {
            // $04:9832. The locked tip owns its own timer and keeps its
            // last anchor even if the earlier body slot retires first.
            int half = Motion.Extension / 2;
            if (--remaining == 0) Kill();
            else BarWaying.Flash(this, true, UpsideDown ? 48 - half : half - 48, 9, half + 16);
            return;
        }
        if (body.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        if (Motion.Linked && body.Target.Dying)
        {
            remaining = 60;
            CollisionData = CollisionData.NONE;
            ContactDamage = 0;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        Motion.Advance(BarWaying.SolidAt);
        if (Motion.Linked)
        {
            ContactDamage = 2;
            CollisionData = CollisionData.SOLID;
        }
        Sync();
    }

    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        if (body.Target is { } owner)
        {
            Direction = owner.Direction;
            UpsideDown = owner.CeilingMounted;
        }
        SetCurrentAnimationByName("Original", Motion.Frame);
        Animating = false;
    }

    protected override void OnDeath()
    {
        if (slotAddress != 0)
        {
            slotAddress = 0;
            X2EnemyFactories.EnsureDispatcher(Engine).ReleaseEnemySlot(this);
        }
        base.OnDeath();
    }

    internal Box PlayerDamageBox => PixelOrigin + new Box(-4, UpsideDown ? -48 : -64, 8, 112);

    protected override void OnContactDamage(Player player)
    {
        // $04:97DC first checks the narrow $C59D/$C5A2 descriptor, then
        // restores the broad $C589/$C593 shape for player blocking.
        if (Motion.Linked && player.IntersectsHitbox(PlayerDamageBox))
            base.OnContactDamage(player);
    }

    protected override Box GetHitbox() => UpsideDown ? new(-12, -64, 24, 112) : new(-12, -63, 24, 110);
    protected override Box GetCollisionBox() => GetHitbox();
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}
