sampler2D image;
float brightness;

// Same integer operations as SnesMasterBrightness.Apply: truncate to five bits,
// round the brightness result, then replicate the high bits into eight-bit RGB.
float4 main(float2 coord : TEXCOORD) : COLOR
{
    float4 color = tex2D(image, coord);
    // Intermediate surfaces use a plain copy. Only the final draw expands RGB.
    if (brightness > 15.0) return color;
    float3 five = floor(floor(color.rgb * 255.0 + 0.5) / 8.0);
    // ps_2_0 can approximate /15 just below an integer. The bias is smaller
    // than the minimum legitimate fractional step (1/15), preserving integer division.
    float3 dimmed = floor((five * brightness + 7.0) / 15.0 + 0.0001);
    color.rgb = (dimmed * 8.0 + floor(dimmed / 4.0)) / 255.0;
    return color;
}

float4 fixedAddition;

// Same five-bit addition as SnesWindowColorFrame. The input is a render
// target, so unpremultiply before the ordinary source-alpha draw. Combining
// the two integer divisions is exact for these nonnegative values.
float4 addFixedColor(float2 coord : TEXCOORD) : COLOR
{
    float4 color = tex2D(image, coord);
    float4 bytes = floor(color * 255.0 + 0.5);
    float3 numerator = bytes.rgb * 255.0 + floor(bytes.a * 0.5);
    // The smallest nonzero step is 1 / (255 * 8).
    float3 five = floor(numerator / (8.0 * max(1.0, bytes.a)) + 0.0001);
    float3 sum = min(31.0, five + fixedAddition.rgb);
    float3 rgb = (sum * 8.0 + floor(sum / 4.0)) / 255.0;
    return bytes.a > 0.0 ? float4(rgb, color.a) : color;
}
