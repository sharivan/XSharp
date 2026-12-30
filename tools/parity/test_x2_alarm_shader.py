"""B63. Offscreen color arithmetic control, isolated from the engine and any game assets."""

import os
import unittest

from native_x2_alarm_pass import alpha_pixels, opaque_pixels


VERTEX = """#version 330 core
void main() {
    vec2 corner = vec2((gl_VertexID << 1) & 2, gl_VertexID & 2);
    gl_Position = vec4(corner * 2.0 - 1.0, 0.0, 1.0);
}
"""

# The two swizzles keep the input and result bytes comparable to .NET BGRA.
# Only the lab reads the framebuffer. No engine shader or renderer is installed.
FRAGMENT = """#version 330 core
uniform sampler2D image;
uniform int layer;     // 0 BG1, 1 BG2, 2 OBJ, 3 backdrop
uniform int palette;
uniform int red;
out vec4 result;

void main() {
    vec4 sampleBytes = floor(texelFetch(image, ivec2(gl_FragCoord.xy), 0).bgra * 255.0 + 0.5);
    bool upperObj = layer == 2 && palette >= 4 && palette <= 7;
    if (sampleBytes.a > 0.0 && (layer == 0 || layer == 1 || upperObj)) {
        float a = sampleBytes.a;
        vec3 c = min(vec3(255.0), floor((sampleBytes.rgb * 255.0 + floor(a * 0.5)) / a));
        vec3 five = min(vec3(31.0), floor(c / 8.0) + vec3(float(red), 0.0, 0.0));
        sampleBytes.rgb = five * 8.0 + floor(five / 4.0);
    }
    result = sampleBytes.bgra / 255.0;
}
"""


def check_surface(ctx, vao, program, original, references, cases):
    """Read back test results only. All input values are generated arithmetic patterns."""
    import moderngl

    size = (256, len(original)//1024)
    tex = ctx.texture(size, 4, data=original, dtype="f1", alignment=1)
    target = ctx.texture(size, 4, dtype="f1")
    fb = ctx.framebuffer([target])
    try:
        tex.filter = (moderngl.NEAREST, moderngl.NEAREST)
        tex.use(location=0)
        program["image"].value = 0
        ctx.disable(moderngl.BLEND)
        fb.use()
        ctx.viewport = (0, 0, *size)
        total = 0
        for red, reference in references:
            program["red"].value = red
            for layer, palette, eligible in cases:
                program["layer"].value = layer
                program["palette"].value = palette
                fb.clear(1, 0, 1, 0)
                vao.render(mode=moderngl.TRIANGLES, vertices=3)
                got = fb.read(components=4, alignment=1, dtype="f1")
                expected = reference if eligible else original
                if got != expected:
                    at = next(i for i, (a, b) in enumerate(zip(got, expected, strict=True)) if a != b)
                    raise AssertionError((red, layer, palette, at//4, at % 4, got[at], expected[at]))
                total += len(got)//4
        return total
    finally:
        fb.release()
        target.release()
        tex.release()


@unittest.skipUnless(os.getenv("XSHARP_TEST_EGL") == "1", "Optional OpenGL 3.3, EGL, ModernGL and glcontext")
class FixedColorShader(unittest.TestCase):
    def test_all_opaque_colors_palette_selection_and_translucency(self):
        import moderngl

        ctx = moderngl.create_context(standalone=True, backend="egl", require=330)
        try:
            print(ctx.info["GL_RENDERER"], ctx.info["GL_VERSION"])
            program = ctx.program(vertex_shader=VERTEX, fragment_shader=FRAGMENT)
            vao = ctx.vertex_array(program, [])
            opaque = [(0, 0, True), (1, 0, True), (3, 0, False)]
            opaque.extend((2, p, p in (4, 5, 6, 7)) for p in range(8))
            all_reds = ((r, opaque_pixels(r)) for r in range(32))
            self.assertEqual(check_surface(ctx, vao, program, opaque_pixels(0), all_reds, opaque),
                             32768*32*11)
            alphas = ((r, alpha_pixels(r)) for r in (0, 1, 14, 17, 18, 31))
            self.assertEqual(check_surface(ctx, vao, program, alpha_pixels(0, original=True),
                                           alphas, [(2, 4, True)]), 65536*6)
            vao.release()
            program.release()
        finally:
            ctx.release()


if __name__ == "__main__":
    unittest.main()
