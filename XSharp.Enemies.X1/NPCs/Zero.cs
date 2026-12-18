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
        SetAnimationNames("Zero");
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

    public void SetPose(ZeroPose pose) => CurrentAnimation.CurrentFrame = (int)pose;
}
