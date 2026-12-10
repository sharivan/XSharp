# XSharp's reviewed extension to the pinned SDL2 source. All resource creation
# remains in the renderer/device lifecycle. Flushes submit commands, never wait
# for GPU readback. No replacement vendor tree is stored in the repository.
function Update-XSharpNativeSource {
    param([string]$Path, [string]$Old, [string]$New)
    $text = [IO.File]::ReadAllText($Path).Replace("`r`n", "`n")
    $Old = $Old.Replace("`r`n", "`n"); $New = $New.Replace("`r`n", "`n")
    if ($text.Contains($New)) { return }
    if (-not $text.Contains($Old) -or $text.IndexOf($Old) -ne $text.LastIndexOf($Old)) {
        throw "Unexpected SDL color-lookup source: $Path"
    }
    [IO.File]::WriteAllText($Path, $text.Replace($Old, $New), [Text.UTF8Encoding]::new($false))
}

function Set-XSharpSdlColorLookupSource {
    param([string]$Source)
    $d3d = Join-Path $Source 'src/render/direct3d11'
    $gl = Join-Path $Source 'src/render/opengl'
    foreach ($header in @((Join-Path $d3d 'SDL_shaders_d3d11.h'), (Join-Path $gl 'SDL_shaders_gl.h'))) {
        Update-XSharpNativeSource $header '    NUM_SHADERS' "    SHADER_XSHARP_LUT, /* XSharp byte color lookup */`n    NUM_SHADERS"
    }
    Update-XSharpNativeSource (Join-Path $d3d 'SDL_shaders_d3d11.c') '#include "SDL_shaders_d3d11.h"' "#include `"SDL_shaders_d3d11.h`"`n#include `"XSharp_ColorLookup.h`""
    Update-XSharpNativeSource (Join-Path $d3d 'SDL_shaders_d3d11.c') @'
};

int D3D11_CreateVertexShader
'@ @'
    { XSharp_ColorLookup, sizeof(XSharp_ColorLookup) }, /* XSharp */
};

int D3D11_CreateVertexShader
'@
    Update-XSharpNativeSource (Join-Path $d3d 'SDL_render_d3d11.c') '    /* Setup space to hold vertex shader constants: */' @'
    SDL_SetHint("XSHARP_COLOR_LUT_SUPPORTED", "1");
    /* Setup space to hold vertex shader constants: */
'@
    Update-XSharpNativeSource (Join-Path $d3d 'SDL_render_d3d11.c') @'
    return D3D11_SetDrawState(renderer, cmd, rendererData->pixelShaders[SHADER_RGB],
                              1, &textureData->mainTextureResourceView, textureSampler, matrix);
'@ @'
    /* XSharp: the host brackets this pass with SDL_RenderFlush, so the hint
       never changes while any affected command is pending. */
    {
        const char *hint = SDL_GetHint("XSHARP_COLOR_LUT");
        if (hint && *hint) {
            SDL_Texture *lut = (SDL_Texture *)(uintptr_t)SDL_strtoull(hint, NULL, 16);
            D3D11_TextureData *lutData = (D3D11_TextureData *)lut->driverdata;
            ID3D11ShaderResourceView *resources[2] = { textureData->mainTextureResourceView, lutData->mainTextureResourceView };
            rendererData->currentShaderResource = NULL; /* resource1 can change independently */
            return D3D11_SetDrawState(renderer, cmd, rendererData->pixelShaders[SHADER_XSHARP_LUT],
                                      2, resources, textureSampler, matrix);
        }
    }
    return D3D11_SetDrawState(renderer, cmd, rendererData->pixelShaders[SHADER_RGB],
                              1, &textureData->mainTextureResourceView, textureSampler, matrix);
'@
    Update-XSharpNativeSource (Join-Path $gl 'SDL_shaders_gl.c') @'
#endif /* SDL_HAVE_YUV */
};
'@ @'
#endif /* SDL_HAVE_YUV */
    /* XSharp: per-channel byte lookup, matching CPU palette rounding. */
    {
        TEXTURE_VERTEX_SHADER,
"varying vec4 v_color;\n"
"varying vec2 v_texCoord;\n"
"uniform sampler2D tex0;\n"
"uniform sampler2D tex1;\n"
"void main() {\n"
"    vec4 c = texture2D(tex0, v_texCoord);\n"
"    vec4 i = (floor(c * 255.0 + 0.5) + 0.5) / 256.0;\n"
"    gl_FragColor = vec4(texture2D(tex1, vec2(i.r, 0.5)).r,\n"
"                        texture2D(tex1, vec2(i.g, 0.5)).g,\n"
"                        texture2D(tex1, vec2(i.b, 0.5)).b,\n"
"                        texture2D(tex1, vec2(i.a, 0.5)).a) * v_color;\n"
"}"
    },
};
'@
    Update-XSharpNativeSource (Join-Path $gl 'SDL_shaders_gl.c') '    /* We''re done! */' @'
    SDL_SetHint("XSHARP_COLOR_LUT_SUPPORTED", "1");
    /* We're done! */
'@
    Update-XSharpNativeSource (Join-Path $gl 'SDL_render_gl.c') '    SetDrawState(data, cmd, texturedata->shader);' @'
    /* XSharp: keep texture unit0 and SDL's state cache intact. The LUT is
       a 256x1 RGBA texture owned by the same renderer. */
    const char *hint = SDL_GetHint("XSHARP_COLOR_LUT");
    if (hint && *hint && data->shaders && data->GL_ARB_multitexture_supported) {
        SDL_Texture *lut = (SDL_Texture *)(uintptr_t)SDL_strtoull(hint, NULL, 16);
        const GL_TextureData *lutData = (GL_TextureData *)lut->driverdata;
        SetDrawState(data, cmd, SHADER_XSHARP_LUT);
        data->glActiveTextureARB(GL_TEXTURE1_ARB);
        data->glBindTexture(data->textype, lutData->texture);
        data->glActiveTextureARB(GL_TEXTURE0_ARB);
    } else {
        SetDrawState(data, cmd, texturedata->shader);
    }
'@
}
