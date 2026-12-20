using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X1.StormEaglePhase;

namespace XSharp.Bosses.X1;

public sealed class Eagle : Boss
{
    internal StormEagleControl Control { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool UseX1DefeatSequence => Engine.Player?.Physics is StrictMegaManXPhysicsProfile;
    private NativeSpriteAnimation animation;
    private int selector, ticks;
    private byte? pendingHealth;

    [Precache]
    internal static void Precache()
    {
        EagleAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<EagleShot>();
        Engine.PrecacheEntityAssets<EagleWind>();
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x2E, 0x1E);
        if (Engine.CurrentStage == 10)
        {
            Engine.PrecacheEntityAssets<X1FortressMusicReturn>();
            Engine.PrecacheNativeMusic(OriginalGame.X1, 0x1B);
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = EagleAtlas.Sheet;
        SetAnimationNames("Body", "Dive");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        Control.Initialize(Engine.CurrentStage == 10, Origin);
        animation = new();
        selector = -1;
        pendingHealth = null;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 4;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-11, -20), (11, 24));
    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-14, -23), (14, 27));

    internal static void PlayCue(byte command) => Engine.PlayNativeSound(OriginalGame.X1, command, "Storm Eagle",
        typeof(Eagle).FullName, "Common", channelIndex: command == 0x0C ? 0 : null);

    internal static byte Sample(X1TerrainSample p) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE);

    private Vector? Land(Vector point)
    {
        var result = X1EnemyTerrain.Resolve(point, (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
            -256, 0, 255, Control.FacesRight, new(0, 2, 14, 25, 8), Sample);
        return (result.Contact & 4) != 0 ? result.Origin : null;
    }

    private static ushort RandomWord() => (ushort)Engine.RNG.NextAccumulatorValue();

    protected override void OnThink()
    {
        bool dying = Exploding;
        base.OnThink();
        if (dying)
        {
            if (Exploding) return;
            var end = Control.Advance(new(default, default, DefeatFinished: true), RandomWord);
            if (end.ChangeCameraBounds)
            {
                EagleRoom.SetBounds(Origin, Control.MinCameraX, Control.MaxCameraX);
                if (Engine.Checkpoints.Count > 2) Engine.RecordRespawnCheckpoint(Engine.Checkpoints[2]);
                if (Consts.ENABLE_OST) X1FortressMusicReturn.Start(end.Music);
            }
            KillOnNextFrame();
            return;
        }

        var player = Engine.Player;
        if (player is not { Alive: true }) return;
        if (Control.Phase == Phase.Admission && !TryBeginPlacedEncounter(Control.Refight)) return;
        var input = new StormEagleInput(player.Origin, Engine.Camera.LeftTop, MusicEnabled: Consts.ENABLE_OST);
        var result = Control.Advance(input, RandomWord, Land, AfterMotion);
        if (result.Music != 0) Engine.PlayNativeMusic(SoundGame, result.Music);
        if (result.Sound != 0) PlayCue(result.Sound);
        if (result.HitCue) PlayCue(0x13);
        if (result.ChangeCameraBounds) EagleRoom.SetBounds(Origin, Control.MinCameraX, Control.MaxCameraX);
        if (result.ReleasePlayer) OnStartBattle();
        if (result.HealthTick) HealthHUD.Visible = true;
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.Selector < 0) return;
        SyncMotion();
        if (result.StartDefeat)
        {
            Die();
            return;
        }

        var target = player.MountedVehicle ?? player;
        if (!IgnoreShots && !player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox))
            Hurt(target, ContactDamage);
    }

    private void SyncMotion()
    {
        Direction = Control.FacesRight ? Direction.RIGHT : Direction.LEFT;
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.StoredVelocity;
        bool dive = Control.Selector == 2;
        if (selector != Control.Selector || ticks > Control.PoseTick)
        {
            selector = Control.Selector;
            animation.Set(dive ? EagleAtlas.DiveScripts : EagleAtlas.Scripts, selector, EagleAtlas.Read);
            ticks = 0;
        }
        while (ticks < Control.PoseTick)
        {
            animation.Advance(0xAF0000, EagleAtlas.Read);
            ticks++;
        }
        SetCurrentAnimationByName(dive ? "Dive" : "Body", animation.Frame);
        Animating = false;
        Visible = true;
        PaletteName = Control.HitCooldown > 0 && (Control.HitCooldown & 3) == 0 ? "flashingPalette" : EagleAtlas.Sheet;
    }

    private byte? AfterMotion(StormEagleStep step)
    {
        PlaceWithoutCollision(Control.Origin);
        Direction = Control.FacesRight ? Direction.RIGHT : Direction.LEFT;
        if (step.Request == StormEagleEmission.WindEffect)
            EagleWind.Emit(step.RequestOrigin, step.RequestFacesRight);
        else if (step.Request != StormEagleEmission.None)
            EagleShot.Emit(step.Request, step.RequestOrigin, step.RequestFacesRight);
        if (step.PlayerShiftX != 0) Engine.Player.Origin += (step.PlayerShiftX, 0);
        HitResponse = HitResponse.ACCEPT;
        if (!pendingHealth.HasValue && !Engine.Player.Dying) CheckOriginalWeapons(stopAfterContact: true);
        var hp = pendingHealth;
        pendingHealth = null;
        return hp;
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    internal static ReadOnlySpan<byte> Damage =>
        [1, 1, 2, 2, 32, 2, 2, 1, 3, 1, 1, 1, 1, 1, 1, 1, 2, 0, 2, 2, 2, 2, 2, 2, 1, 1, 1, 127, 1, 1];

    private static int Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < 30 } native ? native.NativeWeaponIndex : -1;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Exploding || IgnoreShots || Control.Phase < Phase.BeginAttack || pendingHealth.HasValue) return false;
        if (Control.ReceiverRow == 5 && Column(attacker) != 27)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Column(attacker) is >= 0 and var column
            ? Damage[column] : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0) pendingHealth = (byte)System.Math.Max(0, Health.Floor());
    }

    protected override bool OnBreak() => false;
}
