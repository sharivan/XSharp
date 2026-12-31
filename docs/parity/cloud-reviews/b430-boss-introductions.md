# B430. Repeated boss introductions

## X3 USA

A remembered officer room can exist before its speech. The room choice
(`$1FD9`), outcomes (`$1FD8`) and speech history (`$1FB2`) have separate
lifetimes. Use the following tests at the actual introduction request.

| Body | Read | Set | Mask | Message |
|---|---|---|---|---|
| Bit, $46 | $07:90B4 | $07:90C6 | $04 | $38 |
| Byte, $47 | $3C:C5BF | $3C:C5D1 | $08 | $35 |
| Vile Mk-II, $49, stage 9 | $07:9551 | $07:9563 | $10 | $1A |

`test_x3_boss_introductions.py` exercises each gate for all 256 initial
values with the opposite room byte. The first request latches the bit
before calling the effect allocator, including when all slots are full.
After the window clears, the first health unit arrives on fill visit 2.
A repeat bypasses the window and grants it on visit 120. Both grant one
unit every two visits and release control two visits after the 32nd unit.

The complete armor entry reaches this decision on body visit 65.
The Doppler fortress body ($63, stage 14) still requests $1C on visit 64
with all three bits set. Its opening remains independent.

### Persistence

The CPU keeps the three bits on the life path through $00:9D1C.
With zero remaining lives it also retains them through $00:A17C,
password confirmation, the return to selection and the two exercised
selection routes. This control supplies input and substitutes hardware,
wait, drawing and sound services. The new session clear at $00:9995
resets the byte. XSharp keeps the three flags in the session and imports
them independently from story state. They do not change the Zero or saber
flags.

### Engine checks

Before the change all six packaged cases failed. Each officer used the
presence of a saved room as the history test, and Vile never marked his
first window. A separate baseline with $10 already supplied still opened
Vile's window in both slot modes.

`X3BossIntroductionStageTests` supplies the approach camera, player and
campaign conditions. It runs the stage 2 room with either officer, forcing
the two conflicting history and room combinations for each. It checks
window presence, input lock and every health grant through release.
The stage 9 cases cross the door, observe $1A, reload the packaged level
and cross again in both slot modes. They check the silent 120-visit wait,
32 increments and music request at release. The reload isolates retention
from the death animation. The CPU tests cover the life counter separately.

The selected Release run passed 305 tests. The native run passed 50 tests
across these gates, neighboring X3 controllers and the checks below.

## Other routes examined

* X2 roaming Agile, Serges and Violen already use mask $20 in their own
  room records ($1FD6 through $1FD8). `X2HunterEncounter.FirstMeeting` and
  `X2HunterSelection.MarkSeen` handle those records independently. The
  roaming checks and bank $29 Violen checks remain green.
* X1 fortress armor and its companion have a separate first-entry path.
  `test_x1_fortress_window.py` and `test_x1_fortress_ambush.py` exercise
  its scroll, animation and wait behavior with supplied window inputs.
  The controls do not establish a universal rule for all X1 dialogue.
* The X3 Sigma and Kaiser report is B429. No introduction mask from
  this table is applied to their requests.
