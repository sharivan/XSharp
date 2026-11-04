using System.Configuration;
using System.Drawing.Imaging;
using SharpDX.DirectInput;
using XSharp.Engine.Graphics;
using XSharp.Engine.Input;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using XSharp.Rendering;
using static XSharp.Engine.Consts;
using static SDL2.SDL;
using Box = XSharp.Math.Fixed.Geometry.Box;
using Color = XSharp.Graphics.Color;
using DataStream = XSharp.Graphics.DataStream;
using Point = XSharp.Math.Geometry.Point;
using RectangleF = XSharp.Math.Geometry.RectangleF;
using Configuration = System.Configuration.Configuration;

namespace XSharp.Engine;

public abstract class SdlEngine : BaseEngine
{
    private DirectInput directInput;
    private IRenderTarget currentTarget;
    protected abstract string RendererDriver { get; }
    public SdlRenderDevice Device { get; private set; }
    public Control Control { get; private set; }
    public override string Title { get => Control.Text; set => Control.Text = value; }
    public override Size2F ClientSize => new(Control.ClientSize.Width, Control.ClientSize.Height);

    protected override void Initialize(dynamic initializers)
    {
        Control = initializers.control;
        directInput = new DirectInput();
        base.Initialize((object)initializers);
    }

    protected override void Unload()
    {
        try { base.Unload(); }
        finally { directInput?.Dispose(); }
    }

    protected override void InitGraphicDevice() => Device = new SdlRenderDevice(Control.Handle, RendererDriver, VSYNC);
    protected override void DisposeDeviceResources()
    {
        currentTarget = null;
        Device?.Dispose();
        Device = null;
    }
    protected override ITexture CreateStageTexture() => Device.CreateTexture((int)StageSize.X, (int)StageSize.Y, Format.A8R8G8B8, true);
    public override ITexture CreateEmptyTexture(int width, int height, Format format = Format.L8) => Device.CreateTexture(width, height, format);
    public override DataStream CreateDataStream(IntPtr ptr, int sizeInBytes, bool canRead, bool canWrite) => new NativeDataStream(ptr, sizeInBytes, canRead, canWrite);

