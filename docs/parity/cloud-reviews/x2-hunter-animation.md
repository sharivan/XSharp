# X2 roaming Hunter animation

The three requests at $04:B7DD can be made in every Hunter room. The [room selector](x2-hunter-rooms.md) adds the first matching index to the graphics base for the current stage. The load rows for Agile and Serges point to common art groups. Violen already has the group used in stage nine.

The local build follows the object directory, the two palette rows, each frame assembly and the relative redirects of each animation program. The three additional groups have distinct shapes.

| Group | Purpose | Tiles loaded | Poses | Selectors |
| --- | --- | ---: | ---: | ---: |
| $43 | Agile | 224 | 18 | 8 |
| $45 | Agile's blade | 17 | 14 | 2 |
| $7C | Serges | 174 | 28 | 14 |

$2A:FE90 splits the blade upload across two rows. Eleven tiles start at the selected destination. Six more start sixteen tiles later. A contiguous 17-tile bank would drop part of the second row. The private extractor leaves the five intervening addresses empty and the test checks that no frame references those addresses.

$08:C690 selects the first record immediately. $08:C673 decrements a byte before deciding whether to move to the next record. A starting count of zero lasts 256 visits. End markers can jump back to an inner record. The cursor keeps the flags used by the body and projectile controls independently of the pose.

`test_x2_hunter_animation.py` and `X2HunterAnimationTests` compare the countdown, flags and pose on 320 visits for each of the 24 selectors. The three absent bank checks failed before adding the optional extraction. Adjacent controls cover an initial zero, invalid poses, invalid loop targets and truncated records. The result covers individual animation programs. Scene order, collisions, camera and timing of a live attack still require separate checks.
