# X2 Serges projectile slots and launch arithmetic

[Actor and projectile order](../native-code/x2/x2-shared-29a0e3.md) ·
[ROM fixture](../../../tools/parity/test_x2_bank29_serges.py) ·
[Comparison](../../../tools/parity/native_serges_slots.py) ·
[Recorded inputs](comparison.json)

The historical [boss module](../../../XSharp.Bosses.X2/Module.cs) has no
roaming Serges registration. This experiment isolates three existing .NET
operations a future controller can use. For both starting values of $09CC,
the eight-slot policy recovers the first free record, both fractions, both
velocity components and both coordinates after two moves on all 16 admitted
shots. Attempt 17 finds the pool full. The ordinary unbounded policy admits
it. Capacity and retained bytes are explicit compatibility options.

| Initial $09CC | Native slots | Admitted CPU / C# | Different launch X / Y | Different step X / Y | Birth visits with a different integer position after two moves |
| ---: | --- | ---: | ---: | ---: | --- |
| 0 | on | 16 / 16 | 0 / 0 | 0 / 0 | — |
| 0 | off | 16 / 17 | 7 / 7 | 0 / 0 | 268, 271, 274 |
| 1 | on | 16 / 16 | 0 / 0 | 0 / 0 | — |
| 1 | off | 16 / 17 | 7 / 7 | 0 / 0 | 232, 268, 271, 274 |

The X and Y counts compare raw 1/256 pixel values for admissions shared by
both sides. The rightmost column counts the subset visible in integer
coordinates after two moves. It identifies each projectile by its birth
visit. The comparison holds the release schedule fixed in both modes.

## First launch

- Start after setup at stage 01 event 116. Set $1FD7=$21, RNG $634B,
  camera (3840,512) and stationary target (4004,688). The regular
  projectile pass precedes the body. Introductory shot $27 starts at 96.
  Its camera check is on odd $09CC. Changing the initial clock from zero
  to one moves its release from visit 220 to 219 and changes the retained
  Y fraction from 16 to 160.
- At 232, actor $56 writes the integers (4015,559) into slot $1318 for
  projectile $26. The body has Y fraction 88. Applying the recycled slot
  fractions yields 559 + 16/256 or 559 + 160/256. On 233 the child reads
  angle 160, requests page 02 command $10 at heading 32 and speed 1536,
  then stores horizontal and upward values (−1411,−587). World movement
  begins on 234. The second step on 235 ends at (4003,563) or (4003,564).
- On 256, shots born at 241 and 244 retire before the next request.
  The first vacancy at $13D8 contributes fractions (218,131) immediately.
  At 280 none of the eight records is free.

## Scope of the managed comparison

The fixture passes the observed release visits, owners and last positions
to [ContentObjectSlotPool](../../../XSharpShared/Engine/Parity/ContentObjectSlotPool.cs).
It calls TryAllocate on each request, then
[ApplyFractions](../../../XSharpShared/Engine/Parity/SnesObjectSlotPool.cs)
on the body position for accepted requests. In ordinary mode the returned
slot is the default value, so this explicit use of ApplyFractions selects
zero fractions. Other choices for an unimplemented actor remain possible.

The fixture reconstructs the controlled body inputs from starting
(4048,655 + 64/256), a horizontal step of −1 pixel, initial upward speed
1152 and a decrease of 24 before each step. It checks the supplied
positions and phase against the ROM. It uses
[X2Cx4Geometry.Velocity](../../../XSharpShared/Engine/Parity/X2Cx4Geometry.cs)
and reverses both returned world components for the left-facing shot.
The command-side reference uses the actual wrapper and mathematical sine
input. [The polar study](../native-cx4-polar/README.md) covers other
angles and speeds. This comparison does not run a managed boss, derive
release timing from C# collisions, or execute the page 07 projection.

## Reproduction

[Native visits](native.csv) and [managed visits](managed.csv) use a case
label followed by `t retire sourceX sourceY angle free admitted slot x y dx dy movedX movedY`. The native label ends in the
initial clock and the managed label adds the slot-mode flag. All positions
and deltas use integer subpixels, positive right and down. With nonzero
retire, the value is the allocation visit of the departing owner and
sourceX/Y give its release origin. Other columns on these rows are zero.
Otherwise sourceX/Y and angle give the body input, free is pre-admission
capacity (−1 for unbounded), and x/y, dx/dy and movedX/Y describe birth,
movement per visit and position after two moves. Rejected requests have
zero output fields.

Run `python -B tools/parity/native_serges_slots.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` to repeat the
.NET 9 fixture and `--write` to refresh the recording.
