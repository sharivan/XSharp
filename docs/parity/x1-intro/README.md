# X1 Intro enemy observations

The seven user movies are consecutive BizHawk 2.11 BSNESv115+ save-state
segments from USA Rev 1. The last 8192 bytes of low WRAM sampled for each
segment match the initial observation in the next segment. No input or RAM
edits were applied. This comparison does not establish whole-machine equality.

Use tools/parity/capture_x1_ride_armor_movie.py with --movie, --rom, --bizhawk
and --output CAPTURES/N for each clip in CLIPS order (0 through 6). Run
`python tools/parity/audit_x1_intro.py CAPTURES docs/parity/x1-intro`.
The original inputs, ROM and full memory dumps are external. Each numbered
file records its own movie and capture hashes. Frame zero precedes input.
Transitions contain frame, slot, type, bytes 1 and 2, unsigned X/Y in
1/256 px and signed horizontal/upward velocity words. Slot data before
initialization can be stale. Unknown IDs remain numeric. A null boundary
means it was not observed in the segment. Only the enemy pool is covered.

| Clip | Inputs | Observations |
| --- | ---: | --- |
| 0 | 2415 | Spiky, Gun Volt, Crusher, first Bee Blader |
| 1 | 703 | Ball De Voux, second Bee Blader |
| 2 | 1108 | Spiky and Bomb Been |
| 3 | 349 | Five Jamminger allocations |
| 4 | 1170 | Two continuing Jammingers and Road Attackers |
| 5 | 489 | Cars before Vile |
| 6 | 3107 | Vile sequence, including unclassified slots |

Both Bee Bladers use slot 0E68. The first is allocated at (2804,320)
on frame 2030, initializes at 2031 and disappears at 2411. The second
uses (3444,320) and frames 327, 328 and 685. Both transition through
the same phase/subphase pairs with different durations. The XSharp
BeeBlader class still lacks a controller. Do not hardcode these timestamps.

IntroMovieEnemyTests drives the production Jamminger controller from each
allocation, including inherited subpixels. Clip 4 continues at offset 349
without duplicating its initial state. The trace supplies player position
and the preceding camera rectangle. The test checks 632 active body updates,
including animation, phase, position and stored velocity, and retirement on
TAScar frames 202 and 222. It does not test weapon kills, event allocation,
the player's physics, or whole-stage replay.
