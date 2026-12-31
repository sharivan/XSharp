# B355, X3 carrier impact and the 15 small fragments

X3 USA, SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. The carrier hits the floor
at opening update **1138**, completed video observation **2357**.
The effect queue receives **zero** fragment requests on that update.
The next two receive seven and eight. The last request is at 2429
and the last two records release at 2435.

This follows [the airborne bursts](b355-aircraft-trails.md) and
[carrier routine](../native-code/x3/x3-actor-17.md) through the ground
branch. X3 uses the small pool here. The projectile table entry $2B
belongs to another pool. No equivalent scene is asserted for X1 or X2.

## Before and after the crash

At 2356, D=$0D18 has mode 2, substate 2, integer coordinates
(2690, 1166), Y fraction $60 and signed upward velocity −1472.
The cap is −1408 before acceleration. Integration produces 1172.$20
and the observed contact corrects this to 1174.$20. The playback
supplies this terrain result and +$2B=$04. It tests the motion before
the terrain call and the entire allocation loop afterward.
The carrier enters mode 4, holds one visit at 2358 and releases at 2359.
On contact it makes no further body submission.

The previous seed at $09D6 is $5160. One ordinary draw reaches $F454,
the seed in all 30 entry and success callbacks. At those callbacks
$09CB=$68, $09CC=$73 and the camera is (2560, 1022). The fragment
pass uses the final (2560, 1024). The producer takes no random draws.
The small-pool scheduler initializes each success once in address order.
Two draws per success give $D89A before the next update. With N available
slots, the loop issues min(N+1, 15) requests and takes 2 × min(N, 15)
draws in the subsequent pass. The first failure ends the loop.
Tests cover capacities 0 through 16 with alternating holes.

The pool has 40 slots of 32 bytes at $1818–$1D17. The first seven
activity words are occupied. At $18F8 a retired $0502 leaves the
first vacancy. Allocation keeps the existing fractional coordinates,
copies the integer words, group +$16, bias +$18, attributes +$11 and
queue +$12. Here every fragment begins at the same integer origin
with zero fractions, group $27, bias zero, attributes $69 and queue 4.
The activity byte starts at one and the worker changes mode zero to one.
The subtype gives the initial script. Only afterward does the worker
repurpose +$0B for the blinking phase. A free slot with a stale nonzero
+$0C can impose a separate Y bound. A synthetic test exercises that branch.

## Selected executed instructions

The first column pairs SNES bus and headerless LoROM file offset.
DBR=$06. The two widths are accumulator and index bits before each
instruction. At $02:D9C0 the caller passes M8/X8. A successful request
restores the saved status, clears carry and returns its input parameter
in byte A. The final successful comparison against $10 sets carry and
zero again. The caller returns at $07:C40C with M8/X8 and D=$0D18.

