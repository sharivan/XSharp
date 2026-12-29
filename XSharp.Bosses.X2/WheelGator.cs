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
using XSharp.Engine.Entities.Objects;
using Body = XSharp.Bosses.X2.WheelGatorControl;
using Phase = XSharp.Bosses.X2.WheelGatorControl.Phase;
using Signal = XSharp.Bosses.X2.WheelGatorControl.Signal;
using Contact = XSharp.Bosses.X2.WheelGatorContact;

namespace XSharp.Bosses.X2;

public sealed class WheelGator : X2Maverick, IBossRoomPreparation, Body.ISensors, INativeRecoilContact
{
    public override byte RematchCheckpoint => 9;
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;

    private const string Overlay = "Overlay-5C";
    private EntityReference<WheelGatorArena>? arena;
    private Body.Hit? pendingHit;
    private Keys previous;
    [XSharp.Serialization.NamedSnapshotOnly] private int pendingIntroTransfers;
    [XSharp.Serialization.NotSerializable] private bool intercepting;

    public Body Control { get; private set; } = new();
    public WheelGatorArena? Surface => arena?.Target;
    Sprite? IBossRoomPreparation.DoorController => Surface;
    public void PrepareRoom() => arena ??= WheelGatorArena.StartFor(this);
    public int? DoorLandingY(Vector target) => Surface?.TryDoorLanding(target);
    internal byte Sample(int x) => Surface?.Sample(x) ?? 0;

    public override bool ControlsDoorIntroduction => !FortressRoom;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    [Precache]
    internal static void Precache()
    {
        WheelGatorAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<WheelGatorShot>();
        Engine.PrecacheEntityAssets<WheelGatorArena>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = WheelGatorAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = WheelGatorAtlas.Sheet;
        base.OnSpawn();
        Control = new();
        PrepareRoom();
        pendingHit = null;
        previous = Keys.NONE;
        pendingIntroTransfers = 0;
        KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox(Control);
    protected override Box GetCollisionBox() => Contact.CollisionBox(Control);

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal static byte Draw() => (byte)Engine.RNG.NextValue();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Wheel Gator",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    protected override void OnThink()
    {
        if (AwaitFortressAdmission()) return;
        bool dying = X2Dying;
        base.OnThink();
        if (dying)
        {
            Control.Timer = X2DefeatCountdown;
            // $03:BFB7 checks completion before $03:C1C7 advances script 10.
            Control.Advance(new(0, 0, 0, 0, DefeatComplete: !X2Dying), Draw);
            if (X2Dying)
                SetCurrentAnimationByName("Body", WheelGatorAnimation.Pose(0x61, Control.Selector, Control.AnimationAge));
            else KillOnNextFrame();
            return;
        }
        var player = Engine.Player;
        if (player == null) return;
        var camera = Engine.Camera.LeftTop;
        var before = Control.Current;
        if (Control.Captured && (player.CaptureOwner != this || player.GodMode || player.NoClip || player.Dying))
        {
            player.ReleaseCaptureIntoFall(this);
            Control.CancelCapture();
        }

        bool cleared = before == Phase.Entry && Engine.GameManager?.Context is CampaignContext campaign &&
            (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(8) ||
             Engine.HasNativeStageExitWeapon(SoundGame, 8));
        var pressed = player.PhysicalKeys & ~previous;
        previous = player.PhysicalKeys;
        var input = new Body.Input(camera.X.Floor(), camera.Y.Floor(), player.Origin.X.Floor(), player.Origin.Y.Floor(),
            RoomReady: true, Rematch: FortressRoom, PreviouslyCleared: cleared, PlayerOnWall: player.BlockedLeft || player.BlockedRight,
            Loading: before == Phase.Load && (Engine.X2ObjectGraphicsBusy || pendingIntroTransfers > 0),
            PlayerAlive: player.Alive && !player.Dying, Buttons: EscapeButtons(pressed),
            // $03:B88E reads the outgoing weapon count and +$2F. Wall slides
            // and the first unsupported walking step still have zero there.
            ForceGuard: before == Phase.Decide && !player.AirborneForEnemyReaction && Engine.Entities.OfType<Weapon>().Any(w =>
                w.Shooter == player && (w.Alive || w.Spawning) && !w.MarkedToRemove && w.BlocksWeaponSwitch),
            DrillBlocked: before == Phase.Drill && WheelGatorShot.DrillBusy(this),
            Frame: (byte)Engine.FrameCounter, Sensors: this);
        var result = Control.Advance(Surface?.Prepare(Control, input) ?? input, Draw);
        bool Has(Signal signal) => (result.Signals & signal) != 0;
        if (Has(Signal.StageClear))
        {
            Surface?.Clear();
            EndPlacedIntroduction();
            NotifyDefeated();
            KillOnNextFrame();
            return;
        }
        if (Has(Signal.StartRoom))
        {
            // $03:B691..B6BB posts list one and returns before polling slot
            // one. Hosts with preloaded sheets have no decoder task. Count
            // registration plus the upload groups separated by $FF in
            // $2A:BB8E's two scripts ($62 and $63) in that case.
            Engine.NotifyX2ObjectGraphicsRequest(1);
            if (Engine.X2ObjectGraphicsTask == null)
                pendingIntroTransfers = (1 + 8) + (1 + 1);
        }
        if (before == Phase.Entry && Has(Signal.LockPlayer))
        {
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
            return;
        }

        if (Control.Current == Phase.Load)
        {
            if (pendingIntroTransfers > 0) pendingIntroTransfers--;
            return;
        }

        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.Current == Phase.Fill) HealthHUD.Visible = true;
        if (Has(Signal.FillHealth)) PlayCue(0x15);
        if (result.OrdinaryHit) PlayCue(0x21);
        if (before == Phase.Fill && Has(Signal.ReleasePlayer))
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
            OnStartBattle();
        }
        else HandleCapture(player, result);

