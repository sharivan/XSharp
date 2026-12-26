# X3 boss defeat

The reference is the USA X3 image with SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Addresses are CPU addresses.
Times count body updates in decimal. The [registered encounters](../../../XSharp.Bosses.X3/Module.cs)
include 14 classes and two Vile routes. The stage 12 teleporter fights
and the stage-zero wide blast variant at `$06:B7AD` have no registered
body in this module.

## From lethal damage to the first burst

Use the lethal update as zero for the ordinary bosses. The weapon scan
can enter defeat before the controller finishes selecting its last pose.
Blizzard Buffalo selects script 13 at `$03:CA34` and presents image 16
before leaving the update. Preserve that pose and end the previous hit
flash. The first delay still allows other actors to update.

| Caller and dispatch table | Entry and wait sites | First call to `$3F:E1C9` | First burst | Hide | Release |
| --- | --- | ---: | ---: | ---: | ---: |
| Crush Crawfish `$03:D59B` | `$03:D5A3/D5A7` | 62 | 124 | 612 | 705 |
| Neon Tiger `$13:E392` | `$13:E39A/E39E` | 62 | 124 | 612 | 705 |
| Toxic Seahorse `$13:E996` | `$13:E9B7/E9BB` | 62 | 124 | 612 | 705 |
| Volt Catfish `$13:F0A6` | `$13:F0AE/F0B2` | 62 | 124 | 612 | 705 |
| Tunnel Rhino `$3F:EAE9` | `$3F:EB02/EB06` | 62 | 124 | 612 | 705 |
| Blizzard Buffalo `$03:CD7F` | `$03:CD87/CD8B` | 61 | 123 | 611 | 704 |
| Gravity Beetle `$13:F78F` | `$13:F7A8/F7B0` | 71 | 133 | 621 | 714 |
| Press Disposer `$13:CCBF` | `$13:CCC5/CD00` | 32 | 94 | 582 | 675 |
| Volt Kurageil `$3C:BBC4` | `$3C:BBCA/BC04` | 32 | 94 | 582 | 675 |
| Godkarmachine `$05:920E` | `$05:921A/9257` | 33 | 95 | 583 | 613 |

The first five callers use `JML $02:E0BA` followed by `JML $02:E0E6` on
the next visit. Buffalo and Beetle use `JSL`, so both run the first wait
on the setup visit. Beetle replaces 60 with 70 at `$13:F7AC`.

```asm
$02:E0CB  LDA #$3C         ; seed the local 60-visit wait
$02:E0CD  STA $39
$02:E0E6  LDA $39
$02:E0E8  BEQ $E0EE        ; enter only when zero on entry
$02:E0EA  DEC $39
$02:E0EC  BRA $E0E2        ; submit the pose and return
$02:E0EE  JSL $3FE1C9
$02:E0F2  LDA $34
$02:E0F4  BPL $E0FA        ; positive means hidden, FF advances the caller
```

Press and Kurageil load 30 and toggle BG2 every visit at `$13:CCE3`
and `$3C:BBE7`. A positive `+$34` clears BG2. Kurageil's movable page
uses the tile ramp. Godkarmachine decrements on setup, then runs two
separate dispatches at `$05:9230/9236`. Its test at `$05:925D` accepts
the positive hide latch and starts the last 30 immediately.

## Conditional handoffs

* Blast Hornet waits for floor contact at `$39:A110`. The landing visit
  consumes the first of 30 decrements at `$39:A12E`. The first call
  at `$39:A136` is the timing origin after that wait. Burst, hide and
  release occur 62, 550 and 642 updates later. `$39:A13A` checks the
  terminal byte on the same visit.
* Bit falls to the floor and decrements the timer on setup at
  `$07:9355/935F`. Byte branches around the first decrement at
  `$3C:C894/C8BD`. Both call `$02:E13F` once to face the player using
  integer X, facing right on equality. They wait for the farewell. On destruction,
  an outcome visit at `$07:9390` or `$3C:C913` precedes the call at
  `$07:93B0` or `$3C:C933`. Relative to the dialogue clearing, the first
  burst is at 64, hide at 552 and room release at 674, including 30 after
  the terminal byte. Retreat skips the worker.
