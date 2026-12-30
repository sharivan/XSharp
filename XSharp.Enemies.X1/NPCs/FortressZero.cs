using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.NPCs;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Stage-nine operator of $33. The Intro uses its own rescue
/// controller and the independent named NPC.</summary>
public sealed class FortressZero : NPC, IMovieActorState
{
    internal const string Sheet = "X1 Fortress Zero";
    internal FortressZeroControl Control { get; private set; }
    private EntityReference<IntroDialoguePortrait> portrait;
    private EntityReference<X1CapsuleDialogueHUD> panel;
    private bool awaitingPlayer;
    private byte stageProgress;
    public bool VictoryArrival { get; set; }
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    protected override bool ContactsEnabledByDefault => false;

    internal static Sprite Create(BaseEngine engine, ushort parameter, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 9 || parameter != 0)
            return null;
        var zero = engine.Entities.Create<FortressZero>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        zero.Place(respawnable: false);
        return zero;
    }

    [Precache]
    internal static void Precache()
    {
        var assembly = typeof(FortressZero).Assembly;
        Engine.PrecacheTransferredObjectGroup(assembly, Sheet, "X1FortressZero.53.bin", 35, int.MaxValue);
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<IntroDialoguePortrait>();
        Engine.PrecacheEntityAssets<X1CapsuleDialogueHUD>();
        X1CapsuleDialogueHUD.PrepareFortressMessages(assembly);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        // The transferred poses face left. $88:A53A clears the horizontal
        // flip and $88:A4CF sets it for the run to the right.
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(127);
        Visible = Animating = false;
        portrait = null;
        panel = null;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        awaitingPlayer = true;
        // $80:9C29 sets the route flag and $80:9C60 selects the special
        // entrance. The scene may change mode while a window is open.
        VictoryArrival = Engine.CurrentCheckpoint?.Point == 3;
        Control = new();
    }

    private void BeginArrival()
    {
        awaitingPlayer = false;
        if (VictoryArrival) stageProgress |= 0x40;
        Control.Initialize(Origin, VictoryArrival, ref stageProgress);
        if (!VictoryArrival)
            foreach (var placement in Engine.Entities.OfType<FortressZero>())
                placement.stageProgress |= 0x80;
        Visible = Animating = false;
    }

    private static byte Material(X1TerrainSample cell) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(cell.X, cell.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        var player = Engine.Player;
        // $80:9976 reserves the marker during preload. Only the first
        // normal actor pass initializes $33. The following pass moves X
        // while the player is still arriving, before the idle hold.
        if (awaitingPlayer)
        {
            if (player is { Alive: true }) BeginArrival();
            return;
        }
        var camera = Engine.Camera;
        var window = panel?.Target;
        var state = window?.TextState;
        byte cue = state?.Visible ?? 0, mouth = state?.Mouth ?? 0;
        bool printing = window?.DialogueSignals.Printing == true;
        bool idle = player is { Alive: true, Dying: false, InputLocked: false, State: PlayerState.STAND };
        var request = Control.Advance(new(VictoryArrival, idle, cue, mouth, printing, camera.Left.Floor(),
            camera.Top.Floor(), camera.Width.Floor(), camera.Height.Floor()), Material);
        if (Control.Phase == 0)
        {
            Kill();
            return;
        }
        if (request.PlacePlayer && player is { Alive: true })
            player.Origin = (FixedSingle.FromPixelsAndSubPixels(96, (byte)(player.Origin.X.RawValue >> 8)), player.Origin.Y);
        if (request.Hold) player.BeginEncounterHold(this);
        if (request.Portrait) ReservePortrait(IntroSpeaker.FortressAlly, out portrait);
        if (request.Message is byte id)
        {
            // $88:A443 commits the step before $83:F74A. A full bank
            // does not retry on a later visit or release the player.
            X1CapsuleDialogueHUD.TryOpenFortressMessage(id, out panel);
        }
        if (request.Sound is byte sound)
            Engine.PlayNativeSound(OriginalGame.X1, sound, "Fortress departure", GetType().FullName);
        if (request.Release) player?.EndEncounterHold(this);
        if (request.Victory) player?.RequestX1FortressExit(this);

        if (portrait?.Target is { Alive: true, MarkedToRemove: false } face)
            face.Advance(cue, mouth != 0, printing);
        Origin = Control.Origin;
        Velocity = Control.Velocity;
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Control.Visible;
        SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    internal static void ReservePortrait(IntroSpeaker speaker, out EntityReference<IntroDialoguePortrait> portrait)
    {
        portrait = null;
        var bank = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;
        if (bank?.Pool.HasFree == false || !Engine.Entities.TryCreate(out portrait))
            return;
        SnesObjectSlot slot = default;
        if (bank != null && !bank.TryReserveUntilDeath(portrait.Target, out slot))
            throw new InvalidOperationException("Fortress portrait allocation changed.");
        portrait.Target.Begin(speaker, slot);
    }

    protected override void OnDeath()
    {
        Engine.Player?.EndEncounterHold(this);
        portrait?.Target?.Kill();
        panel?.Target?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => Control == null ? null : new
    {
        Control.Phase, Control.Action, Control.Step, Control.Timer, Control.Contact,
        Control.LastMouth, VictoryArrival, stageProgress, queue = 4,
        script = Control.Cursor == 0 ? null : new { Control.Image, Control.Cursor, Control.Remaining, Control.Flags }
    };
}
