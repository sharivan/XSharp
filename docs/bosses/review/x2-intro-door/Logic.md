# X2 Intro Stage horizontal door

The supplied US X2 image has SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Addresses below are
LoROM addresses. Coordinates, event indexes, dimensions and update counts
are decimal. This is a static review of the source routines and the exported
map. It does not establish an emulator frame trace.

## Placement and dispatch

The 13 X2 packages contain one type 0 event with ID `$06`. In
`X2/00.xlevel`, `events/native.json` entry 71 is at (7304,759), with
parameter `$80`. Checkpoint 2 starts at (7304,0) with camera (7168,0).
Event 72 is type 3, ID `$0E` at (7296,864) in the next room.
In the package preceding the fix, entry 71 had no matching entity.

The table at `$00:F59A` selects `$00:F5EA` for ID `$06`. The JSL
dispatches to `$01:DC93`, which indexes the state table at `$01:DC99`.
The adjacent ID `$07` enters `$01:DF49`, the separate vertical family.

| Mode | Routine | Action |
| --- | --- | --- |
| `$00` | `$01:DCA3` | Keep event Y in +$1A. Select descriptor `$06:E361`, assembly `$1B`, script 2. |
| `$02` | `$01:DCD1` | Check player eligibility and overlap. Hold the player, save Y speed, clear active pools, reveal foreground and issue opening commands. |
| `$04` | `$01:DD4F` | Advance the opening script until marker bit 7. Reveal the foreground again. Set descent speed and vertical camera requests. |
| `$06` | `$01:DD7D` | Advance player Y and compare camera Y with the requested minimum. On equality enter closing, select script 3 and move only the door sprite down 16 pixels. |
| `$08` | `$01:DDBB` | Advance the closing script until marker bit 7. Write the closed pattern at the saved origin, release holds, restore player Y speed and retire. |

## Activation and state changes

The predicate at `$01:DCD1` is
`($0A08 == 0 || $0A43 != 0) && overlap`. In particular, the branch at
`$01:DCD9` goes to the return at `$01:DCE8`. The first field is player
+$30, set during damage at `$08:D969` and in other unavailable states.
The second is the blinking timer at +$6B. `$08:95DF..95F8` updates visibility
and clears +$30 at expiry. The door can activate while blinking.

The overlap call at `$01:DCE0` passes the player slot `$09D8` to
`$08:D865`. The four descriptor bytes at `$06:E361` are `00 00 0C 0D`.
Test integer body positions with shared edges included, using the player's
current hitbox against the rectangle centered at (7304,759) with horizontal
radius 12 and vertical radius 13. A fixed 13 by 13 pair of radii grants one
extra horizontal pixel. There is no facing or downward-speed check here.

`$08:DC64` requests held state `$18` and saves the prior state. The
door copies the player's vertical speed at `$09F4` into door +$1C and
sets the six hold bytes `$1F25..1F2A`. Calls at `$01:DD1B..DD2A`
clear enemy, hostile shot, effect and player shot slots via
`$08:DDF6`, `$08:DF05`, `$08:DEE9` and `$08:DF21` respectively.
The last routine also resets player weapon state. The opening sends
`$F6` with Y=1 and `$F1` through `$00:84FB`, then `$36` through
`$00:8549`. Closing uses `$37` for a negative parameter byte and
`$36` otherwise. The high bit is tested for the close cue. No direct
boss spawn call occurs in this handler.

## Foreground

`$01:DE92` reads six little-endian map IDs at
`$06:E365 + 12 × (parameter & $7F)`. They are all zero for this door.
The writes visit X offsets −16, 0 and +16 first at the original Y, then
at Y+16. `$01:DDF3` instead reads three words at
`$06:E375 + 6 × stage` and repeats each map on both rows.
Stage zero uses `$16, $17, $18`. Each write uses `$08:CBCD` and
queues graphics through `$00:B69A`. The two rows occupy map columns
455–457 and rows 47–48. All writes use saved Y even while the closing
sprite is displaced. The existing horizontal `BossDoor.Panel` ordering
accepts these six IDs directly in row-major order.

## Crossing and camera

At `$01:DD65` the player receives native Y speed `$FF40`. The
vertical integrator at `$00:DA02` subtracts that signed 8.8 value
from the subpixel position, giving **+0.75 pixel downward** per update.
The accumulator retains fractions. The movement call precedes the
comparison on every crossing update, including the one that starts
closing. X is not advanced by this handler.

`$01:DD6B..DD79` writes saved Y + 8 = **767** to requested minimum
Y `$1E78` and `$0510` = **1296** to requested maximum Y `$1E7E`.
These are two scroll-space limits. No horizontal limits are written.
The comparison at `$01:DD89` waits for current camera Y `$1E60`
to equal the current requested minimum `$1E78`. The normal camera code
uses direct page `$1E58`. `$00:E0D0..E103` clamps to effective bounds
before `$00:E1E6..E26C` updates the vertical bounds. A requested minimum
above the current scroll advances the effective minimum by the transition
step, capped at the request. See the [X2 boundary study](../../../physics-camera-bound-transitions.md).

The map also contains event 68, a separate camera lock at (7248,792)
with size 96 × 104. It requests minimum Y **768**, minimum X 6688
and maximum X 7648 in world coordinates. Keep this later request
distinct from the door's initial Y target. Event 70 changes the palette
at Y 704 before the door. Treating the door as an axis swap of the
vertical entry would use horizontal speed `$0074` and duplicate the
requested minimum into both limits, unlike the original crossing.

On the final marker the code at `$01:DDC8` restores the panels, calls
`$08:DC9C` and `$08:DCDD` (including the normal living-player
request for state `$1E`), clears the six hold bytes, restores saved
`$09F4` and calls `$00:DB5C`. A separate check is needed for native
boss admission, post-door camera-lock timing, and exact live presentation.
