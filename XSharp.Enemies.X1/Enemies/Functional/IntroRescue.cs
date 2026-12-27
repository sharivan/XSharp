using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Graphics.X1;
using XSharp.NPCs.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public sealed partial class RoadAttackerCarrier : IPlayerPoseEffect, IPlayerPaletteEffect
{
    private IntroPlayerControl rescuePlayer;

    public IntroPlayerControl GetRescueControl(Player player)
    {
        if (player?.CaptureOwner is RoadAttackerPassenger owner && passenger?.Target == owner)
            return rescuePlayer ?? owner.CapturedControl;
        return player is { EncounterHeld: true } && rescuePlayer?.Mode == IntroPlayerControl.Phase.Conversation
            ? rescuePlayer : null;
    }

    // $1A takes control one player pass before it submits the walk image.
    private bool RetainExitPose(Player player) => holdingExitView &&
        player?.VictoryPhase == Player.X1VictoryPhase.Initialize;

    private static bool UseIntroRecoil(Player player) =>
        player.SpriteSheetName == "X" && Engine.PlayerArmorEquipment.Parts == ArmorParts.None;

    public PlayerPoseOverlay? GetPlayerPose(Player player) => RetainExitPose(player)
        ? new PlayerPoseOverlay(IntroPortraitArt.PlayerSheet, 0)
        : GetRescueControl(player)?.PoseFor(player, UseIntroRecoil(player));

    public string GetPlayerPaletteName(Player player)
    {
        var control = GetRescueControl(player);
        if (RetainExitPose(player) || control?.Assembly == 0x66)
            return IntroPortraitArt.PlayerSheet;
        if (control is not { Image: >= 51 and <= 53 } || player.SpriteSheetName != "X")
            return null;
        // $81:8F18 switches to OBJ bank zero while animation bit 6 is set.
        if ((control.Flags & 0x40) != 0)
            return "flashingPalette";
        return UseIntroRecoil(player) ? IntroPortraitArt.PlayerSheet : null;
    }

    // Fallback and localized dialogue. Advance on the player's input,
    // never on a recorded conversation length.
    internal const string Warning = """
        :::language en-US
        Give up, X. There's no way out.
        :::language pt-BR
        Desista, X. Não há saída.
        """;
    internal const string Farewell = """
        :::language en-US
        Zero! I couldn't stop him.
        ---
        I saw the fight, X.
        ---
        You held out long enough for me to get here.
        ---
        Look at the road behind us. You cleared a path through all of that.
        ---
        We can still catch him.
        ---
        I'll follow the ship. You take the road ahead.
        ---
        Keep your radio on. I'll call when I find him.
        ---
        See you soon, X.
        :::language pt-BR
        Zero! Não consegui detê-lo.
        ---
        Eu vi a luta, X.
        ---
        Você resistiu até eu chegar.
        ---
        Olhe a estrada atrás de nós. Você abriu caminho por tudo aquilo.
        ---
        Ainda dá tempo de alcançá-lo.
        ---
        Vou seguir a nave. Siga pela estrada.
        ---
        Fique com o rádio ligado. Aviso quando o encontrar.
        ---
        Até logo, X.
        """;

    private EntityReference<Dialogue> conversation;
    private X1CapsuleDialogueWindowControl dialogueWindow;
    private X1CapsuleDialogueTextControl dialogueText;
    private EntityReference<IntroDialoguePortrait> leftSpeaker, rightSpeaker;
    internal X1CapsuleDialogueWindowControl.State? WindowState => dialogueWindow?.Snapshot;
    internal X1CapsuleDialogueTextControl.State? TextState => dialogueText?.Snapshot;
    private EntityReference<Zero> ally;
    private EntityReference<IntroRescueShot> blast;
    private IntroRescueMotion rescue;
    private int? speakerX;
    private int exitTicks;
    private bool exitRequested;
    internal bool Rescuing => conversation is not null || rescue != null;

    internal void BeginRescue(RoadAttackerPassenger actor)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 4)
        {
            actor.Kill();
            return;
        }
        passenger = Engine.Entities.GetReferenceTo(actor);
        rescuePlayer = actor.TransferControl();
        dialogueWindow = new(0);
        ShowDialogue(Warning);
        rightSpeaker = ReservePortrait(IntroSpeaker.Captor);
        conversation.Target.SetRevealProgress(0, WarningGlyphs);
    }

    private void ShowDialogue(string text)
    {
        conversation = Engine.Entities.Create<Dialogue>();
        var panel = conversation.Target;
        ReserveWindow(panel);
        panel.Text = text;
        panel.StartSilent = false;
        panel.Borderless = true;
        panel.UseCameraCoordinates = true;
        panel.Spawn();
    }

    private EntityReference<IntroDialoguePortrait> ReservePortrait(IntroSpeaker speaker)
    {
        var slots = EnemySlots(Engine);
        if (slots?.Pool.HasFree == false || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null;
        var portrait = Engine.Entities.Create<IntroDialoguePortrait>();
        XSharp.Engine.Parity.SnesObjectSlot slot = default;
        if (slots != null && !slots.TryReserveUntilDeath(portrait.Target, out slot))
        {
            portrait.Target.Kill();
            return null;
        }
        portrait.Target.Begin(speaker, slot);
        return portrait;
    }

    private int AdvancePortrait(ref EntityReference<IntroDialoguePortrait> reference)
    {
        if (reference?.Target is not { MarkedToRemove: false } portrait)
            return 0;
        var text = TextState.GetValueOrDefault();
        portrait.Advance(text.Visible, text.Mouth != 0, dialogueText?.Active == true);
        if (portrait.MarkedToRemove)
            reference = null;
        return portrait is { Visible: true, MarkedToRemove: false } ? 36 : 0;
    }

    private void ClearDialogue()
    {
        leftSpeaker?.Target?.Kill();
        rightSpeaker?.Target?.Kill();
        leftSpeaker = rightSpeaker = null;
        conversation = null;
        dialogueWindow = null;
        dialogueText = null;
    }

    private const int WarningGlyphs = 67;
    private static readonly int[] PageLengths = [46, 71, 44, 78, 39, 74, 54, 23];

    // $84:C8D6 and $84:CB02 (US 1.1). The same text task drives native
    // glyphs, portrait cues and proportional progress for translations.
    internal static class IntroMessages
    {
        private static readonly byte[] bytes = Read();
        private static byte[] Read()
        {
            using var stream = typeof(RoadAttackerCarrier).Assembly.GetManifestResourceStream("IntroDialogue.bin")
                ?? throw new InvalidDataException("Missing X1 Intro dialogue programs.");
            byte[] result = new byte[0x285];
            stream.ReadExactly(result);
            return result;
        }

        internal static ReadOnlySpan<byte> Program(bool farewell) =>
            farewell ? bytes.AsSpan(0, 0x22C) : bytes.AsSpan(0x22C);

        internal static void Prepare()
        {
            _ = new X1CapsuleDialogueTextControl(Program(false));
            _ = new X1CapsuleDialogueTextControl(Program(true));
        }
    }

    private static void RevealFarewell(Dialogue panel, int glyphs)
    {
        for (int page = 0; page < panel.PageIndex; page++)
            glyphs -= PageLengths[page];
        // Keep a completed page on screen during its confirmation wait.
        if (glyphs > PageLengths[panel.PageIndex])
        {
            glyphs -= PageLengths[panel.PageIndex];
            panel.Next();
        }
        panel.SetRevealProgress(glyphs, PageLengths[panel.PageIndex]);
    }

    private void AdvanceDialogue(Dialogue panel)
    {
        panel.TextInsetRight = AdvancePortrait(ref rightSpeaker);
        panel.TextInsetLeft = AdvancePortrait(ref leftSpeaker);
        var step = dialogueWindow.Advance(new(TextRunning: dialogueText?.Active == true));
        panel.SetX1Window(step.Mask);
        if (step.Mask is { } mask)
        {
            panel.Visible = mask.HalfWidth > 0 && mask.HalfHeight > 0;
            panel.PanelBounds = new Box(Engine.Camera.Width / 2 - mask.HalfWidth,
                (Engine.Camera.Height - 224) / 2 + mask.CenterY - mask.HalfHeight,
                2 * mask.HalfWidth, 2 * mask.HalfHeight);
        }
        if (step.BeginText)
            dialogueText = new(IntroMessages.Program(dialogueWindow.Snapshot.IntroFarewell));
        if (dialogueText?.Active == true)
        {
            Keys keys = Engine.Player.PhysicalKeys;
            var update = dialogueText.Advance(new(AdvanceRequested: (keys & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS | Keys.SELECT)) != 0,
                StartHeld: (keys & Keys.START) != 0, Frame: unchecked((byte)Engine.FrameCounter)));
            if (update.SoundCommand is { } sound)
                Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, sound, "Intro text", GetType().FullName);
            if (dialogueWindow.Snapshot.IntroFarewell)
                RevealFarewell(panel, dialogueText.GlyphsPrinted);
            else
                panel.SetRevealProgress(dialogueText.GlyphsPrinted, WarningGlyphs);
            panel.ApplyX1Text(update.Commands);
        }
        else if (dialogueText != null)
            panel.SetRevealProgress(0, 1);
        if (step.FinishPrinting)
            panel.Close();
    }

    private bool WaitingForDialogue()
    {
        if (conversation is null)
            return false;
        if (conversation.Target is { MarkedToRemove: false } panel)
        {
            if (panel.Active && dialogueWindow != null)
            {
                AdvanceDialogue(panel);
                return true;
            }
            if (panel.Spawning || panel.Active)
                return true;
            panel.Kill();
        }
        ClearDialogue();
        return false;
    }

    private void AdvanceRescue(Player player, Func<X1TerrainSample, byte> terrain, int carrierStep)
    {
        if (player.Dying || !player.Alive || player.MarkedToRemove || player.NoClip || player.GodMode)
        {
            Kill();
            return;
        }
        var actor = passenger?.Target;
        if (carrierStep >= 22)
        {
            if (actor != null)
                ReleasePassenger();
            AdvanceDeparture(carrierStep);
            return;
        }
        if (actor is not { Alive: true, MarkedToRemove: false, Combat: not null } ||
            (rescue?.Standing != true && player.CaptureOwner != actor))
        {
            Kill();
            return;
        }
        if (WaitingForDialogue())
            return;
        if (rescue == null)
        {
            var slots = EnemySlots(Engine);
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 3 || slots?.Pool.HasFree == false)
            {
                Kill();
                return;
            }
            ally = Engine.Entities.Create<Zero>();
            var fraction = Vector.NULL_VECTOR;
            if (slots != null)
            {
                if (!ally.Target.TryReserveRescue(slots, actor, out var slot))
                {
                    Kill();
                    return;
                }
                fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
            }
            rescue = new(actor.Combat, player.Origin, Engine.Camera.Left.Floor(), fraction);
            ally.Target.Origin = rescue.Ally;
            ally.Target.Spawn();
            ally.Target.Visible = false;
            return;
        }

        if (ally.Target is not { MarkedToRemove: false } support)
        {
            Kill();
            return;
        }
        if (support.ConsumeRescueInitialization())
            return;
        // $83:D512..D63A calls $83:D80D before movement and recoil
        // throughout the damaged armor's escape, including boarding.
        if (actor.Combat.Phase is 0x1C or 0x1E or 0x20 or 0x22 && player.X1EightTickBoundary)
            XSharp.Engine.Entities.Effects.X1BossSmoke.EmitWithRandomDrift(actor.Combat.Position.RoundToFloor() + (17, -11));
        if (actor.Combat.Phase == 0x1C && player.X1LogicPhase == 0)
            EmitRecoilDust(actor.Combat);
        rescue.Advance(actor.Combat, terrain, Engine.WorldCameraLeftTop.X.Floor() + Engine.Camera.Width.Floor(), ActiveClamp);
        bool flash = actor.SyncEscape(rescue);
        if (rescue.HitThisUpdate)
        {
            rescuePlayer.Request(IntroPlayerControl.Phase.Stun);
            EmitImpact(actor, flash);
        }
        else if (rescue.Player.Started && rescuePlayer.Mode == IntroPlayerControl.Phase.Stun)
            rescuePlayer.AdvanceCapture(rescue.Player.Ready);
        if (rescue.Player.ReleasePulse)
            EmitReleaseEffect();
        if (player.CaptureOwner == actor)
        {
            player.SetCapturedPose(actor, rescue.Player.Position, false, false,
                rescue.Player.Started ? rescue.Player.ControllerVelocity : player.ControllerVelocity);
            if (rescue.Standing)
            {
                rescuePlayer.Request(IntroPlayerControl.Phase.Conversation);
                player.ReleaseCapture(actor, Vector.NULL_VECTOR);
                player.BeginEncounterHold(this, rescue.Player.ControllerVelocity);
            }
        }
        support.Origin = rescue.Ally;
        support.Velocity = rescue.AllyVelocity;
        support.Visible = RoadAttacker.InDisplayWindow(Engine, support.Origin);
        if (rescue.Fired)
            blast = IntroRescueShot.Launch(rescue, support);
        else if (blast?.Target is { MarkedToRemove: false } projectile)
        {
            if (rescue.ShotActive)
                projectile.Sync(rescue);
            else
            {
                projectile.Kill();
                blast = null;
            }
        }
        bool uploading = rescue.MusicRequested &&
            Engine.RequestX1IntroMusic(this, rescue.Standing ? (byte)0x26 : (byte)0x25);
        if (rescue.AllyPhase == 2 && rescue.AllyStep == 2)
            support.Approach();
        else
            support.ShowImage(rescue.AllyImage, suspend: uploading && rescue.Standing);
        if (rescue.Fired)
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x02, "Rescue shot", GetType().FullName);
        if (rescue.Recall && !recall)
            RecallCarrier();
        if (rescue.Pan)
            FrameEscape(support);
        if (rescue.Board)
            ConfirmBoarding();
    }

    private void AdvanceDeparture(int carrierStep)
    {
        if (ally?.Target is not { Alive: true, MarkedToRemove: false } support)
        {
            Kill();
            return;
        }
        // $88:A6C5. The conversation releases the ship, then the NPC
        // springs upward after seven updates. Hand off to X off screen.
        rescuePlayer.Speak(dialogueText?.Snapshot.Visible ?? 0);
        if (motion.Finished)
        {
            if (exitTicks == 0)
            {
                WaitingForDialogue();
                rescue.AllyPhase = 8;
                rescue.AllyStep = 0;
                exitTicks++;
                return;
            }
            if (rescue.AllyStep != 4)
            {
                rescue.AllyStep = 2;
                support.ShowImage(System.Math.Min(11 + exitTicks, 17));
                // $88:A6DA arms VY one update before the first lift.
                if (exitTicks == 7)
                {
                    rescue.AllyStep = 4;
                    support.Velocity = (support.Velocity.X, -XSharp.Math.Fixed.FixedSingle.FromSubpixels(0xAA6));
                }
            }
            else if (!exitRequested)
            {
                // $88:A6F5 reads the previous $0E before advancing only Y.
                // Even the final, already hidden update still moves the NPC.
                if (!support.Visible)
                {
                    Engine.Player.RequestX1IntroExit();
                    exitRequested = true;
                }
                support.Origin += (0, support.Velocity.Y);
            }
            else
            {
                Engine.Player.EndEncounterHold(this);
                exitTicks = -1;
                return;
            }
            support.Visible = RoadAttacker.InDisplayWindow(Engine, support.Origin);
            exitTicks++;
            return;
        }
        rescue.AdvanceFarewell();
        bool uploading = rescue.MusicRequested && Engine.RequestX1IntroMusic(this, 0x26);
        if (dialogueText != null)
            support.Converse(rescue, dialogueText.Snapshot.Visible, dialogueText.Snapshot.Mouth);
        else
            support.ShowImage(rescue.AllyImage, suspend: uploading);
        if (!uploading)
            support.Visible = RoadAttacker.InDisplayWindow(Engine, support.Origin);
        if (carrierStep < 24)
            return;
        if (conversation is null)
        {
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            {
                Kill();
                return;
            }
            // $88:96E3..9708 schedules the window on this update. The right
            // speaker reuses the passenger slot ($87:ABAE, $86:D17A).
            speakerX = Engine.Camera.Left.Floor() + 192;
            dialogueWindow = X1CapsuleDialogueWindowControl.CreateIntroFarewell();
            dialogueWindow.Advance();
            ShowDialogue(Farewell);
            rightSpeaker = ReservePortrait(IntroSpeaker.Ally);
            leftSpeaker = ReservePortrait(IntroSpeaker.Player);
            conversation.Target.SetRevealProgress(0, PageLengths[0]);
            return;
        }
        if (!WaitingForDialogue() || conversation?.Target is { Active: false, Spawning: false })
            ClearDeparture();
    }

    private void EndRescue()
    {
        conversation?.Target?.Kill();
        ally?.Target?.Kill();
        blast?.Target?.Kill();
        ClearDialogue();
        ally = null;
        blast = null;
        rescue = null;
        rescuePlayer = null;
        speakerX = null;
        exitRequested = false;
        exitTicks = 0;
    }
}

