# P02 • How a held update affects a later Frost Shield fragment

The [detached-child trials](b167-x3-child.md) leave a single
extra fragment at t5451. The first relevant difference in its
slot is much earlier. During the nine recovery updates t349–357,
the CPU continues visiting occupied negative headers in $00:DB34.
Skipping ice during this hold eventually changes the Y fraction
in $18B8. A missed horizontal step at t4190 then changes X.
That X fraction delays the last piece by one visit at t5451.

This is a test of one recorded slot. The [restricted dispatch
study](../native-x3-frost-freeze/README.md) identifies the
actor gate. The controls here use the `b278f85d` projection and
keep both t5032 experimental inputs fixed. The earlier column
and outgoing response issues remain separate.

## From ice to dust

The CPU comparisons start from the same wait after t348.
One runs unchanged through t468, comparing all low WRAM.
The other suppresses only ice visits via the restricted header read.
Both see $88 for $18B8 on t349–357.

| Visit | Ordinary CPU | Ice visits suppressed |
| --- | --- | --- |
| 436 | Vacant, fractions (64,176) | Vacant, fractions (64,176) |
| 439 | Spark $0B | Vacant |
| 443 | Spark $0B | Dust $31 |
| 468 | Vacant, fractions (64,176) | Vacant, fractions (64,240) |

The extra dust starts at Y 73392 and subtracts 16 times its
age on each of 24 movement steps. That subtracts 4800 units,
equivalent to adding 64 to the retained byte. Coordinates use
1/256 units relative to (1280,896).

## Two edges, one slot

Both original CPU windows start from their own prior recording
sample and check both subsequent samples. Counterfactuals vary
only the indicated coordinate in low WRAM. The comparison in
$02:D58A uses 16-bit A, eight-bit indices and unsigned bounds
after adding 64. $02:FDD2 decrements $0A82 on retirement.
$02:FDD9 continues motion.

* At t4190 the piece starts at (154688,106448) with camera
  (648,128) in pixels. The biased Y at $02:D5A5 is 351.
  Adding 47 units still passes. Adding 48 reaches 352 and
  sets carry, as does the observed extra 64. The passing
  branch integrates X by −640 and releases on t4191 with
  X fraction 192. Early retirement leaves 64. This changes
  the retained X fraction by 128 modulo 256.
* At t5451 the initial X is 17856 and the camera X is 134.
  $02:D599 sees carry set and A=$FFFF. Adding 63 still
  rejects. Adding 64 or the observed 128 clears carry and
  passes at A=0. The extra piece delays the 3 → 2 change
  in $0A82 to t5452.

## Following all owners in the managed host

Keep the completed movement camera and compare four policies
for the restricted ice pass. The first hold is t349–357. The
other holds are t763–767, t3962–3970, t4035–4043 and t4363–4367.
No extra spark intervention is used. The first hold alone suffices
to recover both exit dates. The other visits affect Y without
changing these two dates.

| Restricted visits | First exit | Fractions at t5384 | X before t5451 | Second exit |
| --- | ---: | --- | ---: | ---: |
| None | 4190 | (192,224) | 17984 | 5452 |
| First hold | 4191 | (64,208) | 17856 | 5451 |
| Other holds | 4190 | (192,16) | 17984 | 5452 |
| All | 4191 | (64,0) | 17856 | 5451 |

In each pair differing only by the first hold, omitting it
changes the two bytes by (0,+64) for all 3,703 dispatched visits
from t468 to t4189, then (+128,+16) for all 1,259 dispatched
visits from t4190 to t5450. The latter includes a shell piece
allocated on t5033, two dust occupants from t5116 and t5160,
and the new ice fragment on t5385.

The all-holds control checks all 5,419 dispatched observations of
$18B8 from t13 to t5452. It compares the actor ID and coordinates
when occupied, and both retained fractions when vacant. The arm
history sentinel $7F00 is absolute at t1127–1128. The 21 supplied
holds omit the host update. The existing stride profile keeps
the completed update at t828. No continuous CPU timing prediction
or other-slot equivalence is implied.

## Reproduction

From `tools/parity` run

```sh
python -B -m unittest -v test_x3_b167_tail
```

The CPU checks use `XSHARP_TEST_ROM_X3` and
`XSHARP_TEST_X3_CAPTURES`. The managed checks add
`XSHARP_TEST_X3_FROST_INITIAL_WRAM` and the same
`XSHARP_TEST_X3_EARTH_B2_MANAGED` directory as
[the preceding trials](b167-x3-child.md#reproduction).
That metadata-only build omitted `X3GravityWellLightTests.cs`
because `StepGravityPlatform` caused CS0103. It uses the
unchanged controller code, empty visual placeholders and
disabled audio.
