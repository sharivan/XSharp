using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics.X1;
using XSharp.NPCs.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public sealed partial class RoadAttackerCarrier : IPlayerPoseEffect
{
    private IntroPlayerControl rescuePlayer;

    public IntroPlayerControl GetRescueControl(Player player)
    {
        if (player?.CaptureOwner is RoadAttackerPassenger owner && passenger?.Target == owner)
            return rescuePlayer ?? owner.CapturedControl;
        return player is { EncounterHeld: true } && rescuePlayer?.Mode == IntroPlayerControl.Phase.Conversation
            ? rescuePlayer : null;
    }

    public PlayerPoseOverlay? GetPlayerPose(Player player) => GetRescueControl(player)?.PoseFor(player);

    // Short local dialogue for this map. Advance on the player's input,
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

    // $84:CB02, message 1. Only the four line lengths affect the
    // typewriter clock. The localized HUD owns the actual characters.
    private const int WarningGlyphs = 19 + 19 + 13 + 16;
    private static byte[] WarningProgram()
    {
        byte[] program = new byte[3 + WarningGlyphs + 4];
        program[0] = 0x8A;
        program[1] = 0x88;
        program[2] = 4;
        program[^4] = 0x81; // Wait for confirmation.
        program[^3] = 0x86;
        program[^2] = 9; // Scroll nine rows.
        program[^1] = 0x82;
        return program;
    }

    // $84:C8D6, message 0. Blank glyphs drive the same scheduler regardless
    // of language. The visibility commands also cue the actors in the scene.
    private static readonly int[] PageLengths = [46, 71, 44, 78, 39, 74, 54, 23];
    private static readonly byte[] FarewellTiming = FarewellProgram();

    private static byte[] FarewellProgram()
    {
        ReadOnlySpan<byte> rows = [7, 9, 7, 11, 5, 11, 7];
        List<byte> program = [0x8A, 0x88, 4, 0x8A];
        for (int page = 0; page < PageLengths.Length; page++)
        {
            if (page == 1)
                program.Add(0x8A);
            for (int i = 0; i < PageLengths[page]; i++)
            {
                if (page == 2 && i == 10)
                    program.Add(0x8A);
                program.Add(0);
            }
            if (page == 0)
                program.Add(0x8A);
            program.Add(0x81);
            if (page < rows.Length)
                program.AddRange([0x86, rows[page], 0x87, 30]);
        }
        program.Add(0x82);
        return program.ToArray();
    }

    private static void RevealFarewell(Dialogue panel, int position)
    {
        int glyphs = FarewellTiming.AsSpan(0, position).Count((byte)0);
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
        if (step.Mask is { } mask)
        {
            panel.Visible = mask.HalfWidth > 0 && mask.HalfHeight > 0;
            panel.PanelBounds = new Box(Engine.Camera.Width / 2 - mask.HalfWidth,
                (Engine.Camera.Height - 224) / 2 + mask.CenterY - mask.HalfHeight,
                2 * mask.HalfWidth, 2 * mask.HalfHeight);
        }
        if (step.BeginText)
            dialogueText = new(dialogueWindow.Snapshot.IntroFarewell ? FarewellTiming : WarningProgram());
        if (dialogueText?.Active == true)
        {
            Keys keys = Engine.Player.PhysicalKeys;
            var update = dialogueText.Advance(new(AdvanceRequested: (keys & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS | Keys.SELECT)) != 0,
                StartHeld: (keys & Keys.START) != 0, Frame: unchecked((byte)Engine.FrameCounter)));
            if (update.SoundCommand is { } sound)
                Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, sound, "Intro text", GetType().FullName);
            if (dialogueWindow.Snapshot.IntroFarewell)
                RevealFarewell(panel, dialogueText.Snapshot.Position);
            else
                panel.SetRevealProgress(dialogueText.Snapshot.Position - 3, WarningGlyphs);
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
                if (!slots.TryReserveUntilDeath(ally.Target, out var slot))
                {
                    Kill();
                    return;
                }
                fraction = slot.ApplyFractions(Vector.NULL_VECTOR);
            }
            rescue = new(actor.Combat, player.Origin, Engine.Camera.Left.Floor(), fraction);
            ally.Target.Origin = rescue.Ally;
            ally.Target.Spawn();
            return;
        }

        if (ally.Target is not { MarkedToRemove: false } support)
        {
            Kill();
            return;
        }
        // $83:D512..D63A calls $83:D80D before movement and recoil
        // throughout the damaged armor's escape, including boarding.
        if (actor.Combat.Phase is 0x1C or 0x1E or 0x20 or 0x22 && player.X1EightTickBoundary)
            XSharp.Engine.Entities.Effects.X1BossSmoke.EmitWithRandomDrift(actor.Combat.Position.RoundToFloor() + (17, -11));
        if (actor.Combat.Phase == 0x1C && player.X1LogicPhase == 0)
            EmitRecoilDust(actor.Combat);
        rescue.Advance(actor.Combat, terrain, Engine.WorldCameraLeftTop.X.Floor() + Engine.Camera.Width.Floor());
        actor.SyncEscape(rescue);
        if (rescue.HitThisUpdate)
        {
            rescuePlayer.Request(IntroPlayerControl.Phase.Stun);
            EmitImpact(actor);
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
        support.SetPose(rescue.AllyPhase switch
        {
            2 when rescue.AllyStep == 2 => ZeroPose.Dash,
            0 when rescue.ShotActive => ZeroPose.Aim,
            0 => ZeroPose.Charge,
            _ => ZeroPose.Idle
        });
        if (rescue.Fired)
            blast = IntroRescueShot.Launch(rescue);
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
        if (rescue.MusicRequested)
            Engine.RequestX1IntroMusic(this, rescue.Standing ? (byte)0x26 : (byte)0x25);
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
                exitTicks++;
                return;
            }
            if (exitTicks < 7)
                support.Crouch();
            else if (exitTicks == 7)
                support.Jump();
            else if (!exitRequested)
            {
                support.Jump();
                support.Origin -= (0, XSharp.Math.Fixed.FixedSingle.FromSubpixels(0xAA6));
                if (support.Origin.Y.Floor() < Engine.Camera.Top.Floor() - 32)
                {
                    Engine.Player.RequestX1IntroExit();
                    exitRequested = true;
                }
            }
            else
            {
                Engine.Player.EndEncounterHold(this);
                exitTicks = -1;
                return;
            }
            exitTicks++;
            return;
        }
        rescue.AdvanceFarewell();
        if (rescue.MusicRequested)
            Engine.RequestX1IntroMusic(this, 0x26);
        support.Idle();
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
        // $88:A678 samples the text task before it advances.
        if (dialogueText?.Snapshot.Visible > 0)
            support.Direction = Direction.LEFT;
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

internal sealed class IntroRescueShot : Sprite
{
    internal int ShotPhase, ShotStep, ShotImage, ShotTicks;
    private Vector fractions;

    // $88:A744 reserves a player weapon slot through $82:833E and writes
    // only integer coordinates. Keep the previous occupant's fractional bytes.
    internal static IntroRescueShot Launch(IntroRescueMotion controller)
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
            if (!slots.TryReserveUntilDeath(shot, out var slot))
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
    }
}
