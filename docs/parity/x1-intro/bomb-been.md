# Bomb Been child slots on the highway

The reference is USA Rev 1 (SHA-1 `C65216760BA99178100A10D98457CF11496C2097`), [falling floor clip 2](2.json), BSNESv115+. Samples below are zero based. The normal-speed and stepped runs agreed on WRAM. Sample 829 repeats a dispatch, so the fuse runs on actor updates.

## Allocation and motion

* At `$82:A040` the carrier checks its timer. `$82:A044` calls `$82:8358` to acquire a 64-byte child record. `$82:A04A..A068` marks the child, assigns its variant and type `$0B`, writes integer X at +5 and integer Y plus 10 at +8. The fractions at +4/+7 and signed velocities at +$1A/+$1C survive this allocation. Both records expose `$F4B8/$F4B8` on their birth sample.
* `$82:8C53` dispatches via the phase at +1. The next update at `$82:8C62` initializes assembly `$24` and image 9, gravity `$40` and the horizontal speed from `$86:C11F` (128, 384 or 768 subpixels per update, sign from the variant). The first motion is on the following update at `$82:8CA2`. It integrates movement, checks retirement via `$82:806E`, then resolves terrain via `$84:91BE`.
* `$82:8CB9..8CE6` changes phase on contact. It leaves both speeds in the record and stops integrating. These values persist through the explosion, release and subsequent reuse. The sign of native Y velocity is positive upward.
* `$82:80B4` updates the draw flag (+$0E) separately. Relative to the camera during the actor pass, the horizontal interval is `[-32, width+32)` and the vertical interval is `[-16, height+16)`. In clip 2 the first bomb is submitted on samples 736–758, the second never enters this window. The camera has already moved by the end of sample 758.

| Child | Allocated | Initialized | Floor contact | Contact X,Y (hex, 8-bit fraction) | Stored VX,VY | Blast starts | Vacant |
| --- | ---: | ---: | ---: | --- | --- | ---: | ---: |
| `$1428` | 735 | 736 | 756 | `114A.28,0149.98` | `0080,FB40` | 837 | 879 |
| `$1468` | 760 | 761 | 780 | `115D.28,0149.58` | `0180,FB40` | 861 | 903 |

## Fuse and blast

Phase 4 (`$82:8CE8`) samples support 12 pixels below. Phase 6 (`$82:8D1F`) probes 8 pixels to either side according to the horizontal flip. Losing support starts the blast immediately. Otherwise +$37 selects the stage and +$38 counts down the durations from `$86:C125` (40, 20, 10, 10). The corresponding scripts at `$AF:B676..B6B5` alternate floor images A/B or wall images C/D every 8, 4, 2 or 1 updates. Initial contact loads the first image. Subsequent stage changes consume one animation tick via `$84:8EEA` on the same update.

At `$82:8D72` the child issues sound `$23`, sets phase 8 and selects assembly `$25` with script `$AF:B6B8`. The ten images last 2, 2, 4, 6, 6, 6, 4, 4, 4 and 4 updates. `$82:8D5E` checks the terminal flag immediately after advancing the script and releases the same child slot. The optional X1 module supplies this assembly through the existing Sky Claw blast sheet. Without that module the generic explosion remains available.

[The integration tests](../../../XSharp.Tests/BombBeenBombTests.cs) check both launch records, the transitions of all four timers, animation selection through the 42 blast updates, visibility across the left fringe and velocities left on release. The trace covers 287 occupied samples, including both pending births. The images on the pending samples are stale. Both explosions are outside the viewport. This clip validates their script and lifetime but cannot verify their rendered pixels or the wall poses. The built-in Bomb Been atlas only supplies falling and floor images.
