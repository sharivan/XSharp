# B99 · X3 ascending jump after an ordinary health refill

**The ascent resumes at its saved speed with a fresh animation.**
Holding B gives image 23 with three ticks remaining after the first
free player update. Releasing B for that update gives image 25 with
three ticks remaining. In both cases the CPU first selects the jump
entry. This control covers a regular ground jump with an ordinary
small or large health item and no weapon in use.

## Two contacts on the same jump

Use stage 6 with X at 6290,1711, HP 4/16 and the camera at 6144,1536,
as in the [standing control](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/tools/parity/test_x3_health_stance.py).
Supply ten neutral updates. Visit 0 presses B and admits item `$02`
at 6290,1666 in `$1518` with parameter `$81` or `$80`. Neither
actor is repositioned after admission. The larger item passes
the overlap test one visit sooner. The four-visit awards run
from 10 to 14 for the smaller item and 9 to 37 for the larger.

Read action and step as one word at `$09DA`, Y at `$09DF–E1`,
and the upward-positive speed at `$09F4`. The image comes from
the low seven bits of `$09EF`, the countdown from `$09EB` and
the active script from `$09EC` in bank `$3F`. The no-pickup
control samples the next motion after the matching contact visit.

| Gain | Sample | Visit | HP | Action | Y | Speed | Script | Image,ticks |
| ---: | --- | ---: | ---: | --- | --- | --- | --- | --- |
| 2 | Contact | 6 | 4 | `0206` | 1684+78/256 | `03D3` | `CF06` | 24,2 |
| 2 | Release | 15 | 6 | `0018` | 1684+78/256 | `03D3` | `CF06` | 24,2 |
| 2 | Keep B | 16 | 6 | `0206` | 1680+187/256 | `0393` | `CF03` | 23,3 |
| 2 | Let go | 16 | 6 | `0208` | 1684+142/256 | `FFC0` | `CF24` | 25,3 |
| 2 | No pickup | 7 | 4 | `0206` | 1680+187/256 | `0393` | `CF06` | 24,1 |
| 8 | Contact | 5 | 4 | `0206` | 1688+33/256 | `0413` | `CF06` | 24,3 |
| 8 | Release | 38 | 12 | `0018` | 1688+33/256 | `0413` | `CF06` | 24,3 |
| 8 | Keep B | 39 | 12 | `0206` | 1684+78/256 | `03D3` | `CF03` | 23,3 |
| 8 | Let go | 39 | 12 | `0208` | 1688+97/256 | `FFC0` | `CF24` | 25,3 |
| 8 | No pickup | 6 | 4 | `0206` | 1684+78/256 | `03D3` | `CF06` | 24,2 |

The control without a pickup matches the resumed position and
velocity when B stays down. Its image is still 24, one cell farther
along. In both pickup runs the existing image and timer stay fixed
through the final award **and** release. The quarter-HP bias at
`$0A4B` clears during the hold. It cannot explain the new air cell.

## Which input matters

The player precedes the item in the room pass at `$00:9C40`
(file `$001C40`). At contact, `$01:D8C2` (file `$00D8C2`)
calls [the hold writer](../native-code/x3/x3-boss-door.md#04d10f).
It saves action 6 at `$0A42` and step 2 at `$0A7E`, then queues
`$98` at `$0A7B`. The next player visit consumes the request.
The [award path](../native-code/x3/x3-sub-tanks.md#01d8c7)
uses the item countdown at `$153E` and remaining budget at `$153F`.

On release, `$01:D91C` calls `$04:D130` (file `$025130`).
That queues `$86` and `$04:D15C` keeps bit 7 of `$0A7D` clear.
The saved 2 stays in memory. The player consumes the pending action
one visit later with step **zero**. At `$04:845E` X indexes words
at `$04:8461` (file `$020461`) using the step as a byte offset.
The first word selects `$04:8467`. Offset 2 would skip the restart.

```asm
; D = $09D8, DBR = $06, A and index registers eight bits
04:8467  LDA #$02
04:8469  STA $03        ; ongoing jump for the following update
; ... sheet setup and steering ...
04:8477  LDA #$01
04:8479  CLC
04:847A  ADC $6F        ; $50 here, giving selector $51
04:847C  JSR $B8F4      ; install the first rise cell
; ... no ceiling, stored upward speed is positive ...
04:84AA  LDA $37        ; mapped held buttons
04:84AC  BIT #$80       ; Z is set if B is up
04:84AE  BNE $04:84B6   ; keep rising when B is down
04:84B0  JSR $A75B      ; otherwise install action $08
04:84B3  JMP $84DA      ; enter fall in this same visit
```

The first free update gives the same rise for B held throughout and
for B pressed again only on that update. Letting go one visit after
contact or on the first free update gives the same fall. The latter
writes both 6 and 8 at `$09DA` and both 23 and 25 at `$09EF`
after masking. Only the last pair remains at the end of the pass.
Delaying release by one more update yields one motion upward first.
See [jump release](../native-code/x3/x3-air-dash.md#0484aa).

## Engine handoff and limits

XSharp `8a7af9301`
[handles the standing and falling resets](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX3HeartTank.cs#L14-L33).
The normal rising case returns at the falling test. Its
[air presentation](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX1AirPresentation.cs#L81-L104)
uses [JumpScriptAge](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Player.cs#L427-L435).
Check whether the old age survives and continues to image 24 when
the original has returned to 23. The prediction comes from source.
No managed run or image comparison is claimed. This control uses
a static floor. Moving platforms, other jump types and the field
route remain open. [The X2 idle result](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/ordinary-health-recovery.md)
retains its active step. No X1 or X2 airborne rule follows from X3.

Run `python -B tools/parity/native_x3_refill_jump.py` with the pinned
X3 USA image in `XSHARP_TEST_ROM_X3`. Add `--write` to regenerate.
SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
