# Logical replay of the 39 recordings on 29 December

The frozen Linux host replayed all 38 saved starts. Offline comparisons
had full low WRAM references for 25 recordings. Thirteen X1 inputs have
only the replay side of this run. The reset recording has two original
references and still lacks an unassisted XSharp startup.

| Game | Recordings | Paired | Host only | Failed | Host states | Paired states | All six |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 22 | 9 | 13 | 0 | 31,247 | 12,441 | 6 |
| X2 | 11 | 10 | 0 | 1 | 32,723 | 32,723 | 1 |
| X3 | 6 | 6 | 0 | 0 | 11,455 | 11,455 | 3 |
| All | 39 | 25 | 13 | 1 | 75,425 | 56,619 | 10 |

All six requires position, velocity, camera, controller family, image
and timer on **every** sample. The [27 December measurement](handoff-2026-12-27/movies.md)
had all six on 18 recordings and the same total of 75,425 host states.
The lower figure here includes gaps in original coverage and an earlier
observer. An unavailable reference gives no evidence of regression.

The test host and comparator were frozen before the later observer
changes in this branch. The private manifest identifies the host by
SHA-256 `00d6441f0ef48b7e6a8675c3622060b73085667c5b03e49ee4577cc454e2e622`.
Do not combine rows from this run with a later build. The exporter
counted 13,565,291 actor observations including 5,442,521 logical
observations and 561,891 hidden sprites. These are observations across
time, not distinct identities.

## First differences and missing readings

States include sample zero, even on rows where no host state could be
read. A number marks the first differing sample. An asterisk means
the field also has missing samples. “all” means equal throughout and
“partial” means equal wherever read with at least one gap. A dash means
no comparison. The last three columns count comparisons between linked
actors in the same layer, including missing order information. A pair
can recur on many samples. A zero count does not prove coverage of all
actors. Slots are linked by address and selector without proof of
generation, identity or all inactive records.

