using SharpDX.DirectInput;
using System.Configuration;
using System.Drawing.Imaging;
using XSharp.Engine.Graphics;
using XSharp.Engine.Input;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using XSharp.Rendering;
using static SDL2.SDL;
using static XSharp.Engine.Consts;
using Box = XSharp.Math.Fixed.Geometry.Box;
using Color = XSharp.Graphics.Color;
using Configuration = System.Configuration.Configuration;
using DataStream = XSharp.Graphics.DataStream;
using Point = XSharp.Math.Geometry.Point;
using RectangleF = XSharp.Math.Geometry.RectangleF;

namespace XSharp.Engine;

public abstract partial class SdlEngine : BaseEngine
{
    // SetRenderTarget scales the final quad to the actual output size.
    protected override bool UsesNativeStageSize => true;
    protected override bool SupportsSnesColorComposition => true;
    protected override ITexture CreateBlendTarget(int width, int height)
        => Device.CreateTexture(width, height, Format.A8R8G8B8, true);
    protected override void ReadSnesColorPixels(ITexture texture, int[] pixels)
    {
        ((SdlTexture) texture).CopyRenderPixels(pixels);
    }

    protected override void DrawSnesComposedTexture(ITexture texture)
    {
        DrawQuad((SdlTexture) texture, 0, 0, (float) StageSize.X, (float) StageSize.Y, Matrix.Identity, null, null);
    }

    private XSharp.ConsoleUI.DesktopConsoleHost consoleHost;
    private DirectInput directInput;
    private IRenderTarget currentTarget;
    private System.Drawing.Size deviceClientSize;
    protected abstract string RendererDriver
    {
        get;
    }
    public SdlRenderDevice Device
    {
        get; private set;
    }
    public Control Control
    {
        get; private set;
    }
    public override string Title
    {
        get => Control.Text; set => Control.Text = value;
    }
    public override Size2F ClientSize => new(Control.ClientSize.Width, Control.ClientSize.Height);

    protected override void Initialize(dynamic initializers)
    {
        Control = initializers.control;
        directInput = new DirectInput();
        base.Initialize((object) initializers);
        consoleHost = new XSharp.ConsoleUI.DesktopConsoleHost(Control, this);
    }

    protected override void Unload()
    {
        consoleHost?.Dispose();
        consoleHost = null;
        try
        {
            base.Unload();
        }
        finally { directInput?.Dispose(); }
    }

    protected override void InitGraphicDevice()
    {
        string native = runtimeRendererDriver ?? RendererDriver;
        var route = ResolveGraphicsDevice(GraphicsDriverNames.Normalize(native));
        Device = new SdlRenderDevice(Control.Handle, native, VerticalSync, native == "direct3d11" ? route?.BackendIndex : null);
        if (route?.RuntimeId is not (null or 0) && Device.AdapterRuntimeId != route.RuntimeId)
            throw new InvalidOperationException("The graphics device does not match the requested physical adapter.");
        ActiveGraphicsDevice = route is null ? new("system", Device.DeviceName, GraphicsDriverNames.Normalize(native), 0, 0, 0) : route with { Name = Device.DeviceName };
        deviceClientSize = Control.ClientSize;
    }
    protected override void DisposeDeviceResources()
    {
        verticalScrollPass = null;
        currentTarget = null;
        Device?.Dispose();
        Device = null;
    }
    protected override ITexture CreateStageTexture()
    {
        var texture = Device.CreateTexture((int) StageSize.X, (int) StageSize.Y, Format.A8R8G8B8, true);
        try
        {
            texture.PrepareSnesBrightness();
            return texture;
        }
        catch { texture.Dispose(); throw; }
    }
    public override ITexture CreateEmptyTexture(int width, int height, Format format = Format.L8)
    {
        var texture = Device.CreateTexture(width, height, format);
        try
        {
            texture.PrepareUpload();
            return texture;
        }
        catch { texture.Dispose(); throw; }
    }
    public override DataStream CreateDataStream(IntPtr ptr, int sizeInBytes, bool canRead, bool canWrite)
    {
        return new NativeDataStream(ptr, sizeInBytes, canRead, canWrite);
    }