* Vile's armor and pilot have separate transitions. The Doppler armor
  fades its track at `$05:ACB5` and the pilot restarts it after the
  second health fill. `$05:A895` allows
  the stage 9 pilot to retreat based on the finishing weapon. In stage 14
  the pilot always takes the destruction route. `$05:A8C6` waits for
  ground, resets the pose and loads 30. `$05:A922` first decrements on
  the next visit. Message `$1B` resolves through `$39:C1F2` to
  `$39:D511`, already present at offset `$3EC` in the script tail of
  `VileArmor.bin`. After the message clears, `$05:A953/A978` follow
  the same timing as the officers. At 644 the fortress controller takes
  over the last 30 visits before opening the escape passage.

## Shared task and effects

The word table at `$3F:E1D3` selects `$E1D9`, `$E209` and `$E268`.
Call the first worker visit **W**. The setup at `$3F:E1E5` restricts
ordinary actors via `$3F:E28E`, promotes the worker slot to `$80`,
requests the music fade `F6/03` and loads 60. Press, Godkarmachine,
the officers and Vile already requested `F6/01` on the lethal hit.
`$3F:E1FA` decrements on W + 1 through W + 60. `$3F:E2BA` restores
the ordinary pools and requests palette `$C8` through `$01:805B`.
The descriptor at `$06:8248` points to `$06:8541`, targeting OBJ 2.

W + 61 starts task `$00:96F6` at `$3F:E214` and sets `+$36 = 1`.
The next visit is **poll 0**. `$3F:E22A` reads `$0058` before the
palette task advances. The task shares [X2's color operations](../../../XSharp/Engine/Graphics/X2DefeatPalette.cs).
Blue rises on both planes, green and red rise on tiles, upper OBJ
darkens and then rises to white. Two groups of three white flashes
interrupt the ramps. At 488 the task starts restoring saved colors.

| Poll | Status | Reload from `$06:B7C1` | Per-axis offset from `$06:B799` |
| --- | --- | ---: | --- |
| 0–61 | 0 | 16 | `-7 + (r & 15)` |
| 62–153 | 1 | 14 | `-15 + (r & 31)` |
| 154–245 | 2 | 12 | `-23 + (r & 47)` |
| 246–367 | 3 | 10 | `-31 + (r & 63)` |
| 368–487 | 4 | 10 | `-31 + (r & 63)` |

* At status below 3, `$3F:E2FC` tests `$09CC & 3`. On zero,
  `$02:D859` reserves a small slot before two signed half-offset draws.
  The smoke handler is `$00:F539 → $00:F5DC → $01:F4DE`.
* `$3F:E34A` decrements the independent burst timer. Only expiry reloads
  the interval. `$07:FE09` chooses `$23` on odd and `$26` on even.
  `$07:FE19` consumes both coordinates before `$04:D6AE` tries a slot.
  The burst path is `$00:F52B → $00:F5B9 → $01:F31C` with the 22-step
  script at `$3F:8598`. There are 43 requests and 61 or 62 smoke
  opportunities. [X2](X2-BossDefeat.md) has 63 burst requests. In
  [X1](../../../XSharp/Engine/Entities/Enemies/Bosses/Boss.cs),
  `$84:AA8F` and `$84:A4D0` gate both producers on one global fourth
  tick. X1 still attempts smoke on odd counts 133 through 191 and
  scatter on 313 if the global tick permits it.
  X1's final sound and completion checks use 314 and 443 respectively.
* Poll 488 hides the body and requests cue `$29` once at `$3F:E243`.
  At poll 520, `$3F:E258` sees `$FF` and loads the final 60.
  `$3F:E289` publishes `+$34 = $FF` on W + 642.

[Controller and effect tests](../../../XSharp.Tests/X3BossDefeatTests.cs)
cover the schedules, lethal pose, palette banks, clock phases, draw order
and slot pressure. Set `XSHARP_TEST_ROM_X3` for the dispatch, address and
table checks.

Named saves retain the scheduler and opening phase. In older files the
engine reconstructs missing delay information before resuming effects.
The [shared legacy audio check](X2-BossDefeat.md#resuming-a-defeat)
prevents a retired explosion loop from restarting with that state.

The [Volt Kurageil smoke test](../../../tests/XSharp.LevelSmoke/VoltKurageilSmoke.cs)
reads the submerged arena before presentation, with and without the BG2
body. It checks the exposed pixels on eleven visits from 92 through 582.
At visit 340 the BG2 page is white while the upper sprite layer is black.
At visit 582 the page must no longer obscure the arena. Separate stage
tests cover both variants of stage 10 and the release of each encounter.
These checks cover selected transitions and layers. A complete
controller-input movie comparison remains separate.
