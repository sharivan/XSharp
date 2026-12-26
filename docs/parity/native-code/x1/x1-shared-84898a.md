# X1 — RGB mode, navigation, window and palette selection

X1 USA v1.0, $84:898A at headerless file offset $02098A. The $86:A5AF text labels, the $86:A5CD hex lookup, the five-bit channel selectors and the $0300 shadow identify an RGB editor. We call this routine directly with DBR=$86, a bank with low WRAM mirrors, and M16/X16. Its PHP/PHD and PLD/PLP pair restores caller status and direct page, but A, X and Y are scratch. The mode sets D=$1E08, saves color zero and two display bytes, then waits for a nonzero $0B9D between submissions. The three $8A4B words select palette half, line and channel editing by offsets 0, 2 and 4. The queue length at $A3 is a byte offset. Requests do not prove when the screen changes. No ordinary entry to this mode has been demonstrated.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E08 | +$00 | 2 | Activity byte followed by the even submode. No range check on the indirect JSR. | `84:8992`, `84:89C1`, `84:8A09`, `84:8A6A`, `84:8A90`, `84:8AEA` |
| D = $1E08 | +$04 | 2 | Inherited horizontal scroll. Neither byte is cleared on entry. | `84:8E84`, `84:8E91`, `84:8E9F`, `84:8EB1` |
| D = $1E08 | +$07 | 2 | Component 0..2 and slot 0..15. | `84:8996`, `84:8AB0`, `84:8ACF` |
| D = $1E08 | +$10 | 2 | Line within a half, then half index. | `84:89BB`, `84:89BD`, `84:8A5C`, `84:8A82` |
| D = $1E08 | +$12 | 2 | Saved display bytes $C0..C1. | `84:89AC`, `84:89B1`, `84:8A2E`, `84:8A33` |
| D = $1E08 | +$16 | 1 | Eight packed activity bits, consumed on exit. | `84:8E55`, `84:8E67` |
| D = $1E08 | +$17 | 1 | Window switch. | `84:89BF`, `84:8D33` |
| D = $1E08 | +$18 | 2 | Left and right screen coordinates used on the next visit. | `84:8A01`, `84:8A06`, `84:8EA8`, `84:8EAD` |
| D = $1E08 | +$2F | 2 | Backdrop snapshot restored to $0300 at exit. | `84:89A5`, `84:8A43` |
| Low bank, DBR $86 | +$B9D | 1 | External ready pulse. Three independent busy waits have no timeout. | `84:89CE`, `84:89D5`, `84:89FA`, `84:8A21` |
| Low bank, DBR $86 | +$AD | 1 | Held mask. Bits $10/$20 scroll and exact $80 exits. | `84:8A17`, `84:8E77` |
| Low bank, DBR $86 | +$B1 | 2 | Bit six in the first byte toggles the window. The next byte selects and edits fields. | `84:8D28`, `84:8AD1`, `84:8AD6`, `84:8AE3` |
| Low bank, DBR $86 | +$8FC | 4 | Measurement bytes 0, vertical count, 1, $20. No calibrated visual time is inferred. | `84:89E4`, `84:89ED`, `84:89F2`, `84:89F7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:89C9` | `F0 8A` | `84` | `84:8AF0` | `84:89C8` | Enqueue four label runs from $86:A59F. |
| `84:89CC` | `4D 8E` | `84` | `84:8E4D` | `84:89CB` | Pack the eight activity bits and suspend their records. |
| `84:89DB` | `A0 8B` | `84` | `84:8BA0` | `84:89DA` | Refresh the backdrop and all displayed channels. |
| `84:8A0C` | `4B 8A` | `84` | `84:8A4B` | `84:8A0B` | Indexed pointer table in the program bank. JSR uses PBR, X8 and the even mode offset. No bounds check. |
| `84:8A0F` | `5E 8C` | `84` | `84:8C5E` | `84:8A0E` | Emit four cursor descriptors. |
| `84:8A12` | `28 8D` | `84` | `84:8D28` | `84:8A11` | Toggle the window on the supplied $00B1 bit 6. |
| `84:8A15` | `77 8E` | `84` | `84:8E77` | `84:8A14` | Move the window and publish the scroll word. |
| `84:8A2C` | `64 8E` | `84` | `84:8E64` | `84:8A2B` | Restore packed bit zero, not the full original records. |
| `84:8A4B` | `51 8A` | `84` | `84:8A51` | `84:8A0B` | Phase zero toggles BG versus OBJ. |
| `84:8A4D` | `6D 8A` | `84` | `84:8A6D` | `84:8A0B` | Phase two selects a line within that half. |
| `84:8A4F` | `93 8A` | `84` | `84:8A93` | `84:8A0B` | Phase four selects an entry and edits one component. |
| `84:8A5F` | `A0 8B` | `84` | `84:8BA0` | `84:8A5E` | Redraw the selected 16-color line. |
| `84:8A85` | `A0 8B` | `84` | `84:8BA0` | `84:8A84` | Refresh even for a zero net change. |
| `84:8AE1` | `57 8D` | `84` | `84:8D57` | `84:8AE0` | Alter the selected channel when either high bit is set. |
| `84:8AED` | `A0 8B` | `84` | `84:8BA0` | `84:8AEC` | Redraw even with no input at all. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:898A

