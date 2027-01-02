using SharpDX.Direct3D9;
using SharpDX.DirectInput;
using SharpDX.DXGI;
using SharpDX.Windows;
using System.Configuration;
using System.Reflection;
using System.Windows.Forms;
using XSharp.Engine.Graphics;
using XSharp.Engine.Input;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Interop;
using static XSharp.Engine.Consts;
using Box = XSharp.Math.Fixed.Geometry.Box;
using Color = XSharp.Graphics.Color;
using Configuration = System.Configuration.Configuration;
using D3D9LockFlags = SharpDX.Direct3D9.LockFlags;
using DataStream = XSharp.Graphics.DataStream;
using Device9 = SharpDX.Direct3D9.Device;
using DeviceType = SharpDX.Direct3D9.DeviceType;
using DX9Format = SharpDX.Direct3D9.Format;
using DX9Matrix = SharpDX.Matrix;
using DXSprite = SharpDX.Direct3D9.Sprite;
using Font = SharpDX.Direct3D9.Font;
using FontDescription = XSharp.Graphics.FontDescription;
using FontDrawFlags = XSharp.Graphics.FontDrawFlags;
using Format = XSharp.Graphics.Format;
using Matrix = XSharp.Math.Geometry.Matrix;
using Point = XSharp.Math.Geometry.Point;
using PresentFlags = SharpDX.Direct3D9.PresentFlags;
using PresentParameters = SharpDX.Direct3D9.PresentParameters;
using RectangleF = XSharp.Math.Geometry.RectangleF;
using ResultCode = SharpDX.Direct3D9.ResultCode;
using Size2F = XSharp.Math.Geometry.Size2F;
using SwapEffect = SharpDX.Direct3D9.SwapEffect;
using Usage = SharpDX.Direct3D9.Usage;
using Vector2 = XSharp.Math.Geometry.Vector2;
using Vector4 = SharpDX.Vector4;

namespace XSharp.Engine;

public partial class DX9Engine : BaseEngine
{
    private SharpDX.Direct3D9.Surface snesReadback, blendReadback;
    protected override ITexture CreateBlendTarget(int width, int height)
    {
        blendReadback = SharpDX.Direct3D9.Surface.CreateOffscreenPlain(Device, width, height, DX9Format.A8R8G8B8, Pool.SystemMemory);
        return new DX9Texture(Device, width, height, 1, Usage.RenderTarget, Format.A8R8G8B8, Pool.Default);
    }
    protected override bool SupportsSnesColorComposition => true;
    protected override void PrepareSnesColorReadback(int width, int height)
    {
        snesReadback = SharpDX.Direct3D9.Surface.CreateOffscreenPlain(Device, width, height, DX9Format.A8R8G8B8, Pool.SystemMemory);
    }

    protected override void ReadSnesColorPixels(ITexture texture, int[] pixels)
    {
        using var source = ((DX9Texture) texture).GetSurfaceLevel(0);
        var readback = blendReadback != null && texture.Width == Consts.SCREEN_WIDTH && texture.Height == Consts.SCREEN_HEIGHT
            ? blendReadback : snesReadback;
        Device.GetRenderTargetData(source, readback);
        var locked = readback.LockRectangle(D3D9LockFlags.ReadOnly);
        try
        {
            for (int y = 0; y < texture.Height; y++)
                System.Runtime.InteropServices.Marshal.Copy(IntPtr.Add(locked.DataPointer, y * locked.Pitch), pixels, y * texture.Width, texture.Width);
        }
        finally { readback.UnlockRectangle(); }
    }
    protected override void DrawSnesComposedTexture(ITexture texture)
    {
        snesBrightnessShader.Function.ConstantTable.SetValue(Device, snesBrightnessHandle, 16f); // Plain copy before final stage brightness.
        // D3D9 pixel centers lie on integer coordinates. Center this copy on
        // source texels rather than sampling their edges.
        DrawTextureCore((-0.5, -0.5, StageSize.X, StageSize.Y), texture, null, false, snesBrightnessShader);
    }

    protected override bool SupportsSnesFixedWhite => true;
    protected override void DrawSnesFixedWhite(ITexture texture, byte level) =>
        DrawSnesFixedColor(texture, new Vector4(level, level, level, 0));

    protected override bool SupportsSnesForegroundAddition => true;
    protected override void DrawSnesForegroundAddition(ITexture texture, byte red, byte blue) =>
        DrawSnesFixedColor(texture, new Vector4(red, 0, blue, 0));