    public override ITexture CreateImageTextureFromFile(string path, bool systemMemory = true)
    {
        using var stream = File.OpenRead(path);
        return CreateImageTextureFromStream(stream, systemMemory);
    }
    public override ITexture CreateImageTextureFromStream(Stream stream, bool systemMemory = true)
    {
        using var source = new Bitmap(stream);
        using var bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
        {
            graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
            graphics.DrawImageUnscaled(source, 0, 0);
        }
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
                        new ReadOnlySpan<byte>((byte*)source.Scan0 + row * source.Stride, bitmap.Width * 4)
                            .CopyTo(new Span<byte>((byte*)dest.DataPointer + row * dest.Pitch, bitmap.Width * 4));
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

    protected override IFont CreateFont(FontDescription description) => new SdlFont(this, description);
    protected override ILine CreateLine() => new SdlLine(this);
    protected override Palette CreatePalette(ITexture texture, int index, string name, int count) => new SdlPalette((SdlTexture)texture, index, name, count);
    protected override SpriteSheet CreateSpriteSheet(bool disposeTexture = false, bool precache = false) => new SdlSpriteSheet(disposeTexture, precache);
    protected override SpriteSheet CreateSpriteSheet(ITexture texture, bool disposeTexture = false, bool precache = false) => new SdlSpriteSheet(texture, disposeTexture, precache);
    protected override SpriteSheet CreateSpriteSheet(string path, bool precache = false) => new SdlSpriteSheet(path, precache);
    protected override Scene CreateScene(int id) => new SdlScene(id);

    protected override WaveStreamFactory CreateWaveStreamUtil() => new NAudioWaveStreamFactory();
    protected override SoundChannel CreateSoundChannel(float volume = 1) => new NAudioSoundChannel(volume);
    protected override IKeyboard CreateKeyboard()
    {
        var keyboard = new Keyboard(directInput);
        keyboard.Properties.BufferSize = 2048;
        keyboard.Acquire();
        return new DX9Keyboard(keyboard);
    }
    protected override IJoystick CreateJoystick()
    {
        var devices = directInput.GetDevices(SharpDX.DirectInput.DeviceType.Gamepad, DeviceEnumerationFlags.AllDevices);
        if (devices.Count == 0)
            devices = directInput.GetDevices(SharpDX.DirectInput.DeviceType.Joystick, DeviceEnumerationFlags.AllDevices);
        if (devices.Count == 0)
            return null;
        var joystick = new Joystick(directInput, devices[0].InstanceGuid);
        joystick.Properties.BufferSize = 2048;
        joystick.Acquire();
        return new DX9Joystick(joystick);
    }

    public override bool IsFocused() => Control.ContainsFocus;
    protected override Point GetCursorPosition() => new(Cursor.Position.X, Cursor.Position.Y);
    public override Point PointToClient(Point point)
    {
        var result = Control.PointToClient(new System.Drawing.Point(point.X, point.Y));
        return new Point(result.X, result.Y);
    }
    public override void ShowErrorMessage(string message) => MessageBox.Show(Control, message, "X#");
    protected override bool BeginScene() => Control.ClientSize.Width > 0 && Control.ClientSize.Height > 0;
    protected override void EndScene() { }
    protected override void Present() => Device.Present();
    protected override void PrepareRender() { }
    protected override void Clear(Color color) => Device.Clear(color);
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
        Device.SetTarget((SdlTexture)target);
        currentTarget = target;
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

    public override void RenderSprite(ITexture texture, Palette palette, FadingControl fading, Box box, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        if (repeatX <= 0 || repeatY <= 0)
            return;
        var dest = WorldBoxToScreen(box, false);
        for (int row = 0; row < repeatY; row++)
        {
            for (int col = 0; col < repeatX; col++)
                DrawQuad((SdlTexture)texture, dest.Left + col * texture.Width, dest.Top + row * texture.Height,
                    texture.Width, texture.Height, transform, palette, fading);
        }
    }

    public override void DrawTexture(Box box, ITexture texture, Palette palette = null, bool linear = false) =>
        DrawQuad((SdlTexture)texture, (float)box.Left, (float)box.Top, (float)box.Width, (float)box.Height,
            Matrix.Identity, palette, FadingControl, linear);

    internal void DrawQuad(SdlTexture texture, float x, float y, float width, float height, Matrix transform, Palette palette, FadingControl fading, bool linear = false)
    {
        var vertices = new[]
        {
            TransformVertex(x,y,0,0,transform), TransformVertex(x+width,y,1,0,transform), TransformVertex(x+width,y+height,1,1,transform),
            TransformVertex(x,y,0,0,transform), TransformVertex(x+width,y+height,1,1,transform), TransformVertex(x,y+height,0,1,transform)
        };
        Device.Draw(texture, vertices, palette, fading, linear);
    }

    private static SDL_Vertex TransformVertex(float x, float y, float u, float v, Matrix transform) =>
        SdlRenderDevice.Vertex(x * transform.M11 + y * transform.M21 + transform.M41,
            x * transform.M12 + y * transform.M22 + transform.M42, u, v, Color.White);

    public override void FillRectangle(RectangleF rect, Color color, FadingControl fading = null)
    {
        color = SdlRenderDevice.Fade(color, fading);
        Device.Draw(null,
        [
            SdlRenderDevice.Vertex(rect.Left,rect.Top,0,0,color), SdlRenderDevice.Vertex(rect.Right,rect.Top,0,0,color), SdlRenderDevice.Vertex(rect.Right,rect.Bottom,0,0,color),
            SdlRenderDevice.Vertex(rect.Left,rect.Top,0,0,color), SdlRenderDevice.Vertex(rect.Right,rect.Bottom,0,0,color), SdlRenderDevice.Vertex(rect.Left,rect.Bottom,0,0,color)
        ]);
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
    public override void DrawText(string text, IFont font, RectangleF rect, FontDrawFlags flags, Matrix transform, Color color, out RectangleF dimensions, FadingControl fading = null) =>
        ((SdlFont)font).Draw(text, rect, flags, color, transform, fading, out dimensions);
    public void LoadConfig()
    {
        Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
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

    public void SaveConfig()
    {
        Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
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
