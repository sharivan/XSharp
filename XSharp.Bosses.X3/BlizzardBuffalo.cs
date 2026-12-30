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
using Body = XSharp.Bosses.X3.BlizzardBuffaloControl;
using Contact = XSharp.Bosses.X3.BlizzardBuffaloContact;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

namespace XSharp.Bosses.X3;

public sealed class BlizzardBuffalo : Boss, ICameraShakeSource
{
    private const string Overlay = "Overlay-5F";

    // The $52 body keeps +$12 = 6 through $03:CC5F and the horn carry.
    protected override byte? OriginalObjectQueue => 6;

    // $03:CD87 returns from $02:E0BA into $02:E0E6 on the same visit.
    protected override X3DefeatSchedule X3Defeat => new(60 + 1);

    protected override string DamageFlashPaletteName => BlizzardBuffaloAtlas.Sheet + ".Hit";

    protected override int? DamageFlashTicks => Control.FlashTicks;

    [Precache]
    internal static void Precache()
    {
        BlizzardBuffaloAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<BlizzardProjectile>();
        Engine.PrecacheEntityAssets<BlizzardMovementEffect>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    private BlizzardBuffaloGrab grab = new();
    private SteppedShakeControl shake = new();
    public Body Control { get; private set; } = new(default);
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(shake.Offset, 0);
    public bool ShatteringIce => shake.Active;
    internal bool FreezeRequested { get; set; }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = BlizzardBuffaloAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = BlizzardBuffaloAtlas.Sheet;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Control = new(Origin, rematch: InDopplerRematch);
        acceptedHit = FreezeRequested = false;
        shake = new();
    }

    protected override void DoPhysics() { } // The controller resolves the moving body in its own pass.
    protected override void OnPlayBossBattleOST() { } // The introduction and fight have their own X3 cues.
    protected override Box GetHitbox() => Contact.Hitbox;
    protected override Box GetCollisionBox() => Contact.Hitbox;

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
        if (player is not { Alive: true, Dying: false } || player.Health <= 0)
        {
            grab.Release(this);
            return;
        }

        var input = new Body.Input(Engine.WorldCameraLeftTop, player.Origin,
            AlreadyCleared: Control.State == Phase.Waiting && Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var cleared) && cleared.Contains(2) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 2)),
            MusicEnabled: Consts.ENABLE_OST, Terrain: Terrain,
            ProjectileSlotAvailable: Control.State is not (Phase.Throwing or Phase.PreparingBeam) || BlizzardProjectile.HasFreeSlot());
        input = grab.Prepare(this, player, Control, input, Control.State == Phase.GrabRun &&
            Contact.CanGrab(Control.Origin + Control.Velocity, player.Hitbox, input.PlayerDefeated));

        var result = Control.Advance(input, NextRandom, ResolveWeapons);
        grab.Apply(this, player, Control, result);
        BlizzardMovementEffect.Dispatch(this, result);
        if (result.Remove)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (result.LockPlayer)
        {
            player.InputLocked = true;
            player.Invincible = true;
            player.StopMoving();
        }
        if (Control.State == Phase.Filling || result.UnlockPlayer)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
        }
        if (result.UnlockPlayer) OnStartBattle();
        if (result.Song != 0) Engine.PlayNativeMusic(SoundGame, result.Song);
        PlayCue(result.Cue);
        if (PresentX3DefeatPose(Control.Frame)) return;

        if (result.Shot is { } shot) BlizzardProjectile.TryLaunch(this, shot);
        if (result.Shake) shake.Begin(40, 2, 1);
        shake.Advance();
        SyncPosition();
        bool wasVisible = Visible;
        Visible = Control.Visible;
        SetCurrentAnimationByName("Body", Control.Frame);
        Animating = false;
        HitResponse = Visible && Control.State >= Phase.WaitingForAction ? HitResponse.ACCEPT : HitResponse.IGNORE;
        if (wasVisible && Control.State is >= Phase.WaitingForAction and not (Phase.Carrying or Phase.ReleasedRun) &&
            !result.UnlockPlayer && !acceptedHit && ContactDamage > 0 && Contact.Overlaps(Origin, player.Hitbox))
            Hurt(player, ContactDamage);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.Facing;
        Velocity = Control.Velocity;
        ContactDamage = Control.ContactDamage;
    }

    private static byte NextRandom() => (byte)Engine.RNG.NextValue();

    private static BlizzardBuffaloTerrain.Contact Terrain(Vector origin, Vector movement) =>
        BlizzardBuffaloTerrain.Resolve(origin, movement, MaterialAt);

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private void PlayCue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, command, "Blizzard Buffalo", GetType().FullName,
                command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private bool acceptedHit;

    // $03:CA0D tests the weapons before passive body contact. The first
    // overlap ends this scan, even if the current receiver deflects the shot.
    private void ResolveWeapons()
    {
        acceptedHit = false;
        SyncPosition();
        if (!Control.Visible) return;
        HitResponse = HitResponse.ACCEPT;
        CheckFirstX3Weapon();
    }

    private static byte? WeaponColumn(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } attack ? attack.NativeWeaponIndex : null;

    private byte? Response(Sprite attacker) =>
        WeaponColumn(attacker) is byte column ? Contact.Response(Control.Receiver, column) :
            Control.Receiver == 0x0D ? Contact.Reflect : Control.Receiver == 1 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding) return false;
        if (Response(attacker) is byte code && code is 0 or Contact.Reflect)
        {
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
        // $04:CF7B latches column 05 from the accepted beam's receiver.
        // OnHurt asks for it after OnDamaged has installed the flash row.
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
        acceptedHit = true;
        var result = Control.AcceptHit(new(Health.Floor(), WeaponColumn(attacker) ?? byte.MaxValue));
        if (result.Release || result.StartDefeat) grab.Release(this);
        PlayCue(result.DamageCue);
        if (Health > 0) MakeBlinking(60);
    }

    protected override void OnDying()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        grab.Release(this);
        BlizzardProjectile.Interrupt(this);
        shake = new();
        base.OnDying();
    }

    protected override void OnDeath()
    {
        grab.Release(this);
        BlizzardProjectile.Interrupt(this);
        base.OnDeath();
    }
}
