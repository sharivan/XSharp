# X2 — Bubble Crab Spin Wheel recoil, floor precedence and counterattack

Entry `$07:C6EA` at file offset `$03C6EA` in the unheadered image. X2 USA. D selects the type 3 ID $1E body, DBR=$06, M8 X8, decimal clear. The existing $07:C310 hit tail saves the receiver column in +$3E, enters action $14 on a surviving hit and leaves +$39 at 59. Recovery uses step bytes 0, 2, 4. Test the preceding pose marker only after landing. Column 10 selects the long dash directly and clears its nested step, bypassing both random draws and the barrier gate. Other columns return to Decide.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1E at D | +$02 | 2 | Action $14, step byte 0, 2 or 4. Counterattack publishes $16,$04. | `07:C2A3`, `07:C6EA`, `07:C6F7`, `07:C738`, `07:C757`, `07:C75B`, `07:C761`, `07:C763` |
| Type 3 ID $1E at D | +$0F | 1 | Negative ends the wait after contact. | `07:C74B`, `07:C74D` |
| Type 3 ID $1E at D | +$11 | 1 | Bit 6, facing saved by the previous damage path. | `07:C6FE`, `07:C700` |
| Type 3 ID $1E at D | +$1A | 2 | Signed horizontal speed. A pure lateral correction stops recoil. | `07:C705`, `07:C742`, `07:C744` |
| Type 3 ID $1E at D | +$1C | 2 | Upward speed before gravity, zeroed on floor. | `07:C70A`, `07:C732`, `07:C734` |
| Type 3 ID $1E at D | +$1E | 1 | Current movement gravity. | `07:C722`, `07:C724` |
| Type 3 ID $1E at D | +$20 | 2 | Bank $06 shape reset to $C644. | `07:C70C`, `07:C70F`, `07:C728` |
| Type 3 ID $1E at D | +$2B | 1 | Terrain bits 0 and 1 for sides, bit 2 for floor. | `07:C72C`, `07:C72E`, `07:C73C`, `07:C73E` |
| Type 3 ID $1E at D | +$2F | 1 | Flight flag before recoil chooses one of two animation streams. | `07:C715`, `07:C717`, `07:C719` |
| Type 3 ID $1E at D | +$37 | 1 | Previous sample, refreshed by the caller after displacement. | `07:C720` |
| Type 3 ID $1E at D | +$3B | 1 | Nested Special step, cleared for the forced long dash. | `07:C75D` |
| Type 3 ID $1E at D | +$3E | 1 | Weapon column from $1F2F on the accepted hit. | `07:C74F`, `07:C751` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C387` | `EA C6` | `07` | `07:C6EA` | `07:C2A5` | Action $14 runs surviving-hit recovery. |
| `07:C6EF` | `F5 C6` | `07` | `07:C6F5` | `07:C6EC` | Step 0 of Hurt, initialize recoil. |
| `07:C6F1` | `20 C7` | `07` | `07:C720` | `07:C6EC` | Step 2 of Hurt, move before testing contact. |
| `07:C6F3` | `4B C7` | `07` | `07:C74B` | `07:C6EC` | Step 4 of Hurt, wait for the prior pose marker. |
| `07:C70D` | `44 C6` | `06` | `06:C644` | `07:C70C` | Normal ten-byte body descriptor in bank $06. |
| `07:C71D` | `90 C6 08` | encoded | `08:C690` | `07:C71C` | Select the pose, then enter movement without another dispatch. |
| `07:C725` | `8D D9 00` | encoded | `00:D98D` | `07:C724` | Apply gravity and position deltas with signed 8.8 velocities. |
| `07:C729` | `5E CD 08` | encoded | `08:CD5E` | `07:C728` | Resolve the resulting terrain probes against the active map. |
| `07:C747` | `73 C6 08` | encoded | `08:C673` | `07:C746` | Advance after each move, including the landing move. |
| `07:C766` | `73 C6 08` | encoded | `08:C673` | `07:C765` | Advance the old animation even on the transition visit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C2A3

Existing action dispatcher for this word

```asm
; Source    M   X   Instruction       Interpretation
07:C2A3   8   8   LDX $02           ; Load the current even action selector.
07:C2A5   8   8   JSR ($C373,X)     ; Use the byte displacement in bank $07. On RTS the caller samples water and tests guard range.
```

### 07:C6EA

Recoil step dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:C6EA   8   8   LDX $03           ; Select by even step byte.
07:C6EC   8   8   JMP ($C6EF,X)     ; Tail jump through words in bank $07. Each target returns to the active body caller.
```

### 07:C6F5

Step zero, initialize position deltas and pose

```asm
; Source    M   X   Instruction       Interpretation
07:C6F5   8   8   LDA #$02          ; Next step is 2.
07:C6F7   8   8   STA $03
07:C6F9   8   8   REP #$20          ; Widen A, retain X8.
07:C6FB  16   8   LDA #$0100        ; Default to +256.
07:C6FE  16   8   BIT $10           ; V copies bit 6 of +$11 from the high byte at +$10.
07:C700  16   8   BVC $07:C705      ; Facing left keeps positive recoil.
07:C702  16   8   LDA #$FF00        ; Facing right recoils at −256.
07:C705  16   8   STA $1A           ; Store the signed 8.8 horizontal velocity.
07:C707  16   8   LDA #$0221
07:C70A  16   8   STA $1C           ; Upward velocity 545 before the first gravity update.
07:C70C  16   8   LDA #$C644        ; Normal shape in bank $06.
07:C70F  16   8   STA $20           ; Discard any raised-claw descriptor.
07:C711  16   8   SEP #$20          ; Return to byte operations.
07:C713   8   8   LDX #$11          ; Ground recoil pose 17.
07:C715   8   8   LDA $2F           ; Existing flight flag also selects the recoil pose.
07:C717   8   8   BEQ $07:C71B
07:C719   8   8   LDX #$1A          ; Nonzero picks pose 26.
07:C71B   8   8   TXA
07:C71C   8   8   JSL $08C690       ; Select the pose, then enter movement without another dispatch.
```

