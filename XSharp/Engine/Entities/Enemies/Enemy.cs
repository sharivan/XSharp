using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Enemies;

public enum BombReaction { Damage, Seek, Anchor, Roll }

public enum HitResponse
{
    ACCEPT = 0,
    IGNORE = 1,
    REFLECT = 2
}

public abstract partial class Enemy : Sprite
{
    public virtual BombReaction ParasiticBombReaction => BombReaction.Damage;
    internal EntityReference<X3ParasiticBombWeapon> Parasite;
    // $02:DE63 follows the actor's link. Several actors can point at the
    // same bomb even though its reverse link names only the last one.
    public bool IsParasitized => Parasite?.Target is { Alive: true, MarkedToRemove: false };
    internal void ReleaseParasiticBomb()
    {
        Parasite = null;
        OnParasiticBombReleased();
    }
    protected virtual void OnParasiticBombReleased() => Break();
    internal bool WeaponHoldsActor => IsParasitized || IsCrystallized;

    public bool IsCrystallized => Engine?.IsCrystalHunterCaptive(this) == true;
    /// <summary>Receivers explicitly opt into capture; ordinary damage and
    /// boss-specific reactions remain owned by the receiver.</summary>
    public virtual bool CanBeCrystallized => false;
    /// <summary>Reviewed native receivers with response80 reverse Crystal Hunter
    /// without damage. This is independent of geometric size and other weapons.</summary>
    public virtual bool ReflectCrystalHunter => false;
    /// <summary>Explicit damage-only weakness, reserved for receivers such as X2 Overdrive Ostrich. Ordinary incompatible targets reflect.</summary>
    public virtual bool TakesCrystalHunterDamageWithoutCapture => false;
    internal void BindCrystal(X2CrystalHunterWeapon controller)
    {
        Engine.TrackCrystalHunterCapture(controller);
        // A mode 06 receiver still submits the hit palette on contact.
        // It restores the palette when the crystal first takes over its pose.
        if (this is not IX2CrystalHunterCaptive)
            ClearHitFlash();
    }
    private static readonly ConcurrentDictionary<Type, OriginalGame> defaultSoundGames = new();
    public virtual OriginalGame SoundGame => GetDefaultSoundGame(GetType());

    internal static OriginalGame GetDefaultSoundGame(Type type)
    {
        return defaultSoundGames.GetOrAdd(type, static contentType =>
    {
        if (contentType.GetCustomAttribute<NativeSoundGameAttribute>() is { } identity)
            return identity.Game;
        string assembly = contentType.Assembly.GetName().Name;
        return assembly.EndsWith(".X2", StringComparison.Ordinal) ? OriginalGame.X2
            : assembly.EndsWith(".X3", StringComparison.Ordinal) ? OriginalGame.X3 : OriginalGame.X1;
    });
    }

    protected bool PlayNativeSound(byte command, string action, string context = "Common", bool deduplicate = false)
    {
        return Engine.PlayNativeSound(SoundGame, command, action, GetType().FullName, context, deduplicate);
    }

    protected virtual byte NativeDamageCommand => SoundGame == XSharp.Engine.Content.OriginalGame.X1 ? (byte) 0x11 : (byte) 0x20;

