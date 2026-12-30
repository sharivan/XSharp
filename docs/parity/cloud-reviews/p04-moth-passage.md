# P04 • X2 Moth, the ten breakable cells between the two saves

**All ten cells open, even though the last four receivers
allocate just five fragments.** They draw from a pool
of forty shared slots. A retained limit in one slot moves a fragment
out of the active area, frees that slot and changes which
actor can take it next.

The [continuous CPU probe](../../../tools/parity/native_x2_moth_passage.py)
runs the original 967 inputs of *Moth Stage (reaching the
capsule)*. All 968 samples agree across the full 8 KiB of low
WRAM. Its [receipt](p04-moth-passage.json) records CPU state,
addresses, counts and the separate controls below.
The [approach](p04-moth-reaching.md) establishes the
interrupts. The [next recording](p04-moth-capsule.md) starts
with precisely these ten foreground bytes changed.

## Resolve destruction before refresh

At the end of 233 ten [type 3 receivers](../native-code/x2/x2-actor-64.md)
with ID $64 and parameter $1E occupy the two columns
X=1400 and X=1384. Their initial health bytes still
belong to previous uses of those slots. $02:D220 installs
two HP on 234. Each later receiver pair gets four more
visits than its predecessor, spread across eight displays.

At all ten contacts at $08:DB02, register X names weapon
slot $12D8, register Y indexes the resistance data at $0396
and A still holds two HP. Weapon column $13 of row $19
gives five damage for charged Spin Wheel. Each lethal return reaches
$02:D245 with $80 in the health byte. The table gives the
physical D address followed by free slots at the first
attempt and the number allocated. Map addresses are in
bank $7E and follow execution order.

| Sample | Visits | Y | Right · free / used | Left · free / used | Map words |
|---:|---:|---:|---|---|---|
| 283 | 49 | 920 | $0D18 · 24 / 4 | $0DD8 · 20 / 4 | $5D2E, $5D2C |
| 291 | 53 | 936 | $0E18 · 17 / 4 | $0E98 · 13 / 4 | $5D4E, $5D4C |
| 299 | 57 | 952 | $0ED8 · 11 / 4 | $0F18 · 7 / 4 | $5D6E, $5D6C |
| 307 | 61 | 968 | $0F58 · 4 / 4 | $0F98 · 0 / 0 | $5D8E, $5D8C |
| 315 | 65 | 984 | $0FD8 · 1 / 1 | $1018 · 0 / 0 | $5DAE, $5DAC |

$02:D272 checks Z after each search. Every success selects
the lowest empty word in $1818–1D17, stepping by $20. A
failure stops the four-attempt loop. The failures at $0F98,
$0FD8 and $1018 all reach $08:CBF9 anyway. Each store
increments its own 16-bit foreground word by one.
The subsequent $00:B69A requests advance $A6 from 0 to 16
to 32 on every pair.

## Separate allocation from first flight

The 29 children use 28 distinct slots. The recording has
2,934 occupied slot samples and a peak of 27 from 315
through 375. Slots $19D8 and $1A38 initialize in the same
display as their allocation. The other 27 cross an interrupt
first. The low-WRAM states independently confirm each
allocation, latch, parity and release. For the two immediate
initializations the CPU trace supplies the selector before
$01:F0E8 overwrites it with slot parity.

From 233 through 425 there are 283 visits to $08:CB42.
The ordinary $00:98FB call accounts for 155. Four magnetic
field callers contribute three each. The other **116**
split evenly between the parent and child.

* $02:D281 and $02:D28A take one bit each. The resulting
  selector is $9E ten times, $9F fourteen times and $A0 five
  times.
* $01:F0C5 and $01:F0D2 choose horizontal and upward
  velocity from separate draws. The receipt's `select` and
  `speed` are one-based indices of the first draw in each
  pair. Every draw in the full sequence follows from the
  previous RNG state.
* All 2,057 movements match the signed velocities and
  acceleration of 48 subpixels. Exactly 1,028 request the
  tighter display test at $01:F134. These requests establish
  no pixel result.

## Follow the retained Y word

Three fragments inherit a nonzero word at offset $0C. For
$1898 the value is $FA61, first seen under ID $1B on 233.
Unsigned Y never passes that value. The other two words
come from earlier magnetic objects. The recording shows
ID $1A at $18F8 on 94 and $1978 on 128, each with upper
limit $0318 (792) and Y=960. The slots clear on 209 and
239 with their limits intact. The receipt's `trail` lists
changes of occupancy, ID or limit, alongside integer Y and
its fraction.

The slot at $18F8 takes ID $31 on 210, clears on 235,
takes ID $0B on 256 and clears on 271. It keeps the limit
of 792 and a Y fraction of 8. The second
fragment on 283 takes that slot. It initializes at Y=920
with upward velocity 1,408 on 284.

On 286, $01:F0FB clamps integer Y to 792. The fraction
survives. The CPU negates the 16-bit speed and shifts right
logically. That gives 32,064. Subtracting gravity leaves
32,016. In 1/256 pixel units the result is
`792 × 256 + 8 − 32016 = 666 × 256 + 248`.

The control clears only the two-byte limit while the slot
is free at the end of 282. It reruns the next eight
recorded inputs. The first consequences outside those two
bytes occur on 286 at $18FF–1901 and $1914–1915.

| Observation | Retained | Cleared |
|---|---:|---:|
| Y at 286 | 666 + 248/256 | 914 + 184/256 |
| Upward velocity | 32,016 | 1,360 |
| End offset at 286 | 196,102 | 196,084 |
| Stacked PC at 287 | $00:8103 | $00:8100 |
| Slot at 288 | Free | ID $37 |
| Slot at 290 | ID $1A | ID $37 |

