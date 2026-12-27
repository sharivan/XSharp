using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Engine.Entities.NPCs;
using XSharp.Engine.Graphics;
using XSharp.Graphics.X1;

namespace XSharp.NPCs.X1;

/// <summary>Scripted X1 actor. Scene progression belongs to the caller.</summary>
[Entity("npc_zero_x1")]
public sealed class Zero : NPC
{
    private bool rescueSlot, initializeWithArmor, awaitingInitialization;
    private int? suspendedImage;
    public override bool InitializeInCurrentUpdate => initializeWithArmor;
    internal int? IntroImage => suspendedImage ?? CurrentAnimation?.CurrentFrame;
    internal bool IntroSubmitted => !suspendedImage.HasValue && Visible;

    // $83:D78A reserves an enemy record from the armor's own sweep.
    // Only a later slot receives its $88:A39C initialization on this pass.
    internal bool TryReserveRescue(SnesObjectPoolController slots, Entity armor, out SnesObjectSlot slot)
    {
        if (!slots.TryReserveUntilDeath(this, out slot))
            return false;
        if (slots.Pool.TryGetOwnedSlot(armor.Index, out var source))
        {
            rescueSlot = true;
            initializeWithArmor = slot.Address > source.Address;
            awaitingInitialization = !initializeWithArmor;
        }
        return true;
    }

    internal bool ConsumeRescueInitialization()
    {
        bool initializing = awaitingInitialization;
        awaitingInitialization = false;
        return initializing;
    }

    [Precache]
    internal static void Precache() => ZeroX1Art.Precache(Engine);

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = PaletteName = ZeroX1Art.Sheet;
        SetAnimationNames("Zero", "Intro", "ChargeOrb");
        InitialAnimationName = "Zero";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Animating = false;
        if (rescueSlot)
        {
            // The charge script and its vertical adjustment start on the
            // following visit. Image zero is live but has not been drawn.
            InitializeHealth(127);
            Visible = false;
            ShowImage(0);
        }
        else
            Idle();
    }

    [Input] public void Idle() => SetPose(ZeroPose.Idle);
    [Input] public void Charge() => SetPose(ZeroPose.Charge);
    [Input] public void Aim() => SetPose(ZeroPose.Aim);
    [Input] public void Dash() => SetPose(ZeroPose.Dash);
    [Input] public void Crouch() => SetPose(ZeroPose.Crouch);
    [Input] public void Jump() => SetPose(ZeroPose.Jump);

    public void SetPose(ZeroPose pose) => SetCurrentAnimationByName("Zero", (int)pose);

    private int speechTicks, speechIndex, dashTicks;
    internal int? SpeechRemaining => speechTicks == 0 ? null : speechTicks;
    private static readonly int[] Speech = [4, 6, 4, 6, 4, 6, 4, 5, 6, 4, 6];

    internal void ShowImage(int image, bool suspend = false)
    {
        // $88:A65D selects the new image before its blocking upload. OAM
        // still displays the previous frame until $88:A3ED resumes.
        if (suspend)
        {
            suspendedImage = image;
            return;
        }
        suspendedImage = null;
        SetCurrentAnimationByName("Intro", image);
        var orb = GetAnimation(2);
        orb.Visible = image is >= 8 and <= 10;
        if (orb.Visible)
            orb.CurrentFrame = image - 8;
        Animating = false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        base.RenderAnimation(target, animation);
        if (animation == GetAnimation(1) && GetAnimation(2).Visible)
            GetAnimation(2).Render(target);
    }

    // $88:A678..A6B9 reads the preceding text update once per dispatch.
    // Turning toward the first speaker and accepting cue 4 are distinct.
    internal void Converse(IntroRescueMotion motion, byte speaker, byte mouth)
    {
        switch (motion.AllyStep)
        {
            case 6 when speaker != 0:
                Direction = Direction.LEFT;
                motion.AllyStep = 8;
                speechIndex = 0;
                speechTicks = 6;
                break;
            case 8 when speaker == 4:
                motion.AllyStep = 10;
                return;
            case 10 when speaker == 0:
                motion.AllyStep = 12;
                speechTicks = 0;
                ShowImage(4);
                return;
            case 10 when mouth != 0:
                speechIndex = 0;
                speechTicks = 6;
                break;
            case 10:
                if (--speechTicks != 0)
                    return;
                speechTicks = 6;
                speechIndex = (speechIndex + 1) % Speech.Length;
                break;
            default:
                return;
        }
        ShowImage(Speech[speechIndex]);
    }

    internal void Approach() => ShowImage((++dashTicks / 3) % 4);

}
