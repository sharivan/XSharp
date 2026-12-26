# X2 — Flame Stag grab charge, asymmetric catch boundary and wall exit

Entry `$04:C722` at file offset `$024722` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. Action $0C prepares the lift bytes before its allocation check. The successful argument-eight request in x2-pool-fa37-1a branches to the current decrement with 40. Thirty-nine visits later the owner selects dash and points at the player. During motion a previously accepted contact can bypass terrain, even on a wall. The body compares integer X only after integration. Grab has no moving countdown.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$02 | 1 | Action byte, changed to four on a wall. | `04:C7AF` |
| Type 3 ID $38 role 0 | +$03 | 1 | Even byte offset, including six for the swing after a catch. | `04:C6D3`, `04:C728`, `04:C795`, `04:C7B1` |
| Type 3 ID $38 role 0 | +$05 | 2 | Integer position before movement used to direct the launch. | `04:C742` |
| Type 3 ID $38 role 0 | +$11 | 1 | Horizontal flip in bit six, updated under a word mask. | `04:C73A`, `04:C749` |
| Type 3 ID $38 role 0 | +$1A | 2 | Signed horizontal rush speed in 1/256 pixels. | `04:C74E` |
| Type 3 ID $38 role 0 | +$1C | 2 | Vertical speed, zero on launch. | `04:C750` |
| Type 3 ID $38 role 0 | +$20 | 2 | Word pointer into bank $06. | `04:C735` |
| Type 3 ID $38 role 0 | +$26 | 1 | Negative contact result suppresses a new ordinary damage subtraction. | `04:C79F` |
| Type 3 ID $38 role 0 | +$2B | 1 | Two wall bits from the terrain correction. | `04:C7A7` |
| Type 3 ID $38 role 0 | +$34 | 1 | Opening timer, exhausted on the transition to substep four. | `04:C722` |
| Type 3 ID $38 role 0 | +$3A | 1 | Previous contact result sampled before the owner rechecks the player. | `04:C789` |
| Type 3 ID $38 role 0 | +$3B | 1 | Lift budget written before the follower request. | `04:C6F0` |
| Type 3 ID $38 role 0 | +$3C | 1 | Companion state byte also reset on a failed request. | `04:C6F2` |
| Low WRAM | $09DD | 2 | Player X sampled on launch and compared again downstream during catch. | `04:C73F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C6D8` | `EE C6` | `04` | `04:C6EE` | `04:C6D5` | Grab phase offset $00. |
| `04:C6DA` | `22 C7` | `04` | `04:C722` | `04:C6D5` | Grab phase offset $02. |
| `04:C6DC` | `5F C7` | `04` | `04:C75F` | `04:C6D5` | Grab phase offset $04. |
| `04:C6DE` | `B9 C7` | `04` | `04:C7B9` | `04:C6D5` | Grab phase offset $06. |
| `04:C6E0` | `CE C7` | `04` | `04:C7CE` | `04:C6D5` | Grab phase offset $08. |
| `04:C6E2` | `04 C8` | `04` | `04:C804` | `04:C6D5` | Grab phase offset $0A. |
| `04:C6E4` | `38 C8` | `04` | `04:C838` | `04:C6D5` | Grab phase offset $0C. |
| `04:C6E6` | `48 C8` | `04` | `04:C848` | `04:C6D5` | Grab phase offset $0E. |
| `04:C6E8` | `B7 C8` | `04` | `04:C8B7` | `04:C6D5` | Grab phase offset $10. |
| `04:C6EA` | `E3 C8` | `04` | `04:C8E3` | `04:C6D5` | Grab phase offset $12. |
| `04:C6EC` | `0C C9` | `04` | `04:C90C` | `04:C6D5` | Grab phase offset $14. |
| `04:C733` | `58 D0` | `06` | `06:D058` | `04:C732` | Shared contact and terrain descriptor for the rush. |
| `04:C72D` | `90 C6 08` | encoded | `08:C690` | `04:C72C` | Select dash script four. No second random draw occurs. |
| `04:C757` | `1E 85 00` | encoded | `00:851E` | `04:C756` | Queue command $74 after the velocity writes. |
| `04:C75B` | `73 C6 08` | encoded | `08:C673` | `04:C75A` | Tick once even if the script just changed. |
| `04:C786` | `AF D9 00` | encoded | `00:D9AF` | `04:C785` | Both paths through $04:C75F..C784 reach the motion service with no moving timeout. |
| `04:C78E` | `25 F6 08` | encoded | `08:F625` | `04:C78D` | Same helper as x2-actor-tiranos. C set on a rightward body strictly left of the player, or a leftward body at or to the right. |
| `04:C79A` | `90 C6 08` | encoded | `08:C690` | `04:C799` | Select script seven before suppressing ordinary contact damage. |
| `04:C7A4` | `5E CD 08` | encoded | `08:CD5E` | `04:C7A3` | Run the terrain callback after integration and the optional direction test. |
| `04:C7B5` | `73 C6 08` | encoded | `08:C673` | `04:C7B4` | Both an uncaught rush and a new swing advance exactly once. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C6D3

