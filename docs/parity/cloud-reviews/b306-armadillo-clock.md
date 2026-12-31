# B306 · Armadillo asks for idle on two consecutive visits

The first difference is **after the radial attack**. Both controllers
start the fan 109 visits after the first guarded charge in all 24
counter paths. On return to waiting, X1 reloads the idle duration with
20 twice. The compiled control steps it to 19 on the second visit.
This difference lasts for 31 visits. The pose and the next action still
agree. It cannot explain a shot that never entered the guard.

This extends [the threat and contact check](b306-armadillo-guard.md)
and [the first room visits](../native-armadillo-visits/README.md).
Both rooms use X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Times are
decimal. Addresses, request bytes and damage columns are hexadecimal.

## Request, contact and return

Run the first boss through its original terrain on stage 03 and the
rematch on stage 0B. Start from visit 425 in Wait or 456 in Volley.
At t0 put the standing player 80 pixels from the boss, set the draw
seed to 4 and issue one request through `81:93A8`. Run the weapon,
trail and first boss passes for 192 visits, including t0. Ignore
the button hold before the request.

| Request | First claim t | Contact t / column | Fan t | First idle t | Second idle t | Jump t | Curl t |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 00 pellet | 0 | 9 / 00 | — | — | — | — | — |
| 02 first charge | 0 | 13 / 01 | 122 | 152 | 153 | 183 | 184 |
| 08 second charge | 1 | 10 / 03 | 119 | 149 | 150 | 180 | 181 |
| 04 arm wave | 0 | 13 / 02 | 122 | 152 | 153 | 183 | 184 |

The table covers 32 cases with X on the right or with X on the left
and a recentered horizontal camera. At `83:BA82` the vertical offsets
are -3 for ordinary shots and 0 for the arm muzzle. The signed horizontal
offsets have magnitudes 64 and 57 respectively. The pellet reflects
without starting a counter. The arm request has further contacts at
t17 and t20 in column 02. The resulting horizontal push totals 12 pixels
away from the player, compared with 4 for either other charge.

For 16 additional left-side controls keep the entry camera fixed. The
boss has reached screen X = -10 and the shots miss. Moving only `$1E4D`
to place the boss at screen X = 128 restores all 16 contacts. In the
fixed-camera cases the second charge never acquires a claim. The other
three requests still get a claim at t0. These are bounded position
controls. They do not establish that the player can stand there in a run.

## Two independent clocks

Let H be the first charged overlap. D remains `$0E68` during the
boss action. The primary, action and substate bytes are +$01..+$03.
The protection field at +$37 and guard ticks at +$3B are distinct
from both countdowns below.

| Visit | Phase after update | +$34 gameplay | +$13 native duration | Managed Remaining |
| --- | --- | ---: | ---: | ---: |
| H+109 | CounterRecovery | 30 | 20 | 20 |
| H+138 | CounterRecovery | 1 | 20 | 20 |
| H+139 | WaitStart | 0 | 20 | 20 |
| H+140 | Wait | 30 | 20 | 19 |
| H+169 | Wait | 1 | 20 | 19 |
| H+170 | Jump | 0 | 20 | 19 |
| H+171 | Curl | — | 17 | 17 |

The [request helper](../native-code/x1/x1-service-83b9c8.md) maps
request 0 through `86:C95D` (ROM `03495D`). Selector 7 indexes the
relative word at `AF:CCC6` (ROM `17CCC6`) from directory `AF:CCB8`.
On both calls the cursor at +$14..+$15 becomes `AF:CD3C` (ROM
`17CD3C`). The flag byte at +$0F is $80. The low seven bits at +$17
select pose 11. Compare the high-bit change latch separately.

