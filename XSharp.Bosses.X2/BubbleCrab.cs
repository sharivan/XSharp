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
using Body = XSharp.Bosses.X2.BubbleCrabControl;
using Phase = XSharp.Bosses.X2.BubbleCrabControl.Phase;
using Event = XSharp.Bosses.X2.BubbleCrabControl.Event;
using Contact = XSharp.Bosses.X2.BubbleCrabContact;

namespace XSharp.Bosses.X2;

public sealed class BubbleCrab : X2Maverick, Body.IHost, IDynamicWaterSource, IX2BackgroundHold
{
    public override byte RematchCheckpoint => 4;
    private const string Overlay = "Overlay-5D";
    private EntityReference<BubbleCrabBarrier>? barrier;
    private BubbleCrabWater? water;
    private Body.Hit? pendingHit;
    public BubbleCrabBarrier? Shield => barrier?.Target;
    public int Waterline => water?.SharedWaterline ?? 0;
    bool IX2BackgroundHold.BackgroundHeld => Control.BackgroundHeld;
    internal bool ShotDetached { get; set; }
    public bool ClearSummons { get; private set; }
    public Body Control { get; private set; } = Body.Start();
    public bool Rematch { get; set; }
    public override bool ControlsDoorIntroduction => !Rematch;

    // Task $06 continues the enemy and water passes during the death
    // burst. The player slot has already retired by then. Do not use it
    // to revoke a room which this live boss already owns.
    private bool HoldingDeathScene => Engine.Boss == this && Engine.Player is { Dying: true } &&
        Engine.IsX2RematchRoom(RematchCheckpoint);

    // $06:AC44 points to this one camera page. Adjacent rooms can expose
    // the same event column before the player has entered the Crab arena.
    private bool InRematchRoom => Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 12 &&
        Engine.Camera.LeftTop == new Vector(256, 1024) && (HoldingDeathScene || Engine.Player is { Alive: true } player &&
        player.Origin.X >= 256 && player.Origin.X < 512 && player.Origin.Y >= 1024 && player.Origin.Y < 1248);

    // Admission uses the selected checkpoint and can start while X
    // descends. The previously installed water writer still has its own
    // camera page and lifetime, including after a saved-room restore.
    private bool InRematchEncounter => Engine.IsX2RematchRoom(RematchCheckpoint) &&
        Engine.CurrentCheckpoint is { } point && Engine.Camera.LeftTop == point.CameraPos &&
        (HoldingDeathScene || Engine.Player is { Alive: true } player && (player.PlayerSpawning || point.Hitbox.Contains(player.Origin)));