There are 49 different low-WRAM bytes by 290. A second
natural instance at $1978 starts at Y=936 with limit
792 and velocity 1,024. The same operation on 293 leaves
Y=666 + 48/256 and speed 32,208. It exits on 295.
When the slot becomes another fragment on 299, Y starts
at 952 + 48/256. Likewise the magnetic object at $18F8 on
290 starts at 960 + 248/256.

## Isolate the next magnetic request

The [magnetic controller](../native-code/x2/x2-pool-f653-1a.md)
at D=$18B8 reaches $29:D0C5 during 290. Draw 94 follows
the first eight children and their 32 draws. For a local
control, enter the request after its population check with
the low state from 289. The observed seed is $B69B. Removing
only those 32 advances from the same caller sequence gives
$9F86. A separate switch reserves $18F8. The CPU accepts
its first X candidate in each case.

| Seed | $18F8 | Timer | Allocated D | Parameter | X |
|---|---|---:|---:|---:|---:|
| $B69B | Free | 31 | $18F8 | $80 | 1348 |
| $9F86 | Free | 5 | $18F8 | $81 | 1556 |
| $B69B | Reserved | 31 | $1978 | $80 | 1348 |
| $9F86 | Reserved | 5 | $1978 | $81 | 1556 |

Only the first row reproduces the request in the recording.
The other three isolate slot selection from random state.
They do not predict how an altered stage would reach this
request.

## Check the managed primitives

The [compiled control](../../../tools/parity/test_x2_moth_breakable_control.py)
at XSharp `999a448e` confirms 2 HP, ordinary and charged
Spin Wheel damage of 1 and 5, and a replacement offset
of +1. With measured speeds injected through a direct
initializer, the shared slot pool, `ReflectFromFloor` and
`Step` reproduce both clamps and the cleared case, including
the next visit's camera test.

The subtype boundary still matters. `X2DebrisMotion.Initialize`
rejects $9E and $9F before its first random call. It also
rejects the masked $1E–20. Raw $A0 reaches a draw, but
this revision assigns that range to the Cheval family.
The isolated motion check uses `InitializePararoid` only
to inject the velocities. It does not demonstrate an
ID-$37 binding, native allocation order or complete managed
replay.

## Test the interval between the two recordings

**A neutral interval is sufficient to reproduce the next
save.** The two recordings omit the intervening inputs.
Their CPU clocks give the length independently of any
proposed controls. The approach starts at 2,513,304,612.
After its 967 inputs the next V225 H0 falls at 2,858,877,536.
The second recording starts at 2,892,112,572. Their
difference of 33,235,036 master clocks comprises 47 odd
fields of 357,364 clocks and 46 even fields of 357,368.

Starting with the CPU and memory left by the approach,
supply zero on P1 for all 93 fields. All 93 interrupts find
the CPU polling. There are 93 player visits, 119 transfer
strobes and exactly one RNG update per visit. The low-WRAM
comparison below uses the initial sample of the independent
capsule recording. The last two columns predict the next
interrupt.

| Neutral inputs | Differing bytes | $09CB | $09CF | $09D6 | Stacked PC | Vector |
|---:|---:|---:|---:|---:|---|---:|
| 0 | 28 | 87 | 24 | 28,228 | $00:8103 | +116 |
| 92 | 9 | 179 | 116 | 34,362 | $00:8103 | +112 |
| 93 | 0 | 180 | 117 | 37,580 | $00:8100 | +120 |

The last field is the only full low-WRAM match among the
93 trials along this sequence. All 29,696 bytes in the
foreground interval $7E:2800–9BFF also agree, including the
ten changed cells. A, X, Y, P, D, DB and S agree after
accounting for the wait loop's repeated load of zero. The
predicted PC and vector delay match the independent
mid-instruction analysis in the [capsule report](p04-moth-capsule.md).

Without copying the second save, apply its first 82 physical
inputs to the continuing CPU. All **671,744 bytes** in those
82 low-WRAM samples match. On input 81 the capsule claims
$1F63 with $14. Input 82 finds the script already in control.
The table numbers inputs from the beginning of the second
recording. End offsets and vector delays count clocks
available to the CPU from V225 H0, excluding line refresh.

| Input | PC | Vector | End | $1F63 | $09DA / $09DB |
|---:|---|---:|---:|---|---|
| 1 | $00:8100 | +120 | 132,602 | $00 | $00 / $02 |
| 80 | $00:8100 | +110 | 176,268 | $00 | $08 / $02 |
| 81 | $00:8100 | +118 | 186,826 | $14 | $08 / $02 |
| 82 | $00:8103 | +120 | 162,994 | $14 | $1E / $02 |

The neutral controls are synthetic. Other unrecorded inputs
could reach the same state. The check covers the intervals
and registers above. It does not compare the entire emulator
state or the rendered scene.

Run `python -m unittest test_x2_moth_passage test_x2_moth_breakable_control`
from `tools/parity`. Set `XSHARP_TEST_ROM_X2` for the four
isolated magnetic requests, `XSHARP_TEST_SCENE_DIR` for
observed slots and both for the full CPU replay. Use
`XSHARP_TEST_CLOCK_BUILD` for the compiled comparison. Point it
at the .NET 9 XSharp.Tests build of `999a448e`, including its
dependencies, X2 enemy assembly and portable PDBs. The checkout
must contain that Git object. The test checks five source documents
and the breakable policy against it before comparing the results.
Use `python native_x2_moth_passage.py` to verify the public
report or add `--private PATH` for both recordings. Add `--write`
to regenerate the report and, with private inputs, the receipt.
