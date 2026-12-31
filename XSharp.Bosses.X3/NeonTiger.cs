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
using Phase = XSharp.Bosses.X3.NeonTigerPhase;
using Contact = XSharp.Bosses.X3.NeonTigerContact;

namespace XSharp.Bosses.X3;

public sealed class NeonTiger : Boss
{
    internal const string Sheet = "X3.NeonTiger";
    internal const string Overlay = "Overlay-59";
    internal const string ShotPalette = Sheet + ".Shot";
    private byte column;

    public NeonTigerControl Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool IgnoresTriadThunderField => Control.Flight;

    protected override int? DamageFlashTicks => Control.Invulnerability;

    [Precache]
    internal static void Precache()
    {
        X3DynamicBossAtlas.Precache(Engine, Sheet, "NeonTiger", 0x56,
            0x26, 0x122, 0x79, 46, 6);
        NeonTigerPalette.Precache(Engine);
        Engine.PrecacheEntityAssets<NeonTigerShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = Sheet;
        base.OnSpawn();
        Control = new(Origin);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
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

        var previous = Control.Phase;
        var output = Control.Advance(new(player.Origin, Engine.WorldCameraLeftTop)
        {
            Rematch = InDopplerRematch,
            RematchSelected = InDopplerRematch,
            AlreadyCleared = previous == Phase.Waiting && Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(8) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 8)),
            PlayerGrounded = previous == Phase.Preparing && player.Landed,
            PlayerUnavailable = player.IsCaptured || player.EncounterHeld,
            GuardRequested = Contact.GuardRequested(Engine.SelectedSpecialWeapon == null, player.ChargedBusterActive),
            PoolFull = X3BossProjectiles.FreeSlots() == 0,
            Probe = static (position, velocity, flight) => NeonTigerTerrain.Resolve(position, velocity, flight, MaterialAt),
            ResolveHit = ResolveWeapons,
            NextRandom = static () => (byte)Engine.RNG.NextValue()
        });
        if (Control.Phase == Phase.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (previous == Phase.Waiting && Control.Phase == Phase.Preparing)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }
        if (Control.Phase == Phase.Filling || previous == Phase.Filling)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
            if (Control.Phase == Phase.Combat)
            {
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
                OnStartBattle();
            }
        }
        PlayCue(output.Sound);
        PlayCue(output.HitSound);
        if (PresentX3DefeatPose(Control.Pose)) return;

        SyncPosition();
        if (output.Projectile is { } shot) NeonTigerShot.Launch(this, shot);
        if (Visible && output.CheckPlayerContact)
        {
            var victim = player.MountedVehicle ?? player;
            if (Contact.Overlaps(Origin, victim.Hitbox)) Hurt(victim, ContactDamage);
        }
        Visible = Control.Phase >= Phase.Falling &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (Visible) SetCurrentAnimationByName("Body", Control.Pose);
        // $13:E3E8 reads $09CB. The independent hit flash reads $09CC.
        PaletteName = NeonTigerPalette.Body(Control, player.X3TaskCounter);
        Animating = false;
        HitResponse = Control.Phase == Phase.Combat ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private void PlayCue(int command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, (byte)command, "Neon Tiger", GetType().FullName,
                command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        ContactDamage = Control.ContactDamage;
    }

    private (int Weapon, int Damage) ResolveWeapons()
    {
        SyncPosition();
        column = byte.MaxValue;
        if (!Visible) return (column, 0);
        CheckFirstX3Weapon();
        return (column, Control.Health - Health.Floor());
    }

    internal static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || Control.Phase != Phase.Combat || !Visible) return false;
        column = Column(attacker) ?? byte.MaxValue;
        byte response = column != byte.MaxValue ? Contact.Response(Control.Receiver, column) :
            Control.Receiver == 0x0D ? Contact.Reflect : Control.Receiver == 1 ? (byte)0 : (byte)1;
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
        bool reflected = response == Contact.Reflect;
        if (attacker is Weapon weapon)
        {
            if (reflected)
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
        damage > 0 && Column(attacker) is byte index ? Contact.Response(Control.Receiver, index) :
            base.GetWeaponDamage(attacker, damage);

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (Health > 0 && damage > 0) MakeBlinking(60);
    }

    protected override void OnDying()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        PaletteName = Sheet;
        base.OnDying();
    }

    protected override void OnDeath()
    {
        foreach (var shot in Engine.Entities.OfType<NeonTigerShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove) shot.Kill();
        base.OnDeath();
    }
}