        SyncPosition();
        Visible = true;
        SetCurrentAnimationByName("Body", WheelGatorAnimation.Pose(Control.Drilling ? 0x62 : 0x61,
            Control.Selector, Control.AnimationAge));
        Animating = false;
        PaletteName = Control.Current != Phase.Defeat && Control.Flash > 0 && (Engine.FrameCounter & 2) != 0
            ? WheelGatorAtlas.FlashPalette : result.GuardColors ? WheelGatorAtlas.GuardPalette : WheelGatorAtlas.Sheet;
        Surface?.Handle(Control, result);
        WheelGatorShot.Handle(this, result);
        if (result.Spawn?.Kind == Body.ChildKind.Splash) PlayCue(0x14);
        if (result.Spawn?.Kind is Body.ChildKind.SpitA or Body.ChildKind.SpitB) PlayCue(0x13);
        if (before == Phase.Charge && (input.Frame & 15) == 0) PlayCue(0x71);
        if (Has(Signal.Debris)) PlayCue(0x72);
        if (Has(Signal.StartDefeat))
        {
            ClearChildren();
            Die();
        }
    }

    // $08:9450 saves newly pressed buttons before forced input. The bite
    // distinguishes horizontal edges and counts at most one edge per update.
    private static ushort EscapeButtons(Keys pressed) =>
        (ushort)(((pressed & (Keys.LEFT | Keys.RIGHT)) != 0 ? 0x300 : 0) |
            ((pressed & (Keys.UP | Keys.DOWN | Keys.ACTION_KEYS | Keys.LWS | Keys.RWS)) != 0 ? 0x8000 : 0));

    private void HandleCapture(Player player, Body.Result result)
    {
        if ((result.Signals & Signal.Capture) != 0)
        {
            if (!player.TryCapture(this))
            {
                Control.CancelCapture();
                return;
            }
            player.RequestX2CapturePose(this);
            PlayCue(0x70);
        }
        if (player.CaptureOwner != this) return;
        if ((result.Signals & Signal.FlipPlayer) != 0)
            player.Direction = player.Direction == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
        if ((result.Signals & Signal.Bite) != 0 && player.DamageCapturedWithEnergy(this, 1, out var cue) &&
            player.Health > 0)
        {
            // $03:BB79 calls $08:DBE4. Its lethal branch returns before
            // the centered feedback at $08:DC34.
            player.RequestX2CapturePose(this, hurt: true);
            PlayCue(cue ?? 0x0D);
        }
        if ((result.Signals & Signal.Flinch) != 0) player.RequestX2CapturePose(this);
        if (result.PlayerY is int y)
        {
            // $03:C0A9/C0B2 pin the integer coordinates. $03:BBC7
            // releases only Y. Neither path writes the subpixel bytes.
            var at = player.Origin;
            var pin = new Vector(result.PlayerX ?? at.X.Floor(), y);
            player.SetCapturedPose(this, pin + (at - at.RoundToFloor()), false, false);
        }
        if ((result.Signals & Signal.ReleasePlayer) != 0)
            player.ReleaseCaptureIntoFall(this);
    }

    private void SyncPosition()
    {
        PlaceWithoutCollision(FromQ8(Control.X256, Control.Y256));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        Velocity = FromQ8(Control.Horizontal, -Control.Upward);
    }

    (int, int, bool, bool) Body.ISensors.Terrain()
    {
        var (x, y, ground, wall) = WheelGatorTerrain.Resolve(Control, MaterialAt);
        return (x, y, ground, wall);
    }

    byte Body.ISensors.WallMaterial() => WheelGatorTerrain.DrillTile(Control, MaterialAt);

    bool Body.ISensors.CanGrab() => Engine.Player is { IsDamageImmune: false, TakingDamage: false } player &&
        player.CanBeCapturedBy(this) && Contact.CanCapture(Control, player.Hitbox);

    byte? Body.ISensors.Intercept()
    {
        // $03:BEB1..BED8 scans the mouth after turning, before SyncPosition.
        var shot = SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true,
            overlaps: w => w.Damage > 0 && Contact.CanIntercept(Control, w.Hitbox));
        if (shot == null) return null;
        byte column = Column(shot);
        if (column == byte.MaxValue)
        {
            shot.Kill();
            return column;
        }
        // $03:BED8 calls the shared receiver with row five. Even zero
        // damage writes the weapon's impact state. Its own dispatcher
        // still owns the shot and releases the slot on a later visit.
        SyncPosition();
        intercepting = true;
        try { shot.Hit(this); }
        finally { intercepting = false; }
        if (column != 0x0F) shot.Damage = 0; // $08:DB21 exempts Giga Crush.
        return column;
    }

    Body.Hit? Body.ISensors.ResolveContacts(bool submerged)
    {
        SyncPosition();
        var player = Engine.Player;
        ContactDamage = Control.ContactDamage;
        if (!Control.Captured && ContactDamage > 0)
        {
            var target = player.MountedVehicle ?? player;
            if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        }
        HitResponse = submerged ? HitResponse.IGNORE : HitResponse.ACCEPT;
        // $03:B806 is a separate receiver pass, including on a swallow.
        if (!submerged && pendingHit == null && !player.Dying)
            SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        var hit = pendingHit;
        pendingHit = null;
        return hit;
    }

    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker)
    {
        byte column = Column(attacker);
        return column < Contact.ColumnCount ? Contact.Response(intercepting ? 5 : Control.ResistanceRow, column) :
            Control.Flash > 0 ? (byte)0 : null;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.Current <= Phase.Fill) return false;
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
        if (intercepting && Health > 0)
            Control.ApplyMouthDamage(Health.Floor());
        else if (damage > 0)
            pendingHit = new(Column(attacker), (byte)(Control.Health - Health.Floor()), X2HitFacesRight(attacker));
    }

    protected override bool OnBreak() => false;

    private void ClearChildren()
    {
        Engine.Player?.ReleaseCaptureIntoFall(this);
        WheelGatorShot.Clear(this);
    }

    protected override void OnDeath()
    {
        ClearChildren();
        // $45 keeps ticking after $3C retires. It belongs to the room
        // for the remainder of the victory sequence, until level unload.
        if (Control.Current == Phase.Retired && Engine.Player is { VictoryTimer: > 0 })
            Surface?.ReleaseOwner();
        else
            Surface?.Clear();
        arena = null;
        X2BossRoom.CancelEntry(this);
        base.OnDeath();
    }
}
