# P02 / P04 · X3 Frost Shield and earlier effects in the shared pool

For ENG-20261231-01, X3 USA and XSharp `2be5ebaed041f79c030de4468007b8c237e3418b`.
The [original control](p02-frost-piece-host.md) differs on **92** of
**5,503** observations. In an isolated .NET host, adding a reservation
after the four shell pieces on each Crablaster death and another on
recoil age **5** gives **zero** differences in the sets of Frost
piece slots and their complete X,Y positions. The comparator includes
both fractional bytes. The 15 added reservations also match the
recorded addresses, fractions and releases independently. This uses
the same input from pause and the existing camera and recovery schedule.

## How the controls differ

Each trial starts from the same setup. The first twelve use
24 source checks against portable symbols. A death is a
Crablaster with `pendingDeath` at entry to the body visit and four
newly pending shell pieces at exit. The ordinary generic explosion
stays in the fixture. After the shell claims, obtain its origin and
call `CreateX3SmallEffect<X3SmallExplosionEffect>` once for selected
deaths. The experiment uses the added instance to hold the slot.
The fixture does no final rendering.

On its first effect pass call `Spawn` for the new instance. This
presents age zero in `BossDefeatExplosion.OnPostSpawn`. The next
eligible pass performs its first advance. The `advance` trial instead
calls the fixture's combined `Activate` on that first pass. This
advances the counter immediately. Recovery and skipped logic visits
matter when converting 22 presented ages to completed observations.

For the isolated hurt control the host takes one free record just
after the player visit at 3187 and releases it at the end of 3204.
This intervention uses a private owner token, the allocator's usual
first free slot and the player origin with the retained fractions.
No slot number or fraction is supplied by the recording. The last
three trials remove both absolute observation tests and repeat this
experiment for every recoil using the player's own counter.

## Results

The labels `ten` and `four` select the first ten deaths through 3140
and the last four of those ten respectively. `last-two` selects
3019 and 3140. The `without` trials remove just one death from
`four-and-hurt`. `advance` uses `ten-and-hurt`. `all-deaths` uses all
13 deaths with the same one isolated hurt reservation. The three
`age` trials use all 13 deaths and both recoil episodes.

All trials start at 13. Last is inclusive. The two Y bytes are for
$1978 and $1998 at 3166. Full and integer count observations with any
difference in the map from slot to XY at the given precision. The last
two columns count differences in slot membership and in the number
of pieces respectively. Each First column gives the first affected
observation for the preceding comparison. A dash means no difference.

| Trial | Last | Y | Full | First | Integer | First | Sets | Count |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| `original` | 5515 | A0 70 | 92 | 3166 | 83 | 3168 | 67 | 1 |
| `ten-and-hurt` | 5515 | 20 B0 | 0 | — | 0 | — | 0 | 0 |
| `ten` | 3259 | 20 B0 | 67 | 3191 | 67 | 3191 | 67 | 1 |
| `last-two` | 3259 | 60 70 | 92 | 3166 | 82 | 3171 | 67 | 1 |
| `four-and-hurt` | 5515 | 20 B0 | 0 | — | 0 | — | 0 | 0 |
| `hurt-only` | 3259 | A0 70 | 94 | 3166 | 85 | 3168 | 69 | 0 |
| `without-2838` | 3259 | 60 70 | 75 | 3166 | 34 | 3171 | 0 | 0 |
| `without-2904` | 3259 | 20 B0 | 55 | 3191 | 14 | 3192 | 0 | 0 |
| `without-3019` | 3259 | 60 B0 | 75 | 3166 | 18 | 3171 | 0 | 0 |
| `without-3140` | 3259 | 20 B0 | 69 | 3191 | 69 | 3191 | 69 | 0 |
| `advance` | 3259 | 20 B0 | 69 | 3191 | 69 | 3191 | 69 | 0 |
| `all-deaths` | 5515 | 20 B0 | 0 | — | 0 | — | 0 | 0 |
| `age-4` | 5515 | 20 B0 | 0 | — | 0 | — | 0 | 0 |
| `age-5` | 5515 | 20 B0 | 0 | — | 0 | — | 0 | 0 |
| `age-6` | 5515 | 20 B0 | 0 | — | 0 | — | 0 | 0 |

The original player and actor output, recovery holds and the three
pose snapshots match the unmodified control for every input row of
each trial. These are internal comparisons between controls. Only
the piece maps and the individual reservations below are compared
directly with the recording here.

## Why 3166 and 3191 diverge differently

