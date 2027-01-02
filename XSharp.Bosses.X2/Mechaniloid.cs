using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.MechaniloidControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>The map event owns the BG2 shell. The boss sprite represents
/// the independent head target, with all collision relative to that anchor.</summary>
public sealed class Mechaniloid : Boss, IBackgroundScrollSource, ICameraShakeSource, IX2FlashSource, IX2HatchEncounter,
    IPlayerControlSource, IPlayerPoseEffect
{
    private const string Overlay = "Overlay-57";
    private readonly EntityReference<MechaniloidPart>?[] links = new EntityReference<MechaniloidPart>?[27];
    private SteppedShakeControl shake = new();
    private bool reserved, claimed;
    [XSharp.Serialization.NamedSnapshotOnly] private X2PlayerWaitControl? hatchWait;
    private SpriteLayerMode previous;
    public MechaniloidControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override byte? OriginalObjectPalette => 4;
    public override byte? OriginalObjectPriority => 2;
    // The head target is submitted before the four hands/feet and all
    // small slots. $02:E37B moves it forward as the eye overlay retires.
    protected override int? ObjectSubmissionIndex => 0;
    protected override byte? OriginalObjectQueue => Control.EyePose == 0 ? (byte)4 : (byte)6;
    public X2FlashWindow? ActiveFlash => Control.Brightness > 0
        ? new((byte)System.Math.Max(0, Control.WindowCenter - Control.DisplayRadius),
            (byte)System.Math.Min(255, Control.WindowCenter + Control.DisplayRadius), (byte)Control.Brightness)
        : null;
    public bool ControlsBackground => claimed;
    public bool BackgroundVisible => Control.Assembled;
    public bool UpperBackgroundOverTerrain => true;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition =>
        new Vector(0x670, 0x758) + Engine.Camera.LeftTop.RoundToFloor() - new Vector(Control.X, Control.Y);
    public (int Red, int Green, int Blue) BackgroundAddition => Control.White ? (31, 31, 31) : default;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);

    [Precache]
    internal static void Precache()
    {
        MechaniloidArt.Precache(Engine);
        X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheEntityAssets<MechaniloidPart>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x26, 0x1B);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = MechaniloidArt.Head;
        SetAnimationNames(MechaniloidArt.Sequence);
        InitialAnimationName = MechaniloidArt.Sequence;
    }

    protected override void OnSpawn()
    {
        PaletteName = MechaniloidArt.Head;
        base.OnSpawn();
        Control = new();
        hatchWait = null;
        shake = new();
        Array.Clear(links);
        reserved = claimed = false;
        CanGoOutOfMapBounds = true;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override bool OnBreak() => false;
    protected override void OnDying() { }
    protected override Box GetHitbox() => new(-17, -9, 34, 38);
    protected override Box GetCollisionBox() => GetHitbox();
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1B);
    }
    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "CF-0",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    internal void ShakeOnImpact() => shake.Begin(16, 3, 1);

    // CF-0's exposed head uses common row 03 even though the sprite owns a boss meter.
    protected override byte? BusterResponse(byte column) =>
        column is 0 or 1 or 3 or 6 ? Control.Response(column) : base.BusterResponse(column);

    private byte? Response(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } weapon
            ? Control.Response(weapon.NativeWeaponIndex) : Control.Flash > 0 ? (byte)0 : null;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Control.State != Phase.Battle || IgnoreShots) return false;
        var code = Response(attacker);
        if (code is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon shot)
        {
            if (code == 0x80)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
            else NotifyBlockedWeapon(shot);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Response(attacker) is byte code ? code : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || !Control.Hit(Health.Floor())) return;
        PlayCue(0x21);
        if (Control.Defeated)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            Die();
        }
    }

    // $01:DDCF posts $9E after the player has run. The first $1E visit
    // initializes the air pose. Subsequent visits integrate before clamping.
    private bool HoldsArrival(Player player) =>
        claimed && Engine.Boss == this && Engine.BossIntroducing && player.InputLocked &&
        player == Engine.Player && player.Alive && !player.Dying && !player.NoClip &&
        !player.IsCaptured && !player.Teleporting && player.Health > 0;

    bool IPlayerControlSource.ControlsPlayer(Player player) => HoldsArrival(player);

    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player) =>
        X2PlayerWaitAdapter.Advance(player, hatchWait ??= new());

    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player) =>
        hatchWait != null && HoldsArrival(player) ? X2PlayerWaitAdapter.SelectPose(Engine, hatchWait) : null;

    void IX2HatchEncounter.OnHatchClosed(Player player)
    {
        if (Control.State == Phase.Entry) Admit(player, fromHatch: true);
    }

    private void Admit(Player player, bool fromHatch = false)
    {
        // The hatch may still be above the camera when the column is
        // selected. Never steal control from the crossing or a teleport.
        if (player.CrossingBossDoor || player.PlayerSpawning || player.InputLocked ||
            player.Origin.Y < Origin.Y - 96 || player.Health <= 0) return;
        if (!reserved && CameraEventSlotAddress == 0 && !X2FortressSlots.ReserveActor(Engine, this, out _)) return;
        reserved = true;
        if (!TryBeginPlacedEncounter()) return;
        claimed = true;
        MechaniloidArt.ApplyShellColors(Engine);
        previous = player.SceneLayer;
        player.SetSceneLayer(SpriteLayerMode.AboveHighTiles);
        player.StopMoving();
        player.Invincible = player.InputLocked = true;
        Engine.NotifyX2ObjectGraphicsRequest(0x0A);
        if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x26);
        Engine.NotifyX2StagePaletteRequest(5);
        Control.RequestEntry(Engine.X2ObjectGraphicsBusy,
            fromHatch ? player.NativeBusterChargePaletteLevel : null);
    }

    private bool Assemble()
    {
        // $07:93F8 creates F, target, D, C, B, A before any of their
        // children. Retain admitted slots, retry a full pool without
        // duplicating the previously accepted parts.
        ReadOnlySpan<int> order = [21,22,23,24,25,26, 18,19, 20, 13,14,15,16,17, 8,9,10,11,12, 4,5,6,7, 0,1,2,3];
        foreach (int index in order)
        {
            if (links[index]?.Target is not { } part)
            {
                if (!Engine.Entities.TryCreate<MechaniloidPart>(out var created)) return false;
                links[index] = created;
                part = created.Target;
                part.Attach(this, index);
                part.Spawn();
            }
            if (!part.Reserve()) return false;
        }
        return true;
    }

    internal static ReadOnlySpan<int> SubmissionOrder =>
        [21,22,23,24,25,26, 13,8,4,0, 18,19,20, 14,15,16,17, 9,10,11,12, 5,6,7, 1,2,3];

    private void Publish(Player player)
    {
        PlaceWithoutCollision((Control.HeadX, Control.HeadY));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = Control.State >= Phase.Scatter; // $07:A15A
        Visible = Control.Assembled || Control.DrawDebris;
        if (Visible)
        {
            SetCurrentAnimationByName(MechaniloidArt.Sequence, Control.Pose);
            Animating = false;
            PaletteName = Control.Assembled && (Control.White || Control.Flash > 0 && (ILogicClockSource.GetTick(this) & 1) == 0)
                ? "flashingPalette" : MechaniloidArt.Head;
        }
        if (Control.State == Phase.Battle)
        {
            HitResponse = HitResponse.ACCEPT;
            ContactDamage = 2;
            SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
            if (!Control.Defeated && IntersectsHitboxes(player)) Hurt(player, ContactDamage);
        }
        // The linked actor scan comes before the small effects. This also
        // determines which fragment gets each draw from the shared RNG.
        foreach (int index in SubmissionOrder)
            if (links[index]?.Target is { Alive: true, MarkedToRemove: false } part) part.Publish(this, player);
    }

    protected override void OnThink()
    {
        base.OnThink();
        shake.Advance();
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        var state = Control.State;
        if (state == Phase.Entry) { Admit(player); return; }
        if (state == Phase.Assemble && Control.Step != 0 && !Assemble()) return;
        bool eyeActive = Control.EyePose != 0;
        int gauge = Control.Gauge;
        bool inReach = player.IntersectsHitbox(new Box(Control.X + 79, Control.Y - 128, 96, 96));
        Control.Advance(player.PixelOrigin.X.Floor(), inReach, Engine.Camera.Left.Floor(),
            (ILogicClockSource.GetTick(this) & 1) != 0, static () => (byte)Engine.RNG.NextValue(), Engine.Camera.Top.Floor(),
            state == Phase.Loading && Engine.X2ObjectGraphicsBusy);
        if (eyeActive && Control.EyePose == 0) RefreshObjectOrder();
        if (Control.Cue != 0) PlayCue((byte)Control.Cue);
        if (Control.Shake > 0) shake.Begin((byte)Control.Shake, 3, 1);
        if (Control.State == Phase.Fill)
        {
            HealthHUD.Visible = true;
            if (Control.Gauge != gauge) InitializeHealth(Control.Gauge);
        }
        if (state == Phase.Fill && Control.State == Phase.Battle) OnStartBattle();
        // $07:98B8 freezes motion through $08:DC64 while $1B keeps
        // playing. CF-0 never enters the common $2A:BFE7 music fade.
        if (Control.Freeze) FreezeX2DefeatMotion();
        if (Control.Release) Engine.UnfreezeSprites();
        if (Control.State >= Phase.Intro) Publish(player);
        if (Control.State == Phase.Victory)
        {
            // The delay raises the room latch independently of remaining
            // fragments. They still run and draw while X begins the exit.
            if (state != Phase.Victory)
            {
                HealthHUD.Visible = false;
                NotifyDefeated();
            }
            for (int i = 0; i < 20; i++)
                if (links[i]?.Target is { Alive: true, MarkedToRemove: false }) return;
            KillOnNextFrame();
        }
    }

    protected override void OnDeath()
    {
        if (claimed)
        {
            if (Control.State < Phase.Battle) X2BossRoom.CancelEntry(this);
            if (Engine.Player is { SceneLayer: SpriteLayerMode.AboveHighTiles } player)
                player.SetSceneLayer(previous);
        }
        foreach (var link in links)
            if (link?.Target is { MarkedToRemove: false } part) part.Kill();
        Array.Clear(links);
        base.OnDeath();
    }
}
