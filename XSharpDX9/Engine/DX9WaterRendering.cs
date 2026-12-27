using SharpDX.Direct3D9;
using SharpDX.Mathematics.Interop;
using System.Runtime.InteropServices;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using Color = XSharp.Graphics.Color;
using Rectangle = System.Drawing.Rectangle;

namespace XSharp.Engine;

public partial class DX9Engine
{
    private PixelShader waterShader;
    private ShaderBytecode waterBytecode;
    private EffectHandle waterFirst, waterSecond, waterThird;
    private StateBlock waterState;
    private readonly WaterVertex[] waterVertices = new WaterVertex[256 * 6];

    // The stage and its scratch texture have identical dimensions. XYZRHW
    // bypasses the world transform. D3D9 samples at integer screen positions,
    // so only the destination edges need a half-pixel shift.
    [StructLayout(LayoutKind.Sequential)]
    private readonly struct WaterVertex(int x, int y, float du, float dv)
    {
        public readonly float X = x - 0.5f, Y = y - 0.5f, Z = 0, Rhw = 1;
        public readonly float U = x * du, V = y * dv;
    }

    private void InitializeWaterShader()
    {
        using var reader = new StreamReader(typeof(DX9Engine).Assembly.GetManifestResourceStream("XSharpDX9.SnesWaterShader.hlsl")!);
        waterBytecode = ShaderBytecode.Compile(reader.ReadToEnd(), "main", "ps_2_0", ShaderFlags.None);
        waterShader = new PixelShader(Device, waterBytecode);
        var constants = waterShader.Function.ConstantTable;
        waterFirst = constants.GetConstantByName(null, "first");
        waterSecond = constants.GetConstantByName(null, "second");
        waterThird = constants.GetConstantByName(null, "third");
        waterState = new StateBlock(Device, StateBlockType.All);
    }

    protected override void DrawWaterRegion(ITexture texture, Rectangle region, SnesWaterColor? water)
        => DrawWaterBatch(texture, [region], water);

    protected override void DrawWaterRegions(ITexture texture, ReadOnlySpan<Rectangle> regions, SnesWaterColor? water)
        => DrawWaterBatch(texture, regions, water);

    private void DrawWaterBatch(ITexture texture, ReadOnlySpan<Rectangle> regions, SnesWaterColor? water)
    {
        static RawVector4 Slot(Color color, int count) =>
            new(color.R >> 3, color.G >> 3, color.B >> 3, count);

        if (regions.IsEmpty) return;
        float du = 1f / texture.Width, dv = 1f / texture.Height;
        // DrawPrimitiveUP clears stream 0. Preserve it along with the FVF,
        // texture, shaders, constants and render states for subsequent draws.
        waterState.Capture();
        try
        {
            Device.SetRenderState(RenderState.AlphaBlendEnable, false);
            Device.SetRenderState(RenderState.ScissorTestEnable, false);
            Device.VertexShader = null;
            Device.VertexFormat = VertexFormat.PositionRhw | VertexFormat.Texture1;
            Device.SetTexture(0, (DX9Texture)texture);
            Device.SetSamplerState(0, SamplerState.MagFilter, TextureFilter.Point);
            Device.SetSamplerState(0, SamplerState.MinFilter, TextureFilter.Point);
            Device.SetSamplerState(0, SamplerState.MipFilter, TextureFilter.None);
            Device.SetSamplerState(0, SamplerState.AddressU, TextureAddress.Clamp);
            Device.SetSamplerState(0, SamplerState.AddressV, TextureAddress.Clamp);
            if (water is { } tone)
            {
                Device.PixelShader = waterShader;
                var constants = waterShader.Function.ConstantTable;
                constants.SetValue(Device, waterFirst, Slot(tone.First, tone.FirstCount));
                constants.SetValue(Device, waterSecond, Slot(tone.Second, tone.SecondCount));
                constants.SetValue(Device, waterThird, Slot(tone.Third, tone.ThirdCount));
            }
            else
            {
                Device.PixelShader = snesBrightnessShader;
                snesBrightnessShader.Function.ConstantTable.SetValue(Device, snesBrightnessHandle, 15f);
            }

            int count = 0;
            var vertices = waterVertices;
            foreach (var rect in regions)
            {
                if (rect.Width <= 0 || rect.Height <= 0) continue;
                vertices[count] = vertices[count + 3] = new(rect.Left, rect.Top, du, dv);
                vertices[count + 1] = new(rect.Right, rect.Top, du, dv);
                vertices[count + 2] = vertices[count + 4] = new(rect.Right, rect.Bottom, du, dv);
                vertices[count + 5] = new(rect.Left, rect.Bottom, du, dv);
                count += 6;
                if (count == vertices.Length)
                {
                    Device.DrawUserPrimitives(PrimitiveType.TriangleList, count / 3, vertices);
                    count = 0;
                }
            }
            if (count > 0)
                Device.DrawUserPrimitives(PrimitiveType.TriangleList, count / 3, vertices);
        }
        finally { waterState.Apply(); }
    }
}