    public override ITexture CreateImageTextureFromFile(string path, bool systemMemory = true)
    {
        RequireAssetPrecache(path);
        using var stream = File.OpenRead(path);
        return CreateImageTextureFromStream(stream, systemMemory);
    }
    public override ITexture CreateImageTextureFromStream(Stream stream, bool systemMemory = true)
    {
        RequireAssetPrecache("image stream");
        using var bitmap = new Bitmap(stream);
        return TextureFromBitmap(bitmap);
    }

    internal unsafe SdlTexture TextureFromBitmap(Bitmap bitmap)
    {
        var texture = Device.CreateTexture(bitmap.Width, bitmap.Height, Format.A8R8G8B8);
        try
        {
            var source = bitmap.LockBits(new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                var dest = texture.LockRectangle();
                try
                {
                    for (int row = 0; row < bitmap.Height; row++)
                        new ReadOnlySpan<byte>((byte*) source.Scan0 + row * source.Stride, bitmap.Width * 4)
                            .CopyTo(new Span<byte>((byte*) dest.DataPointer + row * dest.Pitch, bitmap.Width * 4));
                }
                finally { texture.UnlockRectangle(); }
            }
            finally { bitmap.UnlockBits(source); }
            return texture;
        }
        catch
        {
            texture.Dispose();
            throw;
        }
    }

    protected override IFont CreateFont(FontDescription description)
    {
        return new SdlFont(this, description);
    }

    protected override ILine CreateLine()
    {
        return new SdlLine(this);
    }

    protected override Palette CreatePalette(ITexture texture, int index, string name, int count)
    {
        return new SdlPalette((SdlTexture) texture, index, name, count);
    }

    protected override SpriteSheet CreateSpriteSheet(bool disposeTexture = false, bool precache = false)
    {
        return new SdlSpriteSheet(disposeTexture, precache);
    }

    protected override SpriteSheet CreateSpriteSheet(ITexture texture, bool disposeTexture = false, bool precache = false)
    {
        return new SdlSpriteSheet(texture, disposeTexture, precache);
    }

    protected override SpriteSheet CreateSpriteSheet(string path, bool precache = false)
    {
        return new SdlSpriteSheet(path, precache);
    }

    protected override Scene CreateScene(int id)
    {
        return new SdlScene(id);
    }

    protected override WaveStreamFactory CreateWaveStreamUtil()
    {
        return new NAudioWaveStreamFactory();
    }

    protected override SoundChannel CreateSoundChannel(float volume = 1)
    {
        return new NAudioSoundChannel(volume) { Muted = MuteAudioOutputOnStartup };
    }

    protected override IKeyboard CreateKeyboard()
    {
        var keyboard = new Keyboard(directInput);
        keyboard.Properties.BufferSize = 2048;
        keyboard.Acquire();
        return new DX9Keyboard(keyboard);
    }
    protected override IJoystickProvider CreateJoystickProvider()
    {
        return new DirectInputJoystickProvider(directInput);
    }

    protected override IJoystick CreateJoystick()
    {
        var provider = CreateJoystickProvider();
        var devices = provider.GetDevices();
        return devices.Count == 0 ? null : provider.Open(devices[0]);
    }

    public override bool IsFocused()
    {
        return Control.ContainsFocus;
    }

    protected override Point GetCursorPosition()
    {
        return new(Cursor.Position.X, Cursor.Position.Y);
    }

    public override Point PointToClient(Point point)
    {
        var result = Control.PointToClient(new System.Drawing.Point(point.X, point.Y));
        return new Point(result.X, result.Y);
    }
    public override void ShowErrorMessage(string message)
    {
        MessageBox.Show(Control, message, "X#");
    }

