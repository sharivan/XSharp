using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

internal class BossDoorSprite : Sprite, IFSMEntity<BossDoorState>
{
    #region Precache
    private const string StandardSheet = "BoosDoor";
    private const string RoomSheet = "RoomDoor";
    private const string FloorSheet = "HorizontalDoor";

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        // The cache outlives the map. A previous stage may have needed only
        // the standard sheet, even when it belonged to the same game.
        if (Engine.GetSpriteSheetByName(StandardSheet) == null)
            PrecacheStandardDoor();
        PrecacheLevelPanels();
    }

    private static void PrecacheStandardDoor()
    {
        var spriteSheet = Engine.CreateSpriteSheet(StandardSheet, true, true);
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

    private static void PrecacheLevelPanels()
    {
        // Native actors animate one panel. The other half is already the open map.
        if (Engine.CurrentGame == OriginalGame.X3 && Engine.GetSpriteSheetByName(RoomSheet) == null)
        {
            // $3F:DB5D, assembly $4C. The return selector holds the first pose one tick longer.
            (int Pose, int Ticks)[] opening = [
                (0, 6), (1, 6), (2, 16), (4, 4), (5, 4), (6, 4), (2, 4), (4, 4), (5, 4),
                (6, 4), (2, 4), (3, 4), (2, 4), (3, 4), (2, 5), (7, 5), (8, 5), (9, 5)
            ];
            var closing = opening.Reverse().ToArray();
            closing[0] = (9, 6);
            PrecachePanels(RoomSheet, "Objects/X3/RoomDoor.png", 16, 48, opening, closing);
        }
        else if (Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 0 && Engine.GetSpriteSheetByName(FloorSheet) == null)
        {
            // $2F:C8E9 and $2F:C91E. Atlas cell zero is native pose 9.
            PrecachePanels(FloorSheet, "Objects/X2/HorizontalDoor.png", 48, 16,
                [(0, 4), (4, 2), (5, 4), (4, 2), (1, 4), (2, 4), (3, 4), (0, 4),
                 (1, 2), (2, 4), (3, 2), (4, 2), (5, 4), (4, 2), (6, 4), (7, 4)],
                [(8, 16), (7, 4), (6, 4), (4, 2), (5, 4), (4, 2), (0, 16), (1, 4),
                 (2, 4), (3, 4), (0, 4), (1, 4), (2, 4), (3, 4), (4, 2), (5, 4)]);
        }
    }

    private static void PrecachePanels(string name, string path, int width, int height,
        (int Pose, int Ticks)[] opening, (int Pose, int Ticks)[] closing)
    {
        var sheet = Engine.CreateSpriteSheet(name, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset(path);
        Add("Closed", [(0, 1)]);
        Add("Opening", opening);
        Add("PlayerCrossing", [(opening[^1].Pose, 1)]);
        Add("Closing", closing);
        sheet.ReleaseCurrentTexture();

        void Add(string sequenceName, (int Pose, int Ticks)[] poses)
        {
            var sequence = sheet.AddFrameSquence(sequenceName);
            sequence.OriginOffset = (width / 2, height / 2);
            sequence.Hitbox = new Box(Vector.NULL_VECTOR, (-width / 2, -height / 2), (width / 2, height / 2));
            // The engine advances animation once on the state-entry update.
            // The native selector starts counting on the following update.
            for (int i = 0; i < poses.Length; i++)
            {
                var (pose, ticks) = poses[i];
                int entry = i == 0 && poses.Length > 1 ? 1 : 0;
                sequence.AddFrame(0, 0, pose * width, 0, width, height, ticks + entry, poses.Length == 1);
            }
        }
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

        SpriteSheetName = StandardSheet;
        Respawnable = true;
        CollisionData = CollisionData.SOLID;

        SetAnimationNames("Closed", "Opening", "PlayerCrossing", "Closing");

        SetupStateArray<BossDoorState>();
        RegisterState(BossDoorState.READY, OnStartClosed, OnReady, null, "Closed");
        RegisterState(BossDoorState.OPENING, OnStartOpening, OnOpening, null, "Opening");
        RegisterState(BossDoorState.OPEN, OnStartPlayerCrossing, OnPlayerCrossing, null, "PlayerCrossing");
        RegisterState(BossDoorState.CLOSING, OnStartClosing, null, OnEndClosing, "Closing");
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && Door != null)
            SpriteSheetName = Door.RoomPanel ? RoomSheet : Door.FloorPanel ? FloorSheet : StandardSheet;
        base.OnCreateResources();
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // Both endpoints use the live tiles and palette of the placed door.
        var owner = Door;
        if (owner?.SinglePanel == true)
        {
            if (State is BossDoorState.OPENING or BossDoorState.CLOSING)
                base.RenderAnimation(target, animation);
            return;
        }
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

    private void OnReady(EntityState state, long frameCounter)
    {
        Door?.AdvanceHold();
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