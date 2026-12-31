using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private ConditionalWeakTable<SpriteSheet, X3HighPage> x3HighPages;
    private X3HighPage activeX3HighPage;

    // Register only an indexed, high-priority BG2 page. Its sheet owns the
    // extra frame and disposes it alongside the original crop on unload.
    public void PrecacheX3HighPage(string name)
    {
        var sheet = GetSpriteSheetByName(name);
        var frame = sheet?.GetFrameSequence("Original")?[0];
        if (frame?.Texture is not { Format: Format.L8, Width: <= 256, Height: <= 256 } source)
            return;
        x3HighPages ??= new();
        if (x3HighPages.TryGetValue(sheet, out _)) return;
        var mask = CreateEmptyTexture(source.Width, source.Height, Format.L8);
        try
        {
            var page = new X3HighPage(source, mask);
            sheet.AddPreparedFrame(mask, frame.SourceBox);
            x3HighPages.Add(sheet, page);
        }
        catch
        {
            mask.Dispose();
            throw;
        }
    }

    private X3HighPage BeginX3HighPage(Sprite sprite)
    {
        if (x3HighPages == null || CurrentGame != OriginalGame.X3 || Camera is not { } camera ||
            camera.Width != 256 || camera.Height != 224 || sprite.SpriteSheet is not { } sheet ||
            !x3HighPages.TryGetValue(sheet, out var page))
            return null;
        page.Begin(RenderCameraLeftTop);
        return page;
    }

    private void DrawWithX3HighPage(X3HighPage page, Sprite sprite)
    {
        page.Front = sprite.OriginalObjectPriority == 3;
        activeX3HighPage = page;
        try { sprite.Render(this); }
        finally { activeX3HighPage = null; }
    }

    // SNES OAM selects the first solid OBJ pixel before BG priority is
    // applied. Later draws overwrite earlier draws here. For a winning
    // OBJ2 pixel restore the high BG tile. A winning OBJ3 cancels that
    // restoration even where its pixel coincides with a lower OBJ.
    internal sealed class X3HighPage
    {
        private readonly ITexture page, mask;
        private readonly byte[] original, pending;
        private readonly ConditionalWeakTable<ITexture, byte[]> sources = new();
        private readonly Vector[] positions = new Vector[2];
        private Vector camera;
        private Palette row;
        private FadingControl fading;
        private Matrix pageTransform;
        private int repeats, covered;
        internal bool Front { get; set; }

        internal X3HighPage(ITexture page, ITexture mask)
        {
            this.page = page;
            this.mask = mask;
            original = ReadIndices(page);
            pending = new byte[original.Length];
        }

        internal void Begin(Vector view)
        {
            if (covered > 0) Array.Clear(pending);
            repeats = covered = 0;
            camera = view.RoundToFloor();
        }

        // Source frames are immutable crops. Cache indices or alpha once,
        // on their first overlap. No render target is sampled.
        private static byte[] ReadIndices(ITexture texture)
        {
            int width = texture.Width;
            byte[] data = new byte[width * texture.Height];
            int[] argb = texture.Format == Format.L8 ? null : new int[width];
            var source = texture.LockRectangle();
            try
            {
                for (int y = 0; y < texture.Height; y++)
                {
                    var start = IntPtr.Add(source.DataPointer, y * source.Pitch);
                    if (argb == null) Marshal.Copy(start, data, y * width, width);
                    else
                    {
                        Marshal.Copy(start, argb, 0, width);
                        for (int x = 0; x < width; x++) data[y * width + x] = (byte)(argb[x] >> 24);
                    }
                }
            }
            finally { texture.UnlockRectangle(); }
            return data;
        }

        internal void Observe(ITexture texture, Palette palette, FadingControl control, Vector at,
            Matrix transform, int repeatX, int repeatY)
        {
            if (ReferenceEquals(texture, page))
            {
                if (repeats == positions.Length) return;
                positions[repeats++] = at;
                row = palette;
                fading = control;
                pageTransform = transform;
                return;
            }
            // Animation pivots are expressed in target pixels. The stamp
            // still addresses the original 256 by 224 view at any draw scale.
            float scale = pageTransform.M11;
            if (repeats == 0 || scale <= 0 || Front && covered == 0 || repeatX != 1 || repeatY != 1 ||
                texture.Format is not (Format.L8 or Format.A8R8G8B8) ||
                transform.M12 != 0 || transform.M21 != 0 || System.Math.Abs(transform.M11) != scale ||
                System.Math.Abs(transform.M22) != scale)
                return;

            int width = texture.Width, height = texture.Height;
            int left = (at.X - camera.X).Floor(), top = (at.Y - camera.Y).Floor();
            bool mirror = transform.M11 < 0, flip = transform.M22 < 0;
            left = (int)(transform.M41 / scale) + (mirror ? -left - width : left);
            top = (int)(transform.M42 / scale) + (flip ? -top - height : top);
            for (int i = 0; i < repeats; i++)
            {
                int px = (positions[i].X - camera.X).Floor(), py = (positions[i].Y - camera.Y).Floor();
                int x0 = System.Math.Max(0, System.Math.Max(px, left));
                int x1 = System.Math.Min(256, System.Math.Min(px + page.Width, left + width));
                int y0 = System.Math.Max(0, System.Math.Max(py, top));
                int y1 = System.Math.Min(224, System.Math.Min(py + page.Height, top + height));
                if (x0 >= x1 || y0 >= y1) continue;
                var alpha = sources.GetValue(texture, ReadIndices);
                for (int y = y0; y < y1; y++)
                {
                    int source = (flip ? height - 1 - (y - top) : y - top) * width;
                    int target = (y - py) * page.Width - px;
                    for (int x = x0; x < x1; x++)
                    {
                        int p = target + x;
                        byte ink = Front ? (byte)0 : original[p];
                        if (pending[p] == ink || alpha[source + (mirror ? width - 1 - (x - left) : x - left)] == 0)
                            continue;
                        pending[p] = ink;
                        covered += Front ? -1 : 1;
                    }
                }
            }
        }

        internal void Draw(BaseEngine engine)
        {
            if (covered == 0) return;
            var destination = mask.LockRectangle();
            try
            {
                for (int y = 0; y < mask.Height; y++)
                    Marshal.Copy(pending, y * mask.Width, IntPtr.Add(destination.DataPointer, y * destination.Pitch), mask.Width);
            }
            finally { mask.UnlockRectangle(); }
            for (int i = 0; i < repeats; i++)
            {
                var at = positions[i];
                int x = (at.X - camera.X).Floor();
                if (x + mask.Width > 0 && x < 256)
                    engine.RenderSprite(mask, row, fading, at, pageTransform);
            }
        }
    }
}