    private string runtimeRendererDriver;
    public override string GraphicsDriver => GraphicsDriverNames.Normalize(Device?.Driver ?? runtimeRendererDriver ?? RendererDriver);
    public override bool? ActiveVerticalSync => Device?.VerticalSync;
    protected override bool TryRestartGraphicsDevice(string driver)
    {
        if (driver is not ("dx11" or "gl")) return false;
        string previous = runtimeRendererDriver;
        runtimeRendererDriver = driver == "dx11" ? "direct3d11" : "opengl";
        try { ResetDevice(); }
        catch
        {
            RollBackGraphicsDevicePreference();
            runtimeRendererDriver = previous;
            ResetDevice();
            throw;
        }
        return true;
    }
    protected override void PrepareFrame()
    {
        if (Device == null || Device.VerticalSync == VerticalSync) return;
        try { Device.SetVerticalSync(VerticalSync); }
        catch (InvalidOperationException error)
        {
            VerticalSync = Device.VerticalSync;
            Console.Print("Cannot change VSync: " + error.Message, XSharp.CommandConsole.ConsoleLineKind.Warning);
        }
    }
    protected override bool BeginScene()
    {
        if (Control.ClientSize.Width <= 0 || Control.ClientSize.Height <= 0)
            return false;
        if (Control.ClientSize != deviceClientSize)
        {
            UpdateScale();
            ResetDevice(); // Reflow menu canvases and prepare brightness uploads while loading.
            return false;
        }
        // Present leaves the window contents undefined. Clear the entire
        // back buffer before the stage is scaled and blended onto it.
        Device.Clear(BackgroundColor);
        return true;
    }
    protected override void EndScene()
    {
    }
    protected override void Present()
    {
        Device.Present();
    }

    protected override void PrepareRender()
    {
    }
    protected override void Clear(Color color)
    {
        Device.Clear(color);
    }

    protected override IRenderTarget GetRenderTarget(int level)
    {
        if (level != 0)
            throw new ArgumentOutOfRangeException(nameof(level));
        return currentTarget;
    }
    protected override void SetRenderTarget(int level, IRenderTarget target)
    {
        if (level != 0)
            throw new ArgumentOutOfRangeException(nameof(level));
        Device.SetTarget((SdlTexture) target);
        currentTarget = target;
        int width, height;
        if (target is SdlTexture texture)
        {
            width = texture.Width;
            height = texture.Height;
        }
        else
            SdlRenderDevice.Check(SDL_GetRendererOutputSize(Device.Renderer, out width, out height));
        // Match the engine's logical projection on both the scene target and
        // the window. The window may differ in size/aspect from StageSize.
        SdlRenderDevice.Check(SDL_RenderSetScale(Device.Renderer, width / (float) StageSize.X, height / (float) StageSize.Y));
    }
    protected override void DoRenderLoop(Action action)
    {
        if (Control is Form form)
            form.Show();
        while (!Control.IsDisposed && Running)
        {
            Application.DoEvents();
            SDL_PumpEvents();
            if (!Control.IsDisposed)
                action();
        }
    }

    public override void WriteVertex(DataStream data, float x, float y, float u, float v)
    {
        data.Write(x);
        data.Write(y);
        data.Write(u);
        data.Write(v);
    }

    public override bool TryRenderRegion(ITexture texture, Palette palette, FadingControl fading, Box source, XSharp.Math.Fixed.Geometry.Vector position, Matrix transform)
    {
        var box = new Box(position.X, position.Y, source.Width, source.Height);
        var dest = WorldBoxToScreen(box, false);
        DrawQuad((SdlTexture) texture, dest.Left, dest.Top, (float) source.Width, (float) source.Height,
            transform, palette, fading, false, (float) source.Right / texture.Width, (float) source.Bottom / texture.Height,
            (float) source.Left / texture.Width, (float) source.Top / texture.Height);
        return true;
    }

    public override void RenderSprite(ITexture texture, Palette palette, FadingControl fading, Box box, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        if (repeatX <= 0 || repeatY <= 0)
            return;
        var dest = WorldBoxToScreen(box, false);
        for (int row = 0; row < repeatY; row++)
        {
            for (int col = 0; col < repeatX; col++)
                DrawQuad((SdlTexture) texture, dest.Left + col * texture.Width, dest.Top + row * texture.Height,
                    texture.Width, texture.Height, transform, palette, fading);
        }
    }

