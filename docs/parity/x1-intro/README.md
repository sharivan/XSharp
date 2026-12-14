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
## Crusher drill cycle

The first clip records carrier 0E68 and head 1428. The fixture starts with
the first patrol dispatch at frame 1420 and ends on retirement dispatch
1671. Frame 1672 frees both slots. Repeated logic counters retain the
previous pose. No global slowdown policy is inferred.

The regression uses the actual motion and terrain resolver with a controlled
three-layer surface at 368, 384 and 400 and fixed continuation/stop random
choices. Initial body and head fractions come from independent slots. It
checks carrier position including subpixels, velocity, action, drill step,
image and integer head coordinates. It does not validate full-level RNG,
the runtime map patches, or the player's trajectory.

- $82:98A9 copies the shake position to the head via $82:9995.
- $82:875F allocates the chain before the first movement update.
- $82:8780 and $82:87B7 use the same airborne byte as terrain. The latter
  decrements it even after pulling the body. A landing clears it again.
- $82:8AA9 clears tile replacement flags before the next movement.
- The head signals the carrier before its dispatch. Frame 1598 enters
  rebound and frame 1641 begins retrieval. At 1671 the head still moves
  but $82:9710 skips the carrier update outside the 64-pixel margin.

## Road Attacker

The first pair at $0EE8 and $0F28 in TAScar continues into cars before Vile.
The fixture covers 1,132 consecutive samples (81..1170 and 1..42). The last
sample precedes retirement. The test supplies player X, the previous rider flag,
four damage events, four random choices and the two floor heights. It compares
both images, suspension displacement, HP, timers for shooting, substate, phase,
position and velocity. This isolates the controller from player collision,
weapon damage, global random ordering and level spawn timing.

- $81:D551 dispatches pursuit, coasting, stopped chassis, destruction and hit stun.
- $81:D74C integrates before limiting speed. The wait lasts 32 updates and
  the turn lasts 20. The terrain check at $81:DC05 uses probes 32 and 64 px ahead.
- $81:D815 and $81:D9A2 refresh the 255-tick timer with a rider present.
- $81:DDE0 advances compression and rebound with different intervals.
- Rebuild animation metadata with EnemyExtractor using the supported X1
  revision, --animation-assembly 1F --animation-count 18 and --output pointing
  at RoadAttacker.animations.json. The movie capture uses USA Rev 1.

Remaining checks include the special placement with companion 1B, native
spawn rejection, ride contacts, debris and the complete player trajectory.
