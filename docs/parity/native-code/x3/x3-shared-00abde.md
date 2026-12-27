# X3 — Progress five, first checkpoint-four setup and the two task clocks

$00:ABDE (headerless file offset $002BDE). X3 USA. $00:9DD8 on progress five takes $9E36 and selects mode six. The indexed route from $9987 reaches $AB9B with D zero, DBR=$06 and byte widths. Stage zero and checkpoint four are selected. After the three auxiliary requests the first state sets $D3=2 and suspends. On resume this continuation prepares the window and scene. The later $D3=2 route calls the $AC60 table with an even byte offset in $D4. This selection is distinct from the explicit checkpoint load after $AD97.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F2B | 1 | Nonzero gates ordinary player work in $D957. | `00:ABDE` |
| Low WRAM | $00B5 | 2 | Signed horizontal offset, initialized and replaced after phase two. | `00:ABEE`, `00:AC9B` |
| Player $09D8 | +$05 and +$08 | 2 | Integer coordinates, one word each. | `00:AC27`, `00:AC33` |
| Fixed owner $0CC8 | +$05 and +$08 | 2 | Integer coordinates, one word each. | `00:AC2D`, `00:AC39` |
| Low WRAM | $00D4 | 1 | Even selector, incremented twice at each phase transition. | `00:AC74`, `00:AC76`, `00:AC92`, `00:AC94`, `00:ACB3`, `00:ACB5`, `00:ACC9`, `00:ACCB`, `00:AD6E`, `00:AD70` |
| Low WRAM | $00DE | 1 | Byte countdown used on both sides of the movement loop. The intervening wait uses a word. | `00:AC70`, `00:ACCF`, `00:AD57` |
| Low WRAM | $09CB | 1 | Clock advanced by the scheduler itself. | `00:AC79`, `00:AC9F`, `00:ACB8` |
| Low WRAM | $00CB | 3 | Control shadows with separate changes per phase. | `00:AC80`, `00:AC83`, `00:AC86`, `00:ACA6`, `00:ACA9`, `00:ACBF` |
| Low WRAM | $1F48 | 1 | Scroll step per eligible worker visit. | `00:AD68` |
| Low WRAM | $1F4B | 1 | Enable separate actor-counter eligibility test. | `00:AD6B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:AC21` | `00 80 04` | encoded | `04:8000` | `00:AC20` | Player service preserves the window direct page. |
| `00:AD63` | `7B E9 00` | encoded | `00:E97B` | `00:AD62` | Register the worker using the byte selector in A. |
| `00:AC60` | `70 AC` | `00` | `00:AC70` | `00:AC57` | Phase 00 in the first checkpoint-four script. |
| `00:AC62` | `79 AC` | `00` | `00:AC79` | `00:AC57` | Phase 02 in the first checkpoint-four script. |
| `00:AC64` | `9F AC` | `00` | `00:AC9F` | `00:AC57` | Phase 04 in the first checkpoint-four script. |
| `00:AC66` | `B8 AC` | `00` | `00:ACB8` | `00:AC57` | Phase 06 in the first checkpoint-four script. |
| `00:AC6C` | `57 AD` | `00` | `00:AD57` | `00:AC57` | Phase 0C in the first checkpoint-four script. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:ABDE

First task resume. $ABE6 next calls the common display initializer.

```asm
; Source    M   X   Instruction       Interpretation
00:ABDE   8   8   INC $1F2B         ; Increment the player-pass gate. From zero it becomes one.
00:ABE1   8   8   LDA #$51
00:ABE3   8   8   STA $2107         ; Use DBR=$06 for the direct BG1SC store. The common helper resets all three control bytes $CB..CD.
```

### 00:ABEE

Initial word stores after $ABE9 sets both widths to sixteen.

```asm
; Source    M   X   Instruction       Interpretation
00:ABEE  16  16   STA $00B5         ; A=$FFC8 from $ABEB. Set the first signed horizontal offset to minus 56.
00:ABF1  16  16   LDA #$0020
00:ABF4  16  16   STA $00B7         ; Set the first vertical offset to 32.
00:ABF7  16  16   LDA #$FFE0
00:ABFA  16  16   STA $00BB         ; Set the second vertical offset to minus 32. The intervening word $B9 is untouched.
00:ABFD  16  16   STZ $00BD
00:AC00  16  16   STZ $00BF         ; Clear the last offset. The next path uses $00D6 as D for edges 56, 200, 32 and 127.
```

