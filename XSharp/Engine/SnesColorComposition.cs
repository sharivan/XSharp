using System;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private ITexture snesPass, snesUpload;
    private ITexture blendPass, blendUpload;
    private int[] snesPixels, objectPixels, blendPixels, fullSizeObjects;
    protected bool DrawingLogicalActors { get; private set; }
    protected virtual ITexture CreateBlendTarget(int width, int height) => null;
    private readonly byte[] snesWindowOne = new byte[448], snesWindowTwo = new byte[448];
    private readonly SnesWindowColorFrame snesColor = new();

    /// <summary>Backend capability; hosts without target readback keep their ordinary renderer.</summary>
    protected virtual bool SupportsSnesColorComposition => false;
    protected virtual void PrepareSnesColorReadback(int width, int height)
    {
    }
    protected virtual void ReadSnesColorPixels(ITexture texture, int[] pixels)
    {
        throw new NotSupportedException();
    }

    protected virtual void DrawSnesComposedTexture(ITexture texture)
    {
        throw new NotSupportedException();
    }

    protected virtual bool SupportsSnesFixedWhite => false;
    protected virtual void DrawSnesFixedWhite(ITexture texture, byte level)
    {
        throw new NotSupportedException();
    }

    private bool ForegroundAddition => snesColor.MainScreen == 0x13 && snesColor.MainWindow == 0 &&
        snesColor.MathSelect == 0 && snesColor.MathEnable == 1 && snesColor.Green == 0;

    protected virtual bool SupportsSnesForegroundAddition => false;
    protected virtual void DrawSnesForegroundAddition(ITexture texture, byte red, byte blue)
    {
        throw new NotSupportedException();
    }

    protected virtual bool SupportsSnesFixedRed => false;
    protected virtual void DrawSnesFixedRed(ITexture texture, byte level)
    {
        throw new NotSupportedException();
    }

    private void PrepareSnesColorComposition()
    {
        if (!SupportsSnesColorComposition)
            return;
        int width = stageTexture.Width, height = stageTexture.Height;
        snesPass = CreateStageTexture();
        snesUpload = CreateEmptyTexture(width, height, Format.A8R8G8B8);
        snesPixels = new int[checked(width * height)];
        snesColor.Prepare(width);
        PrepareSnesColorReadback(width, height);
        // BG2 mosaic always samples the console grid. Composite other
        // passes at logical size only when the viewport scales exactly.
        blendPass = CreateBlendTarget(Consts.SCREEN_WIDTH, Consts.SCREEN_HEIGHT);
        if (blendPass != null)
        {
            blendUpload = CreateEmptyTexture(blendPass.Width, blendPass.Height, Format.A8R8G8B8);
            blendPixels = new int[blendPass.Width * blendPass.Height];
        }
        objectPixels = new int[UseLogicalBlend ? blendPixels.Length : snesPixels.Length];
    }

    private bool UseLogicalBlend => blendPass != null && stageTexture.Width % blendPass.Width == 0 &&
        stageTexture.Height % blendPass.Height == 0;

    private void DisposeSnesColorComposition()
    {
        DisposeResource(snesPass);
        DisposeResource(snesUpload);
        snesPass = snesUpload = null;
        DisposeResource(blendPass);
        DisposeResource(blendUpload);
        blendPass = blendUpload = null;
        snesPixels = objectPixels = blendPixels = fullSizeObjects = null;
    }

    private void UploadSnesPass(SnesColorLayer layer)
    {
        int width = snesUpload.Width, height = snesUpload.Height;
        snesColor.Apply(snesPixels, width, height, layer, viewWidth: Camera.Width.Floor(), viewHeight: Camera.Height.Floor());
        UploadSnesPixels(snesUpload, snesPixels);
    }

    private void UploadSnesPixels(ITexture upload, int[] pixels)
    {
        SetRenderTarget(0, stageTexture.RenderTarget);
        DrawSnesPixels(upload, pixels);
    }

    private void DrawSnesPixels(ITexture upload, int[] pixels)
    {
        int width = upload.Width, height = upload.Height;
        var locked = upload.LockRectangle();
        try
        {
            for (int y = 0; y < height; y++)
                Marshal.Copy(pixels, y * width, IntPtr.Add(locked.DataPointer, y * locked.Pitch), width);
        }
        finally { upload.UnlockRectangle(); }
        // Source passes already used the ordinary fade. Do not apply it twice.
        DrawSnesComposedTexture(upload);
    }

    // $2106 expands the top-left sample of each cell, including its
    // transparent index. Apply it to BG2 before terrain, objects and
    // window math. The lattice is fixed to the screen, not the camera.
    private void RenderBackgroundPlanes(bool low, bool high, IBackgroundScrollSource scroll)
    {
        if (!low && !high) return;
        void Draw()
        {
            if (low) World.RenderBackground(0, scroll);
            if (high) World.RenderBackground(1, scroll);
        }

        if (!Editing && scanlinePass != null && CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && CurrentStage == 1 &&
            scroll is { BackgroundVisible: true } && TryWaterRipple(scroll.BackgroundCameraPosition.Y.Floor()))
        {
            var destination = GetRenderTarget(0);
            try
            {
                SetRenderTarget(0, scanlinePass.RenderTarget);
                Clear(Color.Transparent);
                Draw();
            }
            finally { SetRenderTarget(0, destination); }
            DrawTextureWithVerticalScroll(scanlinePass, crystalScrollRows, (float)Camera.Height);
            return;
        }

        if (Editing || blendPass == null ||
            Boss is not { Alive: true, MarkedToRemove: false, BackgroundMosaicSize: > 1 } owner)
        {
            Draw();
            return;
        }

        var output = GetRenderTarget(0);
        try
        {
            SetRenderTarget(0, blendPass.RenderTarget);
            Clear(Color.Transparent);
            Draw();
            ReadSnesColorPixels(blendPass, blendPixels);
        }
        finally { SetRenderTarget(0, output); }

        int width = blendPass.Width, height = blendPass.Height, size = owner.BackgroundMosaicSize;
        for (int y = 0; y < height; y += size)
        {
            var row = blendPixels.AsSpan(y * width, width);
            for (int x = 0; x < width; x += size)
                row.Slice(x, System.Math.Min(size, width - x)).Fill(row[x]);
            for (int j = 1; j < size && y + j < height; j++)
                row.CopyTo(blendPixels.AsSpan((y + j) * width, width));
        }
        DrawSnesPixels(blendUpload, blendPixels);
    }

    private bool TryWaterRipple(int top)
    {
        int first = top + (Camera.Height.Floor() - crystalScrollRows.Length) / 2;
        foreach (var entity in Entities)
            if (entity is X1WaterRipple { Alive: true, Enabled: true, MarkedToRemove: false, Visit: > 0 } ripple)
                return X1WaterRipple.CopyOffsets(first, ripple.Visit, crystalScrollRows);
        return false;
    }

    private void BeginSnesPass()
    {
        SetRenderTarget(0, snesPass.RenderTarget);
        Clear(Color.Transparent);
    }

    private void FinishSnesPass(SnesColorLayer layer)
    {
        if (SupportsSnesForegroundAddition && ForegroundAddition && layer == SnesColorLayer.Bg1)
        {
            SetRenderTarget(0, stageTexture.RenderTarget);
            DrawSnesForegroundAddition(snesPass, snesColor.Red, snesColor.Blue);
            return;
        }
        if (SupportsSnesFixedWhite && snesColor.FixedWhiteAddition(layer) is byte white)
        {
            SetRenderTarget(0, stageTexture.RenderTarget);
            DrawSnesFixedWhite(snesPass, white);
            return;
        }
        if (SupportsSnesFixedRed && snesColor.FixedRedAddition(layer) is byte red)
        {
            SetRenderTarget(0, stageTexture.RenderTarget);
            DrawSnesFixedRed(snesPass, red);
            return;
        }
        ReadSnesColorPixels(snesPass, snesPixels);
        UploadSnesPass(layer);
    }

    private void FinishMapPass(SnesColorLayer layer, int plane, bool lowBg, bool highBg, IBackgroundScrollSource scroll)
    {
        if (sunlight is not { } sky || layer == SnesColorLayer.Bg2 && sky.Level >= 2)
        {
            FinishSnesPass(layer);
            return;
        }

        // $07:FE93 may sample one or two columns beyond the viewport.
        // Render those map cells without changing the camera or actor scan.
        int width = Camera.Width.Floor();
        ReadSnesColorPixels(snesPass, snesPixels);
        BeginSnesPass();
        if (layer == SnesColorLayer.Bg1)
            ForegroundLayout.RenderGrid(World.ForegroundLayout, plane, width);
        else
        {
            if (lowBg) BackgroundLayout.RenderGrid(World.BackgroundLayout, 0, scroll, width);
            if (highBg) BackgroundLayout.RenderGrid(World.BackgroundLayout, 1, scroll, width);
        }
        var adjacent = objectPixels.Length == snesPixels.Length ? objectPixels :
            fullSizeObjects ??= new int[snesPixels.Length];
        ReadSnesColorPixels(snesPass, adjacent);
        spongeSky.ApplySun(snesPixels, adjacent, snesUpload.Width, snesUpload.Height, width, Camera.Height.Floor(), layer, sky);
        UploadSnesPass(layer);
    }

    // A negative plane is a priority within the low sprite queue. BGMODE
    // changes the order of the tile planes around these same OBJ bits.
    internal enum LowerPass { Bg2Low, Obj0, Bg1Low, Obj1, Bg2High, Maps }

    internal static ReadOnlySpan<LowerPass> LowerPasses(bool interleaved) => interleaved
        ? [LowerPass.Bg2Low, LowerPass.Obj0, LowerPass.Bg1Low, LowerPass.Obj1, LowerPass.Bg2High]
        : [LowerPass.Obj0, LowerPass.Obj1, LowerPass.Maps];

    private bool HasRearSprites() => sprites[0].Exists(static sprite => sprite.ObjectPlane < 0);

    internal void RenderLowerWorld(bool background, bool terrain, bool highBackground, bool actors,
        IBackgroundScrollSource scroll, Color backdrop, bool colorMath = false, bool worldOnly = true)
    {
        // $08:E7F1 switches both arenas to mode 2. The rematch has no
        // desert scroll source, but the same OBJ0 runner passes behind BG1.
        bool interleaved = scroll?.UpperBackgroundOverTerrain == true || Boss is IX2OstrichArena { InterleaveMaps: true };
        bool middle = highBackground && interleaved;
        // Sun uses independent scrolls. Crystal Snail adds color only
        // to BG1, even when no sprites separate the two backgrounds.
        if (colorMath && (sunlight.HasValue || ForegroundAddition))
        {
            if (actors && HasRearSprites() && !middle)
            {
                Objects(-2);
                Objects(-1);
            }
            if (actors && HasRearSprites() && middle)
            {
                Maps(background, false, false, false, SnesColorLayer.Bg2);
                Objects(-2);
                Maps(false, terrain, false, false, SnesColorLayer.Bg1);
                Objects(-1);
                Maps(false, false, highBackground, false, SnesColorLayer.Bg2);
                return;
            }
            Maps(background, false, highBackground && !middle, false, SnesColorLayer.Bg2);
            Maps(false, terrain, false, false, SnesColorLayer.Bg1);
            if (middle) Maps(false, false, true, true, SnesColorLayer.Bg2);
            return;
        }
        // Preserve the combined map pass when no sprite separates the maps.
        if (!actors || !HasRearSprites())
        {
            Maps(background, terrain, highBackground, middle, SnesColorLayer.Bg1);
            return;
        }
        foreach (var pass in LowerPasses(interleaved))
        {
            switch (pass)
            {
                case LowerPass.Bg2Low: Maps(background, false, false, false, SnesColorLayer.Bg2); break;
                case LowerPass.Bg1Low: Maps(false, terrain, false, false, SnesColorLayer.Bg1); break;
                case LowerPass.Bg2High: Maps(false, false, highBackground, false, SnesColorLayer.Bg2); break;
                case LowerPass.Maps: Maps(background, terrain, highBackground, false, SnesColorLayer.Bg1); break;
                case LowerPass.Obj0: Objects(-2); break;
                case LowerPass.Obj1: Objects(-1); break;
            }
        }

        void Objects(int plane)
        {
            if (colorMath) RenderSnesSprites(plane, worldOnly);
            else DrawWorldActors(plane);
        }

        void Maps(bool lowBg, bool lowFg, bool highBg, bool after, SnesColorLayer source)
        {
            if (!lowBg && !lowFg && !highBg) return;
            bool compose = colorMath && (source == SnesColorLayer.Bg1 || !ForegroundAddition);
            if (compose) BeginSnesPass();
            RenderMapPlanes(0, lowBg, lowFg, highBg, after, scroll, backdrop);
            if (compose) FinishMapPass(source, 0, lowBg, highBg, scroll);
        }
    }

    // $00:98FF packs X between the same OBJ lists as the moving beam.
    // During the two stationary visits X has no live actor yet. Use the
    // regular insertion rule without touching the simulation or the list.
    private int X2BeamIndex(int plane)
    {
        if (Player is not { Alive: false, State: PlayerState.NONE } p || p.ObjectPlane != plane ||
            ReadyHUD is not { Alive: true, AdmitsX2Enemies: true, X2Opening: null } ||
            !drawX || !Demo.ShowPlayer || IsInterfaceEntity(p) || Stage.EntityLayer(p) != "actors" ||
            p.SpriteSheet?.GetFrameSequence("Spawn") is not { Count: > 0 } row || row[0].Texture == null)
            return -1;
        var layer = sprites[p.Layer];
        int position = p.GetSpawnPriority(layer);
        return position < 0 ? layer.Count : position;
    }

    private void DrawX2StationaryBeam()
    {
        var cell = Player.SpriteSheet.GetFrameSequence("Spawn")[0];
        if (PlayerArmorEquipment.Helmet == null) cell = X2BlueFrame(cell) ?? cell;
        var origin = Player.PixelOrigin + cell.BoundingBox;
        RenderSprite(cell.Texture, GetPaletteByName(NormalPlayerPalette), null,
            origin.LeftTop, XSharp.Math.Geometry.Matrix.Scaling(AnimationDrawScale));
    }

    internal void DrawWorldActors(int plane)
    {
        int layer = System.Math.Max(plane, 0);
        BeginSearchlightLayer(layer);
        int beam = X2BeamIndex(plane);
        X3HighPage page = null;
        var queue = sprites[layer];
        PrepareX2ObjectLimits(plane, true);
        for (int i = 0; i < queue.Count; i++)
        {
            if (i == beam) DrawX2StationaryBeam();
            var sprite = queue[i];
            if (!sprite.Alive || sprite.IsWorldGeometry || !sprite.Visible || sprite.ObjectPlane != plane || IsInterfaceEntity(sprite)
                || Stage.EntityLayer(sprite) != "actors" || sprite == Player && (!drawX || !Demo.ShowPlayer))
                continue;
            if (sprite is IX1ChameleonSubscreen { UsesSubscreen: true } source && DrawChameleonSubscreen(sprite, source))
                continue;
            if (x3HighPages != null && page == null && plane == 0 && sprite.UsesX3BackgroundPage)
                page = BeginX3HighPage(sprite);
            if (page != null) DrawWithX3HighPage(page, sprite);
            else sprite.Render(this);
        }
        page?.Draw(this);
        if (beam == queue.Count) DrawX2StationaryBeam();
        EndSearchlightLayer(layer);
    }

    private ForegroundBlend ActiveLayerBlend()
    {
        if (!Editing && snesPass != null)
            foreach (var entity in aliveEntities)
                if (entity is ForegroundBlend { DisplayedActive: true } blend && !IsInterfaceEntity(entity))
                    return blend;
        return null;
    }

    private int[] shellRows;

    private void DrawBlendedLayers(bool background, bool lower, bool actors,
        XSharp.Enemies.X1.ThunderSlimerControl shell = null)
    {
        bool native = UseLogicalBlend && Camera.Width == blendPass.Width && Camera.Height == blendPass.Height
            && ActiveCrystalWarp?.Active != true;
        var pass = native ? blendPass : snesPass;
        var pixels = native ? blendPixels : snesPixels;
        var objects = objectPixels.Length == pixels.Length ? objectPixels : fullSizeObjects ??= new int[pixels.Length];
        SetRenderTarget(0, pass.RenderTarget);
        Clear(Color.Transparent);
        if (lower) RenderScrolledForeground(0);
        DrawingLogicalActors = native;
        try { if (actors) DrawWorldActors(0); }
        finally { DrawingLogicalActors = false; }
        ReadSnesColorPixels(pass, objects);
        Clear(Color.Transparent);
        if (background) World.RenderBackground(1);
        else RenderScrolledForeground(1);
        ReadSnesColorPixels(pass, pixels);
        if (shell is { ShellInterval: > 1 })
        {
            int width = pass.Width, height = pass.Height;
            if (shellRows == null || shellRows.Length < pixels.Length) shellRows = new int[pixels.Length];
            pixels.CopyTo(shellRows, 0);
            int viewHeight = Camera.Height.Floor();
            for (int y = 0; y < height; y++)
            {
                int line = shell.ShellSourceLine(y * viewHeight / height);
                if ((uint)line >= viewHeight) Array.Clear(pixels, y * width, width);
                else Array.Copy(shellRows, line * height / viewHeight * width, pixels, y * width, width);
            }
        }
        ForegroundBlend.Composite(pixels, objects, halfAdd: shell?.Flash != true);
        UploadSnesPixels(native ? blendUpload : snesUpload, pixels);
    }

    private void RenderSnesSprites(int plane, bool worldActorsOnly = false)
    {
        int layer = System.Math.Max(plane, 0);
        SnesColorLayer? pending = null;
        bool maskObjects = (snesColor.MainWindow & 0x10) != 0 && (snesColor.SelectObject & 0x0A) != 0;
        int beam = X2BeamIndex(plane);
        var queue = sprites[layer];
        PrepareX2ObjectLimits(plane, worldActorsOnly);
        for (int i = 0; i < queue.Count; i++)
        {
            if (i == beam)
            {
                // The beam uses OBJ palette 1, outside color math.
                if (pending.HasValue) FinishSnesPass(pending.Value);
                pending = null;
                DrawX2StationaryBeam();
            }
            var sprite = queue[i];
            if (!sprite.Alive || sprite.IsWorldGeometry || !sprite.Visible || sprite.ObjectPlane != plane || sprite == Player && !drawX)
                continue;
            if (worldActorsOnly && (IsInterfaceEntity(sprite) || Stage.EntityLayer(sprite) != "actors" ||
                sprite == Player && !Demo.ShowPlayer)) continue;
            // SNES palettes0..3 bypass color math. Unknown/custom palettes keep
            // ordinary rendering until their original OAM allocation is reviewed.
            bool math = !ForegroundAddition && sprite.OriginalObjectPalette is >= 4 and <= 7;
            // A window clips both OBJ banks, even if the low bank
            // bypasses the fixed-color sum. Keep their original order.
            SnesColorLayer? pass = math ? SnesColorLayer.ObjectHigh :
                maskObjects ? SnesColorLayer.ObjectLow : null;
            if (pending != pass)
            {
                if (pending.HasValue) FinishSnesPass(pending.Value);
                if (pass.HasValue) BeginSnesPass();
                pending = pass;
            }
            sprite.Render(this);
        }
        if (pending.HasValue) FinishSnesPass(pending.Value);
        if (beam == queue.Count) DrawX2StationaryBeam();
    }

    private bool RenderGigaColorWorld(Color backdrop)
    {
        sunlight = null;
        var window = Player?.GigaWindow;
        PrepareSearchlight(window?.Active == true);
        if (!Editing && snesPass != null && window?.Active != true && RenderStageColor(backdrop)) return true;
        if (Editing || snesPass == null || window?.Active != true)
            return false;
        window.CopyWindowRows(snesWindowOne, snesWindowTwo);
        var r = window.Registers;
        snesColor.Configure(r[0], window.MainWindowMask, r[4], r[5], r[7], 0, window.ObjectWindowLogic,
            r[8], r[9], r[10], r[11], r[12], snesWindowOne, snesWindowTwo);
        Array.Fill(snesPixels, unchecked((int) 0xFF000000));
        UploadSnesPass(SnesColorLayer.Backdrop);
        if (drawSprites && HasRearSprites())
        {
            RenderLowerWorld(drawBackground, drawDownLayer, drawBackground, true, BackgroundLayout.FindScroll(),
                Color.Transparent, colorMath: true, worldOnly: false);
        }
        else
        {
            if (drawBackground)
            {
                RenderParallaxPlanes();
                BeginSnesPass();
                RenderBackgroundPlanes(true, true, BackgroundLayout.FindScroll());
                FinishSnesPass(SnesColorLayer.Bg2);
            }
            if (drawDownLayer)
            {
                BeginSnesPass();
                RenderScrolledForeground(0);
                FinishSnesPass(SnesColorLayer.Bg1);
            }
        }
        if (drawSprites)
            RenderSnesSprites(0);
        if (drawUpLayer)
        {
            BeginSnesPass();
            RenderScrolledForeground(1);
            FinishSnesPass(SnesColorLayer.Bg1);
        }
        if (drawSprites)
            RenderSnesSprites(1);
        return true;
    }
}
