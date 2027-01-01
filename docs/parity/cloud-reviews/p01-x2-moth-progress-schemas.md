# P01 · Slope Jumps diagnostic compatibility

The initialized X2 Moth [progress check](../x2-moth-progress.md) rejected
the current replay at state zero. The timing record now includes the
READY owner. This start has no READY owner. The only new value accepted
in this record is a null `readyTask`. Earlier records omit the key.

A second failure appeared after all 569 states passed the timing check.
The enemy routine aggregate originally covered 224 hanging Reploid and
94 robot samples. The [shield update](p01-x2-moth-shield-release.md)
added both the Disk Boy shield mode and the enemy draw request metric.
Current reports must have 497 exact routines. The checker still verifies
all 318 original routines by selector and now checks 178 active shield
routines and one release separately.

For a report predating both additions, the stored count must be 318.
Re-reading that trace must yield 318 matches and exactly 179 explicit
missing shield modes. The output reports `shieldRoutines` separately
from the original 53,078 comparisons. Mixed coverage fails.

Two local PackagedStage replays exercised the timeline, scene, animation
and actor observers against the paired recording. Both matched the
original 28 scene and seven animation fields on all 569 states, 5,767
occupied slots and 888 active palette clocks. The current replay added
179 exact shield modes. The earlier one had none available and still
differed on 50 enemy draw requests outside this check.

These component checks do not attest a LevelSmoke launch. The full
gate still requires its original launch receipt and a matching trace
digest. No whole-scene claim follows from these counts.
