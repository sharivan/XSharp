# B406 · X2 departure after Sigma and the next fortress selection

**Stage $0C bypasses the celebration at all three decisions.** X waits 32
visits, spends eight in the departure animation and clears the top on the
21st movement. The observed positive signal becomes $FF on visit **65**.
The tested engine takes **387** visits to hide the player. Its 264 extra
wait visits and 58 pose visits account for all 322 extra visits. One
controlled change to `X2VictoryBypass` removes the celebration request
and reproduces visit 65, with the original timeout, delay and rise speed.

**Variant four and a subsequent map confirmation have separate roles.**
The stage event writes variant four immediately. The checkpoint stays one
through departure. With an open map, eight acquired weapons and a new Start
edge on the fortress, the selector resolves stage five, checkpoint zero.
Connecting those two observations still requires checking the actual
return to the map in a continuing campaign.

This follows [B405](b405-sigma-hub.md) and the
[December 31 field notes](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/docs/parity/cloud-reviews/status-2026-12-31.md).
Use these results for X2 USA only. They provide no evidence for X1 or X3.

## Player and room clocks

The approved X2 image runs the B405 admission, transporter, stage, message
task and Start schedule again. B405 supplies a complete eight-bit rematch
mask before transfer. Define `d=0` as `t=333`, the first positive completion.
The worker has released. Replay all 66 stage passes with no pad input,
retaining the gate, bursts, camera and player. The stage reaches the
boundary before `00:99FB` / `0019FB` at `d=65` and stops there.

| d | +02/+03 hex | +8B word | room $D6 word | +0F hex | player Y | camera Y after pass | $1F36 hex |
|---:|---|---:|---:|---:|---:|---:|---:|
| 0 | 1E/04 | 0 | 480 | 00 | 943+0/256 | 787 | 01 |
| 1 | 1A/00 | 0 | 479 | 00 | 943+0/256 | 784 | 01 |
| 2 | 1A/04 | 0 | 478 | 00 | 943+0/256 | 787 | 01 |
| 3 | 1A/06 | 32 | 477 | 00 | 943+0/256 | 784 | 01 |
| 4 | 1A/08 | 32 | 476 | 00 | 943+0/256 | 787 | 01 |
| 5 | 1A/08 | 31 | 475 | 00 | 943+0/256 | 784 | 01 |
| 35 | 1A/08 | 1 | 445 | 00 | 943+0/256 | 784 | 01 |
| 36 | 1A/0C | 0 | 444 | 00 | 943+0/256 | 787 | 01 |
| 42 | 1A/0C | 0 | 438 | 00 | 943+0/256 | 787 | 01 |
| 43 | 1A/0C | 0 | 437 | 80 | 943+0/256 | 784 | 01 |
| 44 | 1A/0E | 0 | 436 | 80 | 943+0/256 | 787 | 01 |
| 45 | 1A/0E | 0 | 435 | 80 | 932+90/256 | 784 | 01 |
| 64 | 1A/0E | 0 | 416 | 80 | 730+8/256 | 787 | 01 |
| 65 | 18/00 | 0 | 415 | 80 | 719+98/256 | 784 | FF |

D=$09D8 for X. The stage sets $D2 to eight and $D6:$D7 to 480 at d=0.
At d=1 X receives action $1A. Grounded initialization at d=2 sets phase
four. The following visit stores 32 at $0A63. The request check at d=4
does not decrement this counter. The 32 decrements occupy d=5 through
36, where selector $71 begins directly. No stage pass executes the
celebration call site `08:B1BB` / `0431BB` or the pose selector.
This records a branch decision only. Presentation queues and audio
requests are outside the execution model.

The marker at +$0F reaches $80 during d=43. The **next** dispatch at
d=44 sees N set and installs speed $0AA6 at +$1C without moving. Isolated
entry with marker $7F holds phase 0C. With $80 it enters
phase 0E and writes 2726.
Each subsequent rise subtracts 2,726 units of 1/256 pixel at +$07..09.
The 21st motion puts Y at 719+98/256. The final pass starts with camera
Y=787 and ends with 784. The table above records the latter.

