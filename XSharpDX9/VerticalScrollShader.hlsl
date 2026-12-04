sampler2D image : register(s0);
sampler2D displacement : register(s1);
float inverseViewHeight;
float4 sampleCenterOffset;

float4 main(float2 coord : TEXCOORD) : COLOR
{
    // An RG8 pair carries a biased signed 16-bit logical-pixel displacement.
    // Point sampling preserves the original integer HDMA scanlines.
    coord += sampleCenterOffset.xy;
    float4 row = tex2D(displacement, float2(0.5, coord.y));
    float offset = floor(row.r * 255.0 + 0.5) + floor(row.g * 255.0 + 0.5) * 256.0 - 32768.0;
    return tex2D(image, coord + float2(0.0, offset * inverseViewHeight));
}
