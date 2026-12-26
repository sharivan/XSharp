# Water color math

`BaseEngine.RenderWaterColors` runs after the gameplay HUD and before independent interface layouts. The meter and ready banner are objects under the high-priority water layer. The water changes their submerged pixels in the same way as the terrain and other actors. The pause menu and console remain outside this pass.

## Controller evidence

Addresses refer to the local, unheadered LoROM reference files. The relevant CGWSEL and CGADSUB values enable half addition with the subscreen. BG3 supplies the main-screen color. BG1, BG2 and OBJ contribute the visible world on the subscreen.

| Game | Controller and registers | Water color |
| --- | --- | --- |
| X1 stage 01 | Type 1 `$19` at `$82:F033` fills tilemap words with `$2002` and queues VRAM word `$0BC0`. `$82:F09E` and `$82:F0A3` supply `$02/$7F`. | `$82:F0A7` writes `$5565` to `$0302..03`, CGRAM slot 1. The fill uses its five-bit components (5, 11, 21). |
| X2 | [Type 1 `$20`](../parity/native-code/x2/x2-pool-f653-20.md) at `$02:E389`. The operands at `$02:E3AE` and `$02:E3B3` are `$02/$5F`. | BG3 tile 1 uses plane 0, giving CGRAM slot 13 with tilemap word `$2C01`. |
| X3 | [Type 2 window controller](../parity/native-code/x3/x3-event-07.md) at `$39:B6C4`. The operands at `$39:B735` and `$39:B73D` are `$02/$7F`. | BG3 tile 1 uses plane 1, giving CGRAM slot 14 with tilemap word `$2C01`. |

In X1, [VRAM initialization at `$80:8B90`](../parity/native-code/x1/x1-shared-808b90.md) selects base word zero through `$86:8130`. Each ordinal writes two eight-word runs. Ordinal one writes `$00FF` at words `$0010..17`, so tile 2 selects slot 1 uniformly in two-bit BG3. `$80:8917` sets BG3's character base to zero.

BG3 row 30 starts at scanline 240. The [scroll calculation at `$82:FCA9`](../parity/native-code/x1/x1-event-10.md) subtracts 176 and the adjustment at `$1F2D` from camera Y, then clamps to 0 through 256. The visible image starts at PPU line 1, so the first wet screen row is `239 - VOFS` clipped to the viewport. The ordinary world reference remains 416. The branch at `$82:FCE4` skips the delay and advancement through `$86:E47F`. The initial adjustment is zero. A platform camera pointer at `$1F2E` normally clears before the scroll calculation.

X1 stages 02 and 11 have water collision cells without this stage 01 controller. They keep their own layer composition.

