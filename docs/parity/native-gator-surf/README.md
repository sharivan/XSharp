# X2 Wheel Gator launch and retained motion

These two [projectile paths](../native-code/x2/x2-pool-fa37-1f.md) share
the same slot and the same rising code, starting at different times.
The first wheel overwrites only the **integer low byte** of Y while it
follows the surface. The lure can leave the pool before rising at all.

## Evidence from checkpoint 3

The X2 USA CPU test `test_x2_gator_capture.py` starts from the [stage 08
checkpoint setup](../native-gator-wave/README.md). Gameplay pass 0 is the
first normal pass after READY. Hold Right for 20 through 97, otherwise neutral
through 1099. The arena first runs on 203, gets the request on 541 and updates
**after** the projectile pool. Wheel Gator requests $1F/0C on 786 at (4024,1745).
The arena camera stays at (3840,1280). On 787 the player is at X=3867.
The reduced replay fixes this one discriminating horizontal target. It uses
the expanded foreground and the native arena routine with the same request.
The test checks every reduced wheel row against the longer pad route.

* On 787 $03:E6D0 moves the slot up 832 units of 1/256 pixel. $03:E725
  reads the ring at the moved X. Carry set selects horizontal travel at
  $03:E6FC, with the player to the left. $03:E716 copies the sampled surface
  into +$08. Neither +$07 nor +$1C is cleared. On 788 the fraction falls
  again from 192 to 128. The later player hit on 831 takes HP from 16 to 14.
* The left wall on 837 takes precedence over resampling and preserves the
  already moved Y. The first ceiling test is on 854. The ceiling hit on 889
  sets the pause to 10. Underflow on 900 and the shared timer reaching zero
  on 933 lead to a fall. Release on 979 leaves fractions 64 and 128 in WRAM.
* For the lure hold Left on 1100 through 1132 and add Jump on 1110 through
  1132. The body sees the last wave update, Y=1410 and the left wall bit
  together on 1132. It issues $1F/02 from the submerged body on 1133.
  Releasing both buttons before 1133 leads to a rise on 1134. Keeping only
  Left for one extra pass instead leads to three earlier writes to $1F38
  on 1134, ending at 34. Both runs are neutral on 1134.
* The busy branch at $03:E363 leaves Y at 1745. That is outside the original
  half-open vertical window [1216,1568). $03:E341 cancels the counter increase
  and releases the slot on the very same dispatch. The alternate free branch
  snaps X to 3864, sets Y to 1472, preserves both fractions, then moves up.

## Managed probes

| Trial | Passes | Different rows | First | Phase differences | Different live centers | Counter differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| before | 194 | 194 | 787 | 2 | 130 | 0 |
| after | 194 | 194 | 787 | 2 | 167 | 0 |
| retain | 194 | 0 | none | 0 | 0 | 0 |
| lure | 3 | 0 | none | 0 | 0 | 0 |
| blocked | 3 | 3 | 1134 | 3 | 0 | 3 |
| cursor | 3 | 3 | 1134 | 3 | 0 | 3 |

**before** calls `WheelGatorProjectile.Advance` before
`WheelGatorControl.Arena.Advance`. **after** reverses only those calls.
**retain** keeps the first order and restores only the upward speed of 832
after the first surface acquisition, using reflection in the test fixture.
All use the fixed room materials checked by the CPU test. The first managed
order gives the same integer surface at acquisition. Clearing the speed
diverges immediately and delays the ceiling contact by one pass. That costs
one horizontal step before the unchanged deadline on 933. The engine test
`SubmergedChildTracksTheMovingSurfaceUntilAHorizontalWall` explicitly expects
the cleared speed. A revision should also check fractional Y, wall entry,
the first ceiling contact, the crossing distance and the next slot user.

**lure** and **blocked** use the default `loading` argument passed by
`WheelGatorShot.OnThink`. The two native comparisons respectively have an
empty or occupied cursor on the first pass. **cursor** explicitly supplies
the busy flag once. Returning early in the loading state preserves the
managed request and defers movement to 1135. This tests load and retention
on the real controller in isolation. The fixture supplies the observed
slot fractions through `RetainFractions` and does not drive host scheduling,
player damage, graphics transfers or rendering.

Each pair reads CPU / managed. Positions are unsigned 24-bit fixed-point
integers in 1/256 pixels. The speed sign is positive upward.

| Trial | Pass | Phase | X | Y | Upward | Timer |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| before | 787 | 4 / 4 | 1030144 / 1030144 | 378816 / 378816 | 832 / 0 | 96 / 96 |
| after | 787 | 4 / 4 | 1030144 / 1030144 | 378816 / 378560 | 832 / 0 | 96 / 96 |
| before | 788 | 4 / 4 | 1029312 / 1029312 | 377984 / 378048 | 832 / 0 | 96 / 96 |
| before | 837 | 6 / 6 | 989056 / 989056 | 376128 / 377024 | 832 / 832 | 96 / 96 |
| before | 889 | 8 / 6 | 989056 / 989056 | 333632 / 333760 | 0 / 832 | 44 / 44 |
| before | 900 | 10 / 8 | 989056 / 989056 | 333632 / 333696 | 0 / 0 | 33 / 33 |
| before | 933 | 12 / 12 | 1016512 / 1015680 | 333632 / 333696 | 0 / 0 | 0 / 0 |
| before | 979 | 0 / 0 | 1054784 / 1053952 | 402816 / 402880 | -2944 / -2944 | 0 / 0 |
| lure | 1134 | 6 / 6 | 989248 / 989248 | 376128 / 376128 | 832 / 832 | 95 / 95 |
| blocked | 1134 | 0 / 6 | 1030208 / 989248 | 446848 / 376128 | 0 / 832 | 0 / 95 |
| cursor | 1134 | 0 / 2 | 1030208 / 1030208 | 446848 / 446848 | 0 / 0 | 0 / 0 |
| cursor | 1135 | 0 / 6 | 1030208 / 989248 | 446848 / 376128 | 0 / 832 | 0 / 95 |

[managed.csv](managed.csv) stores the trial ID and t, phase, x256, y256, horizontal, upward, timer, delay, holds.
Phase numbers map retired, loading, surfing, rising, waiting, crossing and
falling to 0, 2, 4, 6, 8, 10 and 12 respectively. Delay uses the low byte.
Holds compares the sole live contribution to $1F55 with `HoldsDrill`.
The center count only compares integer positions when both sides are active.
The final two submerged rows retain physical fields after retirement for
reuse checks. Inactive lure rows normalize the unused rates and timers to
zero and retain request coordinates.

Run `python -B tools/parity/native_gator_surf.py` for the recorded comparison,
or add `--compare-managed` to remeasure. [comparison.json](comparison.json)
records the input hashes and revision. The CPU model shares the video queue
drain, NTSC status, camera scheduling and idle device assumptions of the
checkpoint study. The measured clock counts gameplay calls, without any
claim about scanlines, display lag or end-to-end frame parity.
