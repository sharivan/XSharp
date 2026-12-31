using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2SigmaVirusControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>The second form is a new type 3 slot. Its health is hidden
/// and the room publishes the clear directly after $2A:D8D9.</summary>
public sealed partial class X2SigmaVirus : X2HunterBody, IPlayerControlSource, IMovieActorState
{
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    private EntityReference<X2VirusShot>? beam;
    private int walk, speed;
    private bool immediate;
    public X2SigmaVirusControl Control { get; private set; } = new();
    public override bool InitializeInCurrentUpdate => immediate;
    protected override byte? OriginalObjectQueue => 4;
    protected override string Bank => X2HunterArt.Sigma;
    protected override int Receiver => Control.Receiver;
    protected override int BodyHealth => Control.Health;
    protected override int? X2FinalPaletteTick => Control.PaletteTick;
    // $2A:D6FB loads OBJ2 when the hold expires, before the wireframe
    // disappears. The tile task only starts after the last dialogue.
    protected override bool X2FinalEffectColors => Control.State == Phase.Defeat && Control.Action >= 4;
    protected override int BackgroundMosaicSize => Control.BackgroundMosaicSize;
    protected override byte ResolveResponse(int row, int column) => X2SigmaVirusControl.Response(row, column);
    protected override bool ApplyDamage(int amount) => Control.ReceiveAppliedDamage(amount);
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, new Vector(-24, -24), new Vector(24, 24));
    protected override Box GetCollisionBox() => GetHitbox();

    [Precache]
    internal static void Precache()
    {
        X2HunterArt.PrecacheFinal(Engine);
        Engine.PrecacheEntityAssets<X2VirusShot>();
        Engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
        X2FinalAudio.Precache(Engine);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x2E);
    }

    internal static bool TryReplace(X2NeoSigma previous)
    {
        if (!Engine.Entities.TryCreate<X2SigmaVirus>(out var created)) return false;
        var virus = created.Target;
        if (!virus.Reserve())
        {
            virus.Spawn();
            virus.Kill();
            return false;
        }
        virus.immediate = virus.NativeSlot > previous.NativeSlot;
        virus.Origin = new Vector(3712, 3456);
        virus.Spawn();
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        MaxHealth = 64;
        Control = new();
        walk = speed = 0;
        dialogue = null;
        beam = null;
    }

    public bool ControlsPlayer(Player player) => walk != 0 && Engine.Boss == this &&
        player.Alive && !player.Dying && player.Health > 0 && !player.NoClip && !player.TakingDamage &&
        !player.PlayerSpawning && !player.Teleporting && !player.IsCaptured && !player.Shoryukening;

    public PlayerControlFrame AdvancePlayerControl(Player player) => AlignForFinalRoom(player, ref walk, ref speed);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true, Dying: false } player || player.Health <= 0 || Control.State == Phase.Done)
            return;
        if (Engine.Boss != this && !TryBeginPlacedEncounter()) return;
        var input = new X2SigmaVirusControl.Input(player.PixelOrigin.X.Floor(), player.PixelOrigin.Y.Floor(), player.Landed)
        {
            PlayerReady = walk == 8,
            ButtonPressed = (player.Keys & ~player.LastKeys) != Keys.NONE,
            MessageOpen = X2CapsuleDialogueHUD.FortressMessageOpen(dialogue),
            PaletteDone = Control.PaletteTick is int tick && FinalPaletteStatus(tick) == 4,
            Random = static () => (byte)Engine.RNG.NextValue()
        };
        var result = Control.Advance(input);
        PlaceWithoutCollision(Position(Control.X256, Control.Y256));
        Visible = Control.Visible;
        if (result.Align) walk = 2;
        if (result.Music is byte music)
        {
            InitializeHealth(Control.Health);
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, music);
        }
        if (result.Release)
        {
            walk = 0;
            OnStartBattle();
        }
        if (result.Projectiles) X2VirusShot.LaunchPair(this);
        if (result.StartBeam) beam = X2VirusShot.Column(this);
        if (result.Sound is byte cue) X2FinalAudio.Play(Engine, cue, "Sigma", GetType().FullName);
        if (result.Sweep && beam?.Target is { Alive: true, MarkedToRemove: false } column)
        {
            column.Follow(Control.X);
            // $2A:D5D1 runs $08:E0F0 even on the last sweep. A missing
            // column skips the burst. A full effect pool still gets its cue.
            if (result.FloorBurstX is int x)
            {
                X2FinalAudio.Play(Engine, 0x23, "Sigma", GetType().FullName);
                Engine.SpawnSilentX2Explosion((x, (Control.Y & ~255) | 0xC0));
            }
        }
        if (result.EndBeam)
        {
            beam?.Target?.Kill();
            beam = null;
        }
        if (Control.Contact)
        {
            ScanPlayer(player, 2);
            ScanWeapons();
            Control.FinishScan();
        }
        Control.AdvanceBackground(Engine.FrameCounter);
        if (result.Hold)
        {
            BeginDefeatMusicFade();
            Engine.FreezeSprites(120, this);
        }
        if (result.Resume) Engine.UnfreezeSprites();
        if (result.Face) player.FaceToScreenCenter();
        if (result.Particles) EmitParticles();
        if (result.Message) dialogue = X2CapsuleDialogueHUD.RequestFortressMessage(Engine, 0x36);
        if (result.Clear) NotifyDefeated();
    }

    // $2A:D8EB calls $08:E10B twice. Each call tests sound before
    // either coordinate, even on a full effect pool.
    private void EmitParticles()
    {
        int tick = unchecked((int)ILogicClockSource.GetTick(this));
        Emit(-96, 96, 1);
        Emit(16, 40, 3);

        void Emit(int top, int heightMask, int cadence)
        {
            if ((tick & 15) == 0)
                Engine.PlayNativeSound(SoundGame, (Engine.RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26,
                    "Sigma", GetType().FullName, "Common");
            if ((tick & cadence) != 0) return;
            int dx = (Engine.RNG.NextValue() & 63) - 32;
            int dy = (Engine.RNG.NextValue() & heightMask) + top;
            EmitSilentDefeatBurst(PixelOrigin + (dx, dy));
        }
    }

    protected override void OnDeath()
    {
        dialogue?.Target?.Kill();
        beam?.Target?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x5E, NativeSlot, walk, speed, state = Control.State.ToString(),
        Control.Action, Control.Step, Control.Timer, Control.Health, Control.Segments,
        Control.Scale, Control.Pitch, Control.Yaw, Control.Roll, Control.Jaw, Control.Bias
    };
}
