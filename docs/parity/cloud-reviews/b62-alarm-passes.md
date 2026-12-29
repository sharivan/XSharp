# B62 and B63 · What the red alarm adds to a desktop frame

At the default 4× size, a single completed color pass handles
**917,504 pixels**. A 32-bit read and a 32-bit write move **7 MiB**
before any driver overhead. An opaque scaled pattern took 8.58 ms
of CPU time per pass on the Linux test host, including two row-copy
loops. This is a measurement of the isolated software work. The
reported 56.11 ms includes a Windows frame, its simulation and its
presentation. Its precise cost split remains open.

## How to count the calls

The [register test](b62-centipede-alarm.md) also passed against
compiled `ec8ed7b1` with a private test assembly. The earlier
`999a448e` produces the same curve. Both select the color path on
124 of the 128 nonterminal visits for an isolated automatic source.
The measured code and the branch tests below use
[ec8ed7b1](https://github.com/sharivan/XSharp/tree/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7).
The same color frame, gate, actor, pass code and two readback methods
are present at `ca446c28`.

Use normal gameplay, all map planes and world actors enabled, no
editing, active Giga window or higher-priority flash or beam.

1. `ConfigureCentipedeAlarm` scans the live writers. A nonzero last
   eligible write configures `$13` and the red channel. This particular
   effect uses fixed color, so a palette upload counter alone will
   miss the work.
2. `RenderLowerWorld` completes one combined map pass unless rear OBJ
   and interleaving split BG2 low, BG1 low and BG2 high. Upper BG1
   adds one pass. The backdrop does not start a pass for `$13`.
3. `RenderSnesSprites` adds one pass for each contiguous run of
   palettes 4 through 7 within one plane, **after** filtering hidden,
   inactive, interface and out-of-plane sprites. A lower palette or
   unknown palette ends a run. Rear planes −2 and −1, then planes
   0 and 1 have their own boundaries. Preserve sprite order around X.
4. `FinishSnesPass` reads the entire target. `UploadSnesPass` calls
   `SnesWindowColorFrame.Apply`. `UploadSnesPixels` locks the destination,
   copies each row back and draws the result. Identical rows can save
   arithmetic in `Apply`. Both complete transfers still take place.

| Controlled layout | Map passes | OBJ passes | Read plus write at 4× |
| --- | ---: | ---: | ---: |
| Inactive effect | 0 | 0 | 0 |
| No rear sprites, no eligible objects | 2 | 0 | 14 MiB |
| Same, one plane with palettes 6, 5, 7, 4 | 2 | 1 | 21 MiB |
| Same, plane 0 has 6, 5, unknown, 7, 4 and plane 1 has 6 | 2 | 3 | 35 MiB |
| Interleaved maps with four eligible runs including a rear plane | 4 | 4 | 56 MiB |

These are branch controls. The screenshot does not supply a live
per-plane list. Three passes on each of 124 active visits would
account for 2,604 MiB of combined copy payload. The count excludes
driver staging, texture conversions and extra draws.

## Backend boundary

- LevelSandbox references XSharpDX9. `DX9Engine.ReadSnesColorPixels`
  requests `GetRenderTargetData`, locks a read-only surface and
  copies its rows. The brightness shader used for the final copy
  receives 15. The fixed-color calculation has already run on the CPU.
- `SdlEngine.ReadSnesColorPixels` calls `SdlTexture.CopyRenderPixels`.
  The latter changes the render target, calls `SDL_RenderReadPixels`,
  restores the target and copies the buffer into the managed span.
  `RenderTargetReadbackCount` can separate these reads in the SDL host.
- The shared upload uses one host row loop per pass. In either backend
  a draw that samples the intermediate texture and applies the color
  on device could remove this round trip. Retain the lower/upper OBJ
  distinction and cross-check plane order at the borders of sprites.
  Whether a draw can be combined with another depends on the backend.

## Controlled CPU measurements

The [probe](../../../tools/parity/native_x2_alarm_pass.py) uses the
compiled frame class. Each case has five warm-ups and 21 measured
passes with red 14. The middle column gives the thread CPU time
inside `Apply`. Total includes a read and a write using the same row
lengths as the DX9 managed copies. The two columns are separate
medians in milliseconds. Wall-clock scheduling, drawing, GPU waits,
present, actor updates and the construction of input data are outside
the measurements.

| Scale and synthetic input | Color only | Both copies and color |
| --- | ---: | ---: |
| 1×, opaque | 1.729 | 1.751 |
| 1×, sparse | 0.091 | 0.105 |
| 1×, varying | 2.228 | 2.255 |
| 2×, opaque | 4.365 | 4.470 |
| 2×, sparse | 0.196 | 0.268 |
| 2×, varying | 9.376 | 9.506 |
| 4×, opaque | 7.577 | 8.575 |
| 4×, sparse | 0.543 | 1.877 |
| 4×, varying | 40.431 | 43.325 |

Opaque expands a native-size pattern by nearest-neighbor repetition.
Sparse keeps one in 32 native pixels. Varying changes physical texels
and defeats repeated-row reuse. It is a stress case. All 189 measured
intervals allocated zero managed bytes on the measured thread after
preparation. This says nothing about allocations elsewhere in the
renderer or game. The inactive branch executes zero of these loops.

## Shader arithmetic and reproduction

The [EGL control](../../../tools/parity/test_x2_alarm_shader.py)
checks an independent GLSL fragment on a scratch target. Every one of
32 red settings and 32,768 opaque colors runs through BG1, BG2,
backdrop and all eight OBJ palettes. The 11,534,336 results match the
integer reference. Six selected red levels add 393,216 premultiplied
cases spanning alpha 0 through 255. The compiled frame matches all
166 reference digests in the [managed test](../../../tools/parity/test_x2_alarm_pass.py).
The fragment reverses premultiplication before five-bit truncation,
saturates red at 31 and expands each channel with `(c << 3) | (c >> 2)`.

The Linux host used .NET 9 with tiered compilation off, Mesa 25.0.7
llvmpipe, OpenGL 4.5 and GLSL 330. The shader uses generated numbers
only. A final lab readback compares each output byte. A shipping
implementation still needs backend-specific measurements.

From `tools/parity`, set `XSHARP_TEST_FIELD_SOURCE=1` and
`XSHARP_TEST_DEC29_BUILD` to the private `ec8ed7b1` assembly directory.
Use the source check only with the pinned Git object available.

```sh
DOTNET_TieredCompilation=0 python -m unittest test_x2_alarm_pass
DOTNET_TieredCompilation=0 python native_x2_alarm_pass.py --repeats 21
XSHARP_TEST_EGL=1 LIBGL_ALWAYS_SOFTWARE=1 LP_NUM_THREADS=1 python -m unittest test_x2_alarm_shader
```

The optional EGL test used ModernGL 5.12.0 and glcontext 3.0.0.
Timing needs 64-bit Linux. Use `--repeats 0` for the color-only checks
on other systems. For the Windows comparison, keep the same camera,
active objects and input, then compare a zero and a nonzero red write
with per-pass timings for simulation, palette work, readback, copies,
color, draws and present. Preserve HP, contacts, the 129th recovery
visit and the ordinary player colors.
