using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Native chip recovery notification; it follows X without sharing
/// his animation clock or collision. All pixels are precached from the atlas.</summary>
[NativeSoundGame(OriginalGame.X3)]
public sealed class X3HelmetRecoveryFlashEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X3 Helmet Recovery", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X3HelmetRecovery.png");
        var sequence = sheet.AddFrameSquence("Flash");
        for (int i = 0; i < 21; i++)
            sequence.AddFrame(31, 31, i * 64, 0, 64, 64);
        sheet.ReleaseCurrentTexture();
    }
    private X3HelmetRecoveryFlashControl control = new();
    private EntityReference<Player> owner;
    private long initializedFrame;
    public Player PlayerOwner
    {
        get => owner; set => owner = Engine.Entities.GetReferenceTo(value);
    }
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X3 Helmet Recovery";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        SetCurrentAnimationByName("Flash");
        Animating = false;
        DefaultDirection = Direction.RIGHT;
        CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        control.Initialize();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused)
            return;
        var player = PlayerOwner;
        if (Engine.FrameCounter != initializedFrame)
            control.Advance(player == null || !player.Alive || player.MarkedToRemove || player.Dying || player.Health <= 0 || player.IsCaptured);
        Sync();
        if (!control.Active)
            Kill();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    private void Sync()
    {
        var player = PlayerOwner;
        Visible = control.Active && control.Visible;
        if (player == null || !Visible)
            return;
        // Original small actors copy integer +05/+08 before the player moves.
        Origin = player.Origin.RoundToFloor();
        Layer = player.Layer;
        Direction = player.Direction;
        CurrentAnimation.CurrentFrame = control.Image - 1;
    }
    protected override void DoPhysics()
    {
    }
}
