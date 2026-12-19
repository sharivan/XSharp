# Overdrive Ostrich runner pair

This controller follows event `35` roles `04` and `02` in the supplied X2 US
source with SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Addresses
below refer to this revision. The runners share a track in `7F:CD97..CD9B`
and the body reads the completion flag and position in `7F:CD90..CD95`.

## Host contract

Call `Initialize(output)` for `OpeningRunner` or `ReturningRunner` emitted by
`OverdriveOstrichControl`. On each admitted runner update call
`Advance(input)` with the current camera, player and logic counter. Supply
the single non-null result as `ApproachResult` on the next body mailbox read.
Use `admitChildImmediately: true` if role 02's allocated slot is still due
on the role 04 crossing update. The default admits it on the following pass.
The host determines whether initial setup and the body's mailbox read happen
earlier or later than the runner in a given pass.

`Visible` gates the active role's `Group`, `Script`, `Frame`, `Origin` and
`Right`. `Scale` is the raw role 02 scale word. `TrailVisible` gates the old
role 04's final group `4B` frame and location during overlap. `DustOrigin`
is meaningful on `Dust` updates only. `Sound` is zero absent a cue.
`Velocity` reports the original motion fields. The screen displacement
also includes the separate camera projection.

## Evidence

| Local source | Behavior |
|---|---|
| `08:E6F9..E707`, `08:E818..E886`, `08:F0C3..F151` | Role 04 receives flag 1 on opening, 0 on return. The body takes the opening position and direction. The return route uses the published Y and the player's then-current X. |
| `08:F160..F1F8` | Choose right when player X minus spawn X is nonnegative as a signed word. Initialize Y to camera top + 134 and horizontal motion to ±8 pixels. Countdown includes setup, one update on opening and 120 on return. Seed the track at camera left or 1024 pixels farther right. |
| `00:D21B..D227`, `08:F1F9..F2BB`, `00:D9AF`, `08:F625..F643` | Event dispatch shifts ID 35, clearing carry. Integrate the shared track, compensate the camera delta and quarter the signed difference from camera left. Apply ±8 again to the projected runner. Opening requires X strictly over camera left + 184. Return crosses the live player at equality when moving right, strictly below when moving left. The old role counts down three updates. |
| `08:F538..F559`, `08:F5E3..F624` | On logic counters divisible by four request dust at projected X and Y + 8 before the ordinary movement. |
| `08:F2C9..F36D`, `08:C673/C690`, `2F:CE07..CE92` | Group 4B script 4 loops images 21..26 at four updates each. Group 4A script 0 uses 6, 6, 9 and a terminal marker. The next dispatch selects script 1, image 3 and sound 73. Role 02 uses logical shifts on the inherited track and skips its first two submission checks. |
| `08:F36E..F3EA`, `00:D859..D884`, `00:D98D` | Reduce the scale word from 2A00 by 0180 down to 1000. Test the prior visibility result. While visible, subtract 0010 from upward speed starting at 0600, then move. Submission accepts integer X offsets −32 through 287 and Y offsets −16 through 239. On the next dispatch after leaving that window, latch integer coordinates and wait 30 updates before signalling the body once. |

## Stage 07 and regression boundaries

The packaged `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel` starts the
player at (128,4864) and camera at (0,4864) in `level.json`.
`events/native.json` places the type 3, ID 35 body at event 99, (6184,908)
and the type 3, ID 3E rocket at event 122, (7424,5040). IDs are hexadecimal.
The rocket's `01:CC95..CCD7` transition preserves the player's horizontal
screen offset relative to a new camera at (5984,0), sets player Y to 96,
writes effective horizontal limits 0..7680, requests 6048..7680 and sets
vertical limits 0..792. `01:CCDB` waits for player Y of at least 768.
The runner consumes the live camera after this transition.

The tests freeze a synthetic camera at (6048,792). Setup plus 89 movements
place role 04 at (6234,926). Role 02 projects X to 6226, then reaches Y
775.0625 on movement 30. With next-pass child admission the single mailbox
result is (6226,775,true) on admitted update 174. Other cases cover both
return directions, moving camera, window edges, immediate child admission,
save continuity and optional source hashes via `XSHARP_TEST_ROM_X2`.

This is a static source reconstruction. Slot allocation success and cleared
fraction fields are assumed. The host owns slot ordering, scene admission,
camera follow, rocket transition, body logic, terrain, effect capacity, audio,
sprite scaling and display. The controller generates no graphics. The packaged regression checks the handoff to the boss. A full-scene emulator
timing comparison is still pending.