| SNES | ROM | A / index bits | Instruction | Effect |
| --- | --- | --- | --- | --- |
| `83:B7A5` | `01B7A5` | 8/8 | `JSR $BAAA` | Apply horizontal push before stepping the counter script. |
| `83:B7A8` | `01B7A8` | 8/8 | `JSL $848EEA` | Advance the counter while substate 2 is active. |
| `83:B7AC` | `01B7AC` | 8/8 | `LDA $17` | Read the new frame latch at +$17. |
| `83:B7AE` | `01B7AE` | 8/8 | `BPL $83:B815` | N clear skips further work on an unchanged frame. |
| `83:B80B` | `01B80B` | 8/8 | `STA $34` | Store 30 at +$34 after the fan. |
| `83:B80D` | `01B80D` | 8/8 | `STZ $37` | Clear protection before checking weapons. |
| `83:B816` | `01B816` | 8/8 | `DEC $34` | Decrement the recovery countdown, setting Z on the last visit. |
| `83:B818` | `01B818` | 8/8 | `BNE $83:B825` | Z clear returns without touching the pose. |
| `83:B81C` | `01B81C` | 8/8 | `STA $02` | Select action 4, the waiting action. |
| `83:B81E` | `01B81E` | 8/8 | `STZ $03` | Clear its substate, selecting the setup branch next time. |
| `83:B820` | `01B820` | 8/8 | `LDA #$00` | Choose request zero. |
| `83:B822` | `01B822` | 8/8 | `JSR $B9C8` | Request idle on the final recovery visit. |
| `83:B600` | `01B600` | 8/8 | `LDA #$02` | On the next visit prepare substate 2. |
| `83:B602` | `01B602` | 8/8 | `STA $03` | Write it to +$03. |
| `83:B606` | `01B606` | 8/8 | `STA $34` | Set the independent wait to 30. |
| `83:B608` | `01B608` | 8/8 | `LDA #$00` | Choose the same request again. |
| `83:B60A` | `01B60A` | 8/8 | `JSR $B9C8` | Repeat idle even with the same selector. |
| `83:B9D7` | `01B9D7` | 8/8 | `LDA $C95D,X` | With armor intact, read selector 7 in DB $86. |
| `83:B9DE` | `01B9DE` | 8/8 | `JSL $848F07` | Enter the script reader with assembly $62 in X. |
| `84:8F3C` | `020F3C` | 8/8 | `LDA ($14)` | Read the first duration through the new pointer, DB $AF. |
| `84:8F3E` | `020F3E` | 8/8 | `STA $13` | Replace +$13 even when the previous duration is nonzero. |

The [controller](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs#L153-L165) asks for selector 7
again on leaving WaitStart. In the [host update](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Armadillo.cs#L184-L191)
the selector and ball flag are unchanged and the old phase is WaitStart.
This takes [Advance instead of Set](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs#L34-L56).
Wait then holds the value. Check the request itself before comparing
the actor's rendered pose. A test for the unchanged selector alone
misses the second native write.

## Scope and reproduction

The [probe](../../../tools/parity/native_x1_armadillo_clock.py) checks
four 580-visit runs without a shot, using seeds 0 and 9 in each room.
It also checks 48 continuations from seed 0. Counting the shared prefixes
once gives 11,536 visits. The 744 duration differences are the only
differences among the 14 compared fields. Those fields are visit,
phase, script cursor, duration, flags, frame, HP, claim, reflection,
fire, radial fire, guard ticks, facing and horizontal movement request.
The two consecutive gameplay countdowns also agree in all 24 returns.

The test uses the compiled Step, Classify, atlas and animation reader.
The tested assemblies were built from `ce0f310a6cdcdf87e155493f6df2f85840e8997f`. The six relevant
source documents are byte-identical at `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`. The control
checks both revisions, the portable symbols and the isolated host
animation block. It supplies positions, terrain flags, decision draws, the
already selected native threat and the fresh overlap column. The host
has eight available shot slots. Live weapon enumeration, the complete
OnThink method, projectile placement, graphics and full scene playback
remain open. This result has no X2 or X3 implication.

With the approved X1 image in `XSHARP_TEST_ROM_X1` and a trusted
.NET 9 Release test output with portable symbols in
`XSHARP_TEST_ARMADILLO_BUILD`, run
`python -B tools/parity/native_x1_armadillo_clock.py --write` and
`python -B -m unittest discover -s tools/parity -p test_x1_armadillo_clock.py`.
The digests cover the labeled runs in generator order with shared
prefixes omitted from continuations. No private frame data is needed
in the repository.

* Native inputs, observations, idle callers and delay · `d34f655673e698e8dce2e9003b95e2c611a0ae7531dc45b7dbf696549817ff0e`
* Managed observations, selectors and delay · `520ccc67b282e4b230681e7c853917791d35040d24ad280a38f285c9fde5c1d0`
