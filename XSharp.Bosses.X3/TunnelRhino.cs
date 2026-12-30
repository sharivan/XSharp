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
using XSharp.Engine.Levels;
using Phase = XSharp.Bosses.X3.TunnelRhinoControl.Phase;
using Contact = XSharp.Bosses.X3.TunnelRhinoContact;

namespace XSharp.Bosses.X3;

public sealed class TunnelRhino : Boss, ICameraShakeSource
{
    internal const string Sheet = "X3.TunnelRhino";
    internal const string Overlay = "Overlay-5D";
    internal const string DrillPalette = Sheet + ".Drills";
    private SteppedShakeControl shake = new();
    private TunnelRhinoPalette palette = new();
    private byte column;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(shake.Offset, 0);

    public TunnelRhinoControl Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;

    protected override int? DamageFlashTicks => Control.FlashTicks;

    [Precache]
    internal static void Precache()
    {
        X3DynamicBossAtlas.Precache(Engine, Sheet, "TunnelRhino", 0x55,
            0x1D, 0x3E, 0x25, 39, 0, DrillPalette);
        Engine.PrecacheEntityAssets<TunnelRhinoDrill>();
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
        shake = new();
        palette = new();
        palette.Apply(Engine.GetPaletteByName(Sheet));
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
        if (player is not { Alive: true, Dying: false } || player.Health <= 0)
        {
            player?.EndEncounterHold(this);
            return;
        }

        var previous = Control.State;
        bool held = player.EncounterHeld;
        var output = Control.Tick(new()
        {
            Camera = Engine.WorldCameraLeftTop,
            Player = player.Origin,
            RequestMusic = Consts.ENABLE_OST,
            Rematch = InDopplerRematch,
            CorrectRoom = InDopplerRematch,
            AlreadyDefeated = previous == Phase.Room && Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(7) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 7)),
            PlayerGrounded = player.Landed,
            PlayerState = held ? 0x1E : player.WallSliding && !player.GodMode && !player.NoClip ? 0x12 : 0,
            PlayerBusy = player.IsCaptured,
            PaletteBusy = palette.Advance(previous),
            FrameCounter = (int)Engine.FrameCounter,
            Probe = Probe,
            Overlap = Overlap,
            FreeSlots = X3BossProjectiles.FreeSlots(),
            ResolveHit = ResolveWeapons,
            NextRandom = static () => (byte)Engine.RNG.NextValue()
        });
        if (Control.State == Phase.Dismissed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (output.EntryCommand != 0)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
        }
        if (Control.State == Phase.Fill || previous == Phase.Fill)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
            if (output.ReleasePlayer) OnStartBattle();
        }
        if (output.Music is int music) Engine.PlayNativeMusic(SoundGame, (byte)music);
        foreach (int cue in output.Sounds) PlayCue((byte)cue);
        if (PresentX3DefeatPose(Control.Frame)) return;

        // $3F:EB66 restrains a wall slide ($12). Carry slots can still write XY.
        if (output.LockPlayer && output.EntryCommand == 0) player.BeginEncounterHold(this);
        if (output.ReleasePlayer || player.GodMode || player.NoClip)
            player.EndEncounterHold(this);
        if (output.RotatePalette || output.RestorePalette) palette.Apply(Engine.GetPaletteByName(Sheet));
        if (output.ShakeTicks != 0)
            shake.Begin((byte)output.ShakeTicks, output.ShakeTicks == 50 ? (byte)2 : (byte)3, 1);
        shake.Advance();
        SyncPosition();
        if (output.DashEffect && Engine.Entities.TryCreate<DashSmokeEffect>(out var dust))
        {
            dust.Target.Origin = output.DashEffectOrigin;
            dust.Target.Direction = Direction;
            dust.Target.Spawn();
        }
        foreach (var drill in output.Drills) TunnelRhinoDrill.Launch(this, drill);
        Visible = Control.State is not (Phase.Room or Phase.WaitForPlayer) &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (Visible) SetCurrentAnimationByName("Body", Control.Frame);
        Animating = false;
        HitResponse = Control.State >= Phase.ChargeStart ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private TunnelRhinoControl.Terrain Probe(Vector origin) =>
        TunnelRhinoTerrain.ResolveBody(origin, Control.StoredVelocity, MaterialAt);

    private static bool Overlap(Vector origin) => Contact.Overlaps(origin, Engine.Player.Hitbox);

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal void PlayCue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, command, "Tunnel Rhino", GetType().FullName,
                command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.StoredVelocity;
        ContactDamage = Control.ContactDamage;
    }

    private (int Weapon, int Damage) ResolveWeapons(int receiver)
    {
        SyncPosition();
        column = byte.MaxValue;
        if (!Visible) return (column, 0);
        CheckFirstX3Weapon();
        int debit = Control.Health - Health.Floor();
        var player = Engine.Player;
        var victim = player.MountedVehicle ?? player;
        if (Contact.AllowsBodyContact(Health.Floor(), 0, player.IsCaptured) && Contact.Overlaps(Origin, victim.Hitbox))
            Hurt(victim, ContactDamage);
        return (column, debit);
    }

    internal static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || Control.State < Phase.ChargeStart || !Visible) return false;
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
        Engine.Player?.EndEncounterHold(this);
        shake = new();
        palette = new();
        palette.Apply(Engine.GetPaletteByName(Sheet));
        PaletteName = Sheet;
        base.OnDying();
    }

    protected override void OnDeath()
    {
        Engine.Player?.EndEncounterHold(this);
        foreach (var drill in Engine.Entities.OfType<TunnelRhinoDrill>().ToArray())
            if (drill.Owner == this && !drill.MarkedToRemove) drill.Kill();
        base.OnDeath();
    }
}
