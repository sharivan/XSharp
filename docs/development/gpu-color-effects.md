# GPU fades and master brightness

The SDL D3D11/OpenGL backends keep faded render targets on the GPU. The previous
path called `SDL_RenderReadPixels`, converted every pixel, and uploaded the
image again on each fade/master-brightness step. At 1024x896 that means 917,504
pixels per step plus a synchronous GPU-to-CPU transfer. This also affected
Release builds without a debugger.

The pinned SDL2 extension adds one byte-color lookup shader to each backend.
The host uploads a 256x1 RGBA table; the shader samples the original scene and
maps its four channels through that table. General fades retain the existing
CPU byte rounding, including independent RGB/alpha amounts. Native master
brightness retains the five-bit channel calculation and bit replication in
`SnesMasterBrightness`, including the unchanged full-brightness case.

Shader resources are created with the renderer. The D3D11 HLSL is compiled by
the Windows SDK's `fxc.exe` at native-library build time and embedded in SDL2;
OpenGL compiles its shader with SDL's other programs during device creation.
The lookup texture/buffers are also prepared during device initialization.
No scene readback, scene-size CPU conversion, texture allocation or shader
compilation is required when a fade begins. Indexed atlases still expand when
their source/palette changes; changing the fade does not re-expand them.

The private lookup hint is bracketed by `SDL_RenderFlush`: pending ordinary
draws are submitted before setting it, and effect draws before restoring it.
This preserves SDL's batching and shader/resource caches and does not wait for
readback. The hint uses override priority so environment hints cannot replace
the renderer-owned texture pointer. Resources belong to one renderer and are
recreated on driver/device restart. D3D9 keeps its existing GPU shaders.

The native build receipt records the archive, patch version, patch/shader input
fingerprints and output DLL hash. A changed shader invalidates the cached DLL.
The reviewed patch is strict/idempotent; unrecognized vendor source is rejected.
Disabling the patched native dependency with `XSharpBuildNativeSDL=false` retains
the compatibility CPU path and its cost. Shipping builds should use the pinned
library, which is copied to build/publish output automatically.

## Repeatable checks

`GpuFadeTests` compares all 256 byte values across 16 native brightness levels
and colored fades on D3D11/OpenGL. It also checks alpha, changing indexed palettes,
unfaded draws after effects, and zero scene readbacks/conversions. Font regressions
cover fading cached text. `SceneFadeProductionTests` runs the complete muted host
through ordinary black/white fades and native brightness, requiring GPU passes,
zero scene readbacks and no discarded/partial logical updates. The full runner
also retains device restart, graphics selection and movie/physics regressions.

The existing timing harness accepts `--timing-fades` to cycle these effects.
For example, run the built Release `XSharp.LevelSmoke.dll` with:

```text
--video-timing=direct3d11 --graphics-device=auto --timing-fades
--timing-frames=180 --timing-skip-synthetic
--content-root=<absolute built Sandbox directory>
--timing-level=<absolute X2/02.xlevel> --timing-checkpoint=1
--timing-position=2832.390625,367.375
```

Use `opengl` or `direct3d9` for the other backends. The JSON output records
Release/Debug, process bitness, actual adapter, debugger/window status, VSync,
frame/update rate, render/present/logic timings and readback/lookup counters.
`--timing-allow-cpu-fades` is only a measurement-fixture escape hatch for comparing
an isolated host copy using the previous native library; regression tests never
enable it. Do not replace the normal host's native DLL to make that comparison.

Measurements and their limits are recorded in `gpu-color-effects-validation.json`.
These checks preserve the existing no-frame-skip policy; they do not establish
all-map throughput or optimize the separate windowed SNES color-math compositor.

## Stage readback on Intel HD Graphics 4000

On December 26, the Windows x64 Release run reproduced an intermittent
OpenGL discrepancy in `ForegroundCompositionMatchesCapturedLayers`.
On frame 3 at (128, 162) one engine read returned `FF506000` and an
immediate device read returned `00000000` from the same target with
no intervening draw. Explicit completion of the GL commands did not
eliminate the discrepancy. Direct3D 9 and 11 passed the same composition
checks on this machine.

Run the composition test alongside
`ScaledStagePreservesEveryOpaqueSampleAcrossTargetChanges` to distinguish
two consecutive reads that disagree from two equal reads that fail the
layer arithmetic. Keep both samples and the first mismatch. These checks
do not isolate the driver, the transfer or the source of a visible error.
