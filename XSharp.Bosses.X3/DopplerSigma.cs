using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.DopplerSigmaOpening;

namespace XSharp.Bosses.X3;

/// <summary>The event link and the enemy slot belong to the full encounter.
/// Only $05:9487 publishes the boss. The first form's lethal response
/// changes the same record at $05:97F1 without rescanning a column.</summary>
public sealed partial class DopplerSigma : CapSigma, IPlayerControlSource, IMovieActorState, IStagePaletteFlash, IX3PlayerWaitPose, IStageMusicEffect
{
    internal const string CapSheet = "X3.DopplerSigma";
    internal const string ShieldSheet = "X3.DopplerShield";
    internal const string KaiserSheet = "X3.DopplerKaiser";
    private const string LaserOverlay = "Overlay-61";
    private const int CapLength = 0x161, KaiserLength = 0x176, Columns = 38;
    private const int ShotTable = CapLength + Columns + 249;
    private const int MissileBank = KaiserLength + Columns + 142 + 177;
    private const int BackgroundBank = MissileBank + Columns;
    private const int CapSize = ShotTable + 0x20B;
    private const int KaiserSize = BackgroundBank + 32 + 120 * 32 + 2048;
    internal const string BackgroundSheet = "X3.DopplerKaiser.BG2";
    private static byte[] cap, kaiser;
    private EntityReference<X3CapsuleDialogueHUD> dialogue;
    private X3PlayerApproachControl approach;
    private X3PlayerWaitControl wait;
    [XSharp.Serialization.NamedSnapshotOnly] private X3DoorMusicFade openingFade;