    protected override bool SupportsSnesFixedRed => true;
    protected override void DrawSnesFixedRed(ITexture texture, byte level) =>
        DrawSnesFixedColor(texture, new Vector4(level, 0, 0, 0));

    private void DrawSnesFixedColor(ITexture texture, Vector4 addition)
    {
        snesAdditionShader.Function.ConstantTable.SetValue(Device, snesAdditionHandle, addition);
        // The next layer can immediately reuse the same texture as a render target.
        try { DrawTextureCore((-0.5, -0.5, StageSize.X, StageSize.Y), texture, null, false, snesAdditionShader); }
        finally { Device.SetTexture(0, null); }
    }

    private XSharp.ConsoleUI.DesktopConsoleHost consoleHost;
    new public static DX9Engine Engine => (DX9Engine) BaseEngine.Engine;

    public const VertexFormat D3DFVF_TLVERTEX = VertexFormat.Position | VertexFormat.Diffuse | VertexFormat.Texture1;
    public const int VERTEX_SIZE = 5 * sizeof(float) + sizeof(int);

    private PresentParameters presentationParams;
    private DXSprite sprite;

    private EffectHandle psFadingLevelHandle;
    private EffectHandle psFadingColorHandle;
    private EffectHandle plsFadingLevelHandle;
    private EffectHandle plsFadingColorHandle;
    private PixelShader snesBrightnessShader;
    private ShaderBytecode snesBrightnessBytecode;
    private EffectHandle snesBrightnessHandle;
    private PixelShader snesAdditionShader;
    private ShaderBytecode snesAdditionBytecode;
    private EffectHandle snesAdditionHandle;

    private DirectInput directInput;

    private IRenderTarget[] renderTargets = new IRenderTarget[16];


    public Control Control
    {
        get;
        private set;
    }

    public Direct3D Direct3D
    {
        get;
        private set;
    }

    public Device9 Device
    {
        get;
        private set;
    }

    public VertexBuffer VertexBuffer
    {
        get;
        private set;
    }

    public PixelShader PixelShader
    {
        get;
        private set;
    }

    public PixelShader PaletteShader
    {
        get;
        private set;
    }

    public override string Title
    {
        get => Control.Text;
        set => Control.Text = value;
    }

    public override Size2F ClientSize
    {
        get
        {
            var size = Control.ClientSize;
            return new Size2F(size.Width, size.Height);
        }
    }

    protected override WaveStreamFactory CreateWaveStreamUtil()
    {
        return new NAudioWaveStreamFactory();
    }

    protected override ITexture CreateStageTexture()
    {
        return new DX9Texture(Device, (int) StageSize.X, (int) StageSize.Y, 1, Usage.RenderTarget, Format.A8R8G8B8, Pool.Default);
    }

