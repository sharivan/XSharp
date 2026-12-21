using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Geometry;
using static SDL2.SDL;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

public sealed unsafe class SdlTexture : ITexture, IRenderTarget
{
    internal SdlRenderDevice Device
    {
        get;
    }

    private IntPtr handle;
    private IntPtr uploadHandle;
    private IntPtr brightnessHandle;
    private uint[] brightnessPixels;
    private int[] uploadPixels;
    private readonly bool target;
    private bool locked;
    private long uploadedRevision = -1;
    private SdlPalette uploadedPalette;
    private long uploadedPaletteRevision;
    private Vector4 uploadedFade;
    private Color uploadedFadeColor;
    private readonly int bytesPerPixel;
    private int contentWidth, contentHeight;
    public int Width
    {
        get;
    }
    public int Height
    {
        get;
    }
    public Format Format
    {
        get;
    }
    public IRenderTarget RenderTarget => this;
    internal long Revision
    {
        get; private set;
    }
    internal IntPtr Pixels { get; private set;
    }
    internal int Pitch => Width * bytesPerPixel;
    internal IntPtr TargetHandle
    {
        get
        {
            ObjectDisposedException.ThrowIf(Pixels == IntPtr.Zero, this);
            return target ? handle : throw new InvalidOperationException("The texture was not created as a render target.");
        }
    }