    public override void DrawTexture(Box box, ITexture texture, Palette palette = null, bool linear = false)
    {
        DrawQuad((SdlTexture) texture, (float) box.Left, (float) box.Top, (float) box.Width, (float) box.Height,
            Matrix.Identity, palette, FadingControl, linear);
    }

    protected override bool TryDrawTextureWithSnesBrightness(ITexture texture, int brightness)
    {
        // Avoid a frame readback on software renderers during normal play.
        if (brightness == 15 && !Device.SupportsColorLookup) return false;
        Device.DrawSnesBrightness((SdlTexture) texture,
        [
            TransformVertex(0, 0, 0, 0, Matrix.Identity), TransformVertex((float)StageSize.X, 0, 1, 0, Matrix.Identity),
            TransformVertex((float)StageSize.X, (float)StageSize.Y, 1, 1, Matrix.Identity),
            TransformVertex(0, 0, 0, 0, Matrix.Identity), TransformVertex((float)StageSize.X, (float)StageSize.Y, 1, 1, Matrix.Identity),
            TransformVertex(0, (float)StageSize.Y, 0, 1, Matrix.Identity)
        ], brightness, brightness == 15 && LinearStageFilter);
        return true;
    }

    internal void DrawQuad(SdlTexture texture, float x, float y, float width, float height, Matrix transform, Palette palette, FadingControl fading, bool linear = false, float u1 = 1, float v1 = 1, float u0 = 0, float v0 = 0)
    {
        var vertices = new[]
        {
            TransformVertex(x,y,u0,v0,transform), TransformVertex(x+width,y,u1,v0,transform), TransformVertex(x+width,y+height,u1,v1,transform),
            TransformVertex(x,y,u0,v0,transform), TransformVertex(x+width,y+height,u1,v1,transform), TransformVertex(x,y+height,u0,v1,transform)
        };
        Device.Draw(texture, vertices, palette, fading, linear, DrawingAdditiveScenery);
    }

    private static SDL_Vertex TransformVertex(float x, float y, float u, float v, Matrix transform)
    {
        return SdlRenderDevice.Vertex(x * transform.M11 + y * transform.M21 + transform.M41,
            x * transform.M12 + y * transform.M22 + transform.M42, u, v, Color.White);
    }

    public override void FillRectangle(RectangleF rect, Color color, FadingControl fading = null)
    {
        color = SdlRenderDevice.Fade(color, fading);
        Device.Draw(null,
        [
            SdlRenderDevice.Vertex(rect.Left,rect.Top,0,0,color), SdlRenderDevice.Vertex(rect.Right,rect.Top,0,0,color), SdlRenderDevice.Vertex(rect.Right,rect.Bottom,0,0,color),
            SdlRenderDevice.Vertex(rect.Left,rect.Top,0,0,color), SdlRenderDevice.Vertex(rect.Right,rect.Bottom,0,0,color), SdlRenderDevice.Vertex(rect.Left,rect.Bottom,0,0,color)
        ], additive: DrawingAdditiveScenery);
    }

    public override void DrawLine(Vector2 from, Vector2 to, float width, Color color, FadingControl fading = null)
    {
        if (width <= 0)
            return;
        float dx = to.X - from.X;
        float dy = to.Y - from.Y;
        float length = MathF.Sqrt(dx * dx + dy * dy);
        if (length == 0)
            return;
        float ox = -dy / length * width * 0.5f;
        float oy = dx / length * width * 0.5f;
        color = SdlRenderDevice.Fade(color, fading);
        Device.Draw(null,
        [
            SdlRenderDevice.Vertex(from.X+ox,from.Y+oy,0,0,color), SdlRenderDevice.Vertex(to.X+ox,to.Y+oy,0,0,color), SdlRenderDevice.Vertex(to.X-ox,to.Y-oy,0,0,color),
            SdlRenderDevice.Vertex(from.X+ox,from.Y+oy,0,0,color), SdlRenderDevice.Vertex(to.X-ox,to.Y-oy,0,0,color), SdlRenderDevice.Vertex(from.X-ox,from.Y-oy,0,0,color)
        ]);
    }