    protected override void InitGraphicDevice()
    {
        presentationParams.PresentationInterval = VerticalSync ? PresentInterval.One : PresentInterval.Immediate;
        presentationParams.PresentFlags = VerticalSync ? PresentFlags.LockableBackBuffer : PresentFlags.None;
        presentationParams.BackBufferWidth = System.Math.Max(1, Control.ClientSize.Width);
        presentationParams.BackBufferHeight = System.Math.Max(1, Control.ClientSize.Height);
        // Creates the Device
        var route = ResolveGraphicsDevice("dx9");
        int adapter = route?.BackendIndex ?? 0;
        var device = new Device9(Direct3D, adapter, DeviceType.Hardware, Control.Handle, CreateFlags.HardwareVertexProcessing | CreateFlags.FpuPreserve | CreateFlags.Multithreaded, presentationParams);
        Device = device;
        ActiveGraphicsDevice = route ?? new("system", Direct3D.GetAdapterIdentifier(adapter).Description, "dx9", adapter, 0, 0);

        var function = ShaderBytecode.CompileFromFile("PixelShader.hlsl", "main", "ps_2_0");
        PixelShader = new PixelShader(device, function);

        psFadingLevelHandle = PixelShader.Function.ConstantTable.GetConstantByName(null, "fadingLevel");
        psFadingColorHandle = PixelShader.Function.ConstantTable.GetConstantByName(null, "fadingColor");

        function = ShaderBytecode.CompileFromFile("PaletteShader.hlsl", "main", "ps_2_0");
        PaletteShader = new PixelShader(device, function);

        plsFadingLevelHandle = PaletteShader.Function.ConstantTable.GetConstantByName(null, "fadingLevel");
        plsFadingColorHandle = PaletteShader.Function.ConstantTable.GetConstantByName(null, "fadingColor");

        // Compile device resources during initialization, never on the first menu frame.
        using (var source = new StreamReader(typeof(DX9Engine).Assembly.GetManifestResourceStream("XSharpDX9.SnesBrightnessShader.hlsl")!))
        {
            string code = source.ReadToEnd();
            snesBrightnessBytecode = ShaderBytecode.Compile(code, "main", "ps_2_0", ShaderFlags.None);
            snesAdditionBytecode = ShaderBytecode.Compile(code, "addFixedColor", "ps_2_0", ShaderFlags.None);
        }
        // SharpDX retains Function for its constant table; it must outlive the shader.
        snesBrightnessShader = new PixelShader(device, snesBrightnessBytecode);
        snesBrightnessHandle = snesBrightnessShader.Function.ConstantTable.GetConstantByName(null, "brightness");
        snesAdditionShader = new PixelShader(device, snesAdditionBytecode);
        snesAdditionHandle = snesAdditionShader.Function.ConstantTable.GetConstantByName(null, "fixedAddition");
        InitializeVerticalScrollShader();
        InitializeWaterShader();

        device.VertexShader = null;
        device.PixelShader = PixelShader;
        device.VertexFormat = D3DFVF_TLVERTEX;

        VertexBuffer = new VertexBuffer(device, VERTEX_SIZE * 6, Usage.WriteOnly, D3DFVF_TLVERTEX, Pool.Managed);

        device.SetRenderState(RenderState.ZEnable, false);
        device.SetRenderState(RenderState.Lighting, false);
        device.SetRenderState(RenderState.AlphaBlendEnable, true);
        device.SetRenderState(RenderState.SourceBlend, Blend.SourceAlpha);
        device.SetRenderState(RenderState.DestinationBlend, Blend.InverseSourceAlpha);
        device.SetTextureStageState(0, TextureStage.AlphaOperation, TextureOperation.SelectArg1);
        device.SetTextureStageState(0, TextureStage.ColorArg1, TextureArgument.Texture);
        device.SetTextureStageState(1, TextureStage.ColorOperation, TextureOperation.Disable);
        device.SetTextureStageState(1, TextureStage.AlphaOperation, TextureOperation.Disable);
        device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        sprite = new DXSprite(device);

        SetupQuad(VertexBuffer, (float) StageSize.X, (float) StageSize.Y);
    }

