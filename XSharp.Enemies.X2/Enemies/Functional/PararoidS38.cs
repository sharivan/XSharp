using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public enum PararoidS38Entrance : byte
{
    Assembly, Underground, Unsupported
}

public sealed class PararoidS38 : ContentEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    internal const string SoundContext = "Song-12";
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(PararoidS38),
        new(EnemyMotion.Leech, EnemyAttack.None, EnemyDefense.Normal, Health: 1, Damage: 1,
            Speed: 1.25, Range: 160, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3, Grab: true),
        nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            Entrance = source switch
            {
                0 => PararoidS38Entrance.Assembly,
                1 => PararoidS38Entrance.Underground,
                _ => PararoidS38Entrance.Unsupported
            }
        }
    };
    private static readonly EnemyProfile AssembledProfile = Data.Profile with
    {
        Motion = EnemyMotion.Hop,
        Health = 36,
        Damage = 2,
        Gravity = 0.1875,
        Grab = false
    };

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassTwo, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;

    public PararoidS38Entrance Entrance
    {
        get => GetConfigurationValue(nameof(Entrance), PararoidS38Entrance.Assembly);
        set => SetConfigurationValue(nameof(Entrance), value);
    }

    internal bool MatchesEncounterPlacement => Entrance switch
    {
        PararoidS38Entrance.Assembly => PixelOrigin == (2976, 352),
        PararoidS38Entrance.Underground => PixelOrigin == (4000, 1888),
        _ => false
    };

    internal Vector ChassisOffset => Entrance == PararoidS38Entrance.Underground ? (32, 144) : (46, 92);

    // A separate entity preserves the body layout for older save states.
    [NamedSnapshotOnly] private byte? objectQueue;
    protected override byte? OriginalObjectQueue => objectQueue ?? base.OriginalObjectQueue;

    // $00:D859 tests the integer anchor before packing the component.
    // Parts can extend onto the picture while the anchor is still outside.
    internal static bool RequestsDraw(Vector origin)
    {
        var scroll = Engine.Camera.EventScroll;
        return X2ActorCulling.IsInsideDrawWindow(origin.X.Floor(), origin.Y.Floor(), scroll.X.Floor(), scroll.Y.Floor());
    }

    private void SelectQueue(byte? queue)
    {
        if (objectQueue == queue)
            return;
        objectQueue = queue;
        RefreshObjectOrder();
    }

    [NotSerializable] private PararoidS38Assembly? assembly;
    [NotSerializable] private PararoidS38Arena? arena;
    [NotSerializable] private PararoidS38Junk? junk;
    [NotSerializable] private PararoidS38SecondEncounter? second;
    [NotSerializable] private PararoidS38Armor? armor;
    [NotSerializable] private PararoidS38Free? free;
    internal PararoidS38Free? Free => free ??= Engine.Entities.OfType<PararoidS38Free>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);
    internal PararoidS38Armor? Armor => armor ??= Engine.Entities.OfType<PararoidS38Armor>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);
    internal PararoidS38SecondEncounter? Second => second ??= Engine.Entities.OfType<PararoidS38SecondEncounter>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);
    internal PararoidS38Assembly? Assembly => assembly ??= Engine.Entities.OfType<PararoidS38Assembly>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);
    internal PararoidS38Arena? Arena => arena ??= Engine.Entities.OfType<PararoidS38Arena>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);
    internal PararoidS38Junk? Junk => junk ??= Engine.Entities.OfType<PararoidS38Junk>()
        .FirstOrDefault(candidate => candidate.Body.Target == this && !candidate.MarkedToRemove);

    protected override EnemyProfile SelectProfile()
    {
        return Assembly == null && Second == null && Armor == null ? Data.Profile : AssembledProfile;
    }

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<PararoidS38Assembly>();
        Engine.PrecacheEntityAssets<PararoidS38Arena>();
        Engine.PrecacheEntityAssets<PararoidS38Junk>();
        Engine.PrecacheEntityAssets<PararoidS38SecondEncounter>();
        Engine.PrecacheEntityAssets<PararoidS38Armor>();
        Engine.PrecacheEntityAssets<PararoidS38Free>();
        Engine.PrecacheEntityAssets<PararoidS38Scrap>();
        Engine.PrecacheEntityAssets<PararoidS38Debris>();
        Engine.PrecacheEntityAssets<PararoidS38Dust>();
        Engine.PrecacheEntityAssets<CrystalImpact>();
        Engine.PrecacheEntityAssets<PararoidS38Components>();
        Engine.PrecacheEntityAssets<PararoidS38Part>();
        Engine.PrecacheEntityAssets<PararoidS38CenterVisual>();
        Engine.PrecacheEntityAssets<PararoidS38Limb>();
        Engine.PrecacheEntityAssets<PararoidS38Panel>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, SoundContext);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Common");
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SelectQueue(null);
        if (!MatchesEncounterPlacement ||
            Engine.CurrentLevelPackage is not { Game: OriginalGame.X2, Stage: 1 } package ||
            !package.Entries["level.json"].TryGetProperty("sourceSha1", out var revision) ||
            !string.Equals(revision.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase))
            return;

        SelectQueue(0);
        if (Entrance == PararoidS38Entrance.Underground)
        {
            second = Engine.Entities.Create<PararoidS38SecondEncounter>().Target;
            second.Initialize(this);
            second.Spawn();
        }
        else
        {
            assembly = Engine.Entities.Create<PararoidS38Assembly>().Target;
            assembly.Initialize(this);
            assembly.Spawn();
        }
        RefreshProfile();
        Health = AssembledProfile.Health;
        ContactDamage = AssembledProfile.Damage;
        HitResponse = HitResponse.ACCEPT;
        Invincible = true;
        Visible = false;
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override void UpdateController()
    {
        if (Arena is { Defeating: true } ending)
        {
            ending.AdvanceDefeat(this);
            return;
        }
        // Saves from before the independent receiver already contain a fighting chassis.
        if (Armor == null && Junk != null && Arena is { CombatReady: true })
            EnableCombat();
        Armor?.Advance();
        // $01:C666 reads the attached chassis before the protected body
        // tests weapons. The later slots can then see a different position.
        if (Armor is { Detached: false, Alive: true } shell && shell.Health > 0)
        {
            if (!ReflectShots || ContactDamage != 4) ProtectBody(); // Older saves.
            if (Junk is not { RunsBeforeBody: true } || Arena is not { CombatReady: true })
                ScanProtectedBody();
        }
        if (Armor is { Detached: true })
        {
            // A pre-controller save can already contain a detached armor receiver.
            if (Free == null)
                StartFreeController();
            Free!.Advance(this);
            if (Junk is { Motion.Dismantling: true } descending)
            {
                // The center and feet submit once after the header clears.
                if (descending.Motion.Retired)
                {
                    descending.Kill();
                    junk = null;
                }
                else
                    descending.Advance(this, presentAssembledBody: false);
            }
            return;
        }
        if (Free != null && Junk is { } rebuilt)
        {
            if (Arena is { CombatReady: false } attaching)
            {
                SelectQueue(6);
                attaching.AdvanceAttachment(this, Origin);
                rebuilt.Advance(this, presentAssembledBody: false);
                if (attaching.CombatReady)
                    EnableCombat();
            }
            else
                rebuilt.Advance(this, presentAssembledBody: true);
            return;
        }
        if (Second is { } secondEncounter)
        {
            secondEncounter.Advance(this);
            return;
        }
        if (Assembly is not { } active)
        {
            base.UpdateController();
            return;
        }

        var opening = active.Opening;
        if (opening.Phase == PararoidS38OpeningPhase.Handoff)
        {
            if (Arena is { CombatReady: false } attaching)
            {
                SelectQueue(6);
                attaching.AdvanceAttachment(this, opening.Placement);
                if (Junk == null)
                {
                    if (!CanCreateChassis()) return;
                    junk = Engine.Entities.Create<PararoidS38Junk>().Target;
                    junk.Initialize(this, opening.Placement);
                    junk.Spawn();
                }
                Junk!.Advance(this, presentAssembledBody: false);
                if (attaching.CombatReady)
                    EnableCombat();
                return;
            }
            if (Junk is { } activeJunk)
            {
                activeJunk.Advance(this, presentAssembledBody: true);
                return;
            }
            if (!Animating)
            {
                SetCurrentAnimationByName("Idle", 0);
                Animating = true;
            }
            base.UpdateController();
            return;
        }
        // $01:C374 creates the stationary 14/00 and its children on the
        // first visit. Only $01:C693 starts its wake timer, after landing.
        if (Junk == null)
        {
            if (!CanCreateChassis()) return;
            junk = Engine.Entities.Create<PararoidS38Junk>().Target;
            junk.Initialize(this, opening.Placement);
            junk.Spawn();
        }
        Junk?.PresentParked();
        if (opening.Phase == PararoidS38OpeningPhase.Waiting && Arena == null)
        {
            RequestArenaLock(opening.Placement);
            return;
        }
        var previous = opening.Phase;
        byte cue = opening.Advance(Engine.Player?.PixelOrigin.X, Engine.Camera.Left, CollisionAt,
            lockRequested: Arena != null);
        if (opening.Phase == PararoidS38OpeningPhase.Waiting)
            return;

        if (previous == PararoidS38OpeningPhase.Assembling && opening.Phase == PararoidS38OpeningPhase.Rising)
            BreakTube(opening.Origin);

        Origin = opening.Origin;
        Velocity = opening.Velocity;
        Direction = Direction.RIGHT;
        // $01:C347 reads +$2C after the landing timer changes. Zero
        // submits the last full-size pose even on an odd logic tick.
        Visible = RequestsDraw(Origin) && (opening.Phase != PararoidS38OpeningPhase.Settling ||
            (X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter & 1) == 0);
        SetCurrentAnimationByName("Original", opening.Animation.Frame);
        Animating = false;
        if (cue != 0)
            PlayNativeSound(cue, cue == 0x75 ? "Pararoid S-38 assembly pulse" : "Pararoid S-38 transformation burst",
                SoundContext);

        if (opening.Phase != PararoidS38OpeningPhase.Handoff)
            return;
        if (Arena is { } started)
        {
            started.ReleasePlayer();
            return;
        }
        EnableCombat(); // Older saves can already be past the arena request.
    }

    // $01:C87A applies edit four once, before the launch. Stage geometry
    // owns the cracked glass after the actor has released the player.
    private void BreakTube(Vector center)
    {
        var layout = Engine.World?.ForegroundLayout;
        if (layout == null || Engine.CurrentLevelPackage?.NativeControllersEnabled == false) return;
        ReadOnlySpan<int> intact = [243, 19, 20, 246, 243, 21, 22, 246];
        var broken = new Map[intact.Length];
        Vector Cell(int index) => center.RoundToFloor() + ((index % 4 - 2) * 16, (index / 4 - 1) * 16);
        try
        {
            // A custom arena may use different maps or omit the tube.
            // Resolve the entire rectangle before changing the first cell.
            for (int i = 0; i < intact.Length; i++)
            {
                var point = Cell(i);
                if (!layout.BoundingBox.Contains(point) ||
                    layout.GetMapFrom(point) != Engine.ResolveLevelMap("ForegroundTilemap", intact[i])) return;
                broken[i] = Engine.ResolveLevelMap("ForegroundTilemap", 0x17 + i);
            }
        }
        catch (ArgumentOutOfRangeException) { return; }
        for (int i = 0; i < broken.Length; i++) layout.SetMapLocal(Cell(i), broken[i]);
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnPararoidGlass(center);
        PaletteAnimation.StopSmallProgram(this, "animations/palette-1E.json");
    }

    private void EnableCombat()
    {
        if (Armor == null)
        {
            armor = Engine.Entities.Create<PararoidS38Armor>().Target;
            armor.Initialize(this);
            armor.Spawn();
        }
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = Junk == null;
        ProtectBody();
        // $01:C31E runs the state handler before testing +$33.
        ScanProtectedBody();
    }

    private void ProtectBody()
    {
        // $01:C69B replaces the parasite's descriptor and strength together.
        ContactDamage = 4;
        CheckTouchingEntities = true;
        HitResponse = HitResponse.REFLECT;
        Invincible = true;
    }

    public override bool OwnsWeaponCollisionPass => ReflectShots;
    public override bool OwnsPlayerCollisionPass => ReflectShots;

    internal void ScanProtectedBody()
    {
        if (Arena is { CombatReady: true } && Junk is { } chassis)
        {
            // $01:C6C3 copies the facing. $01:C672/$C677 copy only the
            // integer words, even while the chassis is still emerging.
            Direction = chassis.Motion.Facing;
            Origin = chassis.Motion.Origin.RoundToFloor() + (Origin - PixelOrigin);
        }
        ScanAssemblyWeapon(this);
        // $01:C343 calls $08:D752 on the same parent visit as the weapon check.
        // Both ends of the integer player and receiver bounds count.
        const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
        if (Visible && Engine.Player is { Alive: true, Dying: false, CheckTouchingEntities: true,
            NoClip: false, MountedVehicle: null } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), closed, closed))
            Hurt(player, ContactDamage);
    }

    internal static void ScanAssemblyWeapon(Enemy? target)
    {
        if (target is { Alive: true, MarkedToRemove: false, CheckTouchingEntities: true })
            SnesObjectPoolController.FirstX2PlayerWeapon(target, includeOtherWeapons: true)?.Hit(target);
    }

    internal void DetachArmor()
    {
        if (Junk is not { Motion.Dismantling: true })
        {
            Junk?.Kill();
            junk = null;
        }
        Assembly?.Kill();
        assembly = null;
        Second?.Kill();
        second = null;
        ContactDamage = AssembledProfile.Damage;
        HitResponse = HitResponse.ACCEPT;
        Invincible = false;
        CheckTouchingEntities = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
        Velocity = Vector.NULL_VECTOR;
        StartFreeController();
    }

    private void StartFreeController()
    {
        SelectQueue(0);
        if (Free == null)
        {
            free = Engine.Entities.Create<PararoidS38Free>().Target;
            free.Initialize(this);
            free.Spawn();
        }
        else
            Free.Restart(this);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetCurrentAnimationByName("Original", Free!.Motion.Animation.Frame);
        Animating = false;
    }

    private bool CanCreateChassis() =>
        Engine.Entities.Count < Consts.MAX_ENTITIES &&
        X2ActorDispatcher.PararoidSlots(Engine, this) is not { PararoidCapacity: < 8 };

    internal void RebuildArmor()
    {
        if (!CanCreateChassis())
            return;
        Armor?.Kill();
        armor = null;
        Invincible = true;
        CheckTouchingEntities = false;
        Arena!.RestartAttachment();
        junk = Engine.Entities.Create<PararoidS38Junk>().Target;
        junk.Initialize(this, Origin, rebuilding: true);
        junk.Spawn();
    }

    // $01:C395 checks X once, requests the lock and returns. Both encounters
    // resume at $01:C3DF on a later update, comparing only the camera pixel.
    private void RequestArenaLock(Vector placement)
    {
        if (Engine.Player is not { Alive: true, Dying: false } player ||
            !PararoidS38Opening.CrossedEntrance(placement, player.PixelOrigin.X))
            return;

        arena = Engine.Entities.Create<PararoidS38Arena>().Target;
        arena.Initialize(this);
        arena.Spawn();
        arena.RequestLock(player, placement);
    }

    internal void AdvanceSecondEncounter(Vector placement, ref bool started)
    {
        if (!started)
        {
            if (Arena == null)
            {
                RequestArenaLock(placement);
                return;
            }
            if (!PararoidS38Opening.Aligned(placement, Engine.Camera.Left) || !CanCreateChassis())
                return;
            // $01:C440 releases X and creates type 14/02 in this update.
            Origin = placement + ChassisOffset;
            Velocity = Vector.NULL_VECTOR;
            Visible = RequestsDraw(Origin);
            Animating = false;
            SetCurrentAnimationByName("Original", 50);
            Arena!.ReleasePlayer();
            junk = Engine.Entities.Create<PararoidS38Junk>().Target;
            junk.Initialize(this, placement);
            junk.Spawn();
            junk.PresentParked();
            started = true;
            return;
        }
        if (Arena is { CombatReady: false } attaching)
        {
            SelectQueue(6);
            attaching.AdvanceAttachment(this, placement);
            Junk!.Advance(this, presentAssembledBody: false);
            if (attaching.CombatReady)
                EnableCombat();
            return;
        }
        Junk!.Advance(this, presentAssembledBody: true);
    }

    internal void PlayJunkCue(byte command)
    {
        PlayNativeSound(command, command switch
        {
            0x31 => "Old Robot takeoff",
            0x32 => "Old Robot landing",
            _ => "Enemy projectile launch"
        }, SoundContext);
    }

    private CollisionData CollisionAt(Vector point)
    {
        return Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;
    }

    protected override Box GetHitbox()
    {
        // $06:C33E is the assembled guard, separate from the damageable center.
        if (ReflectShots)
            return new(1, -39, 16, 50);
        if (Armor is not { Detached: true } || Free is not { } detached)
            return base.GetHitbox();
        var motion = detached.Motion;
        if (motion.Action == 8 || motion.Action == 6 && motion.Step == 4 && motion.Gate != 0)
            return new(-11, -13, 22, 26);
        return new(4 * Direction.GetHorizontalSignal() - 9, -5, 18, 10);
    }

    protected override void DoPhysics()
    {
        if (Free != null || Junk != null || Second != null)
            return;
        if (Arena is { } activeArena &&
            (!activeArena.CombatReady || activeArena.Defeating || activeArena.CombatReadyFrame == Engine.FrameCounter))
            return;
        if (Assembly is not { } active || active.Opening.Phase == PararoidS38OpeningPhase.Handoff)
            base.DoPhysics();
    }

    protected override bool OnBreak()
    {
        if (Arena is not { CombatReady: true } active)
            return base.OnBreak();
        if (active.Defeating)
            return false;
        active.BeginDefeat();
        Invincible = true;
        CheckTouchingEntities = false;
        Velocity = Vector.NULL_VECTOR;
        Animating = false;
        if (Health != 0)
            Health = 0;
        return false;
    }

    protected override void OnDeath()
    {
        Free?.Kill();
        free = null;
        Armor?.Kill();
        armor = null;
        Junk?.Kill();
        junk = null;
        if (Arena is { } active)
        {
            active.RestoreBounds(cleared: false);
            active.Kill();
        }
        arena = null;
        Assembly?.Kill();
        assembly = null;
        Second?.Kill();
        second = null;
        base.OnDeath();
    }
}

internal sealed class PararoidS38SecondEncounter : Entity
{
    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    private Vector placement;
    private bool started;

    internal void Initialize(PararoidS38 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        placement = body.Origin;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    internal void Advance(PararoidS38 body)
    {
        body.AdvanceSecondEncounter(placement, ref started);
    }
}

internal sealed class PararoidS38Assembly : Entity
{
    internal EntityReference<PararoidS38> Body { get; private set; } = null!;
    internal PararoidS38Opening Opening { get; private set; } = null!;

    internal void Initialize(PararoidS38 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Opening = new(body.Origin);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }
}
