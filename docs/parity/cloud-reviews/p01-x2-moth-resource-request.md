# P01 · X2 resources selected before the next marker

Slope Jumps begins with object set 3 selected in the saved state.
The checkpoint default of 0 persisted for 428 states, including the
palette change at 358. The marker at 428 independently selected
object set 4 and ended that discrepancy.

The importer now binds the complete object, background and palette
selection from `$1F18..$1F1A` before actor admission. It requires a
matching stage, a live player in ordinary stage play, an available
package key and idle graphics tasks. A retired task can retain a count.
Activity is determined by the status bytes at `$40`, `$50`, `$90` and
the latches at `$F4` and `$F5`. The post survives between decoder jobs.

The scene comparison distinguishes a requested selection from one
observed with these tasks idle. A historical export lacking the new
observation cannot establish either. Both comparisons are independent
of transfer completion and of the displayed palette.

| Run | Requests equal | Idle keys equal | Active requests | Differences |
| --- | ---: | ---: | ---: | ---: |
| Neons | 729 | 635 | 94 | 0 |
| Burner | 609 | 566 | 43 | 0 |
| Slope Jumps | 569 | 537 | 32 | 0 |

Removing the new observation leaves all three trace streams unchanged.
The controls outside these runs still expose differences. In Gap Jumps
motion first differs at 2,185 and the requested key at 2,425. In Sea
Canthller those boundaries are 249 and 1,696. The comparison preserves
these failures. This does not certify an entire movie.
