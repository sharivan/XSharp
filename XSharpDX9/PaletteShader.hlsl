uniform sampler2D image;
uniform sampler1D palette;
uniform float4 fadingLevel;
uniform float4 fadingColor;

float4 main(in float2 coord : TEXCOORD) : COLOR
{
	float4 color = tex1D(palette, tex2D(image, coord).r * (255. / 256) + (0.5 / 256));
	// RenderLevel tags channel subtraction and minimum without changing opacity.
	if (fadingLevel.a < -1.5)
		return float4(max(0.0, color.rgb - fadingLevel.rgb), color.a);
	return fadingLevel.a < 0.0 ? max(color, fadingLevel) : lerp(color, fadingColor, fadingLevel);
}