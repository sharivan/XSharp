# X2 · Violen impact particles

The first wall in the stage 09 test reaches the impact writer on visit
316. [The 65C816 study](../native-code/x2/x2-shared-29ad11.md) covers the
preceding actor scan. This comparison starts at the writer with weapon
coordinates (2655,78), side flag two and RNG seed $7666. The integer
origin is (2623,78). The two trials supply free slot indices 0, 2, 5, 23,
24, 28 or just 2 and 38 in the forty-slot pool. The loop stops after five
successful requests or the first failure. The unselected sixth slot
remains available.

## Admission and first motion

Each pair gives the CPU result followed by the .NET helper result. Count
is the number of already allocated particles offered to the initializer.
Requests are draw submissions on the next visit. Rendering is outside
the comparison.

| Small ID / argument | Count | Accepted | RNG steps | Last seed | Requests |
| --- | ---: | ---: | ---: | ---: | ---: |
| $37 / $9D | 5 | 5 / 0 | 10 / 0 | $6E54 / $7666 | 3 / 0 |
| $37 / $9D | 2 | 2 / 0 | 4 / 0 | $8A01 / $7666 | 2 / 0 |
| $2B / $96 | 5 | 5 / 5 | 10 / 10 | $6E54 / $6E54 | 3 / 3 |
| $2B / $96 | 2 | 2 / 2 | 4 / 4 | $8A01 / $8A01 | 2 / 2 |

Differing columns in the five-particle Violen case are accepted, draws, after, vx, up, nextX, nextY, nextUp, request, before.
The first decision belongs to the subtype guard in
[X2DebrisMotion.Initialize](../../../XSharp.Enemies.X2/X2DebrisMotion.cs).
A rejected argument produces an ArgumentOutOfRangeException before the
first random draw. The harness records each rejection and offers the
next particle independently. These calls isolate a helper contract.
There is no managed Violen actor in this revision and the comparison
does not establish that a playable stage throws an exception.

The positive control changes both bytes to $2B / $96 before dispatch
for the [Hanged Reploid](../native-code/x2/x2-actor-hanged-reploid.md)
table. It keeps the supplied position and slots. Both routes reach
$01:F068 on the CPU. The weapon's $37 selects $06:ED34 and group $72.
The control uses $06:EB38 and group $0D. They share the first two RNG
calls per admitted particle, the initial velocity calculation, and the
first gravity step. A future weapon implementation needs the separate
table selection as well as the argument. The comparison leaves script
graphics and later animation duration unmeasured.

## Inputs and reproduction

[Native rows](native.csv) and [managed rows](managed.csv) use case name
followed by `slot subtype x y before accepted draws after vx up nextX nextY nextUp request`. Cases end in decimal subtype and count.
Positions are subpixels with positive Y down. Vertical speed is positive
up. Before and after are 16-bit RNG states for that particle's initialization.
The producer leaves both fraction bytes intact. For slot index i the test
supplies 1+i and 255−i. The first motion uses gravity 48 and camera
(2560,0). Its request flag is 0 or 1. Unavailable speed and motion
fields are zero on rejection.

The [ROM test](../../../tools/parity/test_x2_bank29_weapon.py) includes
the full pool scan and the original room sequence. This comparison
isolates each active slot at $00:D00E through the instruction before
$00:D01F, then repeats that loop for the first movement. The .NET 9
fixture calls the existing RNG, Initialize, Step and RequestsDraw with
the CPU-derived slot order and controlled coordinates. No managed
allocation, animation imagery or stage scheduler is inferred.

Run `python -B tools/parity/native_violen_particles.py` with
`XSHARP_TEST_ROM_X2` configured to check the recording. Add
`--compare-managed` to remeasure, and `--write` to refresh the files.
