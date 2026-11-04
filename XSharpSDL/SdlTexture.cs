using Color = XSharp.Graphics.Color;
using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using static SDL2.SDL;

namespace XSharp.Rendering;

public sealed unsafe class SdlTexture : ITexture, IRenderTarget
{
    internal SdlRenderDevice Device { get; }
    private IntPtr pixels;
    private IntPtr handle;
    private IntPtr uploadHandle;
    private readonly bool target;
    private bool locked;
    private long revision;
    private long uploadedRevision = -1;
    private SdlPalette uploadedPalette;
    private long uploadedPaletteRevision;
    private Vector4 uploadedFade;
    private Color uploadedFadeColor;
    private readonly int bytesPerPixel;
    public int Width { get; }
    public int Height { get; }
    public Format Format { get; }
    public IRenderTarget RenderTarget => this;
    internal long Revision => revision;
    internal IntPtr Pixels => pixels;
    internal int Pitch => Width * bytesPerPixel;
    internal IntPtr TargetHandle
    {
        get
        {
            ObjectDisposedException.ThrowIf(pixels == IntPtr.Zero, this);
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
        Format = format;
        this.target = target;
        bytesPerPixel = format == Format.L8 ? 1 : 4;
        int length = checked(Pitch * height);
        pixels = Marshal.AllocHGlobal(length);
        new Span<byte>((void*)pixels, length).Clear();
        if (target)
        {
            try
            {
                handle = SDL_CreateTexture(device.Renderer, SDL_PIXELFORMAT_ARGB8888, (int)SDL_TextureAccess.SDL_TEXTUREACCESS_TARGET, width, height);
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
        ObjectDisposedException.ThrowIf(pixels == IntPtr.Zero, this);
        if (locked)
            throw new InvalidOperationException("The texture is already locked.");
        if (target && !discard)
        {
            var previous = SDL_GetRenderTarget(Device.Renderer);
            try
            {
                SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, handle));
                var rect = new SDL_Rect { w = Width, h = Height };
                SdlRenderDevice.Check(SDL_RenderReadPixels(Device.Renderer, ref rect, SDL_PIXELFORMAT_ARGB8888, pixels, Pitch));
            }
            finally
            {
                SdlRenderDevice.Check(SDL_SetRenderTarget(Device.Renderer, previous));
            }
        }
        locked = true;
        return new DataRectangle(pixels, Pitch);
    }

    public void UnlockRectangle()
    {
        if (!locked)
            throw new InvalidOperationException("The texture is not locked.");
        locked = false;
        revision++;
        if (target)
            SdlRenderDevice.Check(SDL_UpdateTexture(handle, IntPtr.Zero, pixels, Pitch));
    }

    internal IntPtr GetHandle(Palette palette, FadingControl fading)
    {
        ObjectDisposedException.ThrowIf(pixels == IntPtr.Zero, this);
        if (locked)
            throw new InvalidOperationException("A locked texture cannot be rendered.");
        var levels = fading?.FadingLevel ?? Vector4.Zero;
        if (target && levels == Vector4.Zero)
            return handle;
        var sdlPalette = palette as SdlPalette;
        if (palette != null && (sdlPalette == null || ((SdlTexture)sdlPalette.Texture).Device != Device))
            throw new ArgumentException("The palette belongs to another renderer.", nameof(palette));
        if (target)
        {
            LockRectangle();
            locked = false;
            revision++;
        }
        long paletteRevision = sdlPalette?.Revision ?? 0;
        Color fadeColor = fading?.FadingColor ?? Color.Transparent;
        if (uploadedRevision == revision && uploadedPalette == sdlPalette && uploadedPaletteRevision == paletteRevision
            && uploadedFade == levels && uploadedFadeColor == fadeColor)
            return uploadHandle;
        if (uploadHandle == IntPtr.Zero)
        {
            uploadHandle = SDL_CreateTexture(Device.Renderer, SDL_PIXELFORMAT_ARGB8888,
                (int)SDL_TextureAccess.SDL_TEXTUREACCESS_STREAMING, Width, Height);
            SdlRenderDevice.Require(uploadHandle);
            SdlRenderDevice.Check(SDL_SetTextureBlendMode(uploadHandle, SDL_BlendMode.SDL_BLENDMODE_BLEND));
        }
        var colors = new int[checked(Width * Height)];
        for (int i = 0; i < colors.Length; i++)
        {
            var color = Format == Format.L8
                ? sdlPalette?.GetColor(((byte*)pixels)[i]) ?? new Color(((byte*)pixels)[i])
                : Color.FromBgra(((int*)pixels)[i]);
            if (Format == Format.X8R8G8B8)
                color.A = 255;
            colors[i] = SdlRenderDevice.Fade(color, fading).ToBgra();
        }
        fixed (int* pointer = colors)
            SdlRenderDevice.Check(SDL_UpdateTexture(uploadHandle, IntPtr.Zero, (IntPtr)pointer, Width * 4));
        uploadedRevision = revision;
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
        if (pixels != IntPtr.Zero)
            Marshal.FreeHGlobal(pixels);
        handle = uploadHandle = pixels = IntPtr.Zero;
        Device.Release(this);
    }
}