- [Stage 02](native-spatial-triggers.md#x1-stage-02-foreground-composition) uses `$81:FA66` to mix the upper foreground with covered lower actors between the triggers at X = 5184 and 6976. The `homing_torpedo` layout can move water cells into the playable map outside that interval. A collision cell alone cannot establish a color-math window.
- [Stage 11](native-spatial-triggers.md#x1-stage-11-camera-lock-and-upper-background) uses the lock at `$86:EC82` to mix the upper background with the low foreground and lower actors. `$81:FC3B` turns the effect off on exit. The upper foreground and higher actors remain above this effect.

The X2 height reference comes from `$02:E413` and the table at `$06:EAD9` or from the moving boss surface. X3 uses the horizontal and vertical bounds of rows 0 through 2 at `$06:DFF3`. The stage 04 drain changes the upper edge. The shared `WaterWindow` supplies the active bounds for all three games. Rendering projects each half-open interval using the shaken camera and the pixel centers of the actual stage texture.

In X2 the moving Bubble Crab surface supplies both player contact and the stage color pass. The former rectangle overlay would have colored the room twice. The boss retains its waterline through the final motion update. The Sea Canthller searchlight has its own color effect and should be excluded when taking reference samples.

On the flooded X3/11 route, the event setup at `$39:BA4D` modifies four
colors of palette row zero when the camera admits the controller. Index
9 changes from `$28C2` to `$38C2` and indices 10, 11 and 14 change from
`$1840` to `$2840`. At camera (1408, 1792) these writes already apply,
before the first pool becomes visible. Leaving the window preserves the
colors until the next palette load. Loading a saved palette does not
repeat the setup. `X3WaterPaletteTests` checks both map palettes, later
row replacements and reentry.

### Launch Octopus backdrop

In X1/01 the water plane wins the main screen. The subscreen contributes
only where a tile or an object covers that pixel. A clear render target
has no such contribution. The reference at `da44bd2a` uses layer
controls and live color writes to distinguish these cases.

| Subscreen | Visible BGR555 |
| --- | --- |
| Empty | `$5565` |
| Opaque `$2800` | `$3CA2` |
| Opaque `$7900` | `$6522` |
| Opaque `$7FFF` | `$6AB2` |

The renderer seeds the visible water rectangles with BG3 before drawing
the other layers. Averaging a color with itself preserves it. Every
opaque draw still contributes, even when its RGB equals the clear color.
This reuses the existing five-bit operation without a CPU readback.

`LaunchWaterDistinguishesBackdropFromCoveredDots` probes the boundary
at rows 127 and 128 and an eight-row interval at 152 through 159. It
uses 17 controlled opaque pixels to reproduce the coverage count of
2,031 water-only dots out of 2,048. The probes combine operands from
different reference updates. Their positions do not reconstruct a
complete captured frame.

## Camera scroll

At `$02:E3FD` in X2 and `$39:B8A9` in X3 the controller copies foreground camera X from `$1E5D` to `$00BD`. The native horizontal phase is `(screenX + cameraX) & 31`. The vertical offset uses camera Y minus the current surface. It controls which BG3 row is visible and leaves the physical waterline unchanged.

| Controller | Negative offset | Zero and positive offsets |
| --- | --- | --- |
| X2 `$02:E3E7..E3FA` | Clamp to at least −256. | Use +8 from equality onward, skipping all eight edge rows. |
| X3 `$39:B9BA..B9CE` | Keep −240 through −1. Replace smaller values with −240. | Keep 0 through 15. Replace 16 and above with −240. |

The X2 controls in `a544b41e` use the preceding update's scroll and the displayed palette. The first visible wet rows of Sea Canthller 5967 through 5969 are 86, 91 and 95. The tile row is `(screenY + 1 + VOFS) & 511`, with a transparent second page. A repeated presentation preserves the same scroll. The two scroll pairs are part of named saves. At the first presentation with no previous sample the engine uses the current camera. The `$0060` task can suspend writes outside this sample.

X3 clips the mask first. `$39:B8AF` through `$39:B9CE` select inclusive horizontal endpoints and stop before the final nominal world line. The default pair (0,0) admits a single screen column. A missed rectangle retains its last vertical offset. Each new descriptor starts at zero. The texture repeats every 256 lines and uses `(screenY + 1 + VOFS) & 255`. The HDMA mask starts on the actual surface row, which normally shows texture row 1.

During the restricted pass at the Toxic Seahorse room door, `$00:DA23` selects
`$DB7E`. The camera reaches X 4608 while BG3 still holds the preceding
horizontal offset 4352. Both offsets survive until normal updates resume.
The camera then supplies 4608 and the drain moves the upper boundary.
The controller publishes a single left column with VOFS −223 for 31
visits before clearing the gate.

### What reaches the screen in X3

The Toxic Seahorse capture (X3/04) in `21134b24` on `research/snes-trilogy-native-routines`
contains 348 image checks. In each of the 339 with an adjacent preceding
sample, the displayed VOFS matches the preceding update's scroll. The display
uses the submitted screen-relative window and scroll from that update, and
the current layer enable and palette. Advancing physics and the room door
does not depend on presentation. Named saves carry both scroll pairs and
both window descriptors. Drawing twice does not advance them.

| Captured images | Result |
| --- | --- |
| 4741–4743 | The controller arms the drain, then the first interior wet row moves from 0 to 1 on images 4742 and 4743. |
| 4964–4965 | Last interior rows 222 and 223. |
| 4966–4995 | Only column zero remains for 30 complete images. |
| 4996–4997 | The write to TM at `$39:B826` occurs at V43 H168. The first 43 pixels of column zero survive for one partial image. The next image is dry. |

The engine toggles the layer once per image and cannot yet reproduce the
mid-scanline write on 4996. `X3WaterDisplayTimingTests` checks the two
descriptors across camera movement, drain and restore. `X3WaterReferenceTests`
checks seven RGB5 samples from images 1424, 1428, 1466 and 1467, including
the life meter at the edge. Whole-movie parity remains unverified.

## Surface and fill

The X2 graphics descriptors at `$86:F9FF + 5 * id` select `$1E:A035` for group `$1C` and `$1E:AF4D` for group `$22`. X3's DMA descriptors at `$06:A15C` and `$06:A167` select `$3E:FD80` and `$2B:F800`. Both pairs specify 96 bytes of BG3 tile data and a 2048-byte tilemap. The first 32 words use tiles 2 through 5 in palette 2. The remaining 992 words are `$2C01`.

Slots 9 and 11 vary while slot 10 stays at `$1840` throughout the packaged palette loops. X2 stage 03 program `$0E` and X3 stage 04 program `$22` have four frames lasting 14 active updates each. X2 stage 10 program `$41` uses four frames of 15 updates each. Camera admission and player bounds determine when a program runs. The X3 stage 04 placement at (2688, 896) starts its player gate at X = 2560, 64 pixels past the rectangle's left edge. X2 stage 12 and X3 stage 11 have no corresponding loop. Resource changes can also replace the active palette, including X2 stage 03 presets 7 through 9 whose initial water slots are black.

## Indexed surface

The full Sandbox already mounts the strip `Objects/X3/PressFlood.bin`.
The four surface cells at offsets 64 through 127 and the entire map at
offset 128 match X2's decompressed graphics groups `$1C` and `$22`.
X3 reads these tiles from `$3E:FD80` and the map from `$2B:F800`.
The first four map entries repeat across the row. The strip's palette and
its fill tile are specific to that resource. Each stage still supplies its
own live palette and fill selection.

The [surface reader](../../XSharp/Engine/WaterSurfacePattern.cs) decodes
one 32×8 period with the existing SNES tile renderer at level precache.
The three palette slots have separate lists of horizontal runs. Each list
is projected using the same world origin and pixel centers as the terrain.
The geometry can be reused while the palette cycles. A camera move, viewport
resize or moving water boundary reprojects the lists. Each backend batches
rectangles of the same slot before compositing the water body.

A standalone package can provide `Objects/WaterSurface.bin` in the same
strip format. The loader checks this path first. Neither an X3 assembly
reference nor a runtime ROM is required. If neither strip is mounted, the
renderer falls back to the following row frequencies over a 32-pixel period.

| Surface row | Slot 9 | Slot 10 | Slot 11 |
| --- | ---: | ---: | ---: |
| 0, 6, 7 | 0 | 32 | 0 |
| 1 | 1 | 21 | 10 |
| 2 | 11 | 9 | 12 |
| 3 | 12 | 14 | 6 |
| 4 | 9 | 20 | 3 |
| 5 | 5 | 27 | 0 |

For each channel, the five-bit result is `((world >> 3) + (water >> 3)) >> 1`.
It expands with `(v << 3) | (v >> 2)`. Alpha comes from the world.
Only the fallback averages the three expanded results. It loses the
horizontal position of each highlight.

## Rendering and checks

The clipped copy reuses the stage-sized SNES scratch target. Adjacent bands with identical colors merge. DX9 uses a scissored pixel shader. The bundled SDL Direct3D 11 and OpenGL renderers use the existing 256-entry channel lookup. Neither path reads pixels back to the CPU for this effect. An SDL library without the lookup extension falls back to a clipped half-opacity fill with less precise rounding.

- `WaterColorMathTests` covers channel rounding, row weights, clipping and camera scale.
- `WaterColorSourceTests` checks the register operands, palette source, surface tile bytes, maps and distributions in memory with `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3`. It writes no graphics.
- `WaterSurfacePatternTests` checks all 32 horizontal phases, overlapping and missing pixels, sub-unit scales, clipped edges, odd viewport sizes and unchanged geometry.
- `WaterCompositionTests` checks X1 actor and HUD coverage, X2 register timing, X2 and X3 live palette slots and the X3 left edge. It uses the muted hidden graphics host on DX9, Direct3D 11 and OpenGL.
- `X2WaterReferenceTests` checks the sampled HUD and object colors and the three surface indices. `X3WaterWindowTests` checks the upper, lower and horizontal clips and the retained scroll.
- `WaterLookupClipsActorsAndWorldWithoutReadingOrRecoloringTheHud` checks every pixel of synthetic SDL targets including partial alpha and mixed surface colors.

The separate Giga Crush window retains control during its active frames. These checks cover normal world rendering and reference metadata. They do not establish exact original-frame parity or reproduce every PPU priority exception.