    protected override IKeyboard CreateKeyboard()
    {
        var result = new Keyboard(directInput);
        result.Properties.BufferSize = 2048;
        result.Acquire();
        return new DX9Keyboard(result);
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

    protected override void Initialize(dynamic initializers)
    {
        Control = initializers.control;


        presentationParams = new PresentParameters
        {
            Windowed = !FULL_SCREEN,
            SwapEffect = SwapEffect.Discard,
            PresentationInterval = VerticalSync ? PresentInterval.One : PresentInterval.Immediate,
            FullScreenRefreshRateInHz = FULL_SCREEN ? TICKRATE : 0,
            AutoDepthStencilFormat = DX9Format.D16,
            EnableAutoDepthStencil = true,
            BackBufferCount = DOUBLE_BUFFERED ? 2 : 1,
            BackBufferFormat = DX9Format.X8R8G8B8,
            BackBufferHeight = Control.ClientSize.Height,
            BackBufferWidth = Control.ClientSize.Width,
            PresentFlags = VerticalSync ? PresentFlags.LockableBackBuffer : PresentFlags.None
        };

        Direct3D = new Direct3D();

        directInput = new DirectInput();

        base.Initialize((object) initializers);
        consoleHost = new XSharp.ConsoleUI.DesktopConsoleHost(Control, this);
    }

    protected override void Unload()
    {
        consoleHost?.Dispose();
        consoleHost = null;
        DisposeResource(Direct3D);

        try
        {
            base.Unload();
        }
        finally { directInput?.Dispose(); }
    }

    protected override void DisposeDeviceResources()
    {
        DisposeResource(snesReadback);
        snesReadback = null;
        DisposeResource(blendReadback);
        blendReadback = null;
        for (int i = 0; i < renderTargets.Length; i++)
        {
            var target = renderTargets[i];
            DisposeResource(target);
            renderTargets[i] = null;
        }

        DisposeResource(PixelShader);
        DisposeResource(PaletteShader);
        DisposeResource(snesBrightnessShader);
        DisposeResource(snesBrightnessBytecode);
        DisposeResource(snesAdditionShader);
        DisposeResource(snesAdditionBytecode);
        DisposeResource(waterState);
        DisposeResource(waterShader);
        DisposeResource(waterBytecode);
        DisposeVerticalScrollResources();
        DisposeResource(sprite);
        DisposeResource(VertexBuffer);
        DisposeResource(Device);

        Device = null;
    }

    public override DataStream CreateDataStream(IntPtr ptr, int sizeInBytes, bool canRead, bool canWrite)
    {
        return new DX9DataStream(ptr, sizeInBytes, canRead, canWrite);
    }

    // UpdateSurface requires the source surface in system memory.
    public override ITexture CreateAtlasSource(int width, int height)
        => CreateEmptyTexture(width, height, Usage.None, Format.A8R8G8B8, Pool.SystemMemory);

    public override ITexture CreateEmptyTexture(int width, int height, Format format = Format.L8)
    {
        return CreateEmptyTexture(width, height, Usage.None, format, Pool.Managed);
    }

    public DX9Texture CreateEmptyTexture(int width, int height, Usage usage, Format format, Pool pool)
    {
        return new DX9Texture(Device, width, height, 1, usage, format, pool);
    }

    public override ITexture CreateImageTextureFromFile(string filePath, bool systemMemory = true)
    {
        return CreateImageTextureFromFile(filePath, Usage.None, systemMemory ? Pool.SystemMemory : Pool.Default);
    }

    public DX9Texture CreateImageTextureFromFile(string filePath, Usage usage, Pool pool)
    {
        RequireAssetPrecache(filePath);
        using var stream = File.OpenRead(filePath);
        return CreateImageTextureFromStream(stream, usage, pool);
    }

    public DX9Texture CreateImageTextureFromEmbeddedResource(string path, Usage usage = Usage.None, Pool pool = Pool.SystemMemory)
    {
        return CreateImageTextureFromEmbeddedResource(Assembly.GetExecutingAssembly(), path, usage, pool);
    }

    public DX9Texture CreateImageTextureFromEmbeddedResource(Assembly assembly, string path, Usage usage = Usage.None, Pool pool = Pool.SystemMemory)
    {
        RequireAssetPrecache(path);
        string assemblyName = assembly.GetName().Name;
        using var stream = assembly.GetManifestResourceStream($"{assemblyName}.Assets.{path}");
        var texture = CreateImageTextureFromStream(stream, usage, pool);
        return texture;
    }

    public override ITexture CreateImageTextureFromStream(Stream stream, bool systemMemory = true)
    {
        return CreateImageTextureFromStream(stream, Usage.None, systemMemory ? Pool.SystemMemory : Pool.Default);
    }

    public DX9Texture CreateImageTextureFromStream(Stream stream, Usage usage, Pool pool)
    {
        RequireAssetPrecache("image stream");
        // D3DX's default overload rounds dimensions up to powers of two and
        // filters the image. Both the changed coordinates and interpolated colors
        // corrupt sprite crops whose pixels must match an indexed palette exactly.
        var image = ImageInformation.FromStream(stream);
        var result = Texture.FromStream(Device, stream, image.Width, image.Height, 1,
            usage, DX9Format.A8R8G8B8, pool, SharpDX.Direct3D9.Filter.None,
            SharpDX.Direct3D9.Filter.None, 0);
        return new DX9Texture(result);
    }

    protected override IFont CreateFont(FontDescription description)
    {
        return new DX9Font(sprite, new Font(Device, description.ToDX9FontDescription()));
    }

    protected override ILine CreateLine()
    {
        return new DX9Line(new Line(Device));
    }

    public override void RenderSprite(ITexture texture, Palette palette, FadingControl fadingControl, Box box, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        RenderSpriteCore(texture, palette, fadingControl, box, transform, repeatX, repeatY, null);
    }

    public override bool TryRenderRegion(ITexture texture, Palette palette, FadingControl fading, Box source, XSharp.Math.Fixed.Geometry.Vector position, Matrix transform)
    {
        var box = new Box(position.X, position.Y, source.Width, source.Height);
        RenderSpriteCore(texture, palette, fading, box, transform, 1, 1, source);
        return true;
    }

    private void RenderSpriteCore(ITexture texture, Palette palette, FadingControl fadingControl, Box box, Matrix transform, int repeatX, int repeatY, Box? source)
    {
        RectangleF rDest = WorldBoxToScreen(box, false);

        sprite.Begin(SpriteFlags.AlphaBlend);
        if (DrawingAdditiveScenery)
            Device.SetRenderState(RenderState.DestinationBlend, Blend.One);

        Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Point);
        Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Point);
        Device.SetSamplerState(0, SamplerState.MipFilter, TextureFilter.None);

