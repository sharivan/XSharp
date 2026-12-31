# P02 · Frost Shield command timing before the first lost update

The independent packaged run emitted 22 of 36 X3 command IDs between
13 and 733. Ten ground dashes, two landings and two shoulder changes
were absent from the request stream. Dash and landing played the
generic aliases directly.

## US X3 CPU observations

| Event | Request site | Command | Checks |
| --- | --- | --- | --- |
| Ground dash | `$04:8A3A` | `$0A` | 80, 115, 146, 332, 364, 398, 436, 474, 514, 539 |
| Jump | `$04:8470` | `$08` | 81, 496 |
| Shoulder change | `$04:AD81` | `$03` | 90, 112 |
| Landing | `$04:85D5` | `$09` | 105, 510 |

A first pass through the ordinary dash, landing and shoulder handlers
recovered 13 of the missing 14 requests. At 80 a simultaneous dash
and jump bypassed the ordinary dash handler. The outgoing controller
issues the dash request before the jump's first moving update.
The next tick issues the jump. A held dash without a new edge only
issues the jump. X1 and X2 keep their previous paths.

The shoulder reset occurs on a new special weapon. Crossing the Buster,
returning to it with both buttons, holding an existing choice and
direct menu selection are separate paths. The CPU test includes
a sparse list, an empty list and movement in both directions.

## Queue and display timing

The command queue starts at the two equal positions in the saved
BK2. Each admitted request advances the writer by two bytes modulo 32.
Each ready normal interrupt consumes one pending request. The timing
branch tests the command ID. The second byte and the resulting audio
are outside this check. No audio device is opened.

Two shots on 290 request `$38` twice. The next task adds `$2C,$23`
after the remaining shot. Task 721 adds `$2C,$23,$13`. All 36 requests
and consumptions agree through 733. The [display test](p02-x3-sprite-submission.md)
now starts each task with a fresh 8 KiB buffer. It checks and supplies
the ordinary scheduler entry, saved words, propagated video counter,
active event IDs, six sprite queues, palette requests, DMA lengths,
[occupancy and camera claims](p02-x3-starting-links.md), and pending
commands. No copied per-task WRAM initializes that buffer.

The three interrupt anchors still agree. The pause and pre-camera
actor jobs still use measured inputs. This does not establish
independent replay past 734 or audio parity.

Run `test_x3_frost_command_queue`, `test_x3_player_shoulders` and
`test_x3_frost_shoulders` with Python 3.14 under `tools/parity`.
The Release filters are `X3MovementCues` and
`X3FrostSubmissionOrderTests`.
