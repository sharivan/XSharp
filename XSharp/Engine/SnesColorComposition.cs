using System;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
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
        // The two layers are pixel art. Avoid two full-size readbacks and a
        // full-size upload per frame when the viewport scales exactly.
        if (width % Consts.SCREEN_WIDTH == 0 && height % Consts.SCREEN_HEIGHT == 0)
        {
            blendPass = CreateBlendTarget(Consts.SCREEN_WIDTH, Consts.SCREEN_HEIGHT);
            if (blendPass != null)
            {
                blendUpload = CreateEmptyTexture(blendPass.Width, blendPass.Height, Format.A8R8G8B8);
                blendPixels = new int[blendPass.Width * blendPass.Height];
            }
        }
        objectPixels = new int[blendPixels?.Length ?? snesPixels.Length];
    }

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
        int width = upload.Width, height = upload.Height;
        var locked = upload.LockRectangle();
        try
        {
            for (int y = 0; y < height; y++)
                Marshal.Copy(pixels, y * width, IntPtr.Add(locked.DataPointer, y * locked.Pitch), width);
        }
        finally { upload.UnlockRectangle(); }
        SetRenderTarget(0, stageTexture.RenderTarget);
        // Source passes already used the ordinary fade. Do not apply it twice.
        DrawSnesComposedTexture(upload);
    }

    private void BeginSnesPass()
    {
        SetRenderTarget(0, snesPass.RenderTarget);
        Clear(Color.Transparent);
    }

    private void FinishSnesPass(SnesColorLayer layer)
    {
        ReadSnesColorPixels(snesPass, snesPixels);
        UploadSnesPass(layer);
    }

    private bool HasRearSprites() => sprites[0].Exists(static sprite => sprite.UsesRearPlane);

    internal void DrawWorldActors(int layer, bool rear = false)
    {
        BeginSearchlightLayer(layer);
        foreach (var sprite in sprites[layer])
        {
            if (!sprite.Alive || sprite.IsWorldGeometry || !sprite.Visible || sprite.UsesRearPlane != rear || IsInterfaceEntity(sprite)
                || Stage.EntityLayer(sprite) != "actors" || sprite == Player && (!drawX || !Demo.ShowPlayer))
                continue;
            if (sprite is IX1ChameleonSubscreen { UsesSubscreen: true } source && DrawChameleonSubscreen(sprite, source))
                continue;
            sprite.Render(this);
        }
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

    private void DrawBlendedLayers(bool background, bool lower, bool actors)
    {
        bool native = blendPass != null && Camera.Width == blendPass.Width && Camera.Height == blendPass.Height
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
        ForegroundBlend.Composite(pixels, objects);
        UploadSnesPixels(native ? blendUpload : snesUpload, pixels);
    }

    private void RenderSnesSprites(int layer, bool worldActorsOnly = false, bool rear = false)
    {
        bool pending = false;
        foreach (var sprite in sprites[layer])
        {
            if (!sprite.Alive || sprite.IsWorldGeometry || !sprite.Visible || sprite.UsesRearPlane != rear || sprite == Player && !drawX)
                continue;
            if (worldActorsOnly && (IsInterfaceEntity(sprite) || Stage.EntityLayer(sprite) != "actors" ||
                sprite == Player && !Demo.ShowPlayer)) continue;
            // SNES palettes0..3 bypass color math. Unknown/custom palettes keep
            // ordinary rendering until their original OAM allocation is reviewed.
            bool math = sprite.OriginalObjectPalette is >= 4 and <= 7;
            if (pending && !math)
            {
                FinishSnesPass(SnesColorLayer.ObjectHigh);
                pending = false;
            }
            if (math && !pending)
            {
                BeginSnesPass();
                pending = true;
            }
            sprite.Render(this);
        }
        if (pending)
            FinishSnesPass(SnesColorLayer.ObjectHigh);
    }

    private bool RenderGigaColorWorld(Color backdrop)
    {
        var window = Player?.GigaWindow;
        PrepareSearchlight(window?.Active == true);
        if (!Editing && snesPass != null && window?.Active != true && RenderX2WorldColor(backdrop)) return true;
        if (Editing || snesPass == null || window?.Active != true)
            return false;
        window.CopyWindowRows(snesWindowOne, snesWindowTwo);
        var r = window.Registers;
        snesColor.Configure(r[0], window.MainWindowMask, r[4], r[5], r[7], 0, window.ObjectWindowLogic,
            r[8], r[9], r[10], r[11], r[12], snesWindowOne, snesWindowTwo);
        Array.Fill(snesPixels, unchecked((int) 0xFF000000));
        UploadSnesPass(SnesColorLayer.Backdrop);
        if (drawSprites && HasRearSprites()) RenderSnesSprites(0, rear: true);
        if (drawBackground)
        {
            RenderParallaxPlanes();
            BeginSnesPass();
            World.RenderBackground(0);
            World.RenderBackground(1);
            FinishSnesPass(SnesColorLayer.Bg2);
        }
        if (drawDownLayer)
        {
            BeginSnesPass();
            RenderScrolledForeground(0);
            FinishSnesPass(SnesColorLayer.Bg1);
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