        PixelShader shader;
        EffectHandle fadingLevelHandle;
        EffectHandle fadingColorHandle;

        if (palette != null)
        {
            fadingLevelHandle = plsFadingLevelHandle;
            fadingColorHandle = plsFadingColorHandle;
            shader = PaletteShader;
            Device.SetTexture(1, (DX9Texture) palette.Texture);
        }
        else
        {
            fadingLevelHandle = psFadingLevelHandle;
            fadingColorHandle = psFadingColorHandle;
            shader = PixelShader;
        }

        Device.PixelShader = shader;
        Device.VertexShader = null;

        if (fadingControl != null)
        {
            shader.Function.ConstantTable.SetValue(Device, fadingLevelHandle, fadingControl.RenderLevel);
            shader.Function.ConstantTable.SetValue(Device, fadingColorHandle, fadingControl.FadingColor.ToVector4());
        }
        else
        {
            shader.Function.ConstantTable.SetValue(Device, fadingLevelHandle, Vector4.Zero);
        }

        var matTranslation = DX9Matrix.Translation(rDest.Left, rDest.Top, 0);
        DX9Matrix matTransform = matTranslation * transform.ToDX9Matrix();
        // D3DXSprite builds its own projection from the current viewport.
        // Unlike tile geometry it needs an explicit stage-to-target scale.
        if (DrawingLogicalActors)
            matTransform *= DX9Matrix.Scaling(Consts.SCREEN_WIDTH / (float)StageSize.X, Consts.SCREEN_HEIGHT / (float)StageSize.Y, 1);
        sprite.Transform = matTransform;

