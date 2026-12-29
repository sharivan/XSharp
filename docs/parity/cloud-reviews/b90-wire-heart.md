# B90 · The Heart Tank pauses the Wire Sponge weather timer

**The first timer difference in Basic Movements is 3706.** The player
still has a scheduled visit. The positive weather owner at $1878
no longer receives one. Its refresh word stays at 296. Advancing
weather once per admitted task would decrement it to 295.

## Which clock pauses

The [original comparison](p04-wire-weather.md) measured agreement on
the low-memory weather fields. Its timer check used an arithmetic model
that advances on changes of $09CB. Low WRAM omits the refresh word
$7F:CDB0. Reconstruct that word separately from the archived initial
value 579, the [owner and queue](../native-code/x2/x2-pool-f653-19.md)
and the gate at the **start** of the short-slot pass.

At $00:CF2F the CPU reads $1F29. Zero selects $00:D008.
A set gate selects $00:D02D. In that loop $00:D039 skips the update
of a positive status. The owner is $01. The [Heart Tank](../native-code/x2/x2-life-cycle.md)
runs in the subsequent item pass. It first sets the gates during
3705 and clears them during 3794. All 89 restricted scans on 3706–3794
therefore omit $07:F771. $09CC advances from 5 through 94 in the
same interval. The owner's region stays 3 and its phase stays 4.

| Sample | Gate on entering the short-slot pass | Reconstructed timer | Advance once per admission |
|---:|---:|---:|---:|
| 3401 | 0 | 600 | 600 |
| 3705 | 0 | 296 | 296 |
| 3706 | 1 | 296 | 295 |
| 3794 | 1 | 296 | 207 |
| 3795 | 0 | 295 | 206 |
| 4001 | 0 | 89 | 600 |
| 4090 | 0 | 600 | 511 |
| 6842 | 0 | 248 | 159 |

There are 6,835 admissions, 6,746 ordinary owner visits and 17
refreshes. After 3401 the reconstructed refreshes occur on 4090,
4690, 5290, 5890 and 6490. Counting admissions alone shifts each to
89 displays earlier.

The [CPU test](../../../tools/parity/test_x2_wire_heart.py) repeats the
gate decision on all 89 restricted samples and on both sides of the
window. It isolates the owner, uses the observed player and logic
values, and supplies a steady calm queue for the expiry checks. It
stops at $07:F7C1 before consuming the queue or at $00:CF3C after
the restricted scan. Two one-byte controls on 3706, clearing $1F29
or setting bit 7 of the owner status, each restore one decrement.
Forcing the gate on 3795 suppresses the first resumed decrement.
The timer series is a reconstruction, with these selected CPU checks.
No high-memory trace was used as expected output.

## Compiled control

The private `b278f85d` build excludes `X3GravityWellLightTests.cs`
(CS0103). The [test](../../../tools/parity/test_x2_wire_heart_managed.py)
checks the loaded symbols and runs three isolated copies of
`X2WeatherTransition`. All 6,842 low-state comparisons agree on
applied weather, action, phase, transition, hold, toggle and row timer.
The low-only import first synchronizes the queue budget on the region
change at 1890.

* Advancing once per admission reproduces the earlier arithmetic
  comparison. The queue timer differs on every display from 3706
  through 6842.
* Skipping the 89 calls preserves 296. On 3795 the reported timing
  result becomes unavailable. The incoming logic byte has jumped
  from 5 to 95. The transition expects an increment of one.
* A synthetic continuation also skips the calls and writes only
  `previousLogic` on each gated visit. This keeps the queue timer
  available and equal to the reconstruction from 1890 to the end.

Check owner admission and continuity of the logic clock separately.
The third control modifies private state only inside the test. These
isolated calls do not establish the scheduling choices of a running
XSharp session or the behavior of a weather transition outside the
steady calm interval.

Run with the private scene directory in `XSHARP_TEST_SCENE_DIR`,
the pinned USA image in `XSHARP_TEST_ROM_X2` and the test output in
`XSHARP_TEST_B2_BUILD`.

```sh
python tools/parity/test_x2_wire_heart.py
python tools/parity/test_x2_wire_heart_managed.py
```
