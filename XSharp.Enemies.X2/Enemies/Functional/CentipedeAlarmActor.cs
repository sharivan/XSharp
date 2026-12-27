using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;

namespace XSharp.Enemies.X2;

/// <summary>Camera-placed alarm devices use enemy slots but have no combat pass.</summary>
internal abstract class CentipedeAlarmActor : Sprite, ICameraEnemyMarker
{
    private ushort nativeSlot;

    protected abstract string Sheet { get; }
    bool ICameraEnemyMarker.RequiresEnemySlot => true;
    bool ICameraEnemyMarker.HasPendingEnemySlot => nativeSlot != 0;
    public override int ControllerPriority => nativeSlot == 0 ? 0 : 100 + (nativeSlot - 0x0D18) / 64;

    internal void Reserve(SnesObjectSlot slot)
    {
        nativeSlot = slot.Address;
        Origin = slot.ApplyFractions(Origin);
    }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && nativeSlot != 0) && base.RestorePropertyOnSpawn(name);

    protected override void OnDeath()
    {
        base.OnDeath();
        nativeSlot = 0;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    protected void Present(int pose)
    {
        if (CurrentAnimation == null) return;
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
        Visible = Engine.Camera is { } camera && X2ActorCulling.IsInsideDrawWindow(
            PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), camera.Left.Floor(), camera.Top.Floor());
    }

    protected override void DoPhysics() { }
}