        if (repeatX > 1 || repeatY > 1)
        {
            Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Wrap);
            Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Wrap);

            sprite.Draw((DX9Texture) texture, Color.FromRgba(0xffffffff).ToDX9Color(), (box.Scale(box.Origin, repeatX, repeatY) - box.Origin).ToRectangleF().ToDX9RectangleF());
        }
        else
        {
            Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
            Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

            if (source.HasValue)
                sprite.Draw((DX9Texture) texture, Color.FromRgba(0xffffffff).ToDX9Color(), source.Value.ToRectangleF().ToDX9RectangleF());
            else
                sprite.Draw((DX9Texture) texture, Color.FromRgba(0xffffffff).ToDX9Color());
        }

        sprite.End();
    }

    public override void WriteVertex(DataStream vbData, float x, float y, float u, float v)
    {
        vbData.Write(x);
        vbData.Write(y);
        vbData.Write(0f);
        vbData.Write(0xffffffff);
        vbData.Write(u);
        vbData.Write(v);
    }

    public void SetupQuad(VertexBuffer vb, float width, float height)
    {
        DX9DataStream vbData = vb.Lock(0, 0, D3D9LockFlags.None);
        WriteSquare(vbData, (0, 0), (0, 0), (1, 1), (width, height));
        vb.Unlock();
    }

    public void SetupQuad(VertexBuffer vb)
    {
        DX9DataStream vbData = vb.Lock(0, 4 * VERTEX_SIZE, D3D9LockFlags.None);

        WriteVertex(vbData, 0, 0, 0, 0);
        WriteVertex(vbData, 1, 0, 1, 0);
        WriteVertex(vbData, 1, -1, 1, 1);
        WriteVertex(vbData, 0, -1, 0, 1);

        vb.Unlock();
    }

    public void RenderVertexBuffer(VertexBuffer vb, int vertexSize, int primitiveCount, ITexture texture, Palette palette, FadingControl fadingControl, Box box)
    {
        Device.SetStreamSource(0, vb, 0, vertexSize);

        RectangleF rDest = WorldBoxToScreen(box, false);

        var drawScale = GetDrawScale();
        float x = rDest.Left * (float) drawScale.X - (float) StageSize.X * 0.5f;
        float y = -rDest.Top * (float) drawScale.Y + (float) StageSize.Y * 0.5f;

        var matScaling = DX9Matrix.Scaling((float) drawScale.X, (float) drawScale.Y, 1);
        var matTranslation = DX9Matrix.Translation(x, y, 0);
        DX9Matrix matTransform = matScaling * matTranslation;

        Device.SetTransform(TransformState.World, matTransform);
        Device.SetTransform(TransformState.View, DX9Matrix.Identity);
        Device.SetTransform(TransformState.Texture0, DX9Matrix.Identity);
        Device.SetTransform(TransformState.Texture1, DX9Matrix.Identity);
        Device.SetTexture(0, (DX9Texture) texture);

        PixelShader shader;
        EffectHandle fadingLevelHandle;
        EffectHandle fadingColorHandle;

        if (palette != null)
        {
            fadingLevelHandle = plsFadingLevelHandle;
            fadingColorHandle = plsFadingColorHandle;
            shader = PaletteShader;
            Device.SetTexture(1, (DX9Texture) palette.Texture);
        }
        else
        {
            fadingLevelHandle = psFadingLevelHandle;
            fadingColorHandle = psFadingColorHandle;
            shader = PixelShader;
        }

        Device.PixelShader = shader;
        Device.VertexShader = null;

        if (fadingControl != null)
        {
            shader.Function.ConstantTable.SetValue(Device, fadingLevelHandle, fadingControl.RenderLevel);
            shader.Function.ConstantTable.SetValue(Device, fadingColorHandle, fadingControl.FadingColor.ToVector4());
        }
        else
        {
            shader.Function.ConstantTable.SetValue(Device, fadingLevelHandle, Vector4.Zero);
        }

        Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Point);
        Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Point);

        Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        Device.DrawPrimitives(PrimitiveType.TriangleList, 0, primitiveCount);
    }

    protected override SpriteSheet CreateSpriteSheet(bool disposeTexture = false, bool precache = false)
    {
        return new DX9SpriteSheet(disposeTexture, precache);
    }

    protected override SpriteSheet CreateSpriteSheet(ITexture texture, bool disposeTexture = false, bool precache = false)
    {
        return new DX9SpriteSheet(texture, disposeTexture, precache);
    }

    protected override SpriteSheet CreateSpriteSheet(string imageFileName, bool precache = false)
    {
        return new DX9SpriteSheet(imageFileName, precache);
    }

    protected override Palette CreatePalette(ITexture texture, int index, string name, int count)
    {
        return new DX9Palette((DX9Texture) texture, index, name, count);
    }

    protected override Scene CreateScene(int id)
    {
        return new DX9Scene(id);
    }

    public override string GraphicsDriver => "dx9";
    protected override bool TryRestartGraphicsDevice(string driver)
    {
        if (driver != "dx9") return false;
        try { ResetDevice(); }
        catch { RollBackGraphicsDevicePreference(); ResetDevice(); throw; }
        return true;
    }
    public override bool? ActiveVerticalSync => Device == null ? null : presentationParams.PresentationInterval == PresentInterval.One;
    protected override void PrepareFrame()
    {
        var requested = VerticalSync ? PresentInterval.One : PresentInterval.Immediate;
        if (Device != null && presentationParams.PresentationInterval != requested)
            ResetDevice();
    }
    protected override bool BeginScene()
    {
        if (Device == null)
            return false;
        if (Control.ClientSize.Width > 0 && Control.ClientSize.Height > 0 &&
            (presentationParams.BackBufferWidth != Control.ClientSize.Width || presentationParams.BackBufferHeight != Control.ClientSize.Height))
        {
            UpdateScale();
            ResetDevice(); // Rebuild render targets and menu canvases inside the precache scope.
            return false;
        }

        var hr = Device.TestCooperativeLevel();
        if (hr.Success)
        {
            Device.Clear(ClearFlags.Target | ClearFlags.ZBuffer, BackgroundColor.ToDX9Color(), 1.0f, 0);
            Device.BeginScene();
            return true;
        }

        if (hr == ResultCode.DeviceLost)
            return false;

        if (hr == ResultCode.DeviceNotReset)
        {
            ResetDevice();
            return false;
        }

        Running = false;
        throw new Exception($"Exiting process due device error: {hr} ({hr.Code})");
    }

    protected override void EndScene()
    {
        Device.EndScene();
    }

    protected override void Present()
    {
        Device.Present();
    }

    public override bool IsFocused()
    {
        return Control.Focused;
    }

    protected override Point GetCursorPosition()
    {
        return Cursor.Position.ToPoint();
    }

    public override Point PointToClient(Point point)
    {
        return Control.PointToClient(point.ToSDPoint()).ToPoint();
    }

    protected override IRenderTarget GetRenderTarget(int level)
    {
        var result = renderTargets[level];
        if (result != null)
            return result;

        var surface = Device.GetRenderTarget(level);
        if (surface == null)
            return null;

        // GetRenderTarget returns an owned COM reference. Keep that single
        // reference and release it with the device; a borrowed wrapper here
        // leaves the old swap chain attached to the HWND during driver changes.
        result = new DX9RenderTarget(surface);
        renderTargets[level] = result;
        return result;
    }

    protected override void SetRenderTarget(int level, IRenderTarget target)
    {
        Device.SetRenderTarget(0, (DX9RenderTarget) target);
        renderTargets[level] = target;
    }

    protected override void Clear(Color color)
    {
        Device.Clear(ClearFlags.Target | ClearFlags.ZBuffer, color.ToDX9Color(), 1.0f, 0);
    }

    protected override void PrepareRender()
    {
        var orthoLH = DX9Matrix.OrthoLH((float) StageSize.X, (float) StageSize.Y, 0.0f, 1.0f);
        Device.SetTransform(TransformState.Projection, orthoLH);
        Device.SetTransform(TransformState.World, DX9Matrix.Identity);
        Device.SetTransform(TransformState.View, DX9Matrix.Identity);
    }

    protected override void DoRenderLoop(Action action)
    {
        // SDL can hide its wrapped HWND while disposing the old renderer. A new
        // DX9 host also starts hidden; the loop constructor does not show it.
        if (Control is Form form) form.Show();
        using var loop = new RenderLoop(Control);
        while (Running && loop.NextFrame()) action();
    }

    public override void DrawLine(Vector2 from, Vector2 to, float width, Color color, FadingControl fadingControl = null)
    {
        //from *= 4;
        //to *= 4;

        line.Width = width;

        line.Begin();

        Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Linear);
        Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Linear);

        Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        if (fadingControl != null)
        {
            Device.PixelShader = PixelShader;
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingLevelHandle, fadingControl.RenderLevel);
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingColorHandle, fadingControl.FadingColor.ToVector4());
        }
        else
        {
            Device.PixelShader = null;
        }

        line.Draw(from, to, color);
        line.End();
    }

    public override void DrawRectangle(RectangleF rect, float borderWith, Color color, FadingControl fadingControl = null)
    {
        var scale = GetCameraScale();
        float scaleX = (float) scale.X;
        float scaleY = (float) scale.Y;

        rect = new RectangleF(rect.X, rect.Y + 1, rect.Width, rect.Height);

        line.Width = borderWith;

        line.Begin();

        var matScaling = DX9Matrix.Scaling(1, 1, 1);
        var matTranslation = DX9Matrix.Translation(0, 0, 0);
        DX9Matrix matTransform = matScaling * matTranslation;

        Device.SetTransform(TransformState.World, matTransform);
        Device.SetTransform(TransformState.View, DX9Matrix.Identity);

        Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Linear);
        Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Linear);

        Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        if (fadingControl != null)
        {
            Device.PixelShader = PixelShader;
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingLevelHandle, fadingControl.RenderLevel);
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingColorHandle, fadingControl.FadingColor.ToVector4());
        }
        else
        {
            Device.PixelShader = null;
        }

        line.Draw(
            [
                rect.TopLeft,
                rect.TopRight,
                rect.BottomRight,
                rect.BottomLeft,
                rect.TopLeft
            ],
            color);
        line.End();
    }

    public override void FillRectangle(RectangleF rect, Color color, FadingControl fadingControl = null)
    {
        float x = rect.Left;
        float y = rect.Top;

        var matScaling = DX9Matrix.Scaling(rect.Width, rect.Height, 1);
        var matTranslation = DX9Matrix.Translation(x, y, 0);
        DX9Matrix matTransform = matScaling * matTranslation;

        sprite.Begin(SpriteFlags.AlphaBlend);
        if (DrawingAdditiveScenery)
            Device.SetRenderState(RenderState.DestinationBlend, Blend.One);

        Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Linear);
        Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Linear);

        Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        // The texture shader discards the sprite tint on the white pixel.
        // Apply the fade to the solid color and keep fixed-function modulation.
        color = FadingControl.Apply(color, fadingControl);
        Device.PixelShader = null;
        Device.VertexShader = null;

        sprite.Transform = matTransform;

        sprite.Draw((DX9Texture) (color == Color.Black ? blackPixelTexture : whitePixelTexture), color.ToDX9Color());
        sprite.End();
    }

    public override void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, Matrix transform, Color color, out RectangleF fontDimension, FadingControl fadingControl = null)
    {
        sprite.Begin();

        Device.VertexShader = null;
        Device.PixelShader = null;

        Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Linear);
        Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Linear);

        Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        if (fadingControl != null)
        {
            Device.PixelShader = PixelShader;
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingLevelHandle, fadingControl.RenderLevel);
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingColorHandle, fadingControl.FadingColor.ToVector4());
        }
        else
        {
            Device.PixelShader = null;
        }

        Device.VertexShader = null;

        sprite.Transform = transform.ToDX9Matrix();

        fontDimension = font.MeasureText(text, drawRect, drawFlags);
        font.DrawText(text, fontDimension, drawFlags, color);
        sprite.End();
    }

    public override void DrawTexture(Box destBox, ITexture texture, Palette palette = null, bool linear = false)
    {
        DrawTextureCore(destBox, texture, palette, linear);
    }

    protected override bool TryDrawTextureWithSnesBrightness(ITexture texture, int brightness)
    {
        if ((uint) brightness > 15)
            throw new ArgumentOutOfRangeException(nameof(brightness));
        snesBrightnessShader.Function.ConstantTable.SetValue(Device, snesBrightnessHandle, (float) brightness);
        DrawTextureCore((0, 0, StageSize.X, StageSize.Y), texture, null, brightness == 15 && LinearStageFilter, snesBrightnessShader);
        return true;
    }

    private void DrawTextureCore(Box destBox, ITexture texture, Palette palette, bool linear, PixelShader overrideShader = null)
    {
        Device.PixelShader = PixelShader;
        Device.VertexShader = null;

        // Pixel-shader registers are shared across shader objects. Writing the
        // legacy fade constants here would overwrite the SNES brightness register.
        if (overrideShader == null)
        {
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingLevelHandle, FadingControl.RenderLevel);
            PixelShader.Function.ConstantTable.SetValue(Device, psFadingColorHandle, FadingControl.FadingColor.ToVector4());
        }

        // The prepared quad covers StageSize. Scale it to the requested rectangle
        // and anchor it in the stage viewport; smaller HUD images must not draw a
        // full-screen quad or ignore their destination origin.
        var matScaling = DX9Matrix.Scaling((float) (destBox.Width / StageSize.X), (float) (destBox.Height / StageSize.Y), 1);
        var matTranslation = DX9Matrix.Translation((float) (destBox.Left - StageSize.X / 2), (float) (StageSize.Y / 2 - destBox.Top), 1);
        DX9Matrix matTransform = matScaling * matTranslation;

        Device.SetTransform(TransformState.World, matTransform);
        Device.SetTransform(TransformState.View, DX9Matrix.Identity);
        Device.SetTransform(TransformState.Texture0, DX9Matrix.Identity);
        Device.SetTransform(TransformState.Texture1, DX9Matrix.Identity);

        PixelShader shader;

        if (palette != null)
        {
            shader = PaletteShader;
            Device.SetTexture(1, (DX9Texture) palette.Texture);
        }
        else
        {
            shader = PixelShader;
        }

        Device.PixelShader = overrideShader ?? shader;
        Device.VertexShader = null;

        Device.SetSamplerState(0, SamplerState.MagFilter, linear ? TextureFilter.Linear : TextureFilter.Point);
        Device.SetSamplerState(0, SamplerState.MinFilter, linear ? TextureFilter.Linear : TextureFilter.Point);
        Device.SetSamplerState(0, SamplerState.MipFilter, TextureFilter.None);

        Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
        Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);

        Device.SetStreamSource(0, VertexBuffer, 0, VERTEX_SIZE);
        Device.SetTexture(0, (DX9Texture) texture);
        Device.DrawPrimitives(PrimitiveType.TriangleList, 0, 2);
    }

    public override void ShowErrorMessage(string message)
    {
        MessageBox.Show(message);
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

    protected override SoundChannel CreateSoundChannel(float volume = 1)
    {
        return new NAudioSoundChannel(volume) { Muted = MuteAudioOutputOnStartup };
    }
}
