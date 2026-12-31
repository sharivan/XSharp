# P02. Live Catfish pool visits

The Frost Shield CPU observer at `$00:D957` records occupancy as each
walker reaches its slot. Reading every pool before the update misses
60 masks, first the new effect at 115. Reading every pool at the end
misses 96 masks in 87 updates, first the retired camera markers at 103.
The [timing calculation](p02-x3-phase-margin.md) also needs the
hidden records that never reach a draw queue.

`X3FrostActorWalk` reads the game pools at both ends of the update.
The player can reserve weapons and their companions before those
passes. Enemies reserve small effects before the effect pass. A
self-releasing record still received its call. The projectile and
recovery pools run before the enemies, and new camera placements are
too late for either the enemy or the marker pass. The last pass reads
the fixed armor activation bytes.

The test rebuilds each ordinary visit mask, family, dispatch stub and
target. The eight masks and calls go into the CPU cost calculation after
the comparison. The package supplies the trigger selectors by origin.
The CPU export supplies service inputs inside the dispatched bodies.
The ten restricted or incomplete sweeps around health recovery keep
their dedicated path.

| Pool start | Calls through 733 |
| --- | ---: |
| `$10D8` | 638 |
| `$0B48` | 51 |
| `$1318` | 422 |
| `$1518` | 70 |
| `$0D18` | 937 |
| `$1818` | 3,472 |
| `$1D18` | 745 |
| `$0AE8` | 1,422 |

All 711 ordinary sweeps and 7,757 ordered calls agree in the Release
package. The adjacent selection passed 200 tests. The previous export
passed 199 and skipped the new destruction-cost sensitivity test.
The ordinary playback still advances one update early at 734.
