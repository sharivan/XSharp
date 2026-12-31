# P02. Catfish destruction and first fragment visit

## US CPU

The actor clocks previously left 51,466 intrinsic master cycles at
sample 291 and 46,640 at 721. The latter was the last unpriced visit
before the missed display at 734. The CPU replay in
`test_x3_fragment_start.py` keeps the original Frost Shield inputs and
uses separate edited cases for pool occupancy, command pan and unusual
fragment selectors.

| Sample | Crablaster | Four ice launches | Four shell launches | Still unpriced |
| ---: | ---: | ---: | ---: | ---: |
| 291 | 21,408 | 12,752 | 12,376 | 4,930 |
| 721 | 21,512 | 12,752 | 12,376 | 0 |
| 787 | 31,848 | 12,752 | 12,376 | 0 |

The two lateral sparks account for the remaining work at 291.
At 721, the event-backed body at `$0D58` enters `$07:B7CB` with seed
53,977. Each `$02:D96D` call draws orientation before checking the
effect pool. `$04:D6E0` queues command `$2923` before the fifth search.
The Catfish selector at `$06:BC26,X` chooses recovery row seven.
`$04:D5E5` draws once even when every stage slot is occupied.
`$02:D917` retires the actor and clears its event flag.

The resulting seed 4,532 feeds the first `$02:FD23` call. The four ice
visits cost 3,188 each. The four shell visits enter `$02:FD2B` and cost
3,094 each. Each ordinary setup advances the seed twice, reading the
two signed speed tables in order. A high selector retains both speeds
and gravity. `$02:FD94` returns before the integration branch, which
takes over at 722. The full-pool controls exercise zero, one, four and
five free effect slots. The command checks straddle both signed limits
with audio output muted.

## Engine checks

The optional `FragmentStarts` and `CrabBreaks` projections keep all
5,541 prior JSONL records unchanged after those fields are removed.
The continuous and continuation rows contain 148 launches and 13
destructions. The separate CPU windows repeat 12 launches and two
destructions. The Release tests compare the complete retired actor,
every allocated record including retained fractions, queue, command,
occupancy masks, random state and CPU cost.

The 721 updates through sample 733 now leave 870,718 master cycles of
actor work unpriced, down from 963,894. Of these updates 443 have no
remainder, including every one from 664 to 733. The checks still use
observed CPU inputs. Independent playback still advances early at 734.

The 113 Python checks passed. The selected 163 Release checks passed
both with the previous export and with an export regenerated using
`--complete-frost`.
