// XSharp SDL extension: exact byte lookup, with no render-target readback.
Texture2D scene : register(t0);
Texture2D lookup : register(t1);
SamplerState sampleState : register(s0);

float4 main(float4 position : SV_POSITION, float2 uv : TEXCOORD0, float4 tint : COLOR0) : SV_TARGET
{
    float4 color = scene.Sample(sampleState, uv);
    float4 index = (floor(color * 255.0 + 0.5) + 0.5) / 256.0;
    return float4(lookup.Sample(sampleState, float2(index.r, 0.5)).r,
                  lookup.Sample(sampleState, float2(index.g, 0.5)).g,
                  lookup.Sample(sampleState, float2(index.b, 0.5)).b,
                  lookup.Sample(sampleState, float2(index.a, 0.5)).a) * tint;
}