    public override void DrawRectangle(RectangleF rect, float width, Color color, FadingControl fading = null)
    {
        DrawLine(rect.TopLeft, rect.TopRight, width, color, fading);
        DrawLine(rect.TopRight, rect.BottomRight, width, color, fading);
        DrawLine(rect.BottomRight, rect.BottomLeft, width, color, fading);
        DrawLine(rect.BottomLeft, rect.TopLeft, width, color, fading);
    }
    protected override RectangleF DrawOutputText(string text, IFont font, RectangleF rect, FontDrawFlags flags,
        Color color, float offsetY = 0, FadingControl fading = null)
    {
        // SetRenderTarget restores the window with the stage projection.
        // The font has already been rasterized in output pixels.
        SDL_RenderGetScale(Device.Renderer, out float sx, out float sy);
        SdlRenderDevice.Check(SDL_RenderSetScale(Device.Renderer, 1, 1));
        try
        {
            return base.DrawOutputText(text, font, rect, flags, color, offsetY, fading);
        }
        finally
        {
            SdlRenderDevice.Check(SDL_RenderSetScale(Device.Renderer, sx, sy));
        }
    }

    public override void DrawText(string text, IFont font, RectangleF rect, FontDrawFlags flags, Matrix transform, Color color, out RectangleF dimensions, FadingControl fading = null)
    {
        ((SdlFont) font).Draw(text, rect, flags, color, transform, fading, out dimensions);
    }

    public void LoadConfig() => LoadConfig(ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None));

    internal void LoadConfig(Configuration config)
    {
        if (config.Sections["ProgramConfiguratinSection"] is not ProgramConfiguratinSection section)
        {
            section = new ProgramConfiguratinSection();
            config.Sections.Add("ProgramConfiguratinSection", section);
            config.Save();
        }

        if (Control is Form)
        {
            if (section.Left != -1)
                Control.Left = section.Left;

            if (section.Top != -1)
                Control.Top = section.Top;
        }

        drawHitbox = section.DrawCollisionBox;
        showColliders = section.ShowColliders;
        drawLevelBounds = section.DrawMapBounds;
        drawTouchingMapBounds = section.DrawTouchingMapBounds;
        drawHighlightedPointingTiles = section.DrawHighlightedPointingTiles;
        drawPlayerOriginAxis = section.DrawPlayerOriginAxis;
        showInfoText = section.ShowInfoText;
        showCheckpointBounds = section.ShowCheckpointBounds;
        showTriggerBounds = section.ShowTriggerBounds;
        showTriggerCameraLockDirection = section.ShowTriggerCameraLook;
        CurrentSaveSlot = section.CurrentSaveSlot;
    }

    public void SaveConfig() => SaveConfig(ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None));

    internal void SaveConfig(Configuration config)
    {
        if (config.Sections["ProgramConfiguratinSection"] is not ProgramConfiguratinSection section)
        {
            section = new ProgramConfiguratinSection();
            config.Sections.Add("ProgramConfiguratinSection", section);
        }

        if (Control is Form)
        {
            section.Left = Control.Left;
            section.Top = Control.Top;
        }

        section.DrawCollisionBox = drawHitbox;
        section.ShowColliders = showColliders;
        section.DrawMapBounds = drawLevelBounds;
        section.DrawTouchingMapBounds = drawTouchingMapBounds;
        section.DrawHighlightedPointingTiles = drawHighlightedPointingTiles;
        section.DrawPlayerOriginAxis = drawPlayerOriginAxis;
        section.ShowInfoText = showInfoText;
        section.ShowCheckpointBounds = showCheckpointBounds;
        section.ShowTriggerBounds = showTriggerBounds;
        section.ShowTriggerCameraLook = showTriggerCameraLockDirection;
        section.CurrentSaveSlot = CurrentSaveSlot;

        config.Save();
    }

}
