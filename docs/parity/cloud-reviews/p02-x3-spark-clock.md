# P02 · Player movement sparks on the first dash

The [dash clock](p02-x3-dash-clock.md) left 6,166 master clocks at
760. The player marker admits the short spark helper after the dust
search. Ground movement still costs 1,618 clocks. The helper adds
2,644 when slot eleven is the first free word. The short actor
immediately runs setup for 1,904. At 761 its first visible update
costs 330 beyond the already priced submission and tick.

The [spark clock](../../../XSharpShared/Engine/Parity/X3MovementSparkClock.cs)
distinguishes four actions. Recoil samples the player's current integer
coordinates even on retirement. Dash variants retain their anchor.
All four preserve the two fractions already in the slot. Upward dash
alone can reach submission directly from initialization. An action
mismatch precedes the marker test on subsequent visits.

| Full Frost export | Calls | Master clocks |
|---|---:|---:|
| Rightward dashes previously excluded by the spark marker | 14 | 34,060 |
| Their extra allocation work | 14 | 21,878 |
| Movement sparks across all dispatches | 553 | 258,314 |

The spark total includes 41 setups, 471 updates, 21 marker exits
and 20 action mismatches. The two recoil setups account for the
effects seen at 3187 and 3565 in the independent component study.
The complete export has no upward dash. Synthetic X3 USA controls
also exercise upward dash and a full pool.

Use `test_x3_movement_spark_work` and `test_x3_movement_sparks`
with the [private CPU export](p02-x3-player-tail-clock.md) and
`X3TaskClockCaptureTests`. The new fields and residuals leave all
earlier inputs and prefix charges intact across 5,541 rows.
The projected sweep has no unassigned work from 722 through 761.
The next active task at 763 enters restricted recovery and retains
38,204 clocks after the spark. Unassisted playback still diverges
at 734.