    // Kaiser keeps $04:936E in control on landing, even at critical health.
    public byte? PlayerWaitImage => Kaiser && Closing && wait?.Waiting == true ? wait.Image : null;
    private int transfer, stageColors, partColors, grants, flash;
    private bool savedProtection;
    public DopplerSigmaOpening Opening { get; private set; } = new();
    internal ushort RecordAddress => CameraEventSlotAddress;
    public bool Kaiser => Opening.Kaiser;
    public byte Selector => Kaiser ? (byte)0x5F : (byte)0x5E;
    public byte Receiver => flash == 0 ? Opening.DamageRow : (byte)1;
    public StagePaletteFlashStep Flash { get; private set; }
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override byte? OriginalObjectPriority => Kaiser ? (byte)3 : (byte)2;
    public override byte? OriginalObjectPalette => 4;
    // After the dialogue and its signed timer, $05:9AE4 clears
    // the link hold and restores queue six on the same visit.
    internal bool KaiserLinksHeld => Kaiser && Opening.Action >= 6 && Opening.Step < 6;
    protected override byte? OriginalObjectQueue => KaiserLinksHeld ? (byte)12 : (byte)6;
    protected override int? DamageFlashTicks => flash;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override X3DefeatSchedule X3Defeat => Kaiser ? new(93, 30, true) : new(34);
    // The missile impact initializes on visit one with $1F5D = 8.
    // $05:9DE9 sets bit 0 for later effects. Cap leaves it clear.
    protected override bool ForceX3BurstForeground => Kaiser && Exploding && ExplodingFrameCounter > 1;
    private static bool Ready => cap is { Length: CapSize }
        && kaiser is { Length: KaiserSize };

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = Selector, mode = Exploding || finish != End.None ? 4 : Opening.Combat ? 2 : 0,
        action = Opening.Combat ? Battle.Action : Opening.Action,
        step = Opening.Combat ? Battle.Step : Opening.Step,
        Receiver, flash, Opening.Palette, Opening.Timer, transfer,
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        cap = Engine.PrecacheObjectBank("Objects/X3/DopplerSigma.bin", [CapSheet, ShieldSheet],
            225, 45, CapSize, 0, 128, 2, 256);
        kaiser = Engine.PrecacheObjectBank("Objects/X3/DopplerKaiser.bin", [KaiserSheet],
            240, 44, KaiserSize, 0, 256, 1, 256);
        if (Ready)
        {
            ushort[] map = new ushort[1024];
            for (int i = 0; i < map.Length; i++)
            {
                ushort word = BinaryPrimitives.ReadUInt16LittleEndian(kaiser.AsSpan(KaiserSize - 2048 + i * 2));
                if ((word & 1023) != 0) map[i] = word;
            }
            Engine.PrecacheBackgroundPages(BackgroundSheet, kaiser[BackgroundBank..], 299, 120,
                [map], 0, 0, indexed: true);
            Engine.PrecacheX3HighPage(BackgroundSheet);
        }
        Engine.PrecacheEntityAssets<DopplerSigmaHull>();
        Engine.PrecacheEntityAssets<DopplerSigmaVirus>();
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<DopplerSigmaPart>();
        Engine.PrecacheEntityAssets<DopplerSigmaShot>();
        Engine.PrecacheEntityAssets<DopplerSigmaWindow>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3, LaserOverlay);
        Engine.PrecacheNativeMusic(OriginalGame.X3, 0x2D, 0x2E, 0x1B);
    }

    internal static int Read(int address, bool single)
    {
        var bytes = address >= KaiserScripts ? kaiser.AsSpan(address - KaiserScripts) : cap.AsSpan(address - CapScripts);
        return single ? bytes[0] : BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    }

    internal static byte MissileDamage(byte column) => kaiser[MissileBank + column];
    internal static byte ShotByte(int address) => cap[ShotTable + address - 0xF0DF];

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = LockPlayerOnDefeat = false;
        if (!Ready) return;
        SpriteSheetName = PaletteName = CapSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        InvincibilityFrames = 60;
    }

    protected override void OnSpawn()
    {
        if (Ready) SpriteSheetName = PaletteName = CapSheet;
        base.OnSpawn();
        Opening = new();
        Battle = new();
        revealX = 128;
        approach = new();
        openingFade = null;
        dialogue = null;
        wait = null;
        transfer = flash = grants = 0;
        finish = End.None;
        Flash = default;
        savedProtection = false;
        Visible = Animating = HealthHUD.Visible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        CanGoOutOfMapBounds = true;
        if (!Ready) Kill();
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }

    float IStageMusicEffect.StageMusicGain => openingFade?.Gain(Engine) ?? StageMusicGain;

    void IStageMusicEffect.AdvanceAudioFrame()
    {
        openingFade?.Advance(Engine);
        AdvanceAudioFrame();
    }

    protected override Box GetHitbox() => Kaiser
        ? new((-12, -32), (-8, -16), (8, 16))
        : new((0, 0), (-24, -32), (24, 32));

    protected override Box GetCollisionBox() => GetHitbox();

    public bool ControlsPlayer(Player player) => approach?.Controls(player) == true ||
        wait is { Active: true } && Engine.Player == player && player is { Alive: true, Dying: false };

    public PlayerControlFrame AdvancePlayerControl(Player player) =>
        approach.Controls(player) ? approach.Advance(player) : wait.AdvancePlayer(player);

    protected override void OnThink()
    {
        bool exploding = Exploding;
        if (exploding && Kaiser && ExplodingFrameCounter == 0)
            Engine.StopNativeEffectVoices(); // $05:9DC2, first death visit.
        base.OnThink();
        if (exploding || !Ready || Engine.Player is not { Alive: true, Dying: false } player) return;
        if (finish != End.None) AdvanceExit(player);
        else if (!Opening.Combat) Introduce(player);
        else Fight(player);
    }

    private bool Window => dialogue?.Target is { MarkedToRemove: false } hud &&
        (hud.Spawning || hud.DialogueSignals.Printing);

    private void Speak(byte id)
    {
        dialogue = null;
        var slots = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out dialogue)) return;
        var hud = dialogue.Target;
        if (slots != null && !slots.TryReserveUntilDeath(hud, out _))
            throw new InvalidOperationException("Sigma dialogue occupancy changed during the enemy pass.");
        hud.InitialMessageId = id;
        hud.SetSceneMessage(id switch
        {
            0x32 => cap.AsSpan(CapLength + Columns, 249),
            0x33 => kaiser.AsSpan(KaiserLength + Columns, 142),
            0x1F => kaiser.AsSpan(KaiserLength + Columns + 142, 177),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        });
        hud.Spawn();
    }

    internal void BeginHatchWalk(Player player)
    {
        if (Kaiser || Opening.Combat || Opening.Step != 0 || player.InputLocked ||
            player.MountedVehicle != null || !player.Landed) return;
        savedProtection = player.Invincible;
        player.Invincible = true;
        approach.Begin(Engine, this, Destination);
    }

    private void Introduce(Player player)
    {
        bool loading = transfer > 0;
        if (loading) transfer--;
        bool floor = player.Landed && (!player.InputLocked || approach.Controls(player));
        var request = Opening.Advance(Engine.Camera.LeftTop, player.PixelOrigin.X.Floor(), floor, loading, Window, Read);
        // $00:E118 limits each reveal scroll to 16 pixels. The combat
        // controller continues to own the unmodified low offset bytes.
        if (Kaiser)
            revealX = Opening.Action < 10 ? 128 : System.Math.Max(Battle.BackgroundX, revealX - 16);
        if (Opening.Action >= 4 || Opening.Combat) PlaceWithoutCollision(Opening.Origin);
        if (Health != Opening.Health) InitializeHealth(Opening.Health);
        switch (request)
        {
            case Request.Prepare:
                // $05:93E0 repeats F6/01. Keep the old accumulator when
                // taking the fade from the hatch on the patch visit.
                openingFade = Engine.Entities.OfType<DopplerHatch>()
                    .FirstOrDefault(h => h.Alive)?.TakeDoorFade() ?? new(Engine);
                break;
            case Request.Approach:
                if (approach.Controls(player)) break;
                savedProtection = player.Invincible;
                player.Invincible = true;
                approach.Begin(Engine, this, Destination);
                break;
            case Request.Publish:
                if (!TryBeginPlacedEncounter())
                {
                    approach.End(this, cancelled: true);
                    player.Invincible = savedProtection;
                    Kill();
                    return;
                }
                player.Direction = Direction.RIGHT;
                break;
            case Request.Shield:
                DopplerSigmaShot.TryFire(this, 0);
                break;
            case Request.Message:
                dialogue = null;
                if (Engine.GameManager?.HasSeenX3SigmaOpening(Engine, Kaiser) != true)
                    Speak(Opening.Message);
                break;
            case Request.Award:
                HealthHUD.Visible = true;
                Engine.PlayNativeSound(OriginalGame.X3, 0x15, "Boss health fill tick", nameof(DopplerSigma), channelIndex: 0);
                break;
            case Request.Release:
                // The window has finished and control is being returned.
                // A failed HUD reservation must leave this form eligible.
                if (dialogue is not null)
                    Engine.GameManager?.CompleteX3SigmaOpening(Engine, Kaiser);
                dialogue = null;
                approach.End(this);
                Battle.Start(Opening.Origin, Kaiser, Read);
                ContactDamage = 8;
                HitResponse = HitResponse.ACCEPT;
                Invincible = false;
                Flash = default;
                OnStartBattle();
                openingFade = null;
                // $05:9513 and $05:9B48 follow the final HP equality poll.
                if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, Kaiser ? (byte)0x2E : (byte)0x2D);
                player.Invincible = savedProtection;
                break;
            case Request.LoadParts:
                // $00:B1FC runs its first of ten grants immediately.
                transfer = 9;
                break;
            case Request.RestoreBackground:
                // The worker has restored the palette *targets*. The
                // displayed background is still black until the reveal.
                DopplerSigmaHull.Attach(this);
                break;
            case Request.Parts:
                // $05:99F5 replaces +11 with $39. Cap may have died
                // facing right. Keep the face and its weak point on the
                // left of the new anchor before attaching the children.
                Direction = Direction.LEFT;
                wait?.Cancel();
                player.ReleaseSceneInput(this);
                approach.Begin(Engine, this, Destination);
                Battle.PrepareKaiser((int)(Engine.RNG.NextValue() & 3));
                foreach (byte kind in new byte[] { 4, 0, 2 }) DopplerSigmaPart.Attach(this, kind);
                DopplerSigmaShot.TryWindow(this);
                break;
            case Request.TurnRight:
                player.Direction = Direction.RIGHT;
                break;
            case Request.Reveal:
                PlayNativeSound(0x41, "Kaiser reveal");
                break;
            case Request.Darken:
                grants = 0;
                stageColors = System.Math.Max(StagePaletteFlash.FromBlackDistance(Engine.ForegroundPalette, 16, 112),
                    StagePaletteFlash.FromBlackDistance(Engine.BackgroundPalette, 16, 112));
                partColors = StagePaletteFlash.FromBlackDistance(Engine.GetPaletteByName(KaiserSheet), 0, 16);
                Flash = new(0, StagePaletteDirection.FromBlackStage);
                break;
            case Request.Fade:
                if ((player.X3TaskCounter & 7) == 0)
                {
                    grants++;
                    Opening.AdvancePalette(player.X3TaskCounter, (start, _) => grants > (start == 0x20 ? stageColors : partColors));
                    Flash = new(System.Math.Min(grants, 31), StagePaletteDirection.FromBlackStage);
                }
                break;
        }
        // $05:9A83 starts script $10 on the reveal visit. Its four
        // eye-only poses remain lit while the hull and children are held.
        bool eyes = KaiserLinksHeld && Opening.Action == 10 && Opening.Image is >= 25 and <= 28;
        Present(eyes || (Opening.Submitted && !KaiserLinksHeld), Opening.Image);
    }

    private void Present(bool requested, int image)
    {
        Visible = requested && Origin.Y + 96 >= Engine.Camera.Top && Origin.Y < Engine.Camera.Top + 320;
        if (Visible) SetCurrentAnimationByName(Kaiser ? "Kaiser" : "Original", image);
        Animating = false;
    }

    protected override void OnDeath()
    {
        approach?.End(this, cancelled: true);
        wait?.Cancel();
        Engine.Player?.ReleaseSceneInput(this);
        dialogue?.Target?.Kill();
        base.OnDeath();
    }
}