### 00:AC20

Initial window already built. Call the player service before positioning either record.

```asm
; Source    M   X   Instruction       Interpretation
00:AC20  16  16   JSL $048000       ; D=$00D6, M16/X16. The player entry saves D and P and switches to $09D8 internally.
00:AC24  16  16   LDA #$00A8        ; On return the same word widths and temporary D are active.
00:AC27  16  16   STA $09DD         ; Player integer X=168.
00:AC2A  16  16   LDA #$00D0
00:AC2D  16  16   STA $0CCD         ; Fixed record at $0CC8, integer X=208.
00:AC30  16  16   LDA #$00A0
00:AC33  16  16   STA $09E0         ; Player integer Y=160.
00:AC36  16  16   LDA #$0098
00:AC39  16  16   STA $0CD0         ; Fixed integer Y=152. $AC3C narrows A, restores D, seeds the byte delay at $DE and posts the fade.
```

### 00:AC57

Existing indexed call, included to bind the five previously unlisted destinations.

```asm
; Source    M   X   Instruction       Interpretation
00:AC57   8   8   JSR ($AC60,X)     ; X is the even $D4 byte loaded at $AC55. The return path calls $D957 and tail-enters $DD59.
```

### 00:AC70

Phase zero. Spend 120 dispatches before modifying the three shadows.

```asm
; Source    M   X   Instruction       Interpretation
00:AC70   8   8   DEC $DE           ; DEC is byte-sized. An entry of zero needs 256 decrements.
00:AC72   8   8   BNE $00:AC78
00:AC74   8   8   INC $D4           ; Advance only on post-decrement zero. No next-phase work on this call.
00:AC76   8   8   INC $D4
00:AC78   8   8   RTS
```

### 00:AC79

Phase two. Increment three bytes every fourth scheduler pass.

```asm
; Source    M   X   Instruction       Interpretation
00:AC79   8   8   LDA $09CB         ; The counter comes from $008108, including visits on which the main task was suspended.
00:AC7C   8   8   AND #$03
00:AC7E   8   8   BNE $00:AC9E      ; Only residue zero advances.
00:AC80   8   8   INC $00CB         ; Increment all three bytes without masking the stored values.
00:AC83   8   8   INC $00CC
00:AC86   8   8   INC $00CD
00:AC89   8   8   LDA $00CB
00:AC8C   8   8   AND #$1F          ; Compare only the low five bits of the first.
00:AC8E   8   8   CMP #$1F
00:AC90   8   8   BNE $00:AC9E
00:AC92   8   8   INC $D4
00:AC94   8   8   INC $D4
00:AC96   8   8   REP #$20          ; The advancing path selects word A after the phase increments.
00:AC98  16   8   LDA #$FEC8
00:AC9B  16   8   STA $00B5         ; Overwrite $B5 with minus 312.
00:AC9E  16   8   RTS               ; RTS accepts byte A on both early exits and word A after the store. $AB85 forces byte widths on each fresh dispatch.
```

### 00:AC9F

Phase four. Remove one from the last two bytes every fourth scheduler pass.

```asm
; Source    M   X   Instruction       Interpretation
00:AC9F   8   8   LDA $09CB
00:ACA2   8   8   AND #$03
00:ACA4   8   8   BNE $00:ACB7      ; A nonzero residue returns without changing either byte.
00:ACA6   8   8   DEC $00CC         ; Leave the first component alone.
00:ACA9   8   8   DEC $00CD
00:ACAC   8   8   LDA $00CC
00:ACAF   8   8   AND #$1F          ; Transition on the second low-five-bit field reaching zero. No check of the third field.
00:ACB1   8   8   BNE $00:ACB7
00:ACB3   8   8   INC $D4
00:ACB5   8   8   INC $D4
00:ACB7   8   8   RTS
```

### 00:ACB8

