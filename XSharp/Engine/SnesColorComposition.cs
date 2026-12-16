using System;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private ITexture snesPass, snesUpload;
    private int[] snesPixels;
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
    }

    private void DisposeSnesColorComposition()
    {
        DisposeResource(snesPass);
        DisposeResource(snesUpload);
        snesPass = snesUpload = null;
        snesPixels = null;
    }

    private void UploadSnesPass(SnesColorLayer layer)
    {
        int width = snesUpload.Width, height = snesUpload.Height;
        snesColor.Apply(snesPixels, width, height, layer, viewWidth: Camera.Width.Floor(), viewHeight: Camera.Height.Floor());
        var locked = snesUpload.LockRectangle();
        try
        {
            for (int y = 0; y < height; y++)
                Marshal.Copy(snesPixels, y * width, IntPtr.Add(locked.DataPointer, y * locked.Pitch), width);
        }
        finally { snesUpload.UnlockRectangle(); }
        SetRenderTarget(0, stageTexture.RenderTarget);
        // Source passes already used the ordinary fade. Do not apply it twice.
        DrawSnesComposedTexture(snesUpload);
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

    private void RenderSnesSprites(int layer)
    {
        bool pending = false;
        foreach (var sprite in sprites[layer])
        {
            if (!sprite.Alive || sprite.IsWorldGeometry || !sprite.Visible || sprite == Player && !drawX)
                continue;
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

    private bool RenderGigaColorWorld()
    {
        var window = Player?.GigaWindow;
        if (Editing || snesPass == null || window?.Active != true)
            return false;
        window.CopyWindowRows(snesWindowOne, snesWindowTwo);
        var r = window.Registers;
        snesColor.Configure(r[0], window.MainWindowMask, r[4], r[5], r[7], 0, window.ObjectWindowLogic,
            r[8], r[9], r[10], r[11], r[12], snesWindowOne, snesWindowTwo);
        Array.Fill(snesPixels, unchecked((int) 0xFF000000));
        UploadSnesPass(SnesColorLayer.Backdrop);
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
