uniform sampler2D image;
uniform float4 fadingLevel;
uniform float4 fadingColor;

float4 main(in float2 coord : TEXCOORD) : COLOR
{
	float4 color = tex2D(image, coord);
	// RenderLevel uses negative alpha for a per-channel minimum.
	// max leaves the source alpha unchanged in that mode.
	return fadingLevel.a < 0.0 ? max(color, fadingLevel) : lerp(color, fadingColor, fadingLevel);
}