Mode entry. No local DBR setup. The test supplies $86.

```asm
; Source    M   X   Instruction       Interpretation
84:898A  16  16   PHP               ; Keep the caller's status on the stack. The listing uses a wide caller.
84:898B  16  16   PHD               ; Save D before entering the mode record at $1E08.
84:898C  16  16   REP #$20
84:898E  16  16   LDA #$1E08
84:8991  16  16   TCD
84:8992  16  16   STZ $00
84:8994  16  16   STZ $02
84:8996  16  16   STZ $07           ; Clear component and slot in one word. D+$04 remains inherited.
84:8998  16  16   STZ $00BE
84:899B  16  16   STZ $00BC
84:899E  16  16   STZ $14
84:89A0  16  16   STZ $18
84:89A2  16  16   LDA $0300         ; Snapshot the backdrop color before the preview can overwrite it.
84:89A5  16  16   STA $2F
84:89A7  16  16   SEP #$30
84:89A9   8   8   LDA $00C0         ; Save the two display shadows independently.
84:89AC   8   8   STA $12
84:89AE   8   8   LDA $00C1
84:89B1   8   8   STA $13
84:89B3   8   8   LDA #$17          ; Both shadows get $17 during editing.
84:89B5   8   8   STA $00C0
84:89B8   8   8   STA $00C1
84:89BB   8   8   STZ $11
84:89BD   8   8   STZ $10
84:89BF   8   8   STZ $17
84:89C1   8   8   INC $00           ; Set the low activity byte. Adjacent mode offset remains zero.
84:89C3   8   8   LDA #$04
84:89C5   8   8   STA $00A2
84:89C8   8   8   JSR $8AF0         ; Enqueue four label runs from $86:A59F.
84:89CB   8   8   JSR $8E4D         ; Pack the eight activity bits and suspend their records.
84:89CE   8   8   STZ $0B9D         ; Release the ready byte. The next two stores reset the output cursor.
84:89D1   8   8   STZ $14
84:89D3   8   8   STZ $15
```

### 84:89D5

First wait and repeated loop. A visit is a ready pulse, not a modeled video frame.

```asm
; Source    M   X   Instruction       Interpretation
84:89D5   8   8   LDA $0B9D         ; No timeout. First pulse separates setup from the sixteen data rows.
84:89D8   8   8   BEQ $84:89D5
84:89DA   8   8   JSR $8BA0         ; Refresh the backdrop and all displayed channels.
84:89DD   8   8   STZ $0B9D         ; Next pulse separates the first rows from the input loop.
84:89E0   8   8   STZ $14
84:89E2   8   8   STZ $15
84:89E4   8   8   STZ $08FC
84:89E7   8   8   LDA $2137         ; Read PPU counter latch and vertical counter. The tests supply their port values.
84:89EA   8   8   LDA $213D
84:89ED   8   8   STA $08FD         ; Only one byte of the counter is copied.
84:89F0   8   8   LDA #$01
84:89F2   8   8   STA $08FE
84:89F5   8   8   LDA #$20
84:89F7   8   8   STA $08FF
84:89FA   8   8   LDA $0B9D         ; Repeat until the external producer changes $0B9D.
84:89FD   8   8   BEQ $84:89FA
84:89FF   8   8   LDA $18
84:8A01   8   8   STA $2126         ; The left and right window bounds precede this visit's scroll calculation.
84:8A04   8   8   LDA $19
84:8A06   8   8   STA $2127
84:8A09   8   8   LDX $01
84:8A0B   8   8   JSR ($8A4B,X)     ; JSR uses PBR, X8 and the even mode offset. No bounds check.
84:8A0E   8   8   JSR $8C5E         ; Emit four cursor descriptors.
84:8A11   8   8   JSR $8D28         ; Toggle the window on the supplied $00B1 bit 6.
84:8A14   8   8   JSR $8E77         ; Move the window and publish the scroll word.
84:8A17   8   8   LDA $00AD
84:8A1A   8   8   CMP #$80          ; Only exact $80 exits. A held $90 also scrolls and loops.
84:8A1C   8   8   BNE $84:89DD
84:8A1E   8   8   STZ $0B9D
```

