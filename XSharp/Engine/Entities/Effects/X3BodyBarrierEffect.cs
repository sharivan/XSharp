using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Presentation of the player's independent native barrier protocol.
/// Original tiles and palettes are composed ahead of time; gameplay never reads a ROM.</summary>
public sealed class X3BodyBarrierEffect : SpriteEffect
{
    public override bool InitializeInCurrentUpdate => true;
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X3 Body Barrier", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X3BodyBarrier.png");
        var sequence = sheet.AddFrameSquence("Barrier", 0);
        for (int image = 0; image < 13; image++)
            sequence.AddFrame(31, 31, image * 64, 0, 64, 64);
        sheet.ReleaseCurrentTexture();
    }

    private EntityReference<Player> owner;
    public Player PlayerOwner
    {
        get => owner; set => owner = Engine.Entities.GetReferenceTo(value);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X3 Body Barrier";
        UpdateDirectionFromParent = UpdateOriginFromParentDirection = false;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName("Barrier");
        Animating = false;
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        PlayerOwner?.AdvanceBodyBarrier();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused)
            return;
        if (FrameCounter != 0)
            PlayerOwner?.AdvanceBodyBarrier();
        Sync();
    }
    protected override void OnPostThink()
    {
        base.OnPostThink();
        // Custom profiles can complete player motion after actor Think. Follow
        // the final position too, without advancing the native effect clock twice.
        Sync();
    }
    private void Sync()
    {
        var player = PlayerOwner;
        if (player == null || !player.Alive || player.MarkedToRemove || !player.BodyBarrier.Active)
        {
            Kill();
            return;
        }
        // Doors freeze the barrier's callbacks while moving X. Keep the same
        // subpixel origin so inherited deltas also line up at pixel boundaries.
        if (Parent != player) Parent = player;
        if (Origin != player.Origin) Origin = player.Origin;
        Layer = player.Layer;
        Visible = player.BodyBarrier.Visible;
        CurrentAnimation.CurrentFrame = player.BodyBarrier.Image;
    }
    protected override void DoPhysics()
    {
    }
}
