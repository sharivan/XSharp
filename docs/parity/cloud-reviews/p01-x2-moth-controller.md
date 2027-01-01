# P01 · X2 player dispatch during air actions

The movement state alone could not identify the two airborne arm
shots, air dash, dash recovery, carried Speed Burner or Heart Tank
hold. The trace now includes the player's dash controller, whether
an airborne burner already received a player visit, and the active
pickup callback. The arm snapshot already distinguishes both shots.

The item first claims control after player movement. The two award
callbacks reset the timer while the hold continues. On the release
visit the item posts restoration after the held player dispatch.
The native comparison checks the pool gates, unique item, ownership
bit, acquisition code and post. It compares the saved action separately.
A generic freeze or an old trace missing the signal cannot prove a hold.

| Run | Player states | Effective actions compared | Newly covered | Saved actions compared | Differences |
| --- | ---: | ---: | ---: | ---: | ---: |
| Neons | 729 | 729 | 174 | 89 | 0 |
| Burner | 609 | 609 | 146 | 89 | 0 |
| Slope Jumps | 569 | 569 | 0 | 0 | 0 |

The raw movement comparison keeps its existing coverage of 555, 463
and 569 states. The first 189 observations of each blocked start have
no active player. The additional actions do not certify whole scenes.
