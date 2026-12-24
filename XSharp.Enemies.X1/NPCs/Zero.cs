using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.NPCs;
using XSharp.Engine.Graphics;
using XSharp.Graphics.X1;

namespace XSharp.NPCs.X1;

/// <summary>Scripted X1 actor. Scene progression belongs to the caller.</summary>
[Entity("npc_zero_x1")]
public sealed class Zero : NPC
{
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
    private bool speaking;
    private static readonly int[] Speech = [4, 6, 4, 6, 4, 6, 4, 5, 6, 4, 6];

    internal void ShowImage(int image)
    {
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

    // $88:A678..A6B9 reads the preceding text update. The mouth clock
    // restarts at image 4 on every wait, including the scroll between pages.
    internal void Converse(byte speaker, byte mouth)
    {
        if (speaker != 0)
            Direction = Direction.LEFT;
        if (speaker == 4 && !speaking)
        {
            speaking = true;
            speechTicks = 6;
            speechIndex = 0;
        }
        else if (speaker == 0 || mouth != 0 || !speaking)
        {
            speechTicks = 6;
            speechIndex = 0;
        }
        else if (--speechTicks == 0)
        {
            speechTicks = 6;
            speechIndex = (speechIndex + 1) % Speech.Length;
        }
        ShowImage(Speech[speechIndex]);
    }

    internal void Approach() => ShowImage((++dashTicks / 3) % 4);

}