Dispatch grab offsets including the later attachment stages.

```asm
; Source    M   X   Instruction       Interpretation
04:C6D3   8   8   LDX $03           ; X8 reads the independent substep byte.
04:C6D5   8   8   JMP ($C6D8,X)     ; The combat JSR supplied the return. Eleven bank $04 words route offsets zero through $14.
```

### 04:C6EE

Prepare lift state before the opener even if the pool is full.

```asm
; Source    M   X   Instruction       Interpretation
04:C6EE   8   8   LDA #$31          ; Set the 49-count lift budget before the allocation attempt.
04:C6F0   8   8   STA $3B
04:C6F2   8   8   STZ $3C           ; Clear the companion latch. Next $04:C6F4 allocates the flame follower and retries on failure.
```

### 04:C722

Decrement windup first and issue the launch signal.

```asm
; Source    M   X   Instruction       Interpretation
04:C722   8   8   DEC $34           ; $04:C71D branches here on the successful opening visit. DEC immediately leaves 39.
04:C724   8   8   BNE $04:C75A      ; A nonzero byte skips all launch writes and the command.
04:C726   8   8   LDA #$04
04:C728   8   8   STA $03           ; Move into substep four for the next dispatch.
04:C72A   8   8   LDA #$04
04:C72C   8   8   JSL $08C690       ; Select dash script four. No second random draw occurs.
04:C730   8   8   REP #$30          ; Widen registers for descriptor, attribute mask, X test and fixed point velocities.
04:C732  16  16   LDA #$D058        ; Install the same dash contact and terrain geometry as action six.
04:C735  16  16   STA $20
04:C737  16  16   LDA #$0040
04:C73A  16  16   TRB $11           ; Clear orientation bit six without altering other bits of the word.
04:C73C  16  16   LDX #$FBC0        ; Prepare negative 4.25 pixels per moving visit.
04:C73F  16  16   LDA $09DD
04:C742  16  16   CMP $05
04:C744  16  16   BMI $04:C74E      ; Test N after player X minus body X. Equality chooses right.
04:C746  16  16   LDA #$0040
04:C749  16  16   TSB $11           ; Set horizontal flip bit again for rightward launch.
04:C74B  16  16   LDX #$0440
04:C74E  16  16   STX $1A           ; Commit the selected speed. Disable vertical drift.
04:C750  16  16   STZ $1C
04:C752  16  16   SEP #$30          ; Both size flags return to byte mode.
04:C754   8   8   LDA #$74
04:C756   8   8   JSL $00851E       ; Queue command $74 after the velocity writes.
04:C75A   8   8   JSL $08C673       ; Tick once even if the script just changed.
04:C75E   8   8   RTS               ; Resume at the owner recovery and collision tail.
```

### 04:C785