| Bus / file | M/X | Decoded instruction | Effect |
| --- | --- | --- | --- |
| $07:C3DF / $03C3DF | 8/8 | `JSL $02D6F8` | Subtract gravity and integrate the clamped downward velocity. |
| $07:C3E3 / $03C3E3 | 8/8 | `JSL $04C0F7` | Resolve terrain. The replay supplies the observed result of this call. |
| $07:C3E9 / $03C3E9 | 8/8 | `BIT #$04` | Test bit two of the field at +2B. Clear goes to the airborne burst. |
| $07:C3EF / $03C3EF | 8/8 | `STA $01` | Set carrier mode four. +02 is cleared next. |
| $07:C3F5 / $03C3F5 | 8/8 | `STA $0000` | Copy queue +12 to absolute scratch. $0001 becomes zero. |
| $07:C3FD / $03C3FD | 8/8 | `JSL $02D9C0` | Pass subtypes 2 through 16 as byte A. |
| $07:C401 / $03C401 | 8/8 | `BCS $07:C40A` | Carry set stops the loop on the first failed request. |
| $02:D85E / $01585E | 16/16 | `LDA $0000,X` | Require a zero word, including the mode byte. |
| $02:D9D5 / $0159D5 | 8/16 | `STA $0000,X` | Claim the slot selected in X. |
| $02:D9F1 / $0159F1 | 8/16 | `STA $000B,X` | Keep the parameter in +0B until the small-pool visit. |
| $02:DA00 / $015A00 | 16/16 | `STZ $000C` | Clear absolute scratch, leaving the slot's own +0C word intact. |
| $02:DA05 / $015A05 | 16/16 | `STA $0005,X` | Copy integer X. +04 keeps its old fraction. |
| $02:DA0A / $015A0A | 16/16 | `STA $0008,X` | Copy integer Y. +07 keeps its old fraction. |
| $00:DB1B / $005B1B | 8/8 | `JSR ($F527,X)` | Index by twice $2B. $00:F57D contains $F67C. |
| $00:F67C / $00767C | 8/8 | `JSL $02FD2B` | Dispatch the shared fragment worker. |
| $02:FD5E / $017D5E | 8/16 | `JSL $04B967` | Select a script in group $27 using the incoming parameter. |
| $02:FD6D / $017D6D | 16/16 | `STA $1E` | Set the two acceleration bytes to $30 and zero. |
| $02:FD6F / $017D6F | 16/16 | `JSL $04BE35` | First draw selects horizontal velocity with mask $000E. |
| $02:FD7C / $017D7C | 16/16 | `JSL $04BE35` | Second draw selects upward velocity with the same mask. |
| $02:FD92 / $017D92 | 8/16 | `STA $0B` | Replace +0B with (D minus $1818) AND $20. |
| $02:FDA9 / $017DA9 | 8/8 | `TSB $00` | Latch activity bit six for nonpositive incoming upward speed. |
| $02:FDAD / $017DAD | 16/8 | `LDA $0C` | Read a possible per-slot Y limit. All fifteen have zero here. |
| $02:FDC4 / $017DC4 | 8/8 | `INC $10` | Increment age even on the release visit. |
| $02:FDC6 / $017DC6 | 8/8 | `JSL $02D58A` | Compare pre-motion position with the wide camera window. |
| $02:FDD5 / $017DD5 | 8/8 | `JML $02D928` | Outside the window, release this $2B before moving. |
| $02:FDD9 / $017DD9 | 8/8 | `JSL $02D6F8` | Subtract acceleration before applying both velocities. |
| $02:FDDD / $017DDD | 8/8 | `JSL $04B94A` | Advance the pose timer. |
| $02:FDE3 / $017DE3 | 8/8 | `LSR A` | Carry receives the low bit of age. |
| $02:FDE8 / $017DE8 | 8/8 | `BCS $02:FDF2` | For +0B=$20 skip odd ages. |
| $02:FDEC / $017DEC | 8/8 | `BCC $02:FDF2` | For +0B=0 skip even ages. |
| $02:FDEE / $017DEE | 8/8 | `JML $02D636` | Test the narrower post-motion window before queueing. |

## Motion and lifetime

The draw service at $04:BE35 / $023E35 uses the high byte of
three times the seed as the next high byte and adds it to the old
low byte modulo 256. The mask selects eight signed words in each table.

| Bus / file | Field | 1/256 pixels per update |
| --- | --- | --- |
| $06:DAE6 / $035AE6 | +$1A, X | -512, -256, 128, 384, -640, -384, 256, 512 |
| $06:DAF6 / $035AF6 | +$1C, upward Y | 768, 1024, 1408, 640, 896, 1152, 1280, 512 |

The three-byte pointer at $3F:8075 / $1F8075 gives
$3F:9B4D / $1F9B4D. Add the relative word at twice the input
subtype to this base. Each script repeats one pose with a 16-visit
timer at +$13. The pose at +$17 keeps bit 7 set. For age a at +$10,
including zero at allocation, X=2690×256+a×VX and
Y=1174×256−a×VY+24×a×(a+1). The independent formulas use the
initial speeds in the table and apply to these observed records only.

The release window before motion is X [−64, 320), Y [−64, 288)
relative to the camera. For the allowed parity, the submission
window after motion is X [−32, 288), Y [−32, 256).
The six queues are separate. Here $00EB counts up to 32 pointers at
$07C0. A full queue can reject the pointer while retaining +$0E=$81.
A missing entry alone does not mean the record has been freed.

Each range below refers to CPU submissions every second visit,
before the subsequent OAM transfer. The final column is the first
vacant observation. Speeds and poses are decimal.

