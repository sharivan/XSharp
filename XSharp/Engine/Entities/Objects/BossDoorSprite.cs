using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

internal class BossDoorSprite : Sprite, IFSMEntity<BossDoorState>
{
    #region Precache
    private const string StandardSheet = "BoosDoor";
    private const string SingleStandardSheet = "StandardDoorPanel";
    private const string RoomSheet = "RoomDoor";
    private const string FloorSheet = "HorizontalDoor";

    // X2 $2F:C87F/$C8B4 and X3 $3F:AB72/$ABA7 are identical.
    // The horizontal X2 script at $2F:C8E9/$C91E uses poses 9..17.
    private static System.ReadOnlySpan<int> StandardColumns => [2, 5, 6, 7, 3, 4, 8, 9, 0];
    private static readonly (int Pose, int Ticks)[] StandardOpening = [
        (0, 4), (4, 2), (5, 4), (4, 2), (1, 4), (2, 4), (3, 4), (0, 4),
        (1, 2), (2, 4), (3, 2), (4, 2), (5, 4), (4, 2), (6, 4), (7, 4)
    ];
    private static readonly (int Pose, int Ticks)[] StandardClosing = [
        (8, 16), (7, 4), (6, 4), (4, 2), (5, 4), (4, 2), (0, 16), (1, 4),
        (2, 4), (3, 4), (0, 4), (1, 4), (2, 4), (3, 4), (4, 2), (5, 4)
    ];

    [Precache(PerLevel = true)]
    internal static void Precache()
    {
        // The cache outlives the map. A previous stage may have needed only
        // the standard sheet, even when it belonged to the same game.
        var sheet = Engine.GetSpriteSheetByName(StandardSheet) ?? PrecacheStandardDoor();
        PrepareStandardPanels(sheet, Engine.CurrentGame);
        PrecacheLevelPanels();
    }

    private static SpriteSheet PrecacheStandardDoor()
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
        var crossing = spriteSheet.AddFrameSquence("PlayerCrossing");
        crossing.OriginOffset = -bossDoorHitbox.Mins;
        crossing.Hitbox = bossDoorHitbox;
        var closing = spriteSheet.AddFrameSquence("Closing");
        closing.OriginOffset = -bossDoorHitbox.Mins;
        closing.Hitbox = bossDoorHitbox;

        sequence = spriteSheet.AddFrameSquence("OpeningCells");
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

        crossing.AddFrame(0, 0, 32, 48, 1, true);
        spriteSheet.ReleaseCurrentTexture();
        return spriteSheet;
    }

    private static void PrepareStandardPanels(SpriteSheet sheet, OriginalGame game)
    {
        // Rebuild both clocks from immutable cells when switching maps. State
        // entry consumes the first animation tick on the contact update.
        var cells = sheet.GetFrameSequence("OpeningCells");
        var opening = sheet.GetFrameSequence("Opening");
        var closing = sheet.GetFrameSequence("Closing");
        opening.Clear();
        closing.Clear();
        var poses = new SpriteSheet.Frame[10];
        poses[0] = sheet.GetFrameSequence("PlayerCrossing")[0];
        for (int i = 0; i < cells.Count; i++)
            poses[(int)cells[i].SourceBox.Left / 32] = cells[i];

        if (game == OriginalGame.X2)
        {
            // The standard atlas groups the lit cells before the turns.
            var column = StandardColumns;
            opening.Add(poses[column[StandardOpening[0].Pose]]);
            closing.Add(poses[column[StandardClosing[0].Pose]]);
            foreach (var (pose, ticks) in StandardOpening)
                opening.AddRepeated(poses[column[pose]], ticks);
            foreach (var (pose, ticks) in StandardClosing)
                closing.AddRepeated(poses[column[pose]], ticks);
            return;
        }

        for (int i = 0; i < cells.Count; i++)
            opening.Add(cells[i]);
        if (game != OriginalGame.X1)
        {
            for (int i = opening.Count - 1; i >= 0; i--)
                closing.Add(opening[i]);
            return;
        }

        // X1 door slot $1688, cursor $169C, closing frames $B055..$B085.
        closing.AddRepeated(poses[0], 1 + 16);
        System.ReadOnlySpan<(int Column, int Ticks)> timing = [
            (9, 4), (8, 4), (6, 2), (7, 4), (6, 2), (2, 16), (3, 4), (4, 4),
            (5, 4), (2, 4), (3, 4), (4, 4), (5, 4), (6, 2), (7, 4), (6, 2)
        ];
        foreach (var (column, ticks) in timing)
            closing.AddRepeated(poses[column], ticks);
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
            PrecachePanels(RoomSheet, Engine.CreateImageTextureFromAsset("Objects/X3/RoomDoor.png"), 16, 48, opening, closing);
        }
        if (Engine.CurrentGame == OriginalGame.X3 && Engine.GetSpriteSheetByName(SingleStandardSheet) == null)
        {
            // The standard atlas contains two copies of each 16-pixel panel.
            var texture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Objects.BossDoor.png");
            PrecachePanels(SingleStandardSheet, texture, 16, 48, StandardOpening, StandardClosing);
        }
        else if (Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 0 && Engine.GetSpriteSheetByName(FloorSheet) == null)
        {
            PrecachePanels(FloorSheet, Engine.CreateImageTextureFromAsset("Objects/X2/HorizontalDoor.png"), 48, 16, StandardOpening, StandardClosing);
        }
    }

    private static void PrecachePanels(string name, ITexture texture, int width, int height,
        (int Pose, int Ticks)[] opening, (int Pose, int Ticks)[] closing)
    {
        var sheet = Engine.CreateSpriteSheet(name, true, true);
        sheet.CurrentTexture = texture;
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
                int column = name == SingleStandardSheet ? StandardColumns[pose] * 2 : pose;
                if (name == SingleStandardSheet && pose == 8)
                {
                    // X3 $01:E1D4 places the closing panel before its first
                    // submission at $01:E202. Pose 8 then shows the two
                    // thin edges (tile $FA, atlas column 10) until pose 7.
                    sequence.AddFrame(0, 0, 0, 0, width, height, entry + 1);
                    sequence.AddFrame(0, 0, 10 * 2 * width, 0, width, height, ticks - 1);
                }
                else
                    sequence.AddFrame(0, 0, column * width, 0, width, height, ticks + entry, poses.Length == 1);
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
            SpriteSheetName = Door.RoomPanel ? (Door.Style == BossDoorStyle.Room ? RoomSheet : SingleStandardSheet) :
                Door.FloorPanel ? FloorSheet : StandardSheet;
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
             (State == BossDoorState.CLOSING && Engine.CurrentGame != OriginalGame.X2 &&
              animation.CurrentFrame == animation.SequenceLength - 1)))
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

    internal void FinishPanelBeforeActors()
    {
        if (Engine.CurrentGame != OriginalGame.X2 && Door?.RoomPanel != true) return;
        if (State == BossDoorState.CLOSING && Door is { Orientation: BossDoorOrientation.VERTICAL, Style: BossDoorStyle.Standard } &&
            CurrentAnimation is { Name: "Closing", Animating: true } panel &&
            panel.CurrentFrame == panel.SequenceLength - 1)
        {
            // X3 finishes the item pass after X's last locked visit. Keep
            // the new request pending for the following player pass.
            if (Door.RoomPanel) Engine.HoldPlayerForCurrentUpdate();
            panel.NextFrame();
        }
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
