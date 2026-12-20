# Bubble Crab in the stage 03 room

X2 event `1E/00` in the existing stage package registers a dormant boss.
The second door admits it after crossing. The original event coordinates
identify the encounter. The body derives the actual entry position from
the camera page. Stage 12 still needs a teleporter route. See the
[room review](../../encounters/X2-BubbleCrab.md) and the
[controller review](../X2-BubbleCrab.md).

## Evidence and implementation

- [Timing](Timing.md) covers the group 33 animation clock and barrier.
  The actor and the linked receiver use separate turns. An idle distortion
  program can leave a visible, solid barrier. The last burst turn releases
  protection immediately. Missing or removed child slots cannot leave the
  body protected. Small object 1C uses selectors 15 and 16 (hex) for the
  landing and summon requests at 07:C21E and 07:CA94. The small pool
  dispatch at 04:D924 indexes 06:EA05.
- [Contact](Contact.md) identifies the independent body, hurt and barrier
  rows. The receiver tests player contact before weapons. Ordinary Spin
  Wheel breaks a fresh barrier and takes three HP from an exposed body.
- [Terrain](Terrain.md) includes both floors and the moving water target
  sequence. The engine queries the active room's water source for world
  collision and Speed Burner samples. A translucent surface approximates
  the water. The background and palette pipeline still need visual checks.
- [Shots and summons](Projectiles.md) includes the spread defeat path,
  allocation and shield ownership. Diving crabs approximate Cx4 normalization.
- [Art](Art.md) covers 63 poses, hotspots and the barrier source. The
  stable shield uses a complete frame and distortion samples individual rows.
  The atlas digest alone cannot prove final on-screen composition.

## Regression

The packaged test `X2/03 3 bubble-crab` in `tools/Test-Regressions.ps1`
walks from checkpoint 3 with the X2 profile. A muted run without a runtime
ROM produced the following observations, relative to the test start.

| Update | Observation |
| --- | --- |
| 295 | The door closes and the fight owns the player lock. |
| 296 | The body starts at (4048, 512). Water starts at 752. |
| 326 | The body lands at (4048, 687.375), retaining the fractional byte. |
| 467 | The challenge ends. Water at 624 submerges X. |
| 547 | The two-turn HP timer starts. |
| 613 | The player regains control after 32 increments. |
| 631 | The linked barrier has 35 HP. |
| 862 | The test observes a live child after the burst and restore check. |
| 2239 | The boss has retired, the defeat event fired once and no shots or barrier remain. |

The test uses an actual buster lemon, controlled Spin Wheel damage probes
and GodMode after introduction. It compares twelve updates before and after
reloading the burst. Later action choices depend on the random stream.
This is a deterministic integration test. Full input-only movie parity,
native slot contention, exact Cx4 rounding, the room wait gate and rendered
frame comparisons remain open.
