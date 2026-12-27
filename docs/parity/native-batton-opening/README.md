# X1 Batton wake, script advance and first pursuit

The first two markers come from the Penguin cave in stage 08. Their visit numbers are local cave frames. The other two come from the stage 03 mine and use a controlled approach beginning at the first actor call. The same native history is compared twice. The .NET 9 fixture runs the first controller call on the spawn visit (**current**) or one visit later (**next**). The latter is an independent timing control.

In each timeline, read the first wake, opening latch, flight state and position change in order. A dash denotes a transition that did not occur. Counts are unequal rows.

| Marker | First call | ROM timeline | XSharp timeline | Duration | Pose | Position | Any / rows |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| 14 | current | 161 / 185 / 186 / 187 | 161 / 185 / 186 / 187 | 4 | 0 | 0 | 4 / 47 |
| 14 | next | 161 / 185 / 186 / 187 | 161 / 186 / 187 / 188 | 44 | 12 | 18 | 44 / 47 |
| 15 | current | 261 / 272 / 273 / 274 | 261 / 272 / 273 / 274 | 17 | 1 | 0 | 17 / 63 |
| 15 | next | 261 / 272 / 273 / 274 | 261 / 273 / 274 / 275 | 47 | 17 | 34 | 47 / 63 |
| 17 | current | 3 / – / 44 / 45 | 3 / – / 44 / 45 | 2 | 0 | 0 | 2 / 71 |
| 17 | next | 3 / – / 44 / 45 | 3 / – / 44 / 45 | 0 | 0 | 0 | 0 / 71 |
| 19 | current | 3 / 28 / 29 / 30 | 3 / 28 / 29 / 30 | 3 | 0 | 0 | 3 / 71 |
| 19 | next | 3 / 28 / 29 / 30 | 3 / 29 / 30 / 31 | 69 | 19 | 42 | 69 / 71 |

## Why the two alignments differ

At initialization the ROM loads the first duration. On successful wake $87:A18D transfers Bone to the same animation advance used on a failed wake. M-501 instead loads a new program at $87:A1A1. Bone later sets +$3B and advances immediately after loading its opening program. Flight loads a 600-visit timer one call before the first position update.

The measured BattonControl starts with SetOriginalAnimation during spawn. The current alignment also calls AdvanceFlight in that first visit. In the waiting branch the first advance changes the remaining duration. On a successful wake Bone skips that advance. Inspect marker 15 in particular.

| Cave frame | ROM duration / pose | XSharp current | XSharp next |
| ---: | --- | --- | --- |
| 245 | 16 / 0 | 15 / 0 | 16 / 0 |
| 260 | 1 / 0 | 2 / 1 | 1 / 0 |
| 261 | 2 / 1 | 2 / 1 | 1 / 0 |
| 271 | 2 / 1 | 2 / 1 | 1 / 2 |
| 272 | 7 / 4 | 8 / 4 | 2 / 1 |
| 273 | 3 / 5 | 3 / 5 | 8 / 4 |
| 274 | 2 / 5 | 2 / 5 | 3 / 5 |

Changing only the timing of the first call affects the duration at the wake boundary. Compare the movement columns before proposing a shift for every actor. A pose here is the low seven bits of +$17 versus NativeSpriteAnimation.Frame. The probe has no rendered output.

## Inputs and boundaries

The executable image is always X1 USA 1.0. The separate Rev 1 input is the existing [Penguin cave recording](../penguin-stage-cave/README.md). For markers 14 and 15 the right-edge scanner uses the previous camera, and the vacant slot supplies eleven residual bytes from the visit before its claim. Marker 15 retains fractions 1 and 118. The actor sweep uses the captured integer player coordinates and logic clock each visit. The prior camera is supplied again before each sweep. Object set 0 supplies the effect resource pair, also present in sets 1 to 3. All 64 body bytes agree with the recorded WRAM for 47 and 63 successive visits respectively, ending before the lethal shots. No post-update body byte is restored.

In the mine the original scanner admits marker 17 (M-501) or 19 (Bone) separately. The player is 112 pixels below and 128 to the left of the marker, then 127 to the left from visit 3 onward. The camera stays at (marker X − 128, 512) during the actor sweep. These controlled targets test the strict comparison against the word at $86:E47D. No claim is made about reaching those poses by ordinary input.

The integration fixture creates the real enemy and supplies the same target path, integer clock and camera slot $0E68. It sets the camera to the marker, turns off offscreen retirement and calls PreThink, DoFrame and PostThink directly. BaseEngine runs CompleteGameplaySpawns before its entity passes. The fixture isolates the relative timing and omits the live spatial admission and frame scheduler, other actors, projectiles, effect allocation, player damage and later pursuits.

The managed CSV uses the same columns as the native CSV, without a header. X and Y are absolute subpixels (256 per pixel). Player coordinates are integers in pixels. The remaining columns record the script flags, duration, pose and controller state. The comparison JSON records per-field counts and hashes of the inputs. Set XSHARP_TEST_ROM_X1 to replay the native side. A new managed run needs .NET 9.

```sh
python -B tools/parity/native_batton_opening.py
python -B tools/parity/native_batton_opening.py --compare-managed
python -B -m unittest discover -s tools/parity -p test_native_batton_opening.py
```