### 84:8A21

Restore after one last ready pulse.

```asm
; Source    M   X   Instruction       Interpretation
84:8A21   8   8   LDA $0B9D         ; The exit handshake also waits indefinitely.
84:8A24   8   8   BEQ $84:8A21
84:8A26   8   8   LDA #$04
84:8A28   8   8   STA $00A2
84:8A2B   8   8   JSR $8E64         ; Restore packed bit zero, not the full original records.
84:8A2E   8   8   LDA $12
84:8A30   8   8   STA $00C0
84:8A33   8   8   LDA $13
84:8A35   8   8   STA $00C1         ; Last display shadow write. $212E is not reset here.
84:8A38   8   8   STZ $2123         ; Clear window selectors $2123..25.
84:8A3B   8   8   STZ $2124
84:8A3E   8   8   STZ $2125
84:8A41   8   8   REP #$20
84:8A43  16   8   LDA $2F
84:8A45  16   8   STA $0300         ; Restore the old backdrop word. Other palette edits survive.
84:8A48  16   8   PLD               ; Recover D, then P, then return long.
84:8A49  16   8   PLP
```

### 84:8A4A

Restore after one last ready pulse.

```asm
; Source    M   X   Instruction       Interpretation
84:8A4A  16  16   RTL               ; Shown for the M16/X16 caller used in the fixture.
```

### 84:8A51

Select one of two palette halves.

```asm
; Source    M   X   Instruction       Interpretation
84:8A51   8   8   LDA $00B2
84:8A54   8   8   AND #$03          ; Either direction, even both together, toggles exactly once.
84:8A56   8   8   BEQ $84:8A61
84:8A58   8   8   LDA #$01
84:8A5A   8   8   EOR $11
84:8A5C   8   8   STA $11
84:8A5E   8   8   JSR $8BA0         ; Redraw the selected 16-color line.
84:8A61   8   8   LDA $00B2
84:8A64   8   8   AND #$10          ; Bit 4 is independent and advances focus to the line.
84:8A66   8   8   BEQ $84:8A6C
84:8A68   8   8   LDA #$02
84:8A6A   8   8   STA $01
84:8A6C   8   8   RTS
```

### 84:8A6D

Select a line modulo eight.

```asm
; Source    M   X   Instruction       Interpretation
84:8A6D   8   8   LDA $00B2
84:8A70   8   8   BIT #$03
84:8A72   8   8   BEQ $84:8A87
84:8A74   8   8   BIT #$02          ; Decrement before testing increment. Both directions cancel.
84:8A76   8   8   BEQ $84:8A7A
84:8A78   8   8   DEC $10
84:8A7A   8   8   BIT #$01
84:8A7C   8   8   BEQ $84:8A80
84:8A7E   8   8   INC $10
84:8A80   8   8   LDA #$F8
84:8A82   8   8   TRB $10           ; TRB masks the line to three bits.
84:8A84   8   8   JSR $8BA0         ; Refresh even for a zero net change.
84:8A87   8   8   LDA $00B2
84:8A8A   8   8   BIT #$10
84:8A8C   8   8   BEQ $84:8A92
84:8A8E   8   8   LDA #$04          ; Advance the table byte offset to four.
84:8A90   8   8   STA $01
84:8A92   8   8   RTS
```

### 84:8A93

Select red, green or blue, then a row and finally a signed edit.

