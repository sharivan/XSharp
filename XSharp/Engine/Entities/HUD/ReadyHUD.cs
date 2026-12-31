using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.HUD;

public class ReadyHUD : HUD
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        var spriteSheet = Engine.CreateSpriteSheet("Ready", true, true);
        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.HUD.Ready.png");

        var sequence = spriteSheet.AddFrameSquence("Ready");
        sequence.AddFrame(5, 22, 8, 13, 1, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(21, 22, 16, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(45, 22, 16, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(68, 22, 24, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(107, 22, 24, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(139, 22, 31, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(181, 22, 30, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(220, 22, 39, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(267, 22, 39, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(314, 22, 39, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(367, 22, 39, 13, 2, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 10, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(0, 0, 1, 1, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(0, 0, 1, 1, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(0, 0, 1, 1, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(0, 0, 1, 1, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(0, 0, 1, 1, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(0, 0, 1, 1, 8, false, OriginPosition.LEFT_TOP);
        sequence.AddFrame(413, 22, 39, 13, 9, false, OriginPosition.LEFT_TOP);

        // Ready.png contains the twelve expanding cells in order. Preserve
        // the normal animation and index these same crops for X1 playback.
        spriteSheet.CurrentPalette = Engine.PrecachePalette("Ready.Source", [
            Color.Transparent, new Color(29, 29, 29), new Color(44, 59, 121),
            new Color(120, 160, 232), new Color(165, 209, 236), new Color(222, 222, 222)
        ]);
        static Color[] BannerColors(Color highlight) => [
            Color.Transparent, new Color(24, 24, 24), new Color(33, 49, 132),
            new Color(82, 165, 247), new Color(123, 222, 247), highlight
        ];
        Engine.PrecachePalette("Ready.X1", BannerColors(new Color(231, 231, 231)));
        // X2 uses OBJ palette 1, index 13 ($7BDE).
        Engine.PrecachePalette("Ready.X2", BannerColors(new Color(247, 247, 247)));
        var frames = spriteSheet.AddFrameSquence("X1");
        for (int i = 0; i < 12; i++)
        {
            var cell = spriteSheet.GetFrame(i);
            frames.AddFrame(cell.SourceBox, cell.Hitbox);
        }
        spriteSheet.CurrentPalette = null;
        spriteSheet.ReleaseCurrentTexture();
    }
    #endregion

    internal static void RenderOpening(BaseEngine engine, int image)
    {
        if (image == 13)
            return; // blink

        // Anchor the completed banner, including while only the R is visible.
        var center = (engine.Camera.Size * FixedSingle.HALF).RoundToFloor();
        var offset = center - (20, 5);
        var palette = engine.GetPaletteByName(engine.CurrentGame == Content.OriginalGame.X2 ? "Ready.X2" : "Ready.X1");
        float scale = engine.AnimationDrawScale;
        if (image == 0)
        {
            // The leading one-tick glint precedes the first atlas cell.
            float x = (float)offset.X, y = (float)center.Y;
            void Bar(int left, int top, int width, int height, int color) =>
                engine.FillRectangle(new XSharp.Math.Geometry.RectangleF((x + left) * scale, (y + top) * scale, width * scale, height * scale),
                    palette.GetColor(color));
            Bar(1, 0, 6, 3, 1);
            Bar(0, 1, 8, 1, 1);
            Bar(1, 1, 6, 1, 3);
            Bar(2, 1, 4, 1, 4);
            return;
        }
        var texture = engine.GetSpriteSheetByName("Ready").GetFrameSequence("X1")[image - 1].Texture;
        engine.RenderSprite(texture, palette, null, engine.Camera.LeftTop + offset, Matrix.Scaling(scale));
    }

    public ReadyHUD()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        Offset = READY_OFFSET;
        SpriteSheetName = "Ready";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CurrentAnimationIndex = 0;
        CurrentAnimation.StartFromBegin();
        BeginArrival();
        if (x2Checkpoint)
            Animating = Visible = false;
    }

    /// <summary>Opening $0A and the second banner after X2's dismount
    /// share the same schedule. Only the opening owns player admission.</summary>
    public static int StageSequenceLength => StageReadySequence.Allocated;
    public static bool StageSequenceVisible(int remaining) =>
        remaining is > 0 and <= StageReadySequence.FirstVisible;

    public static void RenderStageSequence(BaseEngine engine, int remaining)
    {
        if (StageSequenceVisible(remaining)) RenderOpening(engine, StageReadySequence.At(remaining, 0).Image);
    }

    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference arrival;
    [XSharp.Serialization.NamedSnapshotOnly] private int remaining;
    internal Entity Arrival => arrival?.Target is { Alive: true, MarkedToRemove: false } owner ? owner : null;

    [XSharp.Serialization.NamedSnapshotOnly] private bool x2Checkpoint;
    internal const int StationaryVisits = 2;

    // $00:9868 allocates the HUD. $00:98B7 first initializes $33 and
    // only its next visit can write colors. Use the spawn stamp so both
    // the early and the after-camera effect passes see the same gate.
    internal bool AllowsCheckpointPaletteUpdate => !x2Checkpoint || LifecycleFrame - SpawnFrame >= 2;

    internal bool ShowsX2StartingLife => x2Checkpoint && Engine.Player?.Alive != true;

    internal bool AdmitsX2Enemies => x2Checkpoint && remaining <= 0;

    internal X2StageOpening? X2Opening => x2Checkpoint && remaining >= 0
        ? new X2StageOpening(remaining) : null;

    internal void BeginX2Checkpoint()
    {
        x2Checkpoint = true;
        remaining = StageReadySequence.Allocated;
    }

    private void AdvanceX2Checkpoint()
    {
        // The first frame allocates the task without dispatching it.
        if (FrameCounter != 0) remaining--;
        if (X2Opening is { } ready)
        {
            Engine.LimitFrameBrightness(ready.Brightness);
            Visible = ready.Enabled;
            Engine.AlignX2LogicClock(Engine.Camera.X2RetryClock);
            return;
        }
        // SpawnPlayer resets the camera. As on the scripted path, apply
        // the last scenery visit after the reset.
        if (remaining == -StationaryVisits)
            OnAnimationEnd(CurrentAnimation);
        Engine.AdvanceX2StationaryVisit(-remaining);
    }

    private void BeginArrival()
    {
        arrival = null;
        Visible = true;
        if (Engine.Editing) return;
        foreach (var entity in Engine.Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove || entity is not IStageArrival scene ||
                !scene.TryBeginReady()) continue;
            x2Checkpoint = false;
            arrival = Engine.Entities.GetReferenceTo(entity);
            remaining = StageReadySequence.Allocated;
            Visible = scene.ShowOpeningReady;
            Animating = false;
            return;
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (x2Checkpoint)
        {
            AdvanceX2Checkpoint();
            return;
        }
        if (arrival is null) return;
        if (Arrival is not IStageArrival scene)
        {
            // A removed owner must leave a usable default banner.
            arrival = null;
            Visible = true;
            Animating = true;
            CurrentAnimation.StartFromBegin();
            return;
        }
        if (remaining == 0) return;
        bool release = --remaining == 0;
        if (release) OnAnimationEnd(CurrentAnimation);
        // SpawnPlayer resets the camera to the checkpoint. Apply the
        // last native READY update after that reset.
        scene.AdvanceReady(release);
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (x2Checkpoint)
        {
            if (X2Opening is { Enabled: true } ready) RenderOpening(Engine, ready.Image);
        }
        else if (arrival is null) base.RenderAnimation(target, animation);
        else RenderStageSequence(Engine, remaining);
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        Engine.SpawnPlayer();
        if (!x2Checkpoint && arrival is null && Engine.CurrentGame == Content.OriginalGame.X2)
            Engine.FinishX2Ready();
        KillOnNextFrame();
    }
}
