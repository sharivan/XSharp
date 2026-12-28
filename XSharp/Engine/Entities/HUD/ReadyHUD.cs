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
        Engine.PrecachePalette("Ready.X1", [
            Color.Transparent, new Color(24, 24, 24), new Color(33, 49, 132),
            new Color(82, 165, 247), new Color(123, 222, 247), new Color(231, 231, 231)
        ]);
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
        var palette = engine.GetPaletteByName("Ready.X1");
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
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        Engine.SpawnPlayer();
        if (Engine.CurrentGame == Content.OriginalGame.X2)
            Engine.FinishX2Ready();
        KillOnNextFrame();
    }
}
