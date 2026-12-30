using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.FlameStagControl;
using Signal = XSharp.Bosses.X2.FlameStagControl.Signal;
using Contact = XSharp.Bosses.X2.FlameStagContact;

namespace XSharp.Bosses.X2;

public sealed class FlameStag : X2Maverick, ICameraShakeSource
{
    public override byte RematchCheckpoint => 5;
    private const string Overlay = "Overlay-59";
    private bool outside;
    private XSharp.Engine.Levels.SteppedShakeControl shake = new();
    private Body.Hit? pendingHit;

    public Body Control { get; private set; } = new(4);
    public override bool ControlsDoorIntroduction => !FortressRoom;
    public override bool OwnsWeaponCollisionPass => true;
    public Vector CameraShakeOffset => new(0, shake.Offset);

    [Precache]
    internal static void Precache()
    {
        FlameStagAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<FlameStagShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = FlameStagAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = FlameStagAtlas.Sheet;
        base.OnSpawn();
        Control = new(FortressRoom ? (byte)12 : (byte)4);
        pendingHit = null;
        outside = true;
        shake = new();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(Control.Collider);
    protected override Box GetCollisionBox() => Contact.CollisionBox(Control.Collider);

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    protected override void OnThink()
    {
        if (AwaitFortressAdmission()) return;
        base.OnThink();

        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false } || player.Health <= 0) return;
        var camera = Engine.Camera.LeftTop;
        var previous = Control.Phase;
        var (full, trail) = FlameStagShot.Occupancy(this);
        var result = Control.Advance(new(player.Origin.X.Floor(), player.Origin.Y.Floor(), Engine.MinCameraPos.Y.Floor())
        {
            NextRandom = static () => (byte)Engine.RNG.NextValue(),
            Frame = (byte)Engine.FrameCounter,
            // $04:BEBB waits for action $00. The beam ($22) is still
            // active long after the first rematch column admits the body.
            PlayerBusy = FortressRoom && !player.Standing,
            Loading = FortressRoom && Engine.X2ObjectGraphicsBusy,
            AlreadyCleared = Control.Mode == Body.Behavior.Entry && previous == Body.Step.Start &&
                Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(4) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 4)),
            OffScreen = outside,
            PlayerGrounded = Control.Mode == Body.Behavior.Defeat && player.Landed,
            AttackSlotsFull = full,
            TrailActive = trail,
            CheckBelowGrab = static (x, y) => FlameStagTerrain.SolidBelowGrab(x, y, MaterialAt),
            ResolveContacts = ResolveContacts,
            DefeatEffectStatus = X2DefeatStatus
        }, static probe => FlameStagTerrain.Resolve(probe, MaterialAt));

        var flags = result.Signals;
        if (Control.Mode == Body.Behavior.Removed)
        {
            if (Exploding)
                FinishExplosion();
            else
            {
                EndPlacedIntroduction();
                NotifyDefeated();
            }
            KillOnNextFrame();
            return;
        }
        if (previous == Body.Step.Start && (flags & Signal.LockPlayer) != 0)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
            return;
        }
        if (Control.Phase == Body.Step.Fill || previous == Body.Step.Fill)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
            if ((flags & Signal.UnlockPlayer) != 0)
            {
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
                OnStartBattle();
            }
        }
        SyncPosition();
        outside = OverdriveOstrich.IsOutside(Control.X - camera.X.Floor(), Control.Y - camera.Y.Floor());
        Visible = !outside;
        SetCurrentAnimationByName("Body", FlameStagAnimation.Pose(Control.Animation, Control.AnimationAge));
        Animating = false;
        HitResponse = !outside && Control.Mode is > Body.Behavior.Entry and < Body.Behavior.Defeat
            ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (!Exploding)
            PaletteName = Control.Mode < Body.Behavior.Defeat && Control.Flash > 0 && (Engine.FrameCounter & 2) != 0
                ? "flashingPalette" : FlameStagAtlas.Sheet;

        if (result.Spawn is { } request) FlameStagShot.Launch(this, request);
        ApplyCapture(player, result);
        if ((flags & Signal.HealthTick) != 0) PlayCue(0x15);
        if ((flags & Signal.PlayRush) != 0) PlayCue(0x74);
        if ((flags & Signal.PlayShot) != 0) PlayCue(0x73);
        if ((flags & Signal.PlayCarry) != 0) PlayCue(0x75);
        if ((flags & Signal.PlayHit) != 0) PlayCue(0x21);
        if ((flags & Signal.Shake) != 0) shake.Begin(32, 2, 1);
        shake.Advance();
        if ((flags & Signal.LockPlayer) != 0) Die();
        if ((flags & Signal.Freeze) != 0) FreezeX2Defeat();
        if ((flags & Signal.RequestExplosion) != 0) Explode();
    }

    private void ApplyCapture(Player player, Body.Output result)
    {
        var flags = result.Signals;
        if ((flags & Signal.GrabPlayer) != 0) player.TryCapture(this);
        if (player.CaptureOwner != this) return;
        if ((flags & Signal.SlamDamage) != 0 && player.DamageCaptured(this, result.RequestedPlayerDamage))
            PlayCue(0x22);
        if ((flags & Signal.ReleasePlayer) != 0)
            player.ReleaseCaptureIntoFall(this);
        else if (result.PlayerY is int y)
            player.SetCapturedPose(this, new Vector(result.PlayerX ?? player.Origin.X.Floor(), y), false, false);
    }

    private void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Flame Stag",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    private void SyncPosition()
    {
        PlaceWithoutCollision(FromQ8(Control.X256, Control.Y256));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = FromQ8(Control.Horizontal, -Control.Upward);
        ContactDamage = Control.ContactDamage;
    }

    private (bool Contact, Body.Hit? Damage) ResolveContacts()
    {
        SyncPosition();
        var player = Engine.Player;
        bool dead = player.Dying || player.Health <= 0;
        var victim = player.MountedVehicle ?? player;
        bool overlap = !outside && Contact.Overlaps(Control.Collider, Origin, victim.Hitbox);
        bool accepted = overlap && Contact.CanGrab(!outside, player.CanBeCapturedBy(this), player.IsDamageImmune);
        if (overlap && ContactDamage > 0) Hurt(victim, ContactDamage);

        if (pendingHit == null && Contact.CanScanWeapons(!outside, dead, Control.Health))
        {
            HitResponse = HitResponse.ACCEPT;
            foreach (var actor in Engine.Entities)
            {
                if (actor is not Weapon { Alive: true, MarkedToRemove: false } shot ||
                    shot.Shooter != player || !shot.CanHit(this)) continue;
                shot.Hit(this);
                break;
            }
        }
        var hit = pendingHit;
        pendingHit = null;
        return (accepted, hit);
    }

    private static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker) => Contact.ResolveHit(Control.WeaponDamageRow, Column(attacker)) is { } hit
        ? hit.Reflected ? Contact.Reflect : hit.Damage : Control.WeaponDamageRow == 5 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.Mode is Body.Behavior.Entry or >= Body.Behavior.Defeat)
            return false;
        byte? response = Response(attacker);
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (response == Contact.Reflect)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Response(attacker) is byte code ? code == Contact.Reflect ? 0 : code :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0)
            pendingHit = new((byte)Health.Floor(), Column(attacker),
                Contact.HitFacesRight(attacker.Velocity.X.RawValue >> 8, attacker.Origin.X.Floor(), Control.X));
    }

    // Finish the current contact pass before starting the shared victory sequence.
    protected override bool OnBreak() => false;
    // $04:C294 gates the shared dispatch on BOTH grounded flags after the
    // hold. The controller owns the opening and the final completion poll.
    protected override bool ExplosionFinished => false;
    protected override void OnDying() { }

    protected override void OnDeath()
    {
        Engine.Player?.ReleaseCaptureIntoFall(this);
        foreach (var shot in Engine.Entities.OfType<FlameStagShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove) shot.Kill();
        base.OnDeath();
    }
}
