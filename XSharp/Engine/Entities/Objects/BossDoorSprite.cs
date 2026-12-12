using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

internal class BossDoorSprite : Sprite, IFSMEntity<BossDoorState>
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        var spriteSheet = Engine.CreateSpriteSheet("BoosDoor", true, true);
        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.BossDoor.png");

        var bossDoorHitbox = new Box(Vector.NULL_VECTOR, (-8, -23), (24, 25));

        var sequence = spriteSheet.AddFrameSquence("Closed");
        sequence.OriginOffset = -bossDoorHitbox.Mins;
        sequence.Hitbox = bossDoorHitbox;
        sequence.AddFrame(0, 0, 32, 0, 32, 48, 1, true);

        sequence = spriteSheet.AddFrameSquence("Opening");
        sequence.OriginOffset = -bossDoorHitbox.Mins;
        sequence.Hitbox = bossDoorHitbox;
        sequence.AddFrame(0, 0, 64, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 96, 0, 32, 48, 2);
        sequence.AddFrame(0, 0, 128, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 64, 0, 32, 48, 2);
        sequence.AddFrame(0, 0, 160, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 192, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 224, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 64, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 160, 0, 32, 48, 2);
        sequence.AddFrame(0, 0, 192, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 224, 0, 32, 48, 2);
        sequence.AddFrame(0, 0, 96, 0, 32, 48, 2);
        sequence.AddFrame(0, 0, 128, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 96, 0, 32, 48, 2);
        sequence.AddFrame(0, 0, 256, 0, 32, 48, 4);
        sequence.AddFrame(0, 0, 288, 0, 32, 48, 4);

        sequence = spriteSheet.AddFrameSquence("PlayerCrossing");
        sequence.OriginOffset = -bossDoorHitbox.Mins;
        sequence.Hitbox = bossDoorHitbox;
        sequence.AddFrame(0, 0, 32, 48, 1, true);

        sequence = spriteSheet.AddFrameSquence("Closing");
        sequence.OriginOffset = -bossDoorHitbox.Mins;
        sequence.Hitbox = bossDoorHitbox;
        // X1 door slot $1688, cursor $169C, closing frames $B055..$B085.
        if (Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
        {
            // State entry consumes the first animation tick on the crossing update.
            sequence.AddRepeated(spriteSheet.GetFrameSequence("PlayerCrossing")[0], 1 + 16);
            sequence.AddFrame(0, 0, 288, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 256, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 192, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 224, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 192, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 64, 0, 32, 48, 16);
            sequence.AddFrame(0, 0, 96, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 128, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 160, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 64, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 96, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 128, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 160, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 192, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 224, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 192, 0, 32, 48, 2);
        }
        else
        {
            sequence.AddFrame(0, 0, 288, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 256, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 96, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 128, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 96, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 224, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 192, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 160, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 64, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 224, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 192, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 160, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 64, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 128, 0, 32, 48, 4);
            sequence.AddFrame(0, 0, 96, 0, 32, 48, 2);
            sequence.AddFrame(0, 0, 64, 0, 32, 48, 4);
        }

        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    private EntityReference<BossDoor> door;

    public BossDoor Door
    {
        get => door;
        set => door = value;
    }

    public BossDoorState State
    {
        get => GetState<BossDoorState>();
        set => SetState(value);
    }

    public BossDoorSprite()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "BoosDoor";
        Respawnable = true;
        CollisionData = CollisionData.SOLID;

        SetAnimationNames("Closed", "Opening", "PlayerCrossing", "Closing");

        SetupStateArray<BossDoorState>();
        RegisterState(BossDoorState.READY, OnStartClosed, "Closed");
        RegisterState(BossDoorState.OPENING, OnStartOpening, OnOpening, null, "Opening");
        RegisterState(BossDoorState.OPEN, OnStartPlayerCrossing, OnPlayerCrossing, null, "PlayerCrossing");
        RegisterState(BossDoorState.CLOSING, OnStartClosing, null, OnEndClosing, "Closing");
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // Both endpoints use the live tiles and palette of the placed door.
        var owner = Door;
        if (owner?.ClosingMaps != null && Engine.ForegroundTilemap != null &&
            ((State == BossDoorState.OPENING && animation.CurrentFrame == 0) ||
             (State == BossDoorState.CLOSING && animation.CurrentFrame == animation.SequenceLength - 1)))
        {
            var transform = XSharp.Math.Geometry.Matrix.Scaling(Engine.AnimationDrawScale);
            for (int i = 0; i < 6; i++)
            {
                var point = Functions.GetMapLeftTop(Functions.GetMapCellFromPos(owner.Panel(i)));
                int id = Engine.ResolveLevelMap("ForegroundTilemap", owner.ClosingMaps[i]).ID;
                if (!Engine.TryRenderRegion(Engine.ForegroundTilemap, Engine.ForegroundPalette, FadingControl,
                    new Box(id % 32 * 16, id / 32 * 16, 16, 16), point, transform))
                {
                    base.RenderAnimation(target, animation);
                    return;
                }
            }
            return;
        }
        base.RenderAnimation(target, animation);
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    private void OnStartClosed(EntityState state, EntityState lastState)
    {
        CollisionData = Door?.ClosingMaps != null ? CollisionData.NONE : CollisionData.SOLID;
        Door?.OnStartClosed(lastState?.ID == (int) BossDoorState.CLOSING);
    }

    private void OnStartOpening(EntityState state, EntityState lastState)
    {
        CollisionData = CollisionData.NONE;
        Door?.OnStartOpening();
    }

    private void OnOpening(EntityState state, long frameCounter)
    {
        Door?.OnOpening(frameCounter);
    }

    private void OnStartPlayerCrossing(EntityState state, EntityState lastState)
    {
        Door?.OnStartPlayerCrossing();
    }

    private void OnPlayerCrossing(EntityState state, long frameCounter)
    {
        Door?.OnPlayerCrossing(frameCounter);
    }

    private void OnStartClosing(EntityState state, EntityState lastState)
    {
        Door?.OnStartClosing();
    }

    private void OnEndClosing(EntityState state)
    {
        Door?.OnEndClosing();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        State = BossDoorState.READY;
    }

    protected override void OnDeath()
    {
        door = null;
        base.OnDeath();
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);

        switch (State)
        {
            case BossDoorState.OPENING when animation.Name == "Opening":
                State = BossDoorState.OPEN;
                break;

            case BossDoorState.CLOSING when animation.Name == "Closing":
                State = BossDoorState.READY;
                break;
        }
    }
}