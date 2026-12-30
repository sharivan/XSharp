using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Contact = XSharp.Bosses.X3.CrushCrawfishContact;

namespace XSharp.Bosses.X3;

public sealed class CrushCrawfish : Boss
{
    internal const string Sheet = "X3.CrushCrawfish";
    private const string Overlay = "Overlay-5B";
    private bool clawReturned;
    private byte column;
    private bool reflected;

    public CrushCrawfishControl Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;

    protected override int? DamageFlashTicks => Control.HitCooldown;

    [Precache]
    internal static void Precache()
    {
        X3DynamicBossAtlas.Precache(Engine, Sheet, "CrushCrawfish", CrushCrawfishControl.EventId,
            0x5F, 0xFE, 0x68, 39, 0);
        Engine.PrecacheEntityAssets<CrushCrawfishShot>();
        Engine.PrecacheEntityAssets<DashSmokeEffect>();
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
        clawReturned = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox;
    protected override Box GetCollisionBox() => Contact.CollisionBox;

    internal void ReturnClaw() => clawReturned = true;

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
            player?.ReleaseCapture(this, Vector.NULL_VECTOR);
            return;
        }

        bool entering = Control.Mode == 0;
        bool holding = player.CaptureOwner == this;
        var input = new CrushCrawfishInput(Engine.WorldCameraLeftTop, player.Origin)
        {
            RequestMusic = Consts.ENABLE_OST,
            Gauntlet = InDopplerRematch,
            SelectedForRematch = InDopplerRematch,
            AlreadyCleared = entering && Control.State == 0 &&
                Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(6) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 6)),
            PlayerGrounded = entering && player.Landed,
            PlayerState = holding ? (byte)0x16 : (byte)0,
            PlayerAlive = holding || player.CanBeCapturedBy(this),
            EscapeInput = holding && Contact.EscapeInput(player.Keys, player.LastKeys),
            Overlap = CanGrab,
            Terrain = Terrain,
            ClawReturned = clawReturned,
            FrameCounter = (int)Engine.FrameCounter,
            ProjectileSlotFree = X3BossProjectiles.FreeSlots() != 0
        };
        clawReturned = false;
        Control.Advance(input, ResolveWeapons, NextBit);
        if (Control.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (Control.EntryCommand != 0)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
        }
        if (entering && (Control.Step == 8 || Control.Mode == 2))
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
            if (Control.Mode == 2) OnStartBattle();
        }
        if (Control.MusicCommand != 0) Engine.PlayNativeMusic(SoundGame, Control.MusicCommand);
        PlayCue(Control.SoundCommand);
        PlayCue(Control.HitSound);
        if (PresentX3DefeatPose(Control.Pose)) return;

        SyncPosition();
        ApplyCapture(player);
        if (Control.DashEffect && Engine.Entities.TryCreate<DashSmokeEffect>(out var dust))
        {
            dust.Target.Origin = Control.DashEffectOrigin;
            dust.Target.Direction = Direction;
            dust.Target.Spawn();
        }
        if (Control.ProjectileCreated) CrushCrawfishShot.Launch(this);
        Visible = (Control.Mode == 2 || Control.State == 4) &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (Visible) SetCurrentAnimationByName("Body", Control.Pose);
        Animating = false;
        HitResponse = Control.Mode == 2 ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private bool CanGrab(Vector next) =>
        Engine.Player.CanBeCapturedBy(this) && Contact.Overlaps(next, Engine.Player.Hitbox);

    private void HurtCaptive(Player player)
    {
        if (!player.DamageCapturedWithEnergy(this, 1, out var cue)) return;
        player.RequestX3CapturePose(this, hurt: true);
        PlayCue(cue ?? 0x0D);
    }

    private void ApplyCapture(Player player)
    {
        // $03:D31A posts the hold before the weapon and contact pass.
        // $D20B can overwrite that request on the very same visit.
        if (Control.GrabStarted && !Control.ReleasePlayer && player.TryCapture(this))
        {
            player.RequestX3CapturePose(this);
            if (!Control.DamageAccepted && !player.Invincible)
                HurtCaptive(player);
        }
        if (player.CaptureOwner != this) return;
        if (Control.HoldPlayer)
        {
            var fraction = player.Origin - player.Origin.RoundToFloor();
            player.SetCapturedPose(this, Control.HeldPlayerOrigin + fraction, hidden: false, allowWeapons: false);
            if (Control.HurtHeldPlayer) HurtCaptive(player);
        }
        if (Control.ReleasePlayer || player.GodMode || player.NoClip || Control.Mode != 2 ||
            Control.State != 0 || Control.Step != 4)
            player.ReleaseCaptureIntoFall(this);
    }

    private static CrushCrawfishTerrain.Contact Terrain(Vector next, Vector velocity) =>
        CrushCrawfishTerrain.ResolveBody(next, velocity, MaterialAt);

    private static bool NextBit() => (Engine.RNG.NextValue() & 1) != 0;
    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private void PlayCue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, command, "Crush Crawfish", GetType().FullName,
                command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.Velocity;
        ContactDamage = Control.ContactDamage;
    }

    private Contact.ResolvedHit? ResolveWeapons()
    {
        SyncPosition();
        reflected = false;
        column = byte.MaxValue;
        if (!Visible) return null;
        CheckFirstX3Weapon();
        int debit = Control.Health - Health.Floor();
        Contact.ResolvedHit? hit = reflected || debit > 0 ? new(column, (byte)debit, reflected) : null;
        var player = Engine.Player;
        var victim = player.MountedVehicle ?? player;
        if (!Control.GrabStarted && !Control.HoldPlayer && !player.IsCaptured &&
            Contact.AllowsBodyContact(hit) && Contact.Overlaps(Origin, victim.Hitbox))
            Hurt(victim, ContactDamage);
        return hit;
    }

    internal static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || Control.Mode != 2 || !Visible) return false;
        column = Column(attacker) ?? byte.MaxValue;
        byte response = column != byte.MaxValue ? Contact.Response(Control.Receiver, column) :
            Control.Receiver == 0x0D ? Contact.Reflect : Control.Receiver == 1 ? (byte)0 : (byte)1;
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
        reflected = response == Contact.Reflect;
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
        ReleaseCaptures();
        PaletteName = Sheet;
        base.OnDying();
    }

    private void ReleaseCaptures()
    {
        var player = Engine.Player;
        player?.ReleaseCapture(this, Vector.NULL_VECTOR);
        if (player?.CaptureOwner is CrushCrawfishShot shot && shot.Owner == this)
            player.ReleaseCapture(shot);
    }

    protected override void OnDeath()
    {
        ReleaseCaptures();
        foreach (var shot in Engine.Entities.OfType<CrushCrawfishShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove) shot.Kill();
        base.OnDeath();
    }
}
