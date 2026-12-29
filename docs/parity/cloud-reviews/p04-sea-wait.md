# P04 · The Sea Canthller gate owns the first timer difference

On display **239**, the compiled wait controller already holds the correct
image and timer, **27/4**. The movie trace still reports the earlier fall
cell **27/2**. The first displacement difference has a separate cause.
There is no player call on **249**. Advancing on that display applies
one extra gravity step. The first five missed calls together move the
ground transition from 286 to 281 in the every-display control.

This addresses the first X2 stage 03 differences in the December 27
movie handoff. Both runs of the compiled fixture use `b278f85d` with
`X3GravityWellLightTests.cs` excluded from the private test build after
CS0103. The controls verify source hashes against portable symbols and
check assembly identities.

## Which controller owns the display?

The [observer](../../../tools/parity/linux_x2_sea_timing.py) samples the
archived start and 660 inputs in BizHawk 2.11, BSNESv115+, Linux. It
records 20,401 execution callbacks plus four polling sites summarized
as first time, count and last time at the following callback. Display
numbers count inputs from one. The [original emitter run](b158-emitter.md)
and this muted run agree on all 390 low WRAM blocks from 216 through
605. The archive has the known Waterbox module warning on import.
The run also logged two X11 BadMatch warnings.

| Display | Measured order | End of display |
| --- | --- | --- |
| 238 | Player exits at `$00:CEA8`, then `$07:D93D` calls `$08:DCDD` | `$0A7B=$9E`, action `08/02`, cell 27/2, down speed 737 |
| 239 | `$00:CEA4` sees the request. It has cleared by `$08:962F`. `$08:A73E` enters the wait | `1E/02`, cell 27/4, down speed 0 |
| 240–285 | 41 more air visits. The sweep on 285 corrects Y from 323500 to 323469 | Still `1E/02` and 27/4 on 285 |
| 286 | `$08:A76E` takes the previous floor result on wait visit 43 | `1E/04`, cell 0/80, down speed still 704 |
| 467 | Visit 224 completes before `$07:D9E1` calls `$08:DD02` | `$0A7B=$80`, still `1E/04` and 0/71 |
| 468 | Player consumes the release | Stand `00/02`, cell 0/79, down speed 0 |

All positions and speeds use 1/256 pixel units with downward motion
positive. The [compiled control](../../../tools/parity/test_x2_sea_wait_managed.py)
uses `ApproachSeaCanthllerGate` with its 1024-pixel Y translation.
The recorded fall enters `08/02` on 153. Its 86 calls through 238
set the age of the outgoing air pose in the fixture. Each trial uses
the same BK2 keys, including Right on 248–255. The fixture supplies the
water and floor. The stage 03 package selects X2 on trace reads only.
This avoids starting a resource-dependent splash in the isolated
player fixture.

The test reads the wait object used for this player turn and then
checks which controller is still registered after the actor turn. On
238 the encounter first acquires control. On 467 it has just released
control. Reading only the current owner after actor processing would
lose the final wait cell. Across all **229** displays of the wait,
including five retained states, the compiled player's position and
velocity and its wait object's image and remaining time all match.

In the same control, `MovieSceneTrace.PlayerControllerState` returns no
`x2Scene` on any of the 47 airborne displays. No higher-priority pose
precedes `air`. Both `air` and `X2FollowerCell` stay at 27/2 while
`gateWait` supplies 27/4. `X2ScenePresentation` checks capsule,
victory and Giga Crush. The encounter's `GetPlayerPose` separately
uses `X2PlayerWaitAdapter.SelectPose`. Trace consumers can preserve
the cell used for the player pass, including the release display.
The reviewed comparator also lacks an X2 family for `$1E`. This
accounts for **unavailable** family fields on 239. A family mapping
would need a matching owner and phase to distinguish a gate wait
from other users of the same action.

## Which displays admit the player?

The [callback test](../../../tools/parity/test_linux_x2_sea_timing.py)
counts 224 calls to `$08:A73E` from 239 through 467. On the five
remaining displays, `$09CB/$09CC` and the player record through both
velocity words stay fixed. Each completes a command with `$09CE=$FF`
at the vector and reaches `$00:D2AA`, then `$00:817A`. None reaches
`$00:CEA4`. The counts below group polls up to the next callback
even when the loop crosses a display boundary.

| Display | Polls through `$7E:26CD` | V at that exit | Order of the vector at `$7E:2000` |
| ---: | ---: | ---: | --- |
| 249 | 130 | 227 | After `$7E:26D4` |
| 259 | 148 | 229 | After `$7E:26D4` |
| 266 | 152 | 233 | After `$7E:26D4` |
| 272 | 152 | 234 | After `$7E:26D4`, with `$7E:26C1` already on 272 |
| 279 | 152 | 239 | Before `$7E:2680` |

Running the same fixture on **every** display first produces Y 303700
and down speed 330 on 249. The measured pair is 303370 and 297.
On 281 this control is standing at 323469 with cell 0/80 while the
original still falls at 321289 with cell 27/4. The synthetic release
occurs on 462, five displays early. Matching the observed player
dispatches removes all of these differences in the fixture.

These tests use measured admission times. They isolate the wait
state and trace projection. They do not predict the schedule, load
the full managed movie, compare rendered output or establish the
later causes of camera, RNG, checkpoint or damage differences.

## Reproduce privately

Use the original read-only input, local USA revision, verified firmware
and a fresh directory outside version control. The observer saves
numeric callbacks and low memory only. Set `XSHARP_TEST_X2_EMITTER`
to the prior emitter capture root for the additional overlap check.
Set `XSHARP_TEST_B2_BUILD` to the matching test assembly directory
with portable symbols.

```sh
python tools/parity/linux_x2_sea_timing.py --capture --base "$XSHARP_TEST_SEA_TIMING" \
  --emulator "$EMULATOR" --movie "$SEA_MOVIE" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -m unittest discover -s tools/parity -p test_linux_x2_sea_timing.py
python -m unittest discover -s tools/parity -p test_x2_sea_wait_managed.py
```