```asm
; Source    M   X   Instruction       Interpretation
84:8A93   8   8   LDA $00B2
84:8A96   8   8   BIT #$03
84:8A98   8   8   BEQ $84:8AB5
84:8A9A   8   8   BIT #$01          ; Bit zero takes priority over bit one.
84:8A9C   8   8   BEQ $84:8AA9
84:8A9E   8   8   LDA $07
84:8AA0   8   8   INC A
84:8AA1   8   8   CMP #$03          ; Wrap 2 to 0.
84:8AA3   8   8   BCC $84:8AB0
84:8AA5   8   8   LDA #$00
84:8AA7   8   8   BRA $84:8AB0
```

### 84:8AA9

Select red, green or blue, then a row and finally a signed edit.

```asm
; Source    M   X   Instruction       Interpretation
84:8AA9   8   8   LDA $07           ; The other horizontal input wraps 0 to 2.
84:8AAB   8   8   DEC A
84:8AAC   8   8   BPL $84:8AB0
84:8AAE   8   8   LDA #$02
84:8AB0   8   8   STA $07
84:8AB2   8   8   LDA $00B2
84:8AB5   8   8   BIT #$0C          ; Vertical inputs use bits two and three.
84:8AB7   8   8   BEQ $84:8AD1
84:8AB9   8   8   BIT #$08          ; Bit three wins when both are supplied.
84:8ABB   8   8   BEQ $84:8AC6
84:8ABD   8   8   LDA $08
84:8ABF   8   8   DEC A
84:8AC0   8   8   BPL $84:8ACF
84:8AC2   8   8   LDA #$0F
84:8AC4   8   8   BRA $84:8ACF
```

### 84:8AC6

Select red, green or blue, then a row and finally a signed edit.

```asm
; Source    M   X   Instruction       Interpretation
84:8AC6   8   8   LDA $08           ; Positive direction advances the slot modulo sixteen.
84:8AC8   8   8   INC A
84:8AC9   8   8   CMP #$10
84:8ACB   8   8   BCC $84:8ACF
84:8ACD   8   8   LDA #$00
84:8ACF   8   8   STA $08           ; Also selected when decrement reaches a nonnegative slot.
84:8AD1   8   8   LDA $00B1         ; Shift $00B1 down twice then OR $00B2. Only $00B2 can supply bits 6 or 7.
84:8AD4   8   8   LSR A
84:8AD5   8   8   LSR A
84:8AD6   8   8   ORA $00B2
84:8AD9   8   8   STA $0000
84:8ADC   8   8   BIT #$C0
84:8ADE   8   8   BEQ $84:8AE3
84:8AE0   8   8   JSR $8D57         ; Alter the selected channel when either high bit is set.
84:8AE3   8   8   LDA $00B2
84:8AE6   8   8   AND #$10
84:8AE8   8   8   BEQ $84:8AEC
84:8AEA   8   8   STZ $01           ; Bit four returns focus to palette-half selection.
84:8AEC   8   8   JSR $8BA0         ; Redraw even with no input at all.
84:8AEF   8   8   RTS
```

### 84:8D28

Direct PPU requests on a toggle, with no emulated display.

```asm
; Source    M   X   Instruction       Interpretation
84:8D28   8   8   LDA $00B1
84:8D2B   8   8   AND #$40          ; No write unless the mask contains $40.
84:8D2D   8   8   BEQ $84:8D56
84:8D2F   8   8   LDA $17
84:8D31   8   8   EOR #$01          ; Invert the local latch.
84:8D33   8   8   STA $17
84:8D35   8   8   BEQ $84:8D4A
84:8D37   8   8   LDA #$22
84:8D39   8   8   STA $2123         ; Enable window 1 for the first two layers.
84:8D3C   8   8   STZ $2124
84:8D3F   8   8   LDA #$02
84:8D41   8   8   STA $2125         ; Enable window 1 for OBJ. The main screen request is $17.
84:8D44   8   8   LDA #$17
84:8D46   8   8   STA $212E
84:8D49   8   8   RTS
```

### 84:8D4A

Direct PPU requests on a toggle, with no emulated display.

```asm
; Source    M   X   Instruction       Interpretation
84:8D4A   8   8   STZ $2123         ; Clear all three window masks and the main screen enable.
84:8D4D   8   8   STZ $2124
84:8D50   8   8   STZ $2125
84:8D53   8   8   STZ $212E
84:8D56   8   8   RTS
```

### 84:8E4D

Suspend eight seven-byte records before the first display pulse.

