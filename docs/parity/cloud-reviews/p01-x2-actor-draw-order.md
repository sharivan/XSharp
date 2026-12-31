# P01 · X2 USA · Effect and enemy order in the running game

## What changed

The cell's priority at `+$11` selects its map plane. It does not select
which sprite covers a peer on that plane. `$00:D88C` uses the selector
at `+$12` and `$00:D42A` walks the lists front to back. XSharp draws
each layer in the opposite direction. Keep the original dispatch order
within each list and insert the newly admitted actor at its own position.
Sorting the layer by creation time, entity index or raw address would
change unrelated actors and fail for the player and for slot reuse.

* `98984f019` covers smoke, charge, spark, wall kick and contact flash.
  In Begin with Neons the CPU submits smoke `$1838` in list 0,
  charge `$0B48` in list 2, then the fixed body parts and X on 263.
  On 264 and 265 the spark `$1858` joins after charge in list 2.
  A second smoke at `$1878` joins after the first smoke on 266.
  The earlier insertion test painted smoke before charge. The trace
  also had the spark in front of smoke. The new regression exercises
  insertion in both directions, including a reused lower slot.
* `9b17218c2` covers Hanged Reploid, its separate support and detached
  pieces, Disk Boy and shield. On 289 there is no Reploid entry.
  On 290 `$0D18` follows X in list 4. On 291 the support `$1838`
  follows its owner. The test originally returned append (`-1`)
  instead of insertion index 0 against X. The camera has reserved
  both enemy slots before their controls bind. Resolve ownership
  from that pool so release and reuse cannot leave a stale address.
  The detached pieces use list 2. The shield uses list 0, ahead of
  its own body in list 2. On 398 the shield `$0DD8` is still ahead
  of the reused body slot `$0D18`.

## Reproduction

Use the [paired stage captures](../x2-moth-interrupt-boundary.md#slope-jumps-display-and-stage-palette-split).
Set `XSHARP_TEST_X2_NEONS_VIDEO`, `XSHARP_TEST_X2_BURNER_VIDEO` and
`XSHARP_TEST_X2_SLOPE_VIDEO` to the respective parents of `normal` and
`paused-a`. Each mode contributes its own `calls.csv` and `low.bin`.
Run the following filters against the same Release build.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X2EffectSubmission|FullyQualifiedName~X2CameraSubmission|FullyQualifiedName~X2SlotDrawOrder|FullyQualifiedName~X2AirborneSearchTests'
```

The [effect test](../../../XSharp.Tests/X2EffectSubmissionTests.cs)
uses actual slot selectors and CPU call order. It constructs the
corresponding sprites for each call. It checks the five effect types
in either insertion direction. The [camera test](../../../XSharp.Tests/X2CameraEnemyPoolTests.cs)
also covers slots reserved before actor startup. The following counts
are per playback mode. A pair counts once for each co-occurrence.

| Route | Effect calls | Pairs | Independent states |
| --- | ---: | ---: | ---: |
| Begin with Neons | 960 | 887 | 918 |
| Begin with Burner | 668 | 599 | 798 |
| Slope Jumps | 677 | 615 | 569 |
| Total | 2,305 | 2,101 | 2,285 |

For the CPU controls use Python 3.14, the X2 USA image, the original
movies and `XSHARP_TEST_X2_TASKS`. From `tools/parity` run
`python -B -m unittest discover -p 'test_x2_neons_*.py'`.
The 31 December run also included `test_movie_scene_actors` and
its X1, X2 and X3 variants, for 178 passing cases.

## Independent checks and remaining differences

Repeat the [unassisted recording procedure](p02-x3-live-actors.md#p02-handoff)
with the corresponding X2 movie and `XSHARP_TEST_X2_CAPTURES`. Keep
the diagnostics in new private files. On all 918 Neons states the
before/after comparison found changes only in the drawing order.
The initial 189 unavailable position samples are still unavailable.

| Recording and revision | Equal order | Different | Unavailable | First difference |
| --- | ---: | ---: | ---: | --- |
| Neons before the fixes | 1,965 | 1,170 | 1,168 | 264, spark and smoke |
| Neons after effects | 1,996 | 1,139 | 1,168 | 290, Reploid and X |
| Neons after both | 2,817 | 318 | 1,168 | 483, second arm shot and X |
| Burner after both | 1,820 | 0 | 639 | None among comparable pairs |
| Slope Jumps after both | 1,867 | 524 | 718 | 138, `$1318` and X |

The first unavailable pair in Neons is `$1878` and `$1838` at 266.
Packers may already have cleared a list's count. A stale pointer
cannot establish order. Preserve unknown comparisons in the general
diagnostic even where a separate CPU capture resolves the pair.

On 483 list construction spans the display boundary. The first
`$00:D42A` calls are on 484. `$1158` precedes X, then `$10D8` and
`$1118` follow X. The satellites exchange lists on later visits.
Check `X2PurpleBuster.Sync`, `X2ArmTrailEffect.ReadSample` and
`BaseEngine.OrderX2ArmImage` against the existing
[CPU and display checks](../x2-moth-interrupt-boundary.md#neons-sprite-order-and-the-dash-spark).
Keep the player input discrepancy separate. On 484 the engine advances
logic to 183 instead of 182. There is also no new player call at 491.
The first position and camera differences remain at 484 in Neons.
The corresponding fields agree wherever comparable in Burner and
Slope Jumps. None of these measurements certifies a whole scene.