    internal SdlTexture(SdlRenderDevice device, int width, int height, Format format, bool target)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));
        if (format is not (Format.L8 or Format.A8R8G8B8 or Format.X8R8G8B8))
            throw new NotSupportedException($"Texture format {format} is unsupported.");
        if (target && format == Format.L8)
            throw new ArgumentException("Render targets require a color format.", nameof(format));
        Device = device;
        Width = width;
        Height = height;
        contentWidth = width; contentHeight = height;
        Format = format;
        this.target = target;
        bytesPerPixel = format == Format.L8 ? 1 : 4;
        int length = checked(Pitch * height);
        Pixels = Marshal.AllocHGlobal(length);
        new Span<byte>((void*) Pixels, length).Clear();
        if (target)
        {
            try
            {
                handle = SDL_CreateTexture(device.Renderer, SDL_PIXELFORMAT_ARGB8888, (int) SDL_TextureAccess.SDL_TEXTUREACCESS_TARGET, width, height);
                SdlRenderDevice.Require(handle);
                SdlRenderDevice.Check(SDL_SetTextureBlendMode(handle, SDL_BlendMode.SDL_BLENDMODE_BLEND));
            }
            catch
            {
                Dispose();
                throw;
            }
        }
    }

    public DataRectangle LockRectangle(bool discard = false)
    {
        ObjectDisposedException.ThrowIf(Pixels == IntPtr.Zero, this);
        if (locked)
            throw new InvalidOperationException("The texture is already locked.");
        if (target && !discard)
        {
            Device.RenderTargetReadbackCount++;
            var previous = SDL_GetRenderTarget(Device.Renderer);
            try
            {
                SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, handle));
                var rect = new SDL_Rect { w = Width, h = Height };
                SdlRenderDevice.Check(SDL_RenderReadPixels(Device.Renderer, ref rect, SDL_PIXELFORMAT_ARGB8888, Pixels, Pitch));
            }
            finally
            {
                SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, previous));
            }
        }
        locked = true;
        return new DataRectangle(Pixels, Pitch);
    }

    public void UnlockRectangle()
        => UnlockRectangle(true);

    internal void UnlockRectangle(bool modified)
    {
        if (!locked)
            throw new InvalidOperationException("The texture is not locked.");
        locked = false;
        if (!modified) return;
        Revision++;
        if (target)
            SdlRenderDevice.Check(SDL_UpdateTexture(handle, IntPtr.Zero, Pixels, Pitch));
    }

    // Prepare during the engine's precache/device lifecycle, never on the first
    // equipment frame. The conversion buffer and native upload survive all fades.
    internal void PrepareUpload()
    {
        if (uploadHandle != IntPtr.Zero)
            return;
        uploadPixels = new int[checked(Width * Height)];
        uploadHandle = CreateStreamingHandle();
    }

    internal void PrepareSnesBrightness()
    {
        if (!target)
            throw new InvalidOperationException("SNES scene brightness requires a render target.");
        if (Device.SupportsColorLookup) return;
        if (brightnessHandle != IntPtr.Zero)
            return;
        brightnessPixels = new uint[checked(Width * Height)];
        brightnessHandle = CreateStreamingHandle();
    }

    private IntPtr CreateStreamingHandle()
    {
        var result = SDL_CreateTexture(Device.Renderer, SDL_PIXELFORMAT_ARGB8888,
            (int) SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING, Width, Height);
        SdlRenderDevice.Require(result);
        try
        {
            SdlRenderDevice.Check(SDL_SetTextureBlendMode(result, SDL_BlendMode.SDL_BLENDMODE_BLEND));
            return result;
        }
        catch { SDL_DestroyTexture(result); throw; }
    }

    internal IntPtr GetSnesBrightnessHandle(int brightness)
    {
        ObjectDisposedException.ThrowIf(Pixels == IntPtr.Zero, this);
        if ((uint) brightness > 15)
            throw new ArgumentOutOfRangeException(nameof(brightness));
        if (brightnessHandle == IntPtr.Zero || locked)
            throw new InvalidOperationException("Prepare scene brightness before rendering and unlock its texture.");
        // SDL2 exposes no portable fragment-shader hook. Read the completed scene
        // into the existing target buffer and use the same five-bit calculation
        // as native equipment rendering, without changing the unfaded target.
        Device.RenderTargetReadbackCount++;
        var previous = SDL_GetRenderTarget(Device.Renderer);
        try
        {
            SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, handle));
            var rect = new SDL_Rect { w = Width, h = Height };
            SdlRenderDevice.Check(SDL_RenderReadPixels(Device.Renderer, ref rect, SDL_PIXELFORMAT_ARGB8888, Pixels, Pitch));
        }
        finally { SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, previous)); }
        new ReadOnlySpan<uint>((void*) Pixels, brightnessPixels.Length).CopyTo(brightnessPixels);
        SnesMasterBrightness.Apply(brightnessPixels, brightness);
        fixed (uint* converted = brightnessPixels)
            SdlRenderDevice.Check(SDL_UpdateTexture(brightnessHandle, IntPtr.Zero, (IntPtr) converted, Pitch));
        return brightnessHandle;
    }

    internal void CopyRenderPixels(int[] destination)
    {
        ObjectDisposedException.ThrowIf(Pixels == IntPtr.Zero, this);
        if (!target || locked || destination.Length != checked(Width * Height))
            throw new ArgumentException("Expected an unlocked render target and a complete pixel buffer.");
        Device.RenderTargetReadbackCount++;
        var previous = SDL_GetRenderTarget(Device.Renderer);
        try
        {
            SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, handle));
            var rect = new SDL_Rect { w = Width, h = Height };
            SdlRenderDevice.Check(SDL_RenderReadPixels(Device.Renderer, ref rect, SDL_PIXELFORMAT_ARGB8888, Pixels, Pitch));
        }
        finally { SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, previous)); }
        new ReadOnlySpan<int>((void*) Pixels, destination.Length).CopyTo(destination);
    }

    // Font cache textures reserve capacity during precache but only sample their
    // current text plus a transparent filtering border. Keep CPU conversion and
    // GPU upload proportional to that content, rather than the reserved canvas.
    internal void SetContentSize(int width, int height)
    {
        if (target || width < 1 || height < 1 || width > Width || height > Height)
            throw new ArgumentOutOfRangeException(nameof(width));
        if (contentWidth == width && contentHeight == height) return;
        contentWidth = width; contentHeight = height;
        uploadedRevision = -1;
    }

    private void UploadContent(IntPtr source)
    {
        var rect = new SDL_Rect { w = contentWidth, h = contentHeight };
        SdlRenderDevice.Check(SDL_UpdateTexture(uploadHandle, (IntPtr)(&rect), source, Width * 4));
    }

    internal IntPtr GetHandle(Palette palette, FadingControl fading)
    {
        ObjectDisposedException.ThrowIf(Pixels == IntPtr.Zero, this);
        if (locked)
            throw new InvalidOperationException("A locked texture cannot be rendered.");
        var levels = fading?.FadingLevel ?? Vector4.Zero;
        if (target && levels == Vector4.Zero)
            return handle;
        var sdlPalette = palette as SdlPalette;
        if (palette != null && (sdlPalette == null || ((SdlTexture) sdlPalette.Texture).Device != Device))
            throw new ArgumentException("The palette belongs to another renderer.", nameof(palette));
        if (target)
        {
            LockRectangle();
            locked = false;
            Revision++;
        }
        long paletteRevision = sdlPalette?.Revision ?? 0;
        // The target color has no effect at zero intensity. Sharing the cache key
        // avoids expanding a whole atlas when two sprites differ only in that color.
        Color fadeColor = levels == Vector4.Zero ? Color.Transparent : fading.FadingColor;
        if (uploadedRevision == Revision && uploadedPalette == sdlPalette && uploadedPaletteRevision == paletteRevision
            && uploadedFade == levels && uploadedFadeColor == fadeColor)
            return uploadHandle;
        PrepareUpload();
        if (Format == Format.A8R8G8B8 && sdlPalette == null && levels == Vector4.Zero)
        {
            // Composition passes already contain final BGRA pixels. Upload the
            // prepared native storage directly, avoiding a second color walk.
            UploadContent(Pixels);
        }
        else
        {
            var colors = uploadPixels;
            Device.PixelConversionCount += (long)contentWidth * contentHeight;
            int stride = Width;
            var pixels = (byte*)Pixels;
            if (Format == Format.L8)
            {
                // Palette/fade work scales with the palette, not with every
                // texel in a potentially large level atlas. Preserve exact
                // byte rounding by using the same Fade operation once per entry.
                Span<int> lookup = stackalloc int[256];
                int capacity = sdlPalette == null ? 256 : System.Math.Min(256, sdlPalette.Capacity);
                for (int i = 0; i < capacity; i++)
                    lookup[i] = SdlRenderDevice.Fade(sdlPalette?.GetColor(i) ?? new Color((byte)i), fading).ToBgra();
                for (int row = 0; row < contentHeight; row++)
                {
                    int start = row * stride;
                    int end = start + contentWidth;
                    for (int i = start; i < end; i++)
                    {
                        byte index = pixels[i];
                        if (index >= capacity) throw new ArgumentOutOfRangeException(nameof(palette));
                        colors[i] = lookup[index];
                    }
                }
            }
            else
            {
                bool opaque = Format == Format.X8R8G8B8;
                for (int row = 0; row < contentHeight; row++)
                {
                    int start = row * stride;
                    int end = start + contentWidth;
                    for (int i = start; i < end; i++)
                    {
                        var color = Color.FromBgra(((int*)pixels)[i]);
                        if (opaque) color.A = 255;
                        colors[i] = SdlRenderDevice.Fade(color, fading).ToBgra();
                    }
                }
            }
            fixed (int* pointer = colors)
                UploadContent((IntPtr)pointer);
        }
        uploadedRevision = Revision;
        uploadedPalette = sdlPalette;
        uploadedPaletteRevision = paletteRevision;
        uploadedFade = levels;
        uploadedFadeColor = fadeColor;
        return uploadHandle;
    }

    public void Dispose()
    {
        if (handle != IntPtr.Zero)
            SDL_DestroyTexture(handle);
        if (uploadHandle != IntPtr.Zero)
            SDL_DestroyTexture(uploadHandle);
        if (brightnessHandle != IntPtr.Zero)
            SDL_DestroyTexture(brightnessHandle);
        if (Pixels != IntPtr.Zero)
            Marshal.FreeHGlobal(Pixels);
        handle = uploadHandle = brightnessHandle = Pixels = IntPtr.Zero;
        uploadPixels = null;
        brightnessPixels = null;
        Device.Release(this);
    }
}
