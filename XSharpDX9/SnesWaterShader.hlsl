sampler2D image;
float4 first;
float4 second;
float4 third;

// xyz are five-bit components. w counts occurrences in a 32-pixel period.
float3 contribution(float3 world, float4 slot)
{
    float3 mixed = floor((world + slot.xyz) * 0.5);
    return (mixed * 8.0 + floor(mixed * 0.25)) * slot.w;
}

float4 main(float2 coord : TEXCOORD) : COLOR
{
    float4 color = tex2D(image, coord);
    float3 five = floor(floor(color.rgb * 255.0 + 0.5) * 0.125);
    float3 sum = contribution(five, first) + contribution(five, second) + contribution(five, third);
    color.rgb = floor((sum + 16.0) / 32.0) / 255.0;
    return color;
}