    public virtual bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage)
    {
        var action = this is Bosses.Boss ? XSharp.Engine.Players.CommonAudioAction.BossDamage : XSharp.Engine.Players.CommonAudioAction.EnemyDamage;
        if (damage <= 0 || Invincible)
            return Engine.HasCommonSound(action, SoundGame, NativeDamageCommand);
        bool punch = attacker is INativeWeaponAttack attack && attack.NativeWeaponIndex is 0x19 or 0x1A;
        if (!punch && Health <= damage)
            return Engine.HasCommonSound(action, SoundGame, NativeDamageCommand);
        if (punch)
            action = XSharp.Engine.Players.CommonAudioAction.RideArmorPunch;
        return Engine.PlayCommonSound(action, SoundGame, punch ? "Ride Armor punch impact" : "Nonlethal weapon damage", GetType().FullName,
            punch ? null : NativeDamageCommand);
    }

    public static readonly Color[] FLASHING_PALETTE =
    [
        Color.Transparent, // 0
        new Color(248, 248, 248, 255), // 1
        new Color(240, 248, 248, 255), // 2
        new Color(232, 248, 248, 255), // 3
        new Color(224, 248, 248, 255), // 4
        new Color(216, 248, 248, 255), // 5
        new Color(208, 248, 248, 255), // 6
        new Color(200, 248, 248, 255), // 7
        new Color(192, 248, 248, 255), // 8
        new Color(184, 248, 248, 255), // 9
        new Color(176, 248, 248, 255), // 10
        new Color(168, 248, 248, 255), // 11
        new Color(160, 248, 248, 255), // 12
        new Color(152, 248, 248, 255), // 13
        new Color(144, 248, 248, 255), // 14
        new Color(136, 248, 248, 255) // 15
    ];

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheSound("Small Hit", @"X1\30 - MMX - Small Hit.wav");
        Engine.PrecacheSound("Big Hit", @"X1\31 - MMX - Big Hit.wav");
        Engine.PrecacheSound("Enemy Die (1)", @"X1\56 - MMX - Enemy Die (1).wav");
        Engine.PrecacheSound("Enemy Die (2)", @"X1\57 - MMX - Enemy Die (2).wav");
        Engine.PrecacheSound("Enemy Die (3)", @"X1\58 - MMX - Enemy Die (3).wav");
        Engine.PrecacheSound("Enemy Die (4)", @"X1\59 - MMX - Enemy Die (4).wav");
        Engine.PrecacheSound("Armadillo Laser", @"X1\40 - MMX - Armadillo Laser.wav");

        Engine.PrecachePalette("flashingPalette", FLASHING_PALETTE);
    }

    protected virtual bool UsesSingleHitFlash => true;
    private string lastPaletteName;
    private bool flashing;

    public bool SpawnFacedToPlayer
    {
        get;
        set;
    } = true;

    public bool AlwaysFaceToPlayer
    {
        get;
        set;
    } = false;

    public HitResponse HitResponse
    {
        get;
        set;
    } = HitResponse.ACCEPT;

    public bool AcceptShots => HitResponse == HitResponse.ACCEPT;

    public bool IgnoreShots => HitResponse == HitResponse.IGNORE;

    public bool ReflectShots => HitResponse == HitResponse.REFLECT;

    public FixedSingle ContactDamage
    {
        get;
        set;
    } = 1;

    public ulong SmallHealthDropOdd
    {
        get;
        set;
    } = 0;

    public ulong BigHealthDropOdd
    {
        get;
        set;
    } = 0;

    public ulong SmallAmmoDropOdd
    {
        get;
        set;
    } = 0;

    public ulong BigAmmoDropOdd
    {
        get;
        set;
    } = 0;

    public ulong LifeUpDropOdd
    {
        get;
        set;
    } = 0;

    public ulong NothingDropOdd
    {
        get;
        set;
    } = 100;

    public ulong TotalDropOdd => SmallHealthDropOdd + BigHealthDropOdd + SmallAmmoDropOdd + BigAmmoDropOdd + LifeUpDropOdd + NothingDropOdd;

    protected Enemy()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        CanGoOutOfMapBounds = true;
        KillOnOffscreen = true;
        Health = 1;
        ContactDamage = 1;
    }

    protected override void OnSpawn()
    {
        lastSaberSubmission = null;
        ReleaseGravityWell();
        base.OnSpawn();

        lastPaletteName = null;
        flashing = false;

        if (SpawnFacedToPlayer && Engine.Player != null)
            Direction = GetHorizontalDirection(Engine.Player);
    }

    protected override bool OnPreThink()
    {
        ClearHitFlash();

        return base.OnPreThink();
    }

    /// <summary>The controller checks the player or mounted vehicle at its own update phase.</summary>
    public virtual bool OwnsPlayerCollisionPass => false;

    // X1 $84:9B03 and X2 $08:D865 use integer centers on the actor's
    // own visit. The contact rectangle can differ from every weapon box.
    protected void CheckStagePlayerContact(Box body)
    {
        if (!CheckTouchingEntities || ContactDamage <= 0 || !Alive || MarkedToRemove ||
            Engine.Player is not { Alive: true, NoClip: false, MarkedToRemove: false,
                CheckTouchingEntities: true, MountedVehicle: null } player)
            return;
        const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
        if (body.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), closed, closed))
            OnContactDamage(player);
    }

    protected virtual void OnContactDamage(Player player)
    {
        Hurt(player, ContactDamage);
    }

    protected override void OnTouching(Entity entity)
    {
        if (ContactDamage > 0 && entity is Player player && !OwnsPlayerCollisionPass)
            OnContactDamage(player);

        base.OnTouching(entity);
    }

    protected virtual void OnDamaged(Sprite attacker, FixedSingle damage)
    {
    }

    /// <summary>Report impact without applying damage, flashing or reflecting the shot.</summary>
    protected void NotifyBlockedWeapon(Weapon weapon) => weapon.NotifyHit(this, 0);

    // Scripted hits can share the one-update palette change without
    // repeating damage, reaction or weapon callbacks.
    protected void StartHitFlash()
    {
        if (flashing || PaletteName == null || !UsesSingleHitFlash)
            return;

        lastPaletteName = PaletteName;
        flashing = true;
        PaletteName = "flashingPalette";
    }

    protected void ClearHitFlash()
    {
        if (!flashing || lastPaletteName == null)
            return;

        flashing = false;
        PaletteName = lastPaletteName;
        lastPaletteName = null;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (WeaponHoldsActor) return false;
        if (IgnoreShots)
            return false;
        if (attacker is X2CrystalHunterWeapon crystal && (ReflectCrystalHunter || !CanBeCrystallized && !TakesCrystalHunterDamageWithoutCapture))
        {
            crystal.ReflectionSoundGame=SoundGame;
            crystal.Reflect();damage=0;return false;
        }
        int reaction = CommonX3Damage(attacker, damage);
        if (reaction == 0) return false;
        if (ReflectShots || reaction == 0x80)
        {
            if (attacker is Weapon weapon)
            {
                weapon.ReflectionSoundGame = SoundGame;
                if (weapon is BusterLemon lemon && Engine?.CurrentGame == OriginalGame.X1)
                    lemon.ReflectFrom(this);
                else
                    weapon.Reflect();
            }

            damage = 0;
            return false;
        }

        if (!Invincible && attacker is X3ParasiticBombWeapon bomb && bomb.TryAttach(this))
            return false;

        damage = GetWeaponDamage(attacker, damage);

        if (AcceptShots)
            StartHitFlash();

        if (Invincible)
        {
            if (attacker is Weapon weapon)
                weapon.NotifyHit(this, damage);

            damage = 0;
            return false;
        }

        if (base.OnTakeDamage(attacker, ref damage))
        {
            if (attacker is Weapon weapon)
                weapon.NotifyHit(this, damage);

            return true;
        }

        return false;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        // Physical native weapons do not pass through Weapon.NotifyHit.
        if (attacker is INativeWeaponAttack && attacker is not Weapon && damage > 0)
            PlayNativeDamageSound(attacker, damage);
        // Native capture replaces the normal damaged-enemy dispatcher. Its HP debit still occurs in ApplyHurt.
        if (!IsCrystallized) OnDamaged(attacker, damage);
        base.OnTakeDamagePost(attacker, damage);
    }

    protected virtual XSharp.Math.Fixed.Geometry.Vector ExplosionOrigin => Origin;

    protected virtual void OnExplode() => EmitDeathExplosion(ExplosionOrigin);

    // X3 $04:D6FB. Sound and visual requests use independent masks. Consume
    // both coordinates before attempting to reserve a small-effect slot.
    protected void EmitX3DestructionBurst(int left, int spreadMask, int intervalMask) =>
        EmitX3DestructionBurst(left, -16, spreadMask, intervalMask);

    protected void EmitX3DestructionBurst(int left, int top, int spreadMask, int intervalMask) =>
        EmitX3DestructionBurst(left, top, spreadMask, spreadMask, intervalMask);

    protected void EmitX3DestructionBurst(int left, int top, int xMask, int yMask, int intervalMask)
    {
        byte clock = Engine.Player?.X3LogicCounter ?? unchecked((byte) Engine.FrameCounter);
        if ((clock & 15) == 0)
            PlayNativeSound((byte) ((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26), "Destruction burst");
        if ((clock & intervalMask) != 0) return;
        int x = left + (Engine.RNG.NextValue() & xMask);
        int y = top + (Engine.RNG.NextValue() & yMask);
        Engine.CreateX3SmallEffect<Effects.X3SmallExplosionEffect>(Origin.RoundToFloor() + (x, y))?.Spawn();
    }

    // X3 $07:FE09 and $07:FE19. Sound selection precedes both position rolls,
    // including when no visual slot survives the allocation request.
    protected void EmitX3RoomDestructionBurst(int minimum, int mask)
    {
        PlayNativeSound((byte) ((Engine.RNG.NextValue() & 1) != 0 ? 0x23 : 0x26), "Room destruction burst");
        int x = minimum + (Engine.RNG.NextValue() & mask);
        int y = minimum + (Engine.RNG.NextValue() & mask);
        Engine.CreateX3SmallEffect<Effects.X3SmallExplosionEffect>(Origin.RoundToFloor() + (x, y))?.Spawn();
    }

    protected void EmitDeathExplosion(XSharp.Math.Fixed.Geometry.Vector position)
    {
        // X1 $84:A4AB, X2 $08:E0F0 and X3 $04:D6E0 queue 23 before
        // attempting the visual allocation. A deferred effect spawn must neither
        // delay the cue nor repeat it, and a full visual pool must not suppress it.
        bool nativePlayed = Engine.PlayCommonSound(XSharp.Engine.Players.CommonAudioAction.EnemyExplosion, SoundGame, "Enemy explosion", GetType().FullName);
        if (Engine.Entities.Count >= MAX_ENTITIES)
            return;
        var effect = Engine.CreateExplosionEffect(position,
            nativePlayed ? Effects.ExplosionEffectSound.NONE : Effects.ExplosionEffectSound.ENEMY_DIE_1,
            nativeGame: SoundGame);
        // Keep the prepared legacy fallback when native assets are absent,
        // without retrying the same native request in ExplosionEffect.OnSpawn.
        if (effect?.Target is { } visual)
            visual.NativeSoundGame = null;
    }

    protected override void OnBroke()
    {
        base.OnBroke();

        OnExplode();

        DropItems();
    }

    /// <summary>Allows reviewed actors to supply their native drop row while preserving break events.</summary>
    protected virtual void DropItems()
    {
        var random = ((float) Engine.RNG.Value / ushort.MaxValue) * TotalDropOdd;
        if (random > TotalDropOdd - NothingDropOdd)
            return;

        if (random < LifeUpDropOdd)
        {
            Engine.DropLifeUp(Origin, ITEM_DURATION_FRAMES);
            return;
        }

        random -= LifeUpDropOdd;
        if (random < BigHealthDropOdd)
        {
            Engine.DropBigHealthRecover(Origin, ITEM_DURATION_FRAMES);
            return;
        }

        random -= BigHealthDropOdd;
        if (random < BigAmmoDropOdd)
        {
            Engine.DropBigAmmoRecover(Origin, ITEM_DURATION_FRAMES);
            return;
        }

        random -= BigAmmoDropOdd;
        if (random < SmallHealthDropOdd)
        {
            Engine.DropSmallHealthRecover(Origin, ITEM_DURATION_FRAMES);
            return;
        }

        random -= SmallHealthDropOdd;
        if (random < SmallAmmoDropOdd)
            Engine.DropSmallAmmoRecover(Origin, ITEM_DURATION_FRAMES);
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (AlwaysFaceToPlayer)
            FaceToPlayer();
    }

    protected override void OnDeath()
    {
        Parasite = null;
        ReleaseGravityWell();
        ClearHitFlash();

        base.OnDeath();
    }

    // X1 damage-table selector 3, used by the reviewed ordinary enemies.
    protected virtual bool UseX1StandardBusterDamage => false;

    /// <summary>Use the native common receiver row for reviewed X1 actors.
    /// Other-game/custom attacks retain their own damage contract.</summary>
    protected virtual bool UsesX1CommonResistance => false;

    /// <summary>The current +$28 row for X1 searches, when the receiver supplies one.
    /// A live actor can end its collision pass on a different row from its body.</summary>
    public virtual byte? X1WeaponResponseRow => null;

    protected virtual FixedSingle LegacyHealthScale => UseX1StandardBusterDamage ? 0.5 : 1;

    protected virtual FixedSingle LegacyContactDamage => ContactDamage;

    internal void RestoreLegacyCombatStats()
    {
        Health *= LegacyHealthScale;
        ContactDamage = LegacyContactDamage;
    }

    // X3 $04:CEDC. +$28 is the receiver, independent of the contact
    // damage at +$26. Row zero redirects columns 07 and 0E to reflection.
    protected virtual bool UsesX3CommonResistance => false;

    private int CommonX3Damage(Sprite attacker, FixedSingle damage) =>
        UsesX3CommonResistance && damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: < 38 } attack
            ? X3BusterDamageData.Common(attack.NativeWeaponIndex) : -1;

    protected virtual FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        int common = CommonX3Damage(attacker, damage);
        if (common >= 0) return common == 0x80 ? 0 : common;

        if (damage > 0 && UsesX1CommonResistance && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return X1EnemyDamageData.Common[attack.NativeWeaponIndex];

        // A receiver's X1 fallback only describes shots from the X1 buster.
        // Mixed profiles and custom shots already supplied their own damage.
        if (!UseX1StandardBusterDamage || damage <= 0 || attacker is not BusterWeapon { Profile.SourceGame: OriginalGame.X1 } buster)
            return damage;

        return buster.BusterKind switch
        {
            PlayerWeaponKind.Lemon => buster.IsDashBuster ? 2 : 1,
            PlayerWeaponKind.SemiCharged => 2,
            PlayerWeaponKind.Charged => 4,
            _ => damage
        };
    }
    // Controllers exposing +0E own their submission timing. For other targets
    // sample at the end of the actor update, before the camera scrolls.
    private bool? lastSaberSubmission;

    internal bool SaberSubmitted => this is IX3WeaponTarget native
        ? native.Submitted
        : lastSaberSubmission ?? X3WeaponArea.Contains(Origin, Engine.Camera);

    internal void TrackSaberSubmission()
    {
        if (this is not IX3WeaponTarget)
            lastSaberSubmission = X3WeaponArea.Contains(Origin, Engine.Camera);
    }

    protected override void OnFrame()
    {
        AdvanceEnemyFrameWithGravityWell();
        if (lastSaberSubmission.HasValue && Alive && !MarkedToRemove && !Engine.Paused)
            lastSaberSubmission = X3WeaponArea.Contains(Origin, Engine.Camera);
    }

    // A continuing attack may change native weapon-table columns after contact
    // (X3 saber04 -> 05). Reuse this receiver's resistance policy for the payload.
    internal virtual FixedSingle ResolvePersistentWeaponDamage(Sprite attacker, FixedSingle fallback)
    {
        return GetWeaponDamage(attacker, fallback);
    }

    /// <summary>Suppress automatic projectile-touch delivery when this controller owns its collision phase.
    /// Explicit Weapon.Hit/Hurt calls retain their normal damage semantics.</summary>
    public virtual bool OwnsWeaponCollisionPass => false;

    /// <summary>Use both endpoints for explicit weapon tests against this receiver.</summary>
    public virtual bool UsesInclusiveWeaponContact => false;

    // $84:9C0E compares integer centers and counts exact edge contact.
    // Keep the individual parts, including disjoint parts of a weapon.
    protected internal bool IntersectsInclusiveHitboxes(Entity other)
    {
        for (int i = 0; i < HitboxPartCount; i++)
            if (IntersectsInclusiveHitboxPart(other, i))
                return true;
        return false;
    }

    protected bool IntersectsInclusiveHitboxPart(Entity other, int part)
    {
        const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
        var body = GetHitboxPart(part).RoundOriginToFloor();
        for (int j = 0; j < other.HitboxPartCount; j++)
            if (body.IsOverlaping(other.GetHitboxPart(j).RoundOriginToFloor(), closed, closed))
                return true;
        return false;
    }

    /// <summary>X3 $04:CB98 skips the charged Triad Thunder field for marked
    /// receivers. Its ground bolts and the following weapon slots still qualify.</summary>
    public virtual bool IgnoresTriadThunderField => false;

    protected bool InheritedX3TerrainFlag()
    {
        if (CameraEventSlotAddress is < 0x0D18 or >= 0x10D8 ||
            !Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X3)
            return false;
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        return pool.TryGetOwnedSlot(Index, out var slot) && slot.Address == CameraEventSlotAddress &&
            pool.ReadRetainedByte(Index, 0x2F) != 0;
    }

    protected void CheckOriginalWeapons() => CheckOriginalWeapons(false);

    protected void CheckOriginalWeapons(bool stopAfterContact) =>
        ResolveOriginalWeapons(Engine.Entities.OfType<Weapon>().ToArray(), stopAfterContact);

    /// <summary>X3 $04:CB74 visits player records in address order. The first
    /// overlap transfers control directly to damage. An active Gravity Well
    /// exits the scan even when its origin is away from the receiver.</summary>
    protected bool CheckFirstX3Weapon()
    {
        var entities = Engine.Entities;
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.FindX3PlayerWeapons(Engine) : null;
        if (slots != null)
        {
            // Nine records at $10D8..$1317. Look up the live owners without
            // allocating a pool, sorting entities or imposing a cap on custom shots.
            Span<int> owners = stackalloc int[9];
            owners.Fill(-1);
            bool unnumbered = false;
            for (var e = entities.FirstEntity; e != null; e = e.next)
            {
                if (e is not Weapon shot || !Eligible(shot)) continue;
                if (slots.Pool.TryGetOwnedSlot(shot.Index, out var slot))
                    owners[(slot.Address - slots.StartAddress) / slots.SlotSize] = shot.Index;
                else
                    unnumbered = true;
            }
            foreach (int index in owners)
            {
                if (index < 0) continue;
                var shot = (Weapon)entities[index];
                if (StopsScan(shot)) return false;
                if (!shot.CanHit(this)) continue;
                shot.Hit(this);
                return true;
            }
            if (!unnumbered) return false;
        }

        // Without records, or for extra weapons after the numbered ones,
        // preserve the engine's linked entity order. Hit always ends the pass.
        for (var e = entities.FirstEntity; e != null; e = e.next)
        {
            if (e is not Weapon shot || !Eligible(shot) ||
                slots != null && slots.Pool.TryGetOwnedSlot(shot.Index, out _)) continue;
            if (StopsScan(shot)) return false;
            if (!shot.CanHit(this)) continue;
            shot.Hit(this);
            return true;
        }
        return false;

        // The field controller exposes the active window separately from
        // its damage column. Raw X3 attacks already represent active records.
        static bool StopsScan(Weapon shot) => shot is IGravityWellField field
            ? field.FieldActive
            : shot is INativeWeaponAttack { WeaponGame: OriginalGame.X3, NativeWeaponIndex: 0x0C or 0x15 };

        bool Eligible(Weapon shot) => shot.Alive && !shot.MarkedToRemove && shot.Shooter == Engine.Player &&
            !(shot is INativeWeaponAttack { WeaponGame: OriginalGame.X3, NativeWeaponIndex: 0x12 } && IgnoresTriadThunderField);
    }

    // $84:9B55 scans one X1 descriptor at a time. Keep unnumbered
    // shots in their supplied order after the eight original records.
    protected bool HitFirstX1WeaponPart(Weapon[] shots, int part)
    {
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.FindX1PlayerWeapons(Engine) : null;
        int first = int.MaxValue;
        Weapon selected = null;
        foreach (var shot in shots)
        {
            if (!shot.Alive || shot.MarkedToRemove || shot.Shooter != Engine.Player)
                continue;
            int address = slots != null && slots.Pool.TryGetOwnedSlot(shot.Index, out var slot)
                ? slot.Address : 0x1428;
            if (address >= first || !shot.CanHit(this) || !IntersectsInclusiveHitboxPart(shot, part))
                continue;
            selected = shot;
            first = address;
            if (first == 0x1228)
                break;
        }
        selected?.Hit(this);
        return selected != null;
    }

    // Multi-region receivers must test the same snapshot in each pass.
    protected virtual bool ResolveOriginalWeapons(Weapon[] shots, bool stopAfterContact)
    {
        bool hit = false;
        foreach (var shot in shots)
        {
            if (!shot.Alive || shot.MarkedToRemove || shot.Shooter != Engine.Player || !shot.CanHit(this))
                continue;
            var health = Health;
            shot.Hit(this);
            hit = true;
            if (stopAfterContact || Health != health || MarkedToRemove || WeaponHoldsActor)
                break;
        }
        return hit;
    }

}
