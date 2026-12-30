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
using Contact = XSharp.Bosses.X3.VoltCatfishContact;
using Phase = XSharp.Bosses.X3.VoltCatfishPhase;

namespace XSharp.Bosses.X3;

public sealed class VoltCatfish : Boss, ICameraShakeSource
{
    private const string Overlay = "Overlay-5C";
    private SteppedShakeControl shake = new();
    private VoltCatfishSignal signals;
    private byte column;
    private bool reflected;

    public VoltCatfishControl Control { get; private set; } = new();
    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool IgnoresTriadThunderField => Control.Airborne;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);

    protected override int? DamageFlashTicks => Control.FlashTime;

    [Precache]
    internal static void Precache()
    {
        VoltCatfishAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<VoltCatfishShot>();
        Engine.PrecacheEntityAssets<VoltCatfishCharge>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = VoltCatfishAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = VoltCatfishAtlas.Sheet;
        base.OnSpawn();
        Control = new(Origin);
        shake = new();
        signals = VoltCatfishSignal.None;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox;
    protected override Box GetCollisionBox() => Contact.CollisionBox;

    internal void Signal(VoltCatfishSignal signal) => signals |= signal;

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
        var input = new VoltCatfishInput(Engine.WorldCameraLeftTop, player.Origin.X.Floor())
        {
            Rematch = InDopplerRematch,
            AlreadyCleared = previous == Phase.WaitForRoom &&
                Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(5) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 5)),
            TransitionBusy = previous == Phase.WaitForTransition && !player.Landed,
            Signals = signals,
            FreeProjectileSlots = (byte)X3BossProjectiles.FreeSlots(),
            Terrain = Terrain,
            PullBlocked = previous == Phase.Pull && (player.GodMode || player.NoClip ||
                VoltCatfishTerrain.PullBlocked(player.BlockedLeft, player.BlockedRight))
        };
        signals = VoltCatfishSignal.None;
        Control.Step(input, ResolveWeapons, NextBit);
        if (Control.Phase == Phase.Skipped)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (previous == Phase.WaitForRoom)
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }
        if (Control.Phase == Phase.Fill || previous == Phase.Fill)
        {
            InitializeHealth(Control.Health);
            HealthHUD.Visible = true;
            if (Control.Phase == Phase.JumpStart)
            {
                OnStartBattle();
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
            }
        }

        PlayCue(Control.Sound);
        PlayCue(Control.HitSound);
        if (PresentX3DefeatPose(Control.Pose)) return;
        if (Control.ShakeTicks != 0) shake.Begin((byte)Control.ShakeTicks, (byte)(Control.ShakeTicks == 10 ? 1 : 3), 1);
        shake.Advance();
        if (Control.PlayerDeltaX != 0)
            player.Origin = VoltCatfishTerrain.ApplyPull(player.Origin, Control.PlayerDeltaX);

        SyncPosition();
        if (Control.ChargeEffect) VoltCatfishCharge.Start(this);
        for (int i = 0; i < Control.ProjectileCount; i++)
            if (!VoltCatfishShot.Launch(this, Control.Projectile, Control.ProjectileIndex(i))) break;

        Visible = Control.Phase is >= Phase.Drop and < Phase.Defeated &&
            X3ProjectileWindow.Contains(Origin, Engine.WorldCameraLeftTop);
        if (Visible) SetCurrentAnimationByName("Body", Control.Pose);
        Animating = false;
        HitResponse = InCombat ? HitResponse.ACCEPT : HitResponse.IGNORE;
        // $13:F0FE writes rows 6 and 7 during the electric phase.
        PaletteName = previous is >= Phase.ChargeWind and <= Phase.Dash && Control.Phase != Phase.IdleStart
            ? VoltCatfishAtlas.Charged(Engine.FrameCounter) : VoltCatfishAtlas.Sheet;
    }

    private bool InCombat => Control.Phase is >= Phase.IdleStart and < Phase.Defeated;
    private static bool NextBit() => (Engine.RNG.NextValue() & 1) != 0;
    private static VoltCatfishTerrain.Contact Terrain(Vector next, Vector velocity, bool airborne) =>
        VoltCatfishTerrain.ResolveBody(next, velocity, airborne, MaterialAt);

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    private void PlayCue(byte command)
    {
        if (command != 0)
            Engine.PlayNativeSound(SoundGame, command, "Volt Catfish", GetType().FullName,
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
        if (reflected || debit > 0)
            return new(column, (byte)debit, reflected);

        var player = Engine.Player;
        var victim = player.MountedVehicle ?? player;
        if (!player.IsCaptured && Contact.Overlaps(Origin, victim.Hitbox))
            Hurt(victim, ContactDamage);
        return null;
    }

    internal static byte? Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || !InCombat || !Visible) return false;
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
        // $13:EC14. A deflected Fang still debits two HP, including on a lethal hit.
        if (reflected && Contact.IsWeakness(column))
        {
            Health = FixedSingle.Max(0, Health - 2);
            if (Health > 0) MakeBlinking(60);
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
        shake = new();
        PaletteName = VoltCatfishAtlas.Sheet;
        base.OnDying();
    }

    protected override void OnDeath()
    {
        foreach (var shot in Engine.Entities.OfType<VoltCatfishShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove) shot.Kill();
        base.OnDeath();
    }
}
