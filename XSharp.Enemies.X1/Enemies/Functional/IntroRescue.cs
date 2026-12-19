using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics.X1;
using XSharp.NPCs.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public sealed partial class RoadAttackerCarrier
{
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
        X, are you hurt?
        ---
        I'll follow the ship. Take the road ahead.
        :::language pt-BR
        X, você se machucou?
        ---
        Vou seguir a nave. Siga pela estrada.
        """;

    private EntityReference<Dialogue> conversation;
    private X1CapsuleDialogueWindowControl warningWindow;
    private X1CapsuleDialogueTextControl warningText;
    private EntityReference<Zero> ally;
    private EntityReference<IntroRescueShot> blast;
    private IntroRescueMotion rescue;
    private int departureDelay, exitTicks;
    internal bool Rescuing => conversation is not null || rescue != null;

    internal void BeginRescue(RoadAttackerPassenger actor)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 4)
        {
            actor.Kill();
            return;
        }
        passenger = Engine.Entities.GetReferenceTo(actor);
        warningWindow = new(0);
        ShowDialogue(Warning);
        conversation.Target.SetRevealProgress(0, WarningGlyphs);
    }

    private void ShowDialogue(string text)
    {
        conversation = Engine.Entities.Create<Dialogue>();
        var panel = conversation.Target;
        panel.Text = text;
        panel.StartSilent = false;
        panel.PanelBounds = new Box(16, 12, Engine.StageSize.X - 32, 84);
        panel.Spawn();
    }

    // $84:CB02, message 1. Only the four line lengths affect the
    // typewriter clock. The localized HUD owns the actual characters.
    private const int WarningGlyphs = 20 + 19 + 13 + 16;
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

    private void AdvanceWarning(Dialogue panel)
    {
        var step = warningWindow.Advance(new(TextRunning: warningText?.Active == true));
        if (step.Mask is { } mask)
        {
            panel.Visible = mask.HalfWidth > 0 && mask.HalfHeight > 0;
            panel.PanelBounds = new Box(Engine.StageSize.X / 2 - mask.HalfWidth, mask.CenterY - mask.HalfHeight,
                2 * mask.HalfWidth, 2 * mask.HalfHeight);
        }
        if (step.BeginText)
            warningText = new(WarningProgram());
        if (warningText?.Active == true)
        {
            Keys keys = Engine.Player.PhysicalKeys;
            warningText.Advance(new(AdvanceRequested: (keys & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS | Keys.SELECT)) != 0,
                StartHeld: (keys & Keys.START) != 0, Frame: unchecked((byte)Engine.FrameCounter)));
            panel.SetRevealProgress(warningText.Snapshot.Position - 3, WarningGlyphs);
        }
        if (step.FinishPrinting)
            panel.Close();
    }

    private bool WaitingForDialogue()
    {
        if (conversation is null)
            return false;
        if (conversation.Target is { MarkedToRemove: false } panel)
        {
            if (panel.Active && warningWindow != null)
            {
                AdvanceWarning(panel);
                return true;
            }
            if (panel.Spawning || panel.Active)
                return true;
            panel.Kill();
        }
        conversation = null;
        warningWindow = null;
        warningText = null;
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
            blast = Engine.Entities.Create<IntroRescueShot>();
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
            blast.Target.Spawn();
            return;
        }

        if (ally.Target is not { MarkedToRemove: false } support ||
            blast.Target is not { MarkedToRemove: false } projectile)
        {
            Kill();
            return;
        }
        rescue.Advance(actor.Combat, terrain);
        actor.SyncEscape(rescue);
        if (player.CaptureOwner == actor)
        {
            player.SetCapturedPose(actor, rescue.Player.Position, false, false,
                rescue.Player.Started ? rescue.Player.ControllerVelocity : player.ControllerVelocity);
            if (rescue.Standing)
            {
                player.ReleaseCapture(actor, Vector.NULL_VECTOR);
                player.BeginEncounterHold(this, rescue.Player.ControllerVelocity);
            }
        }
        support.Origin = rescue.Ally;
        support.SetPose(rescue.AllyPhase switch
        {
            2 when rescue.AllyStep == 2 => ZeroPose.Dash,
            0 when rescue.ShotVisible => ZeroPose.Aim,
            0 => ZeroPose.Charge,
            _ => ZeroPose.Idle
        });
        projectile.Visible = rescue.ShotVisible;
        projectile.Origin = rescue.Shot;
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
        if (motion.Finished)
        {
            if (exitTicks == 0)
            {
                exitTicks++;
                return;
            }
            if (exitTicks <= 7)
                support.Crouch();
            else if (support.Origin.Y.Floor() >= Engine.Camera.Top.Floor() - 32)
            {
                support.Jump();
                support.Origin -= (0, XSharp.Math.Fixed.FixedSingle.FromSubpixels(0xAA6));
            }
            else
            {
                Engine.Player.BeginX1IntroExit();
                Engine.Player.EndEncounterHold(this);
                exitTicks = -1;
                return;
            }
            exitTicks++;
            return;
        }
        support.Idle();
        if (carrierStep < 24)
            return;
        // The second dialogue starts after the ship clears the view.
        if (++departureDelay < 52)
            return;
        if (departureDelay == 52)
        {
            if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            {
                Kill();
                return;
            }
            ShowDialogue(Farewell);
            return;
        }
        if (WaitingForDialogue())
            return;
        ClearDeparture();
    }

    private void EndRescue()
    {
        conversation?.Target?.Kill();
        ally?.Target?.Kill();
        blast?.Target?.Kill();
        conversation = null;
        warningWindow = null;
        warningText = null;
        ally = null;
        blast = null;
        rescue = null;
        departureDelay = exitTicks = 0;
    }
}

internal sealed class IntroRescueShot : Sprite
{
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