```asm
; Source    M   X   Instruction       Interpretation
84:8E4D   8   8   LDX #$00
84:8E4F   8   8   STZ $16
84:8E51   8   8   LDA $0AA1,X       ; Low bit of $0AA1 + 7*i for i=0..7.
84:8E54   8   8   LSR A
84:8E55   8   8   ROL $16           ; ROL shifts the first activity bit toward bit seven.
84:8E57   8   8   STZ $0AA1,X       ; Clear the whole byte. The high bits are discarded.
84:8E5A   8   8   TXA
84:8E5B   8   8   CLC
84:8E5C   8   8   ADC #$07
84:8E5E   8   8   TAX
84:8E5F   8   8   CMP #$38          ; Stop after the record with offset $31.
84:8E61   8   8   BCC $84:8E51
84:8E63   8   8   RTS
```

### 84:8E64

Resume in reverse byte order.

```asm
; Source    M   X   Instruction       Interpretation
84:8E64   8   8   LDA #$31          ; Start at slot seven, offset $31.
84:8E66   8   8   TAX
84:8E67   8   8   LSR $16           ; Old bit seven is last to emerge.
84:8E69   8   8   BCC $84:8E70
84:8E6B   8   8   LDA #$01
84:8E6D   8   8   STA $0AA1,X       ; Only previously active records get a write of one.
84:8E70   8   8   TXA
84:8E71   8   8   SEC
84:8E72   8   8   SBC #$07
84:8E74   8   8   BCS $84:8E66      ; Stop on unsigned borrow after offset zero.
84:8E76   8   8   RTS
```

### 84:8E77

Shift the inspection window horizontally in steps of four.

```asm
; Source    M   X   Instruction       Interpretation
84:8E77   8   8   LDA $00AD
84:8E7A   8   8   BIT #$30          ; With no held input skip the bounds computation, but still publish the scroll.
84:8E7C   8   8   BEQ $84:8EAF
84:8E7E   8   8   BIT #$20          ; $20 wins over $10.
84:8E80   8   8   REP #$20
84:8E82  16   8   BEQ $84:8E91
84:8E84  16   8   LDA $04
84:8E86  16   8   CLC
84:8E87  16   8   ADC #$0004        ; Positive direction clamps to zero.
84:8E8A  16   8   BMI $84:8E9F
84:8E8C  16   8   LDA #$0000
84:8E8F  16   8   BRA $84:8E9F
```

### 84:8E91

Shift the inspection window horizontally in steps of four.

```asm
; Source    M   X   Instruction       Interpretation
84:8E91  16   8   LDA $04           ; Negative direction clamps to $FF50, or minus 176.
84:8E93  16   8   SEC
84:8E94  16   8   SBC #$0004
84:8E97  16   8   CMP #$FF50
84:8E9A  16   8   BPL $84:8E9F
84:8E9C  16   8   LDA #$FF50
84:8E9F  16   8   STA $04           ; Store a word. Only the low byte is negated next.
84:8EA1  16   8   SEP #$20
84:8EA3   8   8   LDA $04
84:8EA5   8   8   EOR #$FF
84:8EA7   8   8   INC A
84:8EA8   8   8   STA $18           ; Left bound = -scroll modulo 256.
84:8EAA   8   8   CLC
84:8EAB   8   8   ADC #$48          ; Right bound = left + 72 modulo 256.
84:8EAD   8   8   STA $19
84:8EAF   8   8   REP #$20
84:8EB1  16   8   LDA $04
84:8EB3  16   8   STA $00BC         ; Publish the scroll even if no button was pressed.
84:8EB6  16   8   STZ $00BE         ; Clear the other axis each visit.
84:8EB9  16   8   SEP #$20
84:8EBB   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-shared-849156.md`
- `tools/parity/test_x1_bank84_rgb.py`
- `tools/parity/native_notes/x1-shared-84893d.json`
- `tools/parity/native_notes/x1-shared-848d57.json`

## Open questions

- Pulsed reads feed only the external ready bit, input and port state. CPU-side traces prove the order of writes. They do not establish vblank alignment, pixel output or whether the mode is available to players.
- No direct JSL/JML to bank $84 or its mirror $04 appears in the pinned X1 image. The text signature and entry byte sequence do not occur verbatim in the pinned sequels. An indirect caller or a rewritten equivalent is still possible.
- The XSharp engine has not been run in a corresponding inspection mode. Avoid treating these controls as ordinary gameplay.