### 07:C720

Step two, floor wins shared contacts

```asm
; Source    M   X   Instruction       Interpretation
07:C720   8   8   LDA $37           ; Read the previous gravity sample.
07:C722   8   8   STA $1E           ; Copy the byte into the movement parameter.
07:C724   8   8   JSL $00D98D       ; Apply gravity and position deltas with signed 8.8 velocities.
07:C728   8   8   JSL $08CD5E       ; Resolve the resulting terrain probes against the active map.
07:C72C   8   8   LDA $2B
07:C72E   8   8   AND #$04          ; Mask floor bit 2 before lateral bits.
07:C730   8   8   BEQ $07:C73C      ; No floor continues at the wall test.
07:C732   8   8   STZ $1C           ; Clear both bytes of upward velocity.
07:C734   8   8   STZ $1D
07:C736   8   8   LDA #$04
07:C738   8   8   STA $03           ; Start step 4, deferring marker inspection to a later visit.
07:C73A   8   8   BRA $07:C746      ; Keep horizontal velocity even if wall contact was simultaneous.
```

### 07:C73C

Step two, side stop and common animation

```asm
; Source    M   X   Instruction       Interpretation
07:C73C   8   8   LDA $2B           ; Reload contacts.
07:C73E   8   8   AND #$03          ; Either side counts.
07:C740   8   8   BEQ $07:C746      ; No wall preserves both velocities.
07:C742   8   8   STZ $1A           ; Clear both bytes of horizontal velocity only.
07:C744   8   8   STZ $1B
07:C746   8   8   JSL $08C673       ; Advance after each move, including the landing move.
07:C74A   8   8   RTS               ; Return M8 X8 to the water and player range checks.
```

### 07:C74B

Step four, wheel exception

```asm
; Source    M   X   Instruction       Interpretation
07:C74B   8   8   LDA $0F           ; Sample the previous pose marker.
07:C74D   8   8   BPL $07:C765      ; N clear keeps waiting, with one animation call.
07:C74F   8   8   LDA $3E           ; Read the weapon column saved on hit.
07:C751   8   8   CMP #$0A          ; Regular Spin Wheel is decimal 10.
07:C753   8   8   BNE $07:C761      ; Any other column, including charged 19, returns to Decide.
07:C755   8   8   LDA #$16
07:C757   8   8   STA $02           ; Publish Special directly.
07:C759   8   8   LDA #$04
07:C75B   8   8   STA $03           ; Select the long dash.
07:C75D   8   8   STZ $3B           ; Its local step must be zero, regardless of the interrupted attack.
07:C75F   8   8   BRA $07:C765      ; Skip Decide. Guard can still preempt this choice in the caller.
```

### 07:C761

Other columns and marker wait tail

```asm
; Source    M   X   Instruction       Interpretation
07:C761   8   8   STZ $02           ; Enter Decide.
07:C763   8   8   STZ $03           ; Reset outer step only.
07:C765   8   8   JSL $08C673       ; Advance the old animation even on the transition visit.
07:C769   8   8   RTS               ; Return with M8 X8. No action RNG has been drawn.
```

## Sources

- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-shared-07ca3d.md`
- `docs/parity/native-code/x2/x2-shared-07c0bf.md`
- `docs/bosses/review/X2-BubbleCrab.md`
- `docs/bosses/review/bubble-crab/Contact.md`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Tests/X2BubbleCrabContactTests.cs`
- `docs/parity/native-code/x2/x2-shared-07c34d.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank07_crab_dash.py`

## Open questions

- The seeded unprotected body starts at (128.5,175.125) relative to camera (3840,512) on stage 3 or (256,1024) on stage 12. Water equals camera Y+175, +$37=96, HP=32. Seed an expiring dash, player X 46 pixels to either side at the same whole Y and a Spin Wheel object. The first launch blocks collision. Call the weapon then body pass on t0.. with queue releases between calls, observing the first enabled contact at t0. Each side starts facing away from the player. No live player input, moving water or barrier actor is simulated.
- The first enabled shot center is 25 pixels toward the boss from player X and six pixels up. Center offsets ±2 at $06:C644, radius 16, and shot radii 9 and 7 at $06:B754 and $06:B9DD yield inclusive player distances 52 and 50 facing the player, 48 and 46 facing away. Stage 3 tests both signs exactly at each limit and one pixel beyond. Only the accepted hit supplies the new facing.
- With the player on the left and +$2F=0, t1 starts pose 17, moves to relative X=129.5 and leaves upward velocity 449. Land on t9 at X=137.5, Y=175+215/256. Read the negative marker on t18. With the player on the right and +$2F=1 at the same height the pose is 26, landing t11 at X=117.5, Y=175+117/256 and transition t15. These are controlled flag variants. Both rooms agree. Counterattack moves on the next visit at t19 or t16. The charged column leaves +$3B=2 stale when selecting Decide.
- BubbleCrabControl.Hurt likewise tests the floor before the walls and uses lastWeapon==10. BubbleCrabControl stores its current substate separately and clears it on Decide. The stale CPU nested step has no effect here because the special chooser and wheel counter both initialize it explicitly. The test checks native receiver, timers and state, leaving managed scheduling, repeated shots, audio and pixel parity open.