| Game | Movie | Source | States | Position | Velocity | Camera | Action | Image | Timer | Order equal | Order different | Order unread |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | Iceless | paired | 419 | all | all | all | all | all | all | 298 | 0 | 220 |
| X1 | Kuwanger Stage (after Iceless) | host only | 1,410 | — | — | — | — | — | — | — | — | — |
| X1 | Kuwanger Stage (before Iceless) | host only | 1,342 | — | — | — | — | — | — | — | — | — |
| X1 | Kuwanger Stage (elevator) | host only | 1,574 | — | — | — | — | — | — | — | — | — |
| X1 | Kuwanger Stage | host only | 1,685 | — | — | — | — | — | — | — | — | — |
| X1 | Penguin Fight | paired | 3,254 | partial | partial | 3239 | partial | partial | partial | 16,017 | 0 | 8,926 |
| X1 | Penguin Stage (begin) | paired | 992 | partial | partial | all | partial | partial | partial | 6,513 | 0 | 2,290 |
| X1 | Penguin Stage (capsule) | paired | 1,610 | all | all | all | all | all | all | 6,097 | 0 | 15,284 |
| X1 | Penguin Stage (ending) | paired | 839 | all | all | all | partial | all | all | 4,040 | 0 | 1,797 |
| X1 | Penguin Stage (entering the cave) | paired | 2,839 | all | all | all | all | all | all | 17,803 | 18 | 4,880 |
| X1 | Penguin Stage (non stop ostrich) | host only | 702 | — | — | — | — | — | — | — | — | — |
| X1 | Penguin Stage (post capsule) | paired | 733 | all | all | all | all | all | all | 4,161 | 0 | 2,866 |
| X1 | Penguin Stage (ride armor) | paired | 605 | all | all | all | all | all | all | 1,669 | 0 | 1,361 |
| X1 | Penguin Stage | host only | 2,745 | — | — | — | — | — | — | — | — | — |
| X1 | X Physics Collision Regresion in XSharp | paired | 1,150 | all | all | all | all | all | all | 176 | 0 | 88 |
| X1 | X1 Intro Stage (Jamminger area) | host only | 350 | — | — | — | — | — | — | — | — | — |
| X1 | X1 Intro Stage (TAScar) | host only | 1,171 | — | — | — | — | — | — | — | — | — |
| X1 | X1 Intro Stage (Vile) | host only | 3,108 | — | — | — | — | — | — | — | — | — |
| X1 | X1 Intro Stage (cars before Vile) | host only | 490 | — | — | — | — | — | — | — | — | — |
| X1 | X1 Intro Stage (falling floor area) | host only | 1,109 | — | — | — | — | — | — | — | — | — |
| X1 | X1 Intro Stage (ultil first Bee Blade) | host only | 2,416 | — | — | — | — | — | — | — | — | — |
| X1 | X1 Intro Stage (ultil second Bee Blade) | host only | 704 | — | — | — | — | — | — | — | — | — |
| X2 | Basic Movements | paired | 6,843 | 2006\* | 2166\* | 2006 | 2165\* | 2007\* | 2006\* | 6,246 | 2,723 | 7,593 |
| X2 | Chop Register Floor Travel With CSG | reset | 7,601 | — | — | — | — | — | — | — | — | — |
| X2 | Gap Jumps | paired | 4,187 | 2185 | 2185 | 2185 | 2192 | 2192 | 2185 | 6,212 | 2,118 | 4,349 |
| X2 | Gator Capsule | paired | 7,396 | partial | partial | all | partial | partial | partial | 8,072 | 5,049 | 3,210 |
| X2 | Moth Stage (begin with burner) | paired | 798 | partial | partial | all | partial | 341\* | partial | 1,127 | 693 | 639 |
| X2 | Moth Stage (begin with neons) | paired | 918 | 484\* | 484\* | 484 | 535\* | 484\* | 484\* | 1,965 | 1,170 | 1,168 |
| X2 | Moth Stage (capsule) | paired | 1,469 | 934 | 934 | 1126 | 945\* | 604\* | 604\* | 1,118 | 8 | 0 |
| X2 | Moth Stage (reaching the capsule) | paired | 968 | 105 | 116 | 105 | 116\* | 116 | 105 | 1,397 | 627 | 793 |
| X2 | Moth Stage (slope jumps) | paired | 569 | all | all | all | all | all | all | 1,725 | 666 | 718 |
| X2 | Sea Canthller | paired | 6,087 | 249\* | 249\* | 249 | 547\* | 281\* | 239\* | 37,860 | 93,603 | 34,515 |
| X2 | Stag Final Climb | paired | 3,488 | 216\* | 216\* | 216 | 364\* | 219\* | 216\* | 1,362 | 406 | 392 |
| X3 | Catfish Stage (begin) | paired | 1,355 | 538\* | 538\* | 538 | 541\* | 538\* | 538\* | 8,326 | 2,730 | 3,075 |
| X3 | Catfish Stage (climbing to body armor) | paired | 1,364 | 155 | 155 | 155 | 173\* | 163\* | 155\* | 1,931 | 1,448 | 1,184 |
| X3 | Catfish Stage (heart tank) | paired | 482 | all | all | all | all | all | all | 16 | 0 | 0 |
| X3 | Catfish Stage (neons to heart tank) | paired | 702 | all | all | all | all | all | all | 517 | 559 | 98 |
| X3 | Frost Shield | paired | 5,516 | 734 | 795 | 734 | 762\* | 736\* | 734\* | 15,575 | 23,849 | 9,283 |
| X3 | Tornado Fang | paired | 2,036 | all | all | all | all | all | all | 6,248 | 5,574 | 3,593 |

## Follow-up

* P01 has 189 unavailable player positions at startup. Of the remaining
  positions 295 agree and 434 differ. Inspect the return at 484 and the
  second interruption at 491 before interpreting later movement.
* P02 has 734 equal positions and 4,782 differences. The first timer
  difference occurs on 734. The first velocity difference is later, at
  795. Recheck the later holds even if the first interruption is fixed.
* P03 preserves all 839 positions, velocities, camera positions, image
  cells and timers, including 286 and 527. The frozen observer could not
  classify 202 actions from 608. The [continuous route](x1-penguin-end-boundary.md#continuous-ending)
  and newer actor observations remain separate evidence.
* P04 includes 18 same-layer differences on the X1 cave entrance despite
  six matching player and camera fields. Sea Canthller contributes 93,603
  same-layer differences. Check link identity, activation and timing
  before attributing these differences to the renderer.

Use the [packaged runner](movie-scene-trace.md#running-the-logical-host-without-a-graphics-device)
on a fixed Release build with private X2 and X3 capture directories.
The retained X1 references are offline evidence. New X1 observations
require Snes9x. No pixels were rendered by this host. Per-piece OAM and
tile priority, unmapped fields, and complete actor state from the initial
sample remain unverified. No recording was added to the verified registry.
