using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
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
    public bool MeasureScenes { get; set; }
    public long SceneMeshTicks { get; internal set; }
    public long SceneDrawTicks { get; internal set; }
    public long SceneVertices { get; internal set; }
    public long PixelConversionCount { get; internal set; }
    public long RenderTargetReadbackCount { get; internal set; }
    public bool SupportsColorLookup { get; private set; }
    public long ColorLookupDrawCount { get; private set; }
    private SdlTexture colorLookup;
    private readonly int[] lookupPixels = new int[256];
    private string lookupHandleHint;
    private Vector4 lookupFade;
    private Color lookupColor;
    private int lookupBrightness = -2;
    private SnesWaterColor? lookupWater;
    private readonly SDL_Vertex[] waterVertices = new SDL_Vertex[6 * 512];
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
            SDL_SetHintWithPriority("XSHARP_COLOR_LUT", "", SDL_HintPriority.SDL_HINT_OVERRIDE);
            SDL_SetHint("XSHARP_COLOR_LUT_SUPPORTED", "0");
            Renderer = SDL_CreateRenderer(window, index, flags);
            Require(Renderer);
            SupportsColorLookup = SDL_GetHint("XSHARP_COLOR_LUT_SUPPORTED") == "1";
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
            if (SupportsColorLookup)
            {
                colorLookup = CreateTexture(256, 1);
                colorLookup.PrepareUpload();
                lookupHandleHint = colorLookup.GetHandle(null, null).ToInt64().ToString("X");
            }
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

    public void Draw(SdlTexture texture, SDL_Vertex[] vertices, Palette palette = null, FadingControl fading = null, bool linear = false, bool additive = false)
        => Draw(texture, vertices, vertices.Length, palette, fading, linear, additive);

    internal void Draw(SdlTexture texture, SDL_Vertex[] vertices, int count, Palette palette, FadingControl fading,
        bool linear = false, bool additive = false)
    {
        if ((uint)count > (uint)vertices.Length) throw new ArgumentOutOfRangeException(nameof(count));
        ObjectDisposedException.ThrowIf(Renderer == IntPtr.Zero, this);
        if (texture != null && texture.Device != this)
            throw new ArgumentException("The texture belongs to another device.", nameof(texture));
        if (!additive && texture != null && SupportsColorLookup && fading != null && fading.FadingLevel != Vector4.Zero)
        {
            DrawColorLookup(texture, vertices, count, palette, fading, -1, linear);
            return;
        }
        var handle = texture?.GetHandle(palette, fading) ?? IntPtr.Zero;
        if (handle != IntPtr.Zero)
            Check(SDL_SetTextureScaleMode(handle, linear ? SDL_ScaleMode.SDL_ScaleModeLinear : SDL_ScaleMode.SDL_ScaleModeNearest));
        if (additive && handle == IntPtr.Zero)
        {
            // A solid color window has no texture. SDL_RenderGeometry
            // takes its blend mode from the renderer in this case.
            Check(SDL_GetRenderDrawBlendMode(Renderer, out var previous));
            Check(SDL_SetRenderDrawBlendMode(Renderer, SDL_BlendMode.SDL_BLENDMODE_ADD));
            try { Check(SDL_RenderGeometry(Renderer, handle, vertices, count, null, 0)); }
            finally { Check(SDL_SetRenderDrawBlendMode(Renderer, previous)); }
            return;
        }
        if (additive) Check(SDL_SetTextureBlendMode(handle, SDL_BlendMode.SDL_BLENDMODE_ADD));
        try { Check(SDL_RenderGeometry(Renderer, handle, vertices, count, null, 0)); }
        finally
        {
            if (additive) Check(SDL_SetTextureBlendMode(handle, SDL_BlendMode.SDL_BLENDMODE_BLEND));
        }
    }

    internal void DrawSnesBrightness(SdlTexture texture, SDL_Vertex[] vertices, int brightness, bool linear = false)
    {
        if (texture.Device != this)
            throw new ArgumentException("The texture belongs to another renderer.", nameof(texture));
        if ((uint) brightness > 15) throw new ArgumentOutOfRangeException(nameof(brightness));
        if (SupportsColorLookup)
        {
            DrawColorLookup(texture, vertices, vertices.Length, null, null, brightness, linear);
            return;
        }
        var handle = texture.GetSnesBrightnessHandle(brightness);
        Check(SDL_SetTextureScaleMode(handle, linear ? SDL_ScaleMode.SDL_ScaleModeLinear : SDL_ScaleMode.SDL_ScaleModeNearest));
        Check(SDL_RenderGeometry(Renderer, handle, vertices, vertices.Length, null, 0));
    }

    internal void DrawWaterRegion(SdlTexture texture, System.Drawing.Rectangle region, SnesWaterColor? water)
        => DrawWaterRegions(texture, MemoryMarshal.CreateReadOnlySpan(ref region, 1), water);

    internal void DrawWaterRegions(SdlTexture texture, ReadOnlySpan<System.Drawing.Rectangle> regions, SnesWaterColor? water)
    {
        if (texture.Device != this)
            throw new ArgumentException("The texture belongs to another renderer.", nameof(texture));
        if (regions.IsEmpty) return;

        var handle = texture.GetHandle(null, null);
        Check(SDL_GetTextureBlendMode(handle, out var previousBlend));
        Check(SDL_GetTextureScaleMode(handle, out var previousScale));
        Check(SDL_SetTextureBlendMode(handle, SDL_BlendMode.SDL_BLENDMODE_NONE));
        try
        {
            // Never allocate a mesh per frame. All runs in this group share the
            // same palette slot, so only an oversized group needs a second pass.
            var vertices = waterVertices;
            while (!regions.IsEmpty)
            {
                int length = System.Math.Min(regions.Length, vertices.Length / 6);
                int count = 0;
                foreach (var region in regions[..length])
                {
                    if (region.Width <= 0 || region.Height <= 0) continue;
                    // Sample the same pixel centers in both staging targets.
                    int left = region.Left, right = region.Right, top = region.Top, bottom = region.Bottom;
                    float u0 = (float)left / texture.Width, u1 = (float)right / texture.Width;
                    float v0 = (float)top / texture.Height, v1 = (float)bottom / texture.Height;
                    vertices[count] = vertices[count + 3] = Vertex(left, top, u0, v0, Color.White);
                    vertices[count + 1] = Vertex(right, top, u1, v0, Color.White);
                    vertices[count + 2] = vertices[count + 4] = Vertex(right, bottom, u1, v1, Color.White);
                    vertices[count + 5] = Vertex(left, bottom, u0, v1, Color.White);
                    count += 6;
                }
                regions = regions[length..];
                if (count == 0) continue;
                if (water is { } tone && SupportsColorLookup)
                    DrawColorLookup(texture, vertices, count, null, null, -1, false, tone);
                else
                {
                    Draw(texture, vertices, count, null, null);
                    if (water is { } fallback) DrawWaterTint(vertices, count, fallback);
                }
            }
        }
        finally
        {
            try { Check(SDL_SetTextureScaleMode(handle, previousScale)); }
            finally { Check(SDL_SetTextureBlendMode(handle, previousBlend)); }
        }
    }

    private void DrawWaterTint(SDL_Vertex[] vertices, int count, SnesWaterColor water)
    {
        // Unpatched SDL approximates the half-add without reading the stage.
        // Keep the copied destination alpha on drivers with separate blending.
        var color = water.Apply(Color.Black);
        var tint = new SDL_Color
        {
            r = (byte)(color.R * 2), g = (byte)(color.G * 2), b = (byte)(color.B * 2), a = 128
        };
        for (int i = 0; i < count; i++) vertices[i].color = tint;

        Check(SDL_GetRenderDrawBlendMode(Renderer, out var previous));
        try
        {
            var blend = SDL_ComposeCustomBlendMode(
                SDL_BlendFactor.SDL_BLENDFACTOR_SRC_ALPHA, SDL_BlendFactor.SDL_BLENDFACTOR_ONE_MINUS_SRC_ALPHA,
                SDL_BlendOperation.SDL_BLENDOPERATION_ADD,
                SDL_BlendFactor.SDL_BLENDFACTOR_ZERO, SDL_BlendFactor.SDL_BLENDFACTOR_ONE,
                SDL_BlendOperation.SDL_BLENDOPERATION_ADD);
            if (SDL_SetRenderDrawBlendMode(Renderer, blend) < 0)
            {
                SDL_ClearError();
                Check(SDL_SetRenderDrawBlendMode(Renderer, SDL_BlendMode.SDL_BLENDMODE_BLEND));
            }
            Draw(null, vertices, count, null, null);
        }
        finally { Check(SDL_SetRenderDrawBlendMode(Renderer, previous)); }
    }

    private void DrawColorLookup(SdlTexture texture, SDL_Vertex[] vertices, int count, Palette palette,
        FadingControl fading, int brightness, bool linear, SnesWaterColor? water = null)
    {
        // Submit the scene before changing the pass state. RenderFlush does not
        // read pixels or wait for completion, unlike RenderReadPixels.
        Check(SDL_RenderFlush(Renderer));
        Vector4 fade = fading?.RenderLevel ?? Vector4.Zero;
        Color color = fading?.FadingColor ?? Color.Transparent;
        if (lookupBrightness != brightness || lookupFade != fade || lookupColor != color || lookupWater != water)
        {
            for (int i = 0; i < 256; i++)
            {
                var input = new Color((byte)i, (byte)i, (byte)i, (byte)i);
                lookupPixels[i] = (water?.Apply(input) ?? Fade(input, fading)).ToBgra();
            }
            if (brightness >= 0)
                XSharp.Graphics.Snes.SnesMasterBrightness.Apply(MemoryMarshal.Cast<int, uint>(lookupPixels), brightness);
            var memory = colorLookup.LockRectangle(true);
            try { Marshal.Copy(lookupPixels, 0, memory.DataPointer, 256); }
            finally { colorLookup.UnlockRectangle(); }
            colorLookup.GetHandle(null, null);
            lookupBrightness = brightness; lookupFade = fade; lookupColor = color;
            lookupWater = water;
        }
        var handle = texture.GetHandle(palette, null);
        Check(SDL_SetTextureScaleMode(handle, linear ? SDL_ScaleMode.SDL_ScaleModeLinear : SDL_ScaleMode.SDL_ScaleModeNearest));
        string previous = SDL_GetHint("XSHARP_COLOR_LUT");
        try
        {
            SDL_SetHintWithPriority("XSHARP_COLOR_LUT", lookupHandleHint, SDL_HintPriority.SDL_HINT_OVERRIDE);
            Check(SDL_RenderGeometry(Renderer, handle, vertices, count, null, 0));
            Check(SDL_RenderFlush(Renderer));
            ColorLookupDrawCount++;
        }
        finally
        {
            SDL_SetHintWithPriority("XSHARP_COLOR_LUT", previous ?? "", SDL_HintPriority.SDL_HINT_OVERRIDE);
        }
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

    internal static Color Fade(Color color, FadingControl fading) => FadingControl.Apply(color, fading);
}