Phase six. Decrement the first byte every eighth scheduler pass.

```asm
; Source    M   X   Instruction       Interpretation
00:ACB8   8   8   LDA $09CB
00:ACBB   8   8   AND #$07          ; Use the low three clock bits.
00:ACBD   8   8   BNE $00:ACD1
00:ACBF   8   8   DEC $00CB
00:ACC2   8   8   LDA $00CB
00:ACC5   8   8   AND #$1F          ; Use the low five result bits. Zero selects phase eight.
00:ACC7   8   8   BNE $00:ACD1
00:ACC9   8   8   INC $D4
00:ACCB   8   8   INC $D4
00:ACCD   8   8   LDA #$78
00:ACCF   8   8   STA $DE           ; Write only $DE. $ACD4 reads $DE and $DF together, so an old high byte would add 256 grants per unit.
00:ACD1   8   8   RTS
```

### 00:AD57

Phase twelve. Decrement the same low byte, then post the next task.

```asm
; Source    M   X   Instruction       Interpretation
00:AD57   8   8   DEC $DE           ; The movement phases leave zero here in the recorded history. The first call wraps to $FF.
00:AD59   8   8   BNE $00:AD72      ; Only call 256 posts the job from that seed.
00:AD5B   8   8   LDA #$40
00:AD5D   8   8   STA $1F5E         ; Set the request flag before registering the selector.
00:AD60   8   8   LDA #$52
00:AD62   8   8   JSL $00E97B       ; A=$52. $E97B registers $E624 at $0060 in this revision.
00:AD66   8   8   LDA #$01
00:AD68   8   8   STA $1F48         ; Override the default scroll step with one.
00:AD6B   8   8   STA $1F4B         ; Enable the test of $09CC low three bits in $E840.
00:AD6E   8   8   INC $D4           ; Advance to $0E. $AD73 waits on the task status, independent of the preceding timer.
00:AD70   8   8   INC $D4
00:AD72   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-shared-009571.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-shared-07fdd6.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-shared-04b4bc.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Entities/PlayerX3Victory.cs`
- `XSharp.Tests/X3VictoryTimingTests.cs`
- `tools/parity/test_x1_sigma_handoff.py`
- `tools/parity/test_x2_scripted_actions.py`

## Open questions

- Regression. test_x3_final_checkpoint.py exercises the real $9DD8 progression check, then supplies stage zero, checkpoint four and $D3=2 at the resume. Isolated calls check all eight clock phases, a stale $DF and a zero byte timer. The $AC55 paths stop before running the common actor and display calls. The new test complements the single-increment, hooked $AD02 experiment in test_x3_bank07.py.
- The optional --complete path supplies stage 0D, the last countdown visit at $03:B965 and a one-count remaining victory deadline. Suppress audio using $1FB2 bit zero and use the draining and grant assumptions of test_x3_gauntlet_rooms. No calls are replaced or physical frame rate inferred. The setup continuation runs on grant 110. Phases 0, 2, 4, 6 and 8 first run on 111, 231, 353, 477 and 721. The word wait sees 120. There are 56 updates at $ACE1 on the even grants 842..952.
- Phase ten actually sees two grants between successive $AD40 samples, giving 64 visits on grants 954..1080. Only 32 samples adjust vertical positions. After the final window result of one, $AD4D starts the conditional setup. Phase twelve begins at 1081 and posts the next task at 1336. The separate $09CC clock advances inside $D957 and the new job tests its low three bits. The job enters on 1336 with $09CC=$52 and retires on 6711 with $09CC=$51. The main task sees the idle state at 6712. The next 180-visit delay expires on 6892. After 31 further fade grants the second branch starts on 6924.
- PlayerX3Victory and X3VictoryTimingTests use native variant five to suppress the victory pose in ordinary rooms. That player rule alone does not perform the later two-branch script or select checkpoint four. Check the campaign callback independently before inferring a missing route. The X2 test_x2_scripted_actions comparison instead selects stage 05 checkpoint seven. X1 test_x1_sigma_handoff checks a different late handoff where availability of a message slot changes when progress four appears. The three timers have no established one-to-one mapping.