    public override bool CanSpawnFromProximity() => base.CanSpawnFromProximity() &&
        (!Rematch || InRematchEncounter && !Engine.BossBattle);
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    [Precache]
    internal static void Precache()
    {
        BubbleCrabAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<BubbleCrabShot>();
        Engine.PrecacheEntityAssets<BubbleCrabEffect>();
        Engine.PrecacheEntityAssets<BubbleCrabBarrier>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = BubbleCrabAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = BubbleCrabAtlas.Sheet;
        base.OnSpawn();
        bool cleared = !Rematch && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(3) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 3));
        Control = Body.Start(rematch: Rematch, cleared: cleared, fractionX: (byte)(Origin.X.RawValue >> 8),
            fractionY: (byte)(Origin.Y.RawValue >> 8));
        ShotDetached = ClearSummons = false;
        pendingHit = null;
        barrier = null;
        water = null;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(false, Control.Expanded);
    protected override Box GetCollisionBox() => Contact.CollisionBox(false);

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal static byte Draw() => (byte)Engine.RNG.NextValue();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Bubble Crab",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    protected override void OnThink()
    {
        bool exploding = Exploding;
        base.OnThink();
        if (exploding && !Exploding)
        {
            Control.Advance(default(Body.Input) with { DefeatComplete = true }, this);
            KillOnNextFrame();
            return;
        }
        var player = Engine.Player;
        if (player == null) return;
        if (Control.Rematch)
        {
            if (!InRematchEncounter)
            {
                Engine.FinishBossEncounter(this);
                RetireForProximity();
                return;
            }
            if (Control.State == Phase.Entry && AwaitFortressAdmission()) return;
        }
        var camera = Engine.Camera.LeftTop;
        ushort top = (ushort)camera.Y.Floor();
        var priorWater = water;
        Control.Advance(new((ushort)camera.X.Floor(), top, (ushort)player.Origin.X.Floor(),
            (ushort)Waterline, (byte)Engine.FrameCounter,
            Waiting: Control.Rematch && Engine.X2ObjectGraphicsBusy,
            PlayerAlive: player.Alive && !player.Dying && player.Health > 0, ShotDetached: ShotDetached,
            ActiveSummons: BubbleCrabShot.ActiveSummons(this)), this);
        priorWater?.Advance(top, Control.State == Phase.Defeat);
        if (Control.State == Phase.Removed)
        {
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (Control.State == Phase.Waiting) return;
        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.State == Phase.Fill) HealthHUD.Visible = true;
        SyncPosition();
        SetCurrentAnimationByName("Body", Control.Frame);
        Animating = false;
        if (!Exploding)
        {
            Visible = true;
            PaletteName = Control.State == Phase.Battle && Control.HitTimer > 0 && (Engine.FrameCounter & 2) != 0
                ? "flashingPalette" : Control.BarrierActive ? BubbleCrabAtlas.Shielded : BubbleCrabAtlas.Sheet;
        }
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(FromQ8(Control.X, Control.Y));
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Velocity = Control.State == Phase.Defeat ? Vector.NULL_VECTOR : FromQ8(Control.Horizontal, -Control.Upward);
        ContactDamage = Control.State == Phase.Battle ? 3 : 0;
        UpdateReceiver();
    }

    internal void UpdateReceiver()
    {
        HitResponse = Control.State == Phase.Battle && !Control.BodyProtected ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    bool Body.IHost.HasBarrierSlot => Shield is { Alive: true, MarkedToRemove: false };
    byte Body.IHost.NextRandom() => Draw();
    Body.Terrain Body.IHost.Resolve(int previousX, int previousY, int movedX, int movedY, short upward, bool right) =>
        BubbleCrabTerrain.Resolve(previousX, previousY, movedX, movedY, upward, right, Control.Flight, MaterialAt);

    bool Body.IHost.TouchPlayer(Body.Receiver receiver)
    {
        if (!receiver.Barrier) SyncPosition();
        var victim = Engine.Player.MountedVehicle ?? Engine.Player;
        if (!Contact.Overlaps(receiver, victim.Hitbox)) return false;
        Sprite source = receiver.Barrier ? Shield! : this;
        // $07:C2F9..C300 latches a nonzero $08:D752 result. Both Crab
        // receivers deal positive damage. An immune player or vehicle
        // can overlap the claws without accepting a hit.
        var before = victim.Health;
        source.Hurt(victim, receiver.Damage);
        return victim.Health < before;
    }

    Body.Hit? Body.IHost.ReceiveWeapon(Body.Receiver receiver)
    {
        if (receiver.Barrier) return Shield?.ReceiveWeapon();
        if (pendingHit == null) SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        var hit = pendingHit;
        pendingHit = null;
        return hit;
    }

    bool Body.IHost.TryLinkedShot()
    {
        ShotDetached = false;
        return BubbleCrabShot.TryLinkedShot(this);
    }
    void Body.IHost.RequestSpreadShot(short horizontal, short upward) =>
        BubbleCrabShot.RequestSpreadShot(this, horizontal, upward);
    void Body.IHost.RequestSummon(byte pattern, byte index) => BubbleCrabShot.RequestSummon(this, pattern, index);

    void Body.IHost.Notify(Event signal)
    {
        switch (signal)
        {
            case Event.LockPlayer:
                Engine.Player.InputLocked = Engine.Player.Invincible = true;
                Engine.Player.StopMoving();
                break;
            case Event.StageEntry:
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
                break;
            case Event.InitializeBarrier:
                SyncPosition();
                barrier = BubbleCrabBarrier.Create(this);
                break;
            case Event.EntryEffect:
                // Inherit the moving $1F40 word, or zero on direct entry.
                // The stage's fallback BG3 scroll is not a physical surface.
                var view = Engine.Camera.LeftTop;
                water = BubbleCrabWater.Start((ushort)view.Y.Floor(),
                    (ushort)(DynamicWater?.GetSurfaceY(view) ?? 0));
                break;
            case Event.LandingEffect: BubbleCrabEffect.Request(this, false); break;
            case Event.SummonEffect: BubbleCrabEffect.Request(this, true); break;
            case Event.ChallengeCue: PlayCue(0x75); break;
            case Event.HealthCue: PlayCue(0x15); break;
            case Event.GuardCue: PlayCue(0x72); break;
            case Event.ShotCue: PlayCue(0x3F); break;
            case Event.BarrierCue: PlayCue(0x71); break;
            case Event.HitCue: PlayCue(0x21); break;
            case Event.ReleasePlayer:
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
                OnStartBattle();
                break;
            case Event.ClearSummons: ClearSummons = true; break;
            case Event.CancelClear: ClearSummons = false; break;
            case Event.StartDefeat:
                ClearSummons = true;
                ClearChildren(defeated: true);
                Die();
                break;
        }
    }

    private bool InWaterRegion(Vector position) =>
        (!Control.Rematch || InRematchRoom && position.Y >= 1024) &&
        position.Y < Engine.Camera.LeftTop.Y + 256 &&
        position.X >= Engine.Camera.LeftTop.X && position.X < Engine.Camera.LeftTop.X + 256;

    public int? GetSurfaceY(Vector position) =>
        Waterline != 0 && InWaterRegion(position) ? Waterline : null;

    int? IDynamicWaterSource.GetScrollReferenceY(Vector position) =>
        Control.Rematch && water != null && InWaterRegion(position) ? water.ScrollReference : GetSurfaceY(position);

    public bool IsSubmerged(Vector position) => GetSurfaceY(position) is int line && position.Y.Floor() > line;

    internal static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker)
    {
        byte column = Column(attacker);
        return column < Contact.ColumnCount ? Contact.Response(Control.HitTimer == 0 ? 8 : 5, column) :
            Control.HitTimer > 0 ? (byte)0 : null;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.State != Phase.Battle || Control.BodyProtected)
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
            pendingHit = new((byte)Health.Floor(), Contact.HitFacesRight(attacker.Velocity.X.RawValue >> 8,
                attacker.Origin.X.Floor(), Control.X >> 8), Column(attacker));
    }

    // Finish the current contact pass before starting the shared victory sequence.
    protected override bool OnBreak() => false;
    private void ClearChildren(bool defeated = false)
    {
        if (Shield is { MarkedToRemove: false } active) active.Kill();
        foreach (var shot in Engine.Entities.OfType<BubbleCrabShot>().ToArray())
            if (shot.Owner == this && !shot.MarkedToRemove &&
                !(defeated && shot.Projectile.Role == BubbleCrabProjectile.Kind.Spread))
                shot.Kill();
    }

    protected override void OnDeath()
    {
        ClearChildren();
        base.OnDeath();
    }
}
