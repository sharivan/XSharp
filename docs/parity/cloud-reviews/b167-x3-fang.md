# B167 • X3 Tornado Fang hits on ordinary receivers

**The first surviving receiver blocks the next receiver that pass.
A lethal hit leaves the same weapon eligible.** This holds for both
drills against Crablaster. Repeated contact then depends on three
separate decisions in the [USA CPU control](../../../tools/parity/test_x3_b167_fang.py).

* The shared scanner can accept a weapon already in response mode $06.
  It checks occupancy and +$30. It does not require a fresh draw.
* An unreleased body in its hurt routine does not scan again. Even the
  visit that decrements the last tick to zero takes that path.
* The ordinary drill spends a contact and has its own recovery. The
  charged drill clears its gate at the late weapon visit.

These are local logic visits. Zero is the first overlap. The
[recorded Catfish route](../native-x3-catfish-crablaster/README.md)
independently checks ordinary recontacts 30 updates apart and a
different drill reaching the same body after just two updates.
The coincident bodies and charged holds below are controlled placements.

## Field order

Run from $00:D992 to the boundary at $00:D9F7 with X held still.
The control supplies the two clocks and clears per-pass counters.
The ordinary drill runs at $00:D9A1 before $00:D9D5. With the charged
attachment, $1F35 selects $00:D9E7 after both bodies. The ordinary
weapon's first position is (1947,1163). The charged weapon remains at
(1978,1169). The original Catfish body is at (1952,1168). A second copy
of its initialized controller occupies $0D98 after $0D58 for the pair
tests. Both execute $07:B68F and reach $07:B72D on visit zero.

At $04:CB74, mask bit 7 of receiver +$27. Reject zero HP, nonzero
receiver +$30 or zero receiver +$0E. For the first eligible overlapping
weapon, $04:CEDC takes its +$0A column and receiver +$28 row.
The offset word at $06:E4A5 + 2 × row is relative to $06:E4A5.
The test observes the lookup at $04:CF0E with DB=$06, M8 and X16.
Row 2 has offset $00B8. Column $0E reads 2 at $06:E56B and column
$17 reads 6 at $06:E574. The shell break in this experiment preserves
row 2.

$04:CF3D subtracts the positive response. A surviving body gives the
weapon routine $08, clears +$02 and +$03 and increments +$30 at $04:CF57.
These two columns also give the body +$30=16, routine $0A and write
its address to weapon +$38. A lethal debit clears HP and writes weapon
routine $06 at $04:CF60 without that gate or pointer. In both cases
$04:CFA1 sets the body HP marker. The table masks that marker.
The second body can see the same slot in mode $06 and overwrite the
first response.

| Ordered starting HP | Ordinary after 0 | Charged after 0 | Charged after 1 |
| --- | --- | --- | --- |
| 12, 12 | 10, 12 | 6, 12 | 6, 6 |
| 2, 12 | 0, 10 | 0, 6 | 0, 6 |
| 12, 2 | 10, 2 | 6, 2 | 6, 0 |
| 2, 2 | 0, 0 | 0, 0 | 0, 0 |

The tests also reverse the exact six-point charged boundary.
With two survivors the first ordinary drill reaches the first body
again at 30 and leaves the second untouched. The charged pair dies
on 17 and 18 respectively. The second body's ordinary action continues
during the first body's hold. No global pause is needed to produce
this spacing.

## Continued overlap, separation and display flags

[Ordinary modes 6 and 8](../native-code/x3/x3-pool-f7a8-0e.md)
share $01:AC1D. Two debits in the first pass still cost just one of
seven contacts on visit 1. The gate falls to 15 there. $01:AAC5 ages
the countdown in phase 6. The $01:AACB reload skips this decrement.
On visit 16 the first body is free and weapon +$30 is 7. On 29 it
is still 1. The next accepted contact is at 30.

[Charged modes 6 and 8](../native-code/x3/x3-tornado-fang.md) clear
weapon +$30 at $01:BEAE and set routine 2 at $01:BEB2. The
[body's hurt routine](../native-code/x3/x3-actor-crablaster.md)
calls $02:DDF6 at $07:B6F6. With an intact shell, surviving at
one through four HP takes $07:B709, clears +$30 and schedules
the shell action. Starting at ten HP, charged damage leaves four on
visit 0, the body recovers on 1 and dies on 2. Starting at eleven
leaves five. The body recovers on 16 and dies on 17.

Moving the only 12-HP body to X=1910 and returning on 7 preserves
the 30 and 17 deadlines. Returning after each deadline produces
the second debit on the return itself, at 33 and 20 respectively.
The ordinary weapon moves during recovery. The charged tip stays still.

Forcing weapon +$0E to $01 immediately before the enemy pass leaves
both deadlines unchanged. Even a zero byte allows the initial debit.
Its later effect depends on the weapon. The ordinary controller reads
zero at $01:AB43 on visit 1, schedules $0A at $01:AB49 and releases
through $01:AC79 and $02:D933 on 2. The charged attachment restores
$81 during the late pass even when the test clears the byte before
every scan. Its next debit still lands at 17. These are field
perturbations at the dispatch boundary. They do not measure a pixel
or cancel a pointer already queued for display.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the private pinned US image. From the
research root run

```sh
python -B -m unittest discover -s tools/parity -p 'test_x3_b167_fang.py' -v
```

The controls bind the [ordinary setup](../../../tools/parity/test_x3_crablaster_drill.py)
and the [charged setup](../../../tools/parity/test_x3_crablaster_charged.py)
to both live slot walks. The input, movement of X, interrupt clock and
later display pass are outside the measured interval.