After any trail, move and consume the previous overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:C785   8   8   JSL $00D9AF       ; Both paths through $04:C75F..C784 reach the motion service with no moving timeout.
04:C789   8   8   LDA $3A           ; +$3A still belongs to the preceding scan. The post-action tail clears it later.
04:C78B   8   8   BEQ $04:C7A3
04:C78D   8   8   JSL $08F625       ; Same helper as x2-actor-tiranos. C set on a rightward body strictly left of the player, or a leftward body at or to the right.
04:C791   8   8   BCC $04:C7A3      ; Failed directional test takes the ordinary terrain route.
04:C793   8   8   LDA #$06
04:C795   8   8   STA $03           ; Queue the swing phase for the next scan.
04:C797   8   8   LDA #$07
04:C799   8   8   JSL $08C690       ; Select script seven before suppressing ordinary contact damage.
04:C79D   8   8   LDA #$FF
04:C79F   8   8   STA $26           ; Negative contact damage allows the accepted-contact return at $08:D963.
04:C7A1   8   8   BRA $04:C7B4      ; Bypass terrain and advance the swing on this visit.
```

### 04:C7A3

Move against terrain only if there is no catch.

```asm
; Source    M   X   Instruction       Interpretation
04:C7A3   8   8   JSL $08CD5E       ; Run the terrain callback after integration and the optional direction test.
04:C7A7   8   8   LDA $2B
04:C7A9   8   8   AND #$03          ; The two wall bits govern cancellation.
04:C7AB   8   8   BEQ $04:C7B4      ; No wall joins the selector tick. The floor alone cannot cancel movement.
04:C7AD   8   8   LDA #$04
04:C7AF   8   8   STA $02           ; On a wall queue the jump opener with no recovery write.
04:C7B1   8   8   STZ $03
04:C7B3   8   8   RTS               ; Unlike dash, return before advancing the selector.
```

### 04:C7B4

Tick the current selector and return to combat.

```asm
; Source    M   X   Instruction       Interpretation
04:C7B4   8   8   JSL $08C673       ; Both an uncaught rush and a new swing advance exactly once.
04:C7B8   8   8   RTS               ; The caller clears +$3A before a new contact test and then scans weapons.
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-pool-fa37-1a.md`
- `docs/parity/native-code/x2/x2-pool-f653-26.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagAnimation.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagContact.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `tools/parity/test_x2_bank04_stag_rush.py`

## Open questions

- The owner fixture follows X2FlameStagControlTests.Decision. Hold player (100,256), minimum camera Y zero, scroll Y 128. Return a wall and floor at (100,256) on the third scan. Preserve the first combat jump X at its next air visit and set Y=63 with a wall. Return the original landing pair at the first drop. Keep other terrain responses clear. The room lock, loader completion, selector changes, HP refill and combat choice all run before the attack. Children remain allocated without receiving their own scheduler scans. Commands at $00:849D and $00:8457 are intercepted.
- For rush_samples(image,12,blocked,0,100) the completed refill leaves $7F:CD91=4, choosing the powered row. Request random 8 at n=-1. With blocked=0, n0 sets owner +$3B,$3C=49,0, follower ID $1A argument eight and timer 39. Two forced allocation failures demonstrate that both lift bytes are rewritten before each retry, without pose advancement. From the successful opener, n39 starts the rush without consuming a second random value, n40 emits the first trail then moves by $0440/256 pixels. A wall at that point preserves the prior duration of 15 and schedules wall jump without writing recovery.
- The overlap control enables player descriptor $06:A153 for the first moving scan. At X=90 or 110 with Y=256, n40 keeps the rush active but sets +$3A=1, player HP $10 to $8E and $0A62=1. On n41 the two integrations leave body X=91.5 or 108.5. With a simultaneous wall response left catches X=91 and misses 92. Right misses X=108 and catches 109. The miss calls terrain and returns to wall jump. The catch skips terrain, sets +$26=$FF and immediately advances swing once. Player movement, post-hit recovery and actual attachment are outside this fixture.
- FlameStagContact.CanCatch agrees on those boundaries. FlameStagControl.Rush returns on successful allocation with timer 40 and charge age zero. The native timer and charge pose advance immediately. Compare the first signal at relative n39, then the n40 change of position and spawn eligibility against GrabUsesPreviousContactAndTheIntermediateSwingMarkerThenResumesFromSave. Its artificial contact is aligned to the controller clock.