Re-entering the motion handler with the same pre-d=65 camera and
shifting only integer player Y by 0, 3, 4 or 5 pixels gives the following
post-motion values. With horizontal position in range, −64 remains
admitted and −65 clears the player action.

| Y minus camera | +02/+03 hex | $1F36 hex |
|---:|---|---:|
| -68 | 18/00 | FF |
| -65 | 18/00 | FF |
| -64 | 1A/0E | 01 |
| -63 | 1A/0E | 01 |

## Three independent decisions

Use separate copies of the d=3, 4 and 36 entries with D=$09D8, DB=$06
and 8-bit A/X/Y. Call `08:B15B` / `04315B`, `08:B198` / `043198` and
`08:B1C0` / `0431C0`. The last starts with delay one to test expiration
for every combination. Only the four listed bytes vary. The first row
matches the actual room. The others measure branch conditions and make
no claim that the hub naturally combines those stage IDs and flags.

| $1FAD hex | $1FAE | $1F39 | $1FD4 | initial delay | celebration calls | phase after expiry hex |
|---:|---:|---:|---:|---:|---:|---:|
| 0C | 4 | 1 | 0 | 32 | 0 | 0C |
| 0B | 4 | 1 | 0 | 296 | 1 | 0A |
| 0B | 5 | 1 | 0 | 32 | 0 | 0C |
| 0B | 4 | 0 | 0 | 32 | 0 | 0C |
| 0C | 4 | 1 | 1 | 32 | 0 | 0C |
| 0B | 4 | 1 | 1 | 296 | 1 | 0A |
| 09 | 4 | 1 | 1 | 296 | 1 | 0A |
| 08 | 4 | 1 | 1 | 32 | 0 | 0C |
| 08 | 4 | 1 | 0 | 296 | 1 | 0A |

The short path is selected by zero admission, variant five, stage $0C,
or a nonzero repeat flag below stage nine. Stage $0B with variant four
still takes the long path. A fix based solely on variant four would
change that control. Preserve the three tests for independently changing
context. The stage-$0C path is sufficient in the measured rematch.

## Campaign controls

Start a **separate** stage-selector session from the research fixture's
stage $0C, variant four, cursor $3F, eight weapon words at $1FBA (all
$DC00, ownership bit 14 set) and zero $1FB2 override. Supply $1FD2=1
for the open map. The research fixture itself has $1FD2=0, retained in
the final row. No continuation through the intervening system tasks is
assumed. A newly initialized map need not inherit the departed room's
checkpoint or player coordinates.

Run the native map loop with idle input until phase $0A and give it a
single Start edge. The selector reads $FF at `06:9954` / `031954`, indexed
from `06:9915` / `031915` by the saved cursor. It consumes the variant
and updates $1FAD on that same confirmation. During phase $0C call the
exit dispatcher directly with D=$1E58, leaving out independent visual
map updates. Resume mode two to reach mode four. The exit dispatch
counts and chosen stage are the evidence here. Map visit indices are local
to this controlled harness. The presentation queues are drained and the
scratch buffer at $6000..65FF is filled with zeros or $FF.

| case | variant | Start index | exit visits | stage | checkpoint | cursor | mode four index |
|---|---:|---:|---:|---:|---:|---:|---:|
| Map | 4 | 88 | 47 | 5 | 0 | 63 | 137 |
| Inverted buffer | 4 | 88 | 47 | 5 | 0 | 63 | 137 |
| Earlier variant | 3 | 87 | 47 | 12 | 0 | 63 | 136 |
| Gate zero | 4 | none | 0 | 0 | 0 | 63 | 2 |

The independently run `X2StageSelectControl` returns the same stage,
checkpoint, cursor, confirmation count and exit count on these three
distinct route inputs. The resource work is acknowledged explicitly.
The zero-gate control routes to stage zero without a confirmation. Thus
variant four alone does not select the next stage in this experiment.

## Compiled host comparison

