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
using Body = XSharp.Bosses.X3.ToxicSeahorseControl;
using Contact = XSharp.Bosses.X3.ToxicSeahorseContact;

namespace XSharp.Bosses.X3;

public sealed class ToxicSeahorse : Boss
{
    private const string Overlay = "Overlay-5E";

    protected override int? DamageFlashTicks => Control.FlashTime;

    [Precache]
    internal static void Precache()
    {
        ToxicSeahorseAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<ToxicSeahorseProjectile>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    public Body Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool IgnoresTriadThunderField => Control.Airborne;
    private ToxicSeahorsePalette palette = new();
    private byte lastColumn;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = ToxicSeahorseAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = ToxicSeahorseAtlas.Sheet;
        base.OnSpawn();
        Control = new(Origin);
        RestorePalette();
        CanGoOutOfMapBounds = true;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox;
    protected override Box GetCollisionBox() => Contact.CollisionBox;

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
        bool cleared = Control.Mode == 0 && Control.Action == 0 &&
            Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(4) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 4));
        var input = new Body.Input(player.Origin.X.Floor(), Engine.WorldCameraLeftTop,
            Rematch: InDopplerRematch, RematchSlot: 7, Cleared: cleared,
            EntryReady: player.Landed, FreeProjectiles: X3BossProjectiles.FreeSlots(),
            PaletteComplete: palette.Tick(Control), Terrain: Terrain);
        var result = Control.Step(input, NextRandom, ResolveWeapons);
        if (result.Remove)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (result.BeginRoom)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }
        if (Control.Mode == 0 && Control.Substep == 8 || result.BeginFight)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
        }
        if (result.BeginFight)
        {
            OnStartBattle();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
        }
        if (result.Sound is byte cue) PlayCue(cue);
        if (result.HitSound is byte hit) PlayCue(hit);
        if (PresentX3DefeatPose(Control.Pose)) return;
        if (result.PollPalette) ApplyPalette();
        SyncPosition();
        ToxicSeahorseProjectile.Launch(this, result.FirstShot);
        ToxicSeahorseProjectile.Launch(this, result.SecondShot);
        Visible = (Control.Mode != 0 || Control.Action == 4) &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (Visible) SetCurrentAnimationByName("Body", Control.Pose);
        Animating = false;
        HitResponse = Control.Mode == 2 && Visible ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private static byte NextRandom() => (byte)Engine.RNG.NextValue();

    private static ToxicSeahorseTerrain.Contact Terrain(Vector next, Vector velocity, bool airborne) =>
        ToxicSeahorseTerrain.ResolveBody(next, velocity, airborne, MaterialAt);

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal static void PlayCue(byte command) =>
        Engine.PlayNativeSound(OriginalGame.X3, command, "Toxic Seahorse", typeof(ToxicSeahorse).FullName,
            command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        ContactDamage = Control.ContactDamage;
    }

    // $13:E641 resolves the action first, then scans with the previous visibility flag.
    private Contact.ResolvedHit? ResolveWeapons()
    {
        SyncPosition();
        if (!Visible) return null;
        CheckFirstX3Weapon();
        int debit = Control.Health - Health.Floor();
        if (debit > 0) return new(lastColumn, (byte)debit, false);

        // A reflected shot leaves a zero result. The player pass still runs.
        var player = Engine.Player;
        var victim = player.MountedVehicle ?? player;
        if (!player.IsCaptured && Contact.Overlaps(Origin, victim.Hitbox))
            Hurt(victim, ContactDamage);
        return null;
    }

    private static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } attack ? attack.NativeWeaponIndex : null;

    private byte? Response(Sprite attacker) =>
        Column(attacker) is byte column ? Contact.Response(Control.Receiver, column) :
            Control.Receiver == 0x0D ? Contact.Reflect : Control.Receiver == 1 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || Control.Mode != 2 || !Visible) return false;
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
        lastColumn = Column(attacker) ?? byte.MaxValue;
        if (Health > 0 && Control.CurrentMove != Body.Move.Stagger) MakeBlinking(60);
    }

    private void ApplyPalette() => palette.Apply(Engine.GetPaletteByName(ToxicSeahorseAtlas.Sheet));

    private void RestorePalette()
    {
        palette.Reset();
        ApplyPalette();
    }

    protected override void OnDying()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        RestorePalette();
        base.OnDying();
    }

    protected override void OnDeath()
    {
        RestorePalette();
        ToxicSeahorseProjectile.Interrupt(this);
        base.OnDeath();
    }
}