* Reserve $1978 at 2838. Dust on 2841 then uses $1998 and leaves Y
  fraction $20 at release. The shell pieces at 2904 start at
  $1978/$70 and $1998/$20. Omitting the earlier claim changes those
  two starting fractions by +$40 and −$40 respectively.
* Reserve $19B8 at 2904. Dust on 2906 then uses $19D8 and leaves
  $D0 there at 2933. Omitting this death's explosion leaves $90
  there. The first four Frost pieces still agree. The third piece
  at 3191 is the first affected.
* Reserve $1958 at 3019. The ordinary dash spark on 3034 takes
  $1978 and dust on 3036 takes $1998. Omitting only this reservation
  moves the dust to $1978 and adds $40 to its Y residue.
* Reserve $18D8 at 3140. It is still occupied when the 3162
  player pass claims $1918. Only afterward does $18D8 become free.
  In the combined control the hurt reservation at 3187 then uses
  $18F8. The isolated hurt control takes $18D8 instead. At 3251 it
  has the right count even though the slot sets differ.
* Advancing a newly added explosion right after spawning it releases
  $18D8 at 3161. The player spark on 3162 takes $18D8 and the hurt
  claim returns to $18D8 at 3187. As in the trial omitting the 3140
  explosion, the second batch starts at $18F8. The preceding dust
  and its fractions distinguish these two paths.

The [native reuse trace](p02-frost-reuse.md) records the corresponding
writers. The [$0B handler](../native-code/x3/x3-service-04b497.md)
distinguishes the tracking subtype zero from the ground dash subtype.
For the two measured calls, see the [native marker trace](p02-frost-spark.md).

## Recoil without an observation number

The last three trials include two further source checks for
`PlayerX3RecoilPresentation.cs` and `PlayerX1BusterTransitions.cs`.
After a non-held player visit, test `TakingDamage` and
`TakingDamageFrameCounter`. On a matching counter claim one record.
Keep it until the effect pass 17 updates later, or until the player
leaves recoil if earlier. This models occupancy only. It does not
advance the five animation cells or synthesize their images.

Only `age-5` reproduces all the entries below. At ages four and
six the slot and both fractions still match, while claim and release
move one visit early or late respectively. Each row compares
the additional host claim to the recorded small effect with the
indicated ID and subtype. Fractions are hexadecimal X/Y. Free is
the first observation in which the activity word is clear.

| Claim | ID/subtype | Slot | Fractions | Free | Elapsed |
| ---: | --- | --- | --- | ---: | ---: |
| 291 | 02/05 | $1958 | 90/80 | 313 | 22 |
| 721 | 02/05 | $1958 | 90/C0 | 744 | 23 |
| 787 | 02/05 | $1AD8 | 00/00 | 816 | 29 |
| 1415 | 02/05 | $1958 | 90/00 | 1437 | 22 |
| 1570 | 02/05 | $1958 | 90/00 | 1592 | 22 |
| 2254 | 02/05 | $1958 | 90/F0 | 2276 | 22 |
| 2838 | 02/05 | $1978 | 60/70 | 2860 | 22 |
| 2904 | 02/05 | $19B8 | 00/70 | 2929 | 25 |
| 3019 | 02/05 | $1958 | 90/B0 | 3041 | 22 |
| 3140 | 02/05 | $18D8 | 40/40 | 3162 | 22 |
| 3187 | 0B/00 | $18F8 | 60/80 | 3204 | 17 |
| 3565 | 0B/00 | $18D8 | 40/90 | 3582 | 17 |
| 3936 | 02/05 | $18D8 | 40/50 | 3958 | 22 |
| 4013 | 02/05 | $19B8 | 00/30 | 4044 | 31 |
| 4322 | 02/05 | $1958 | 90/60 | 4345 | 23 |

The age test is specific to the two ordinary hits in this route.
For implementation, check the actual player marker, equipment,
inhibition and available slot at the original call. Do not use the
recording's observation numbers as conditions. The results establish
sufficiency in the controlled playback. They leave foreground
priority, drawing, unrelated pool owners, other routes and X1/X2
open. No production engine files change in this experiment.

## Private reproduction

Use the [compiled fixture setup](p02-frost-piece-host.md#reproduction-and-limits)
with the pinned revision, including its .NET 9 output and the
original private X3 data. From `tools/parity` run
`python -B -m unittest test_x3_frost_piece_reservations` or
`python -B managed_x3_frost_piece_reservations.py --write`.
The host runs in five batches of three. Temporary builds live
outside Git. Keep the recording, WRAM, build output and ROM private.