The local .NET 9 build is [`ce0f310a6`](https://github.com/sharivan/XSharp/tree/ce0f310a6cdcdf87e155493f6df2f85840e8997f).
The probe verifies portable PDB identities and 26 source documents. The
[field revision `12d90e3ea`](https://github.com/sharivan/XSharp/tree/12d90e3ea87b48a14846a9298e24379a6834dbf2) matches 25 of them, including
the departure, selector and campaign methods. Both versions of `Player.cs`
are pinned separately. The later file changes wall handling, landing,
door holds and X3 presentation. These measurements apply to the tested
build. A run of the later binary remains open.

`PrepareX2VictoryRoom` supplies a grounded 16-HP player on a test floor,
dummy animation boxes and no real graphics. Camera Y=16 and player Y=175
give the same 159-pixel initial gap as the unshaken room. The fixture calls
[`FinishX2Rematches`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/X2RematchProgress.cs#L52) for stage 12 with
a campaign at variant three. It writes variant four and records the level
in `CompletedStages`. No new Maverick is credited. At entry and every
subsequent neutral player tick, both campaign observations are checked.

- `normal` leaves the engine's decision in place.
- `short` sets only `player.X2VictoryBypass=true` immediately after the call.
- `calls` counts X2 celebration requests without rendering anything.
  Rise distance is measured upward in 1/256-pixel units.
  The table lists each transition. The full check compares all 456 player
  records, two callback summaries and three selector records.

| case | d | phase | delay | room timer | calls | rise distance | visible |
|---|---:|---|---:|---:|---:|---:|---|
| normal | 0 | Request | 0 | 480 | 0 | 0 | True |
| normal | 1 | Initialize | 0 | 479 | 0 | 0 | True |
| normal | 2 | Grounded | 0 | 478 | 0 | 0 | True |
| normal | 3 | Command | 296 | 477 | 0 | 0 | True |
| normal | 4 | Wait | 296 | 476 | 1 | 0 | True |
| normal | 300 | Pose | 0 | 180 | 1 | 0 | True |
| normal | 358 | Depart | 8 | 122 | 1 | 0 | True |
| normal | 366 | Rise | 0 | 114 | 1 | 0 | True |
| normal | 387 | Gone | 0 | 93 | 1 | 57246 | False |
| normal | 388 | Fade | 0 | 93 | 1 | 57246 | False |
| short | 0 | Request | 0 | 480 | 0 | 0 | True |
| short | 1 | Initialize | 0 | 479 | 0 | 0 | True |
| short | 2 | Grounded | 0 | 478 | 0 | 0 | True |
| short | 3 | Command | 32 | 477 | 0 | 0 | True |
| short | 4 | Wait | 32 | 476 | 0 | 0 | True |
| short | 36 | Depart | 8 | 444 | 0 | 0 | True |
| short | 44 | Rise | 0 | 436 | 0 | 0 | True |
| short | 65 | Gone | 0 | 415 | 0 | 57246 | False |
| short | 66 | Fade | 0 | 415 | 0 | 57246 | False |

[`SkipX2VictoryPose`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/StageProgress.cs#L159) checks the final
stage-five context, imported flags and then campaign repeats. In this
stage-12 room it returns false. [`PlayerX2Victory`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Entities/PlayerX2Victory.cs#L90)
also consults variant five, which leaves the rematch at variant four
eligible for all three celebration decisions. The first discrepancy in
the observed timing occurs when the delay is written at d=3. Changing
only the request at d=4 would preserve both delays and the pose.

For each case the first player visit after `Gone` enters `Fade`. The test
then calls `FadingControl.DoFrame` separately and observes the campaign
callback on the 61st call. The fixture intercepts the callback before
loading a level. Its timing is a host observation only. In source, the
[ordinary campaign callback](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Games/GameManager.cs#L601)
can fall through to [reloading the current stage](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/BaseEngine.cs#L3062).
The [selector](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2StageSelectControl.cs#L249)
itself maps the variant correctly. Verify the real manager, map entry,
persistence of the eight ownership bits and the next player admission
before marking the campaign transition complete.

## Dispatch and instruction evidence

The first table uses little-endian offsets in banks $08 and $00.
Unvisited alternatives are included for context. Phase two and the
victory pose handler of action $1A are outside the measured short path.
All instruction rows below require the stated widths on an executed
stage, selector or control trace. Offsets refer to the headerless image.

| dispatcher | index hex | pointer bus / ROM | target bus / ROM | purpose |
|---|---|---|---|---|
| Action $1A | 00 | `08:B0B2` / `0430B2` | `08:B0C2` / `0430C2` | initialize |
| Action $1A | 02 | `08:B0B4` / `0430B4` | `08:B132` / `043132` | await ground |
| Action $1A | 04 | `08:B0B6` / `0430B6` | `08:B140` / `043140` | choose delay |
| Action $1A | 06 | `08:B0B8` / `0430B8` | `08:B198` / `043198` | request gate |
| Action $1A | 08 | `08:B0BA` / `0430BA` | `08:B1C0` / `0431C0` | count down |
| Action $1A | 0A | `08:B0BC` / `0430BC` | `08:B1F2` / `0431F2` | victory pose |
| Action $1A | 0C | `08:B0BE` / `0430BE` | `08:B210` / `043210` | departure |
| Action $1A | 0E | `08:B0C0` / `0430C0` | `08:B234` / `043234` | rise |
| Map exit | 00 | `00:BFFD` / `003FFD` | `00:C005` / `004005` | first |
| Map exit | 02 | `00:BFFF` / `003FFF` | `00:C02D` / `00402D` | second |
| Map exit | 04 | `00:C001` / `004001` | `00:C03D` / `00403D` | third |
| Map exit | 06 | `00:C003` / `004003` | `00:C05F` / `00405F` | fourth |

| bus / ROM | A / X,Y bits | decoded instruction | observed role |
|---|---|---|---|
| `2A:EFF2` / `156FF2` | 8/8 | `INC $1F36` | D=$1518. Publish the gate completion after message closure. |
| `2A:EFF7` / `156FF7` | 8/8 | `STA $1FAE` | Promote the campaign variant before the player departs. |
| `00:993A` / `00193A` | 8/8 | `STA $D2` | D=0. Enter stage phase eight. |
| `00:9941` / `001941` | 8/8 | `STA $D6` | Low byte of 480. The next store sets the high byte to one. |
| `08:95DC` / `0415DC` | 8/8 | `JMP $BA9D` | D=$09D8. Request player action $1A for the next dispatch. |
| `08:C664` / `044664` | 8/8 | `STA $02` | Set action and clear +$03 on this path. |
| `08:B0AF` / `0430AF` | 8/8 | `JMP ($B0B2,X)` | Use the byte offset in X to dispatch the action phase. |
| `08:B0F0` / `0430F0` | 8/8 | `BIT #$04` | The ground flag from +$5E makes Z clear and selects +$03=$04. |
| `08:B15F` / `04315F` | 8/8 | `LDA $001F39` | Z set skips the long delay if the admission flag is clear. |
| `08:B168` / `043168` | 8/8 | `CMP #$05` | Compare variant against five. Equality also selects the short path. |
| `08:B16F` / `04316F` | 8/8 | `CMP #$0C` | Stage equality selects the short path independently of the repeat flag. |
| `08:B175` / `043175` | 8/8 | `BCS $08:B184` | C set for other stage IDs at least nine selects the long path. |
| `08:B17E` / `04317E` | 8/8 | `STA $8B` | Write delay low byte 32. Clear high byte at +$8C. |
| `08:B18A` / `04318A` | 8/8 | `STA $8C` | Long path only. Write high byte one after low byte $28. |
| `08:B1AE` / `0431AE` | 8/8 | `BEQ $08:B1BF` | Recheck stage equality. Z set returns before the celebration request. |
| `08:B1C2` / `0431C2` | 16/8 | `DEC $8B` | Decrement the entire player delay. Z clear returns. |
| `08:B1DA` / `0431DA` | 8/8 | `BEQ $08:B1F6` | Read stage again after expiry. Z set skips the pose. |
| `08:B1EC` / `0431EC` | 8/8 | `LDA #$76` | Long control selects pose $76 after installing phase $0A. |
| `08:B1F8` / `0431F8` | 8/8 | `STA $03` | Install departure phase $0C, then +$64 and selector $71. |
| `08:B212` / `043212` | 8/8 | `BPL $08:B230` | N clear on +$0F keeps ticking the departure animation. |
| `08:B227` / `043227` | 16/8 | `STA $1C` | Set upward speed to 2,726 subpixels per visit. X speed is zero. |
| `08:B234` / `043234` | 8/8 | `JSR $C61F` | First motion one visit after installing speed. |
| `00:D827` / `005827` | 16/8 | `SBC $1E60` | Subtract camera Y from the integer position after motion. |
| `00:D82E` / `00582E` | 16/8 | `CMP #$0160` | Compare the difference plus 64 against 352. C clear admits −64 through 287. |
| `08:B23B` / `04323B` | 8/8 | `BCC $08:B233` | C clear returns without publishing exit. |
| `08:B23F` / `04323F` | 8/8 | `STA $1F36` | Write $FF to the completion byte outside the bounds. |
| `08:BA88` / `043A88` | 8/8 | `LDA #$18` | Select action $18 and reset its phase. |
| `00:96D1` / `0016D1` | 8/8 | `LDA $1FD2` | D=0. The independent stage selector needs a nonzero map gate. |
| `00:96D6` / `0016D6` | 8/8 | `STZ $1FAD` | Gate zero chooses the opening stage. |
| `00:BF93` / `003F93` | 8/8 | `LDA $9915,X` | D=$1E58, DB=$06. Cursor $3F fetches the fortress sentinel. |
| `00:BFB8` / `003FB8` | 8/8 | `LDA $1FAE` | The confirmed fortress entry reads the current variant. |
| `00:BFBD` / `003FBD` | 8/8 | `BCC $00:BFC3` | C clear for variants below four. |
| `00:BFBF` / `003FBF` | 8/8 | `LDA #$05` | Variant four selects stage five. |
| `00:BFC4` / `003FC4` | 8/8 | `ADC #$09` | Control variant three adds nine to select stage twelve. |
| `00:BFC6` / `003FC6` | 8/8 | `STA $1FAD` | Write stage and enter phase $0C. |
| `00:BFFA` / `003FFA` | 8/8 | `JMP ($BFFD,X)` | Use the exit phase byte at +$02 as a second pointer-table offset. |
| `00:C08C` / `00408C` | 8/8 | `INC $00D1` | Increment mode twice on exit, then clear loader phase. |
| `00:976C` / `00176C` | 8/8 | `STZ $1FB4` | Reset checkpoint. The copied override at $1FB2 is zero. |
| `00:977E` / `00177E` | 8/8 | `STA $D1` | Mode four is the load boundary used here. |

## Reproduction

Supply the approved private X2 USA path in `XSHARP_TEST_ROM_X2` and both
pinned source revisions in Git. To replay the compiled comparison, set
`XSHARP_TEST_SIGMA_DEPARTURE_BUILD` to the trusted historical build
directory containing the test assembly, dependencies and portable symbols.
Use a temporary directory outside the checkout. Without the optional
build, the report uses the verified record formulas and the test marks
the live comparison skipped.

```sh
python tools/parity/native_x2_sigma_departure.py --write
python tools/parity/native_x2_sigma_departure.py --build "$XSHARP_TEST_SIGMA_DEPARTURE_BUILD"
python -m unittest tools/parity/test_x2_sigma_departure.py -v
```

The 461 ASCII host records, each ending in LF, have SHA-256
`b92fdf0768b2bc86bcd8e0aedf312f3e1e190178c72272ebe83216e8653871ab`. No game, movie, savestate or presentation
asset is part of this report. These checks add bounded observations to
B406 and do not change the project-wide parity count.
