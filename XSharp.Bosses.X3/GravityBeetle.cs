using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X3.GravityBeetleControl;
using Contact = XSharp.Bosses.X3.GravityBeetleContact;
using Phase = XSharp.Bosses.X3.GravityBeetleControl.Phase;

namespace XSharp.Bosses.X3;

public sealed class GravityBeetle : Boss, ICameraShakeSource
{
    // $13:F7AC replaces +$39 with 70 before the first decrement.
    protected override X3DefeatSchedule X3Defeat => new(70 + 1);

    // $3F:E28E blocks the ordinary effect pass. $3F:E1FA clears the
    // restriction on the final decrement, before starting the palette task.
    internal bool HoldsFieldWindow => Exploding && ExplodingFrameCounter >= X3Defeat.WorkerVisit &&
        ExplodingFrameCounter < X3Defeat.PaletteVisit - 1;

    internal const string Overlay = "Overlay-5A";

    // The body follows the player and both $22 shots, even during the hit flash.
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;

    protected override int? DamageFlashTicks => Control.RecoveryTicks;

    [Precache]
    internal static void Precache()
    {
        GravityBeetleAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<GravityBeetleProjectile>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    public Body Control { get; private set; } = new();
    public GravityBeetleProjectiles Projectiles { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool IgnoresTriadThunderField => Control.Airborne;
    private GravityBeetlePalette dashPalette = new();
    private SteppedShakeControl shake = new();
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = GravityBeetleAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = GravityBeetleAtlas.Sheet;
        base.OnSpawn();
        Control = new(Origin);
        Projectiles = new();
        dashPalette = new();
        ApplyPalette();
        shake = new();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(Control.DashShape);
    protected override Box GetCollisionBox() => Contact.CollisionBox(Control.DashShape);

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (!Exploding) KillOnNextFrame();
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false } || player.Health <= 0) return;
        bool waiting = Control.State == Phase.Waiting;
        if (waiting && !InDopplerRematch && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var cleared) && cleared.Contains(3) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 3)))
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }

        var phase = Control.State;
        var input = new Body.Input(player.Origin, Engine.WorldCameraLeftTop, PlayerGrounded: player.Landed,
            PaletteRestored: dashPalette.Tick(phase), FrameCounter: (byte)Engine.FrameCounter,
            Draw: NextRandom, Terrain: Terrain, DashProbe: CanCapture);
        var result = Control.Tick(Projectiles.Prepare(input), ResolveWeapons);
        if (phase is Phase.DashWindup or Phase.Dashing or Phase.DashStop or Phase.RestoringPalette or Phase.Interrupted)
            ApplyPalette();
        if (waiting && Control.State != Phase.Waiting)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }
        if (Control.State == Phase.Filling || result.ReleasePlayer)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
        }
        if (result.ReleasePlayer)
        {
            OnStartBattle();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
        }
        PlayCue(result.Cue);
        PlayCue(result.DamageCue);
        if (PresentX3DefeatPose(Control.Pose)) return;
        if (result.Shake) shake.Begin(20, 2, 1);
        shake.Advance();
        bool captured = Projectiles.Launch(this, result.Shot) && result.Shot?.Kind == Body.ShotKind.DashContact;
        SyncPosition();
        bool wasVisible = Visible;
        int frame = GravityBeetlePose.BodyFrame(Control);
        Visible = frame >= 0 &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (Visible) SetCurrentAnimationByName("Body", frame);
        Animating = false;
        HitResponse = InCombat ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (wasVisible && result.CheckPlayerContact && !captured &&
            !player.IsCaptured && Contact.Overlaps(Origin, Control.DashShape, player.Hitbox))
            Hurt(player, ContactDamage);
    }

    private bool InCombat => Control.State is >= Phase.Ready and < Phase.Defeated;
    private bool CanCapture(Vector origin, bool right) =>
        Engine.Player is { } player && player.CanBeCapturedBy(this) &&
        Contact.CanDashCapture(origin, right, player.Hitbox, wall: false);

    private static byte NextRandom() => (byte)Engine.RNG.NextValue();

    private static GravityBeetleTerrain.Contact Terrain(Vector next, Vector velocity, bool dash, bool airborne) =>
        GravityBeetleTerrain.ResolveBody(next, velocity, dash, airborne, MaterialAt);

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private void PlayCue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, command, "Gravity Beetle", GetType().FullName,
                command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        ContactDamage = Control.ContactDamage;
    }

    // $04:CB74 tests the first eligible player shot against the post-motion box.
    private void ResolveWeapons()
    {
        SyncPosition();
        if (!Visible) return;
        HitResponse = HitResponse.ACCEPT;
        CheckFirstX3Weapon();
    }

    private static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } attack ? attack.NativeWeaponIndex : null;

    private byte? Response(Sprite attacker) =>
        Column(attacker) is byte column ? Contact.Response(Control.Receiver, column) :
            Control.Receiver == 0x0D ? Contact.Reflect : Control.Receiver == 1 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || !InCombat) return false;
        if (Response(attacker) is byte code && code is 0 or Contact.Reflect)
        {
            Control.TakeHit(Health.Floor(), Column(attacker) ?? byte.MaxValue, code == Contact.Reflect);
            if (attacker is Weapon weapon)
            {
                if (code == Contact.Reflect)
                {
                    weapon.ReflectionSoundGame = SoundGame;
                    weapon.Reflect();
                }
                else NotifyBlockedWeapon(weapon);
            }
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (attacker is X3SaberWeapon { NativeWeaponIndex: 5 })
            return base.GetWeaponDamage(attacker, damage);
        if (damage > 0 && Response(attacker) is byte code)
            return code == Contact.Reflect ? 0 : code;
        return base.GetWeaponDamage(attacker, damage);
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0) return;
        Control.TakeHit(Health.Floor(), Column(attacker) ?? byte.MaxValue);
        if (Health > 0) MakeBlinking(Control.RecoveryTicks);
    }

    private void ApplyPalette() => dashPalette.Apply(Engine.GetPaletteByName(GravityBeetleAtlas.Sheet));

    private void RestorePalette()
    {
        dashPalette.Tick(Phase.Defeated);
        ApplyPalette();
    }

    protected override void OnDying()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        shake = new();
        RestorePalette();
        base.OnDying();
    }

    protected override void OnDeath()
    {
        RestorePalette();
        Projectiles.Interrupt(this);
        base.OnDeath();
    }
}
