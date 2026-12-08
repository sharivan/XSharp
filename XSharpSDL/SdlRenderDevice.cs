using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using static SDL2.SDL;
using Color = XSharp.Graphics.Color;

namespace XSharp.Rendering;

/// <summary>Owns an SDL renderer using the explicitly selected native graphics driver.</summary>
public sealed class SdlRenderDevice : IDisposable
{
    private IntPtr window;
    private bool videoInitialized;
    private readonly HashSet<SdlTexture> textures = [];
    public long TextureCreationCount { get; private set; }
    public long PixelConversionCount { get; internal set; }
    public IntPtr Renderer
    {
        get; private set;
    }
    public string Driver
    {
        get;
    }

    public bool VerticalSync { get; private set; }
    public long AdapterRuntimeId { get; private set; }
    public string DeviceName { get; private set; }
    public SdlRenderDevice(IntPtr windowHandle, string driver, bool vsync = false, int? adapterIndex = null)
    {
        SDL_SetMainReady();
        // SDL disables automatic batching for an explicitly selected renderer.
        // Every draw here goes through SDL, so batching is safe and avoids a
        // GPU submission for every tile/sprite primitive.
        SDL_SetHint("SDL_RENDER_BATCHING", "1");
        Check(SDL_InitSubSystem(SDL_INIT_VIDEO));
        videoInitialized = true;
        try
        {
            string requestedAdapter = (adapterIndex ?? 0).ToString(System.Globalization.CultureInfo.InvariantCulture);
            SDL_SetHint("XSHARP_D3D11_ADAPTER", requestedAdapter);
            SDL_SetHint("XSHARP_D3D11_ADAPTER_ACTIVE", "pending");
            // OpenGL needs a pixel format when SDL wraps an existing WinForms HWND.
            SDL_SetHint("SDL_VIDEO_FOREIGN_WINDOW_OPENGL", driver == "opengl" ? "1" : "0");
            window = SDL_CreateWindowFrom(windowHandle);
            Require(window);
            int index = -1;
            for (int i = 0; i < SDL_GetNumRenderDrivers(); i++)
            {
                Check(SDL_GetRenderDriverInfo(i, out var info));
                if (Marshal.PtrToStringUTF8(info.name) == driver)
                    index = i;
            }
            if (index < 0)
                throw new NotSupportedException($"SDL graphics driver '{driver}' is unavailable.");
            var flags = SDL_RendererFlags.SDL_RENDERER_ACCELERATED | SDL_RendererFlags.SDL_RENDERER_TARGETTEXTURE;
            if (vsync)
                flags |= SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC;
            Renderer = SDL_CreateRenderer(window, index, flags);
            Require(Renderer);
            VerticalSync = vsync;
            Check(SDL_GetRendererInfo(Renderer, out var actual));
            Driver = Marshal.PtrToStringUTF8(actual.name);
            if (driver == "direct3d11")
            {
                if (adapterIndex.HasValue && SDL_GetHint("XSHARP_D3D11_ADAPTER_ACTIVE") != requestedAdapter)
                    throw new NotSupportedException("The loaded SDL2 does not support explicit adapter selection. Build the pinned XSharp native SDL library.");
                var iid = new Guid("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
                // SDL_RenderGetD3D11Device adds a reference. Balance it even
                // though QueryInterface gives us a separate owned DXGI reference.
                nint nativeDevice = SDL_RenderGetD3D11Device(Renderer);
                Require(nativeDevice);
                nint pointer;
                try
                {
                    int hr = Marshal.QueryInterface(nativeDevice, in iid, out pointer);
                    if (hr < 0) Marshal.ThrowExceptionForHR(hr);
                }
                finally { Marshal.Release(nativeDevice); }
                using var device = new SharpDX.DXGI.Device(pointer);
                using var adapter = device.Adapter;
                var description = adapter.Description;
                AdapterRuntimeId = description.Luid;
                DeviceName = description.Description.TrimEnd('\0', ' ');
            }
            else
            {
                var getString = Marshal.GetDelegateForFunctionPointer<GetGlString>(SDL_GL_GetProcAddress("glGetString"));
                DeviceName = Marshal.PtrToStringAnsi(getString(0x1F01)) ?? "System-selected OpenGL device";
            }
            Check(SDL_SetRenderDrawBlendMode(Renderer, SDL_BlendMode.SDL_BLENDMODE_BLEND));
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate IntPtr GetGlString(uint name);

    public SdlTexture CreateTexture(int width, int height, Format format = Format.A8R8G8B8, bool target = false)
    {
        ObjectDisposedException.ThrowIf(Renderer == IntPtr.Zero, this);
        var texture = new SdlTexture(this, width, height, format, target);
        textures.Add(texture);
        TextureCreationCount++;
        return texture;
    }
    public void SetVerticalSync(bool enabled)
    {
        ObjectDisposedException.ThrowIf(Renderer == IntPtr.Zero, this);
        if (enabled == VerticalSync) return;
        Check(SDL_RenderSetVSync(Renderer, enabled ? 1 : 0));
        VerticalSync = enabled;
    }

    internal void Release(SdlTexture texture)
    {
        textures.Remove(texture);
    }

    public void SetTarget(SdlTexture target)
    {
        if (target != null && target.Device != this)
            throw new ArgumentException("The render target belongs to another device.", nameof(target));
        Check(SDL_SetRenderTarget(Renderer, target?.TargetHandle ?? IntPtr.Zero));
    }

    public void Clear(Color color)
    {
        Check(SDL_SetRenderDrawColor(Renderer, color.R, color.G, color.B, color.A));
        Check(SDL_RenderClear(Renderer));
    }

    public void Draw(SdlTexture texture, SDL_Vertex[] vertices, Palette palette = null, FadingControl fading = null, bool linear = false)
    {
        ObjectDisposedException.ThrowIf(Renderer == IntPtr.Zero, this);
        if (texture != null && texture.Device != this)
            throw new ArgumentException("The texture belongs to another device.", nameof(texture));
        var handle = texture?.GetHandle(palette, fading) ?? IntPtr.Zero;
        if (handle != IntPtr.Zero)
            Check(SDL_SetTextureScaleMode(handle, linear ? SDL_ScaleMode.SDL_ScaleModeLinear : SDL_ScaleMode.SDL_ScaleModeNearest));
        Check(SDL_RenderGeometry(Renderer, handle, vertices, vertices.Length, null, 0));
    }

    internal void DrawSnesBrightness(SdlTexture texture, SDL_Vertex[] vertices, int brightness)
    {
        if (texture.Device != this)
            throw new ArgumentException("The texture belongs to another renderer.", nameof(texture));
        var handle = texture.GetSnesBrightnessHandle(brightness);
        Check(SDL_SetTextureScaleMode(handle, SDL_ScaleMode.SDL_ScaleModeNearest));
        Check(SDL_RenderGeometry(Renderer, handle, vertices, vertices.Length, null, 0));
    }

    public int[] ReadPixels(int width, int height)
    {
        var pixels = new int[checked(width * height)];
        var rect = new SDL_Rect { w = width, h = height };
        unsafe
        {
            fixed (int* ptr = pixels)
                Check(SDL_RenderReadPixels(Renderer, ref rect, SDL_PIXELFORMAT_ARGB8888, (IntPtr) ptr, width * 4));
        }
        return pixels;
    }

    public void Present()
    {
        SDL_RenderPresent(Renderer);
    }

    internal static void Check(int result)
    {
        if (result < 0)
            throw new InvalidOperationException(SDL_GetError());
    }

    internal static void Require(IntPtr pointer)
    {
        if (pointer == IntPtr.Zero)
            throw new InvalidOperationException(SDL_GetError());
    }

    public void Dispose()
    {
        foreach (var texture in textures.ToArray())
            texture.Dispose();
        if (Renderer != IntPtr.Zero)
            SDL_DestroyRenderer(Renderer);
        if (window != IntPtr.Zero)
            SDL_DestroyWindow(window);
        Renderer = window = IntPtr.Zero;
        if (videoInitialized)
        {
            SDL_QuitSubSystem(SDL_INIT_VIDEO);
            videoInitialized = false;
        }
    }

    internal static SDL_Vertex Vertex(float x, float y, float u, float v, Color color)
    {
        return new()
        {
            position = new SDL_FPoint { x = x, y = y },
            tex_coord = new SDL_FPoint { x = u, y = v },
            color = new SDL_Color { r = color.R, g = color.G, b = color.B, a = color.A }
        };
    }

    internal static Color Fade(Color color, FadingControl fading)
    {
        if (fading == null || fading.FadingLevel == Vector4.Zero)
            return color;
        var levels = fading.FadingLevel;
        var target = fading.FadingColor;
        return new Color(Blend(color.R, target.R, levels.X), Blend(color.G, target.G, levels.Y),
            Blend(color.B, target.B, levels.Z), Blend(color.A, target.A, levels.W));
    }

    private static byte Blend(byte source, byte target, float level)
    {
        return (byte) System.Math.Clamp(
        (int) System.Math.Round(source + (target - source) * System.Math.Clamp(level, 0, 1)), 0, 255);
    }
}
