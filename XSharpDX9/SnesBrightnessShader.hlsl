sampler2D image;
float brightness;

// Same integer operations as SnesMasterBrightness.Apply: truncate to five bits,
// round the brightness result, then replicate the high bits into eight-bit RGB.
float4 main(float2 coord : TEXCOORD) : COLOR
{
    float4 color = tex2D(image, coord);
    if (brightness >= 15.0) return color;
    float3 five = floor(floor(color.rgb * 255.0 + 0.5) / 8.0);
    // ps_2_0 can approximate /15 just below an integer. The bias is smaller
    // than the minimum legitimate fractional step (1/15), preserving integer division.
    float3 dimmed = floor((five * brightness + 7.0) / 15.0 + 0.0001);
    color.rgb = (dimmed * 8.0 + floor(dimmed / 4.0)) / 255.0;
    return color;
}