| Slot | Subtype | Pose | Script bus / file | VX | VY | CPU range | Entries | Free |
| --- | ---: | ---: | --- | ---: | ---: | --- | ---: | ---: |
| $18F8 | 2 | 9 | $3F:9B8E / $1F9B8E | -512 | 1408 | 2359–2429 | 36 | 2435 |
| $1918 | 3 | 10 | $3F:9B93 / $1F9B93 | -256 | 1280 | 2358–2424 | 34 | 2431 |
| $1938 | 4 | 11 | $3F:9B98 / $1F9B98 | -512 | 1152 | 2359–2421 | 32 | 2427 |
| $1958 | 5 | 12 | $3F:9B9D / $1F9B9D | -640 | 896 | 2358–2412 | 28 | 2419 |
| $1978 | 6 | 13 | $3F:9BA2 / $1F9BA2 | 384 | 1408 | 2359–2429 | 36 | 2435 |
| $1998 | 7 | 14 | $3F:9BA7 / $1F9BA7 | 512 | 1280 | 2358–2424 | 34 | 2431 |
| $19B8 | 8 | 15 | $3F:9BAC / $1F9BAC | 384 | 640 | 2359–2405 | 24 | 2412 |
| $19D8 | 9 | 16 | $3F:9BB1 / $1F9BB1 | -640 | 1152 | 2358–2420 | 32 | 2427 |
| $19F8 | 10 | 17 | $3F:9BB6 / $1F9BB6 | 128 | 1024 | 2359–2417 | 30 | 2423 |
| $1A18 | 11 | 18 | $3F:9BBB / $1F9BBB | 256 | 1152 | 2358–2420 | 32 | 2427 |
| $1A38 | 12 | 19 | $3F:9BC0 / $1F9BC0 | 384 | 896 | 2359–2413 | 28 | 2419 |
| $1A58 | 13 | 20 | $3F:9BC5 / $1F9BC5 | -512 | 1152 | 2358–2420 | 32 | 2427 |
| $1A78 | 14 | 21 | $3F:9BCA / $1F9BCA | -384 | 1152 | 2359–2421 | 32 | 2427 |
| $1A98 | 15 | 22 | $3F:9BCF / $1F9BCF | -512 | 768 | 2358–2408 | 26 | 2415 |
| $1AB8 | 16 | 23 | $3F:9BD4 / $1F9BD4 | -256 | 1152 | 2359–2421 | 32 | 2427 |

The 15 lifetimes have 1,027 occupied snapshots.
Phase admits 506 submission attempts. The narrower window
rejects 38, leaving **468**. The first and last
packets with debris reach OAM processing at 2359 and 2430.
These numbers count actor requests. They do not measure pixel parity.

## Engine handoff and verification

At `78be450ea58391343df487a277d8339b13e9d38e`,
`X3IntroControl.AdvanceCarrier` sets `CarrierBreak` and clears
`CarrierPresent` at lines 263–264. `X3IntroScene` then calls
`X3IntroTrail.Emit`. Its airborne branch requires `CarrierPresent`.
I found no consumer of `CarrierBreak` there. Check the seed after opening
update 1138, actual pool vacancies, the empty first submission and the
subsequent alternating submissions before comparing the visible poses.

The cold-start controls use [the earlier private captures](b355-aircraft-trails.md).
The held run adds button A at 2418 and keeps complete low WRAM through
the last release. The neutral observer and held run agree on all fifteen
records from 2356 through 2418. The pool replay checks all 40 records
from 2357 through 2413. Another producer claims $1818 on 2414. From
2414 through 2435 only the fifteen relevant slots are checked.
This gives 2,610 independent 32-byte comparisons, plus the body and
queue checks. The neutral run and held run both match every command
including slot, queue, integer coordinates, attributes, group, pose,
bias and two-byte ID. The SHA-256 of those decimal CSV rows in CPU order
with an LF per record is `8681ab08a59f365bdf5aeffd3f3aad152279c91dfdd6f3ec5660f5da17835d5c`.

Use `XSHARP_TEST_ROM_X3` for the headerless image and set
`XSHARP_TEST_X3_AIRCRAFT` to the private directory with `normal`,
`trails` and `held` from the earlier studies. From `tools/parity` run
`python -B -m unittest test_x3_carrier_debris`.
`python -B x3_carrier_debris_review.py --write` regenerates the report
from the ROM. Add `--captures "$XSHARP_TEST_X3_AIRCRAFT"` to repeat
the three-run comparison before rendering. Keep every capture outside Git.