internal sealed class IntroRescueShot : IntroEncounterShot, IMovieActorState
{
    internal int ShotPhase, ShotStep, ShotImage, ShotTicks;
    private Vector fractions;
    private ushort? sourceAddress;

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = ShotPhase, step = ShotStep, remaining = ShotTicks, source = sourceAddress
    };

    protected override void OnReserve(ContentObjectSlotPool pool)
    {
        pool.WriteRetainedByte(Index, 0x0A, 0x1C);
        if (sourceAddress.HasValue)
            pool.WriteRetainedWord(Index, 0x0C, sourceAddress.Value);
    }

    // $88:A744 reserves a player weapon slot through $82:833E and writes
    // only integer coordinates. Keep the previous occupant's fractional bytes.
    internal static IntroRescueShot Launch(IntroRescueMotion controller, Zero source = null)
    {
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1228, 64, 8) : null;
        if (slots?.Pool.HasFree == false)
            return null;
        IntroRescueShot shot = Engine.Entities.Create<IntroRescueShot>();
        if (shot == null)
            return null;
        if (slots != null)
        {
            if (source != null && RoadAttackerCarrier.EnemySlots(Engine) is { } actors &&
                actors.Pool.TryGetOwnedSlot(source.Index, out var parent))
                shot.sourceAddress = parent.Address;
            if (!shot.TryReserve(slots, out var slot))
            {
                shot.Kill();
                return null;
            }
            shot.fractions = slot.ApplyFractions(Vector.NULL_VECTOR);
        }
        shot.Spawn();
        shot.Sync(controller);
        return shot;
    }

    internal void Sync(IntroRescueMotion controller)
    {
        (ShotPhase, ShotStep, ShotImage, ShotTicks) = controller.ShotState;
        Origin = controller.Shot + fractions;
        Visible = controller.ShotVisible;
        if (!Spawning)
            CurrentAnimation.CurrentFrame = ShotImage;
    }

    [Precache] internal static void Precache() => ZeroX1Art.Precache(Engine);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = PaletteName = ZeroX1Art.Sheet;
        SetAnimationNames("Blast");
        InitialAnimationName = "Blast";
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = Visible = false;
        Direction = Direction.RIGHT;
        // $81:A5CA programs the speed before the ten stationary muzzle ticks.
        Velocity = (IntroRescueMotion.ShotHorizontal, 0);
    }
}
