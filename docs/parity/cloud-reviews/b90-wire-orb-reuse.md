# B90 · A reused Croaker slot still points to the weather marker

At Basic Movements sample 2713, two live enemy records have
`+$0C = $FA2A`. Only the newly admitted weather orb owns that
placement. Using every nonzero link in a busy slot as proof of
ownership would suppress the fourth orb. The camera scan would finish
1,850 master clocks early.

## How the link survives

The [four observed entrances](p04-wire-weather.md) all reach marker 8,
type 3 ID `$20/00`, at (720,848). The camera reaches (448,784).
The table counts intrinsic master clocks from `$00:DC50` through the
return at `$00:DCE8`, including the final instruction. It excludes
refresh, interrupt and device stalls.

| Sample | Old camera X | Busy enemy mask | Slot selected | Scan clocks | Release sample |
| ---: | ---: | --- | --- | ---: | ---: |
| 1889 | 446 | `$0003` | `$0D98` | 4,198 | 1983 |
| 2125 | 447 | `$0003` | `$0D98` | 4,198 | 2245 |
| 2387 | 446 | `$0003` | `$0D98` | 4,198 | 2588 |
| 2713 | 447 | `$0005` | `$0D58` | 4,024 | 2844 |

1. The scanner claims `$7E:FA2A` at `$00:DD60`. It writes the new
   record's link at `$00:DD92`. Mode two begins on the next actor
   dispatch. Forcing the claim byte to one before each scan prevents
   even the first slot probe and returns in 2,174 clocks.
2. On range exit `$04:9969` reaches `$00:DB58`, which clears the
   marker. The slot header clears with the old link still present.
   At sample 2587 the original task is held. In an isolated extra
   actor call on that display, the marker and header would clear one
   sample early. Actual release is 2588.
3. The empty `$0D98` retains that link through 2670. At 2671 the
   Croaker in `$0D18` writes a new header at `$07:A718` and child ID
   `$18` at `$07:A71D`. Neither it nor the child's dispatch writes
   either link byte or claims the weather marker. The child has
   `+$0C = $FA2A` throughout the 43 checked visits from 2671 to 2713.
4. At 2713 `$0D58` is free and the authoritative marker byte is
   zero. The scanner skips one busy record. The first three crossings
   had each skipped two. This saves 174 clocks. The child keeps its
   inherited link while `$0D58` becomes the real placement owner.

The [CPU control](../../../tools/parity/test_x2_wire_orb.py) builds the
directory from the private X2 image. For the observed route it retains
the high placement byte across the isolated calls and reads the
resource lookup state from the verified archive. Each call uses the
previous low sample. The camera tests receive the next camera endpoint.
The actor tests receive that visit's logic counter and player position.
All 64 bytes of the relevant slot match on each reservation, 542
post-reservation orb calls including the exits, and 43 child visits.
Repeated samples 2567, 2577, 2587 and 2819 keep the same orb record.
This control checks local causation with recorded surroundings.

## Compiled action and timing paths

The private `b278f85d` build excludes `X3GravityWellLightTests.cs`
because of CS0103. The [compiled controls](../../../tools/parity/test_x2_wire_orb_managed.py)
repeat the [level action comparison](b66-b90-admission.md) at this
revision. All four authored actions reach the type and subtype lookup
in each of eight configurations. None creates the orb. The temporary
subtype factory still receives all 32 calls.

The standalone `X2CameraEventScan.Measure` timing interface has a
separate limit. With space for a new orb, the first available enemy
record reaches the unsupported startup branch in
`X2TriggerPlacementBuffer.Allocate`. Both settings of
`queuePendingEnemies` leave the mask and allocation list untouched.
With a preclaimed link, the timing result is 2,174. With all 15
records busy, it is 5,448. Both match the CPU. A stage 1 positive
control at the same leading edge admits `$49/00` at (720,896) with
pending enemies enabled. It matches 4,198 or 4,024 clocks and the
selected slot for the two observed masks.

Separate centered crossings exercise the [four rows](../native-weather/README.md).
Event 22 has one height miss, adding 326 clocks. Event 72 has two
co-located neighbors, here marked as already owned so only the orb
can allocate. They add 880. Events 8 and 82 have no surcharge. The
CPU costs with the first record free are 3,850, 4,176, 4,730 and
3,850 in marker order. All four claimed and saturated controls match
the compiled timing calls. All four available-orb cases encounter
the same unsupported startup.

These results distinguish a missing action factory from an unsupported
timing path. They do not establish that a live engine call supplies
the spurious inherited link. For a future implementation, test the
placement claim and the busy-slot mask independently. Verify that
a dynamically allocated child cannot claim the previous occupant's
marker. Keep the [automatic controller](b90-wire-heart.md) and
[manual shot controls](../native-weather/commands.md) separate.

## Reproduction

Use the private X2 USA image in `XSHARP_TEST_ROM_X2`, the verified
scene root in `XSHARP_TEST_SCENE_DIR`, and the test output folder
described above in `XSHARP_TEST_B2_BUILD`. Run from the repository root.

```sh
PYTHONPATH=tools/parity python -B -m unittest -v test_x2_wire_orb test_x2_wire_orb_managed
```
