using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.NPCs;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;

namespace XSharp.Enemies.X1;

/// <summary>Stage-nine placement $66/06. The marker starts the ambush
/// unless the broken armor has already selected the equipment handoff.</summary>
public sealed class FortressAmbush : NPC, IMovieActorState, IStageMusicEffect
{
    internal FortressAmbushControl Control { get; private set; }
    private EntityReference<IntroDialoguePortrait> portrait;
    private EntityReference<X1CapsuleDialogueHUD> panel;
    private NativeMusicFadeControl fade;
    private string fadingTrack;

    public float StageMusicGain => fade != null && Engine.GetSoundChannelByIndex(3)?.Stream.Source?.RelativePath == fadingTrack
        ? fade.Gain : 1;

    public void AdvanceAudioFrame()
    {
        if (fade == null) return;
        var channel = Engine.GetSoundChannelByIndex(3);
        if (channel?.Stream.Source?.RelativePath != fadingTrack)
        {
            fade = null;
            return;
        }
        fade.Advance();
        // The command stream and the hold both outlive the music. Leaving
        // the music source running would bring it back when the marker dies.
        if (fade.EffectiveLevel == 0 && channel?.Stream.Source != null)
            channel.Stop();
    }
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;
    protected override bool ContactsEnabledByDefault => false;

    internal static Sprite Create(BaseEngine engine, ushort parameter, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 9 || parameter != 6)
            return null;
        var marker = engine.Entities.Create<FortressAmbush>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        marker.Place(respawnable: false);
        return marker;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<FortressZero>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = PaletteName = FortressZero.Sheet;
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
        fade = null;
        fadingTrack = null;
        Control = new();
    }

    private static byte Material(X1TerrainSample cell) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(cell.X, cell.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { Alive: true, Dying: false, CrossingBossDoor: false } player)
            return;
        var state = X1FortressEncounter.For(Engine);
        if (Control.Phase == 0)
        {
            Control.Initialize(Origin, 6, state.Progress);
            Origin = Control.Origin;
            return;
        }

        if (Control.Action == 6)
        {
            var request = Control.AdvanceAmbush(state.Progress, player.Origin.X.Floor(), Material);
            if (request.Hold)
            {
                // $88:D375..D379 sends F6/02 before waiting for X.
                fadingTrack = Engine.GetSoundChannelByIndex(3)?.Stream.Source?.RelativePath;
                fade = new();
                fade.Submit(0xF6, 2, delay: 2);
                player.BeginEncounterHold(this);
            }
            // $88:D3B9 reads all ten pairs, including four after release.
            if (request.Command is int command)
                Engine.PlayNativeSound(OriginalGame.X1, (byte)command, "Fortress hallway battle", GetType().FullName);
            if (request.Release) player.EndEncounterHold(this);
        }
        else
            HandOff(player, state);

        if (Control.Phase == 0)
        {
            Kill();
            return;
        }
        Origin = Control.Origin;
        Visible = Control.Cursor != 0;
        Direction = Control.Action == 6 ? Direction.RIGHT : Direction.LEFT;
        if (Visible) SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }

    private void HandOff(Player player, X1FortressEncounter state)
    {
        var camera = Engine.Camera;
        var bounds = Engine.CameraConstraintsBox;
        var window = panel?.Target;
        byte cue = window?.TextState?.Visible ?? 0, mouth = window?.TextState?.Mouth ?? 0;
        bool printing = window?.DialogueSignals.Printing == true;
        var request = Control.HandOff(player.Origin.X.Floor(), player.Landed,
            bounds.Left.Floor(), camera.EffectiveX1Left, (Engine.PlayerArmorParts & ArmorParts.Arms) != 0,
            new(cue, mouth, printing));
        if (request.Hold)
        {
            player.BeginEncounterHold(this);
            // $88:D6F1 requests only the left edge. The dialogue waits for
            // the effective edge to catch up on a later camera pass.
            camera.RequestX1FollowWindow(new Box(2872, bounds.Top, bounds.Right - 2872, bounds.Height), 96);
        }
        if (request.Portrait == 6)
            FortressZero.ReservePortrait(IntroSpeaker.WoundedAlly, out portrait);
        if (request.Message is byte message)
            X1CapsuleDialogueHUD.TryOpenFortressMessage(message, out panel);
        if (portrait?.Target is { Alive: true, MarkedToRemove: false } face)
            face.Advance(cue, mouth, printing);
        if (request.AwardArms) Engine.TryGrantArmor(ArmorParts.Arms);
        if (request.Release) player.EndEncounterHold(this);
        if (request.AwardArms || request.Release) state.DefeatVile();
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
        Control.Phase, Control.Action, Control.Step, Control.Delay, Control.EventIndex, Control.HoldTime,
        Control.Contact, Control.LastMouth, queue = 6,
        script = Control.Cursor == 0 ? null : new { Control.Image, Control.Cursor, Control.Remaining, Control.Flags }
    };
}
