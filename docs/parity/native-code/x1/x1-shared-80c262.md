# X1 — Stage information panel, priority clear and delayed single-cell updates

X1 USA v1.0, $80:C262 at headerless file offset $004262. After the stage-select handler, the caller processes the panel with D still at $1E48. A refresh takes one whole visit and uses selector $36 to overwrite a ten-by-ten rectangle. A pending stage stream survives this pass. On later visits each ordinary cell consumes three ticks. A row break immediately spends one tick of the next interval. The final $FF does not disable the local state or advance its pointer. It leaves an unsigned wait of 255.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E48 | +$03 | 1 | Page zero, two or four. | `80:C0CD`, `80:C257` |
| D = $1E48 | +$04 | 1 | Column on the four-by-four board. | `80:C0DC` |
| D = $1E48 | +$07 | 1 | Row on the board. | `80:C0D7` |
| D = $1E48 | +$0A | 1 | Movement request. | `80:BE4A`, `80:C0C9` |
| D = $1E48 | +$16 | 1 | Zero inactive, positive pending setup, negative active. The terminator never clears it. | `80:BD03`, `80:C0D5`, `80:C0EB`, `80:C25F`, `80:C274`, `80:C27D` |
| D = $1E48 | +$17 | 1 | Stage minus one, range zero through seven on the reviewed path. | `80:C0E9`, `80:C283` |
| D = $1E48 | +$18 | 1 | Full refresh has priority over activity. The service consumes all nonzero requests together. | `80:C036`, `80:C088`, `80:C0B8`, `80:C0D3`, `80:C262`, `80:C271` |
| D = $1E48 | +$19 | 1 | Countdown. Three per cell. Row break returns two, end marker returns 255. | `80:C0EF`, `80:C281`, `80:C298`, `80:C2AF`, `80:C2FA` |
| D = $1E48 | +$1A | 1 | Panel column begins at eleven. | `80:C296`, `80:C2C2`, `80:C2FC` |
| D = $1E48 | +$1B | 1 | Panel row begins at nine. Nine row breaks in each reviewed stream. | `80:C292`, `80:C2B1`, `80:C2CA` |
| D = $1E48 | +$1C | 2 | Current stream pointer in bank $86. The high byte has a different role on page zero. | `80:C034`, `80:C28C`, `80:C29D`, `80:C2A9`, `80:C2F4` |
| Low WRAM | $0000 | 2 | Panel column used for address addition. | `80:C2C7`, `80:C2D5` |
| Low WRAM | $00A4 | 1 | Byte end of the inline queue. | `80:C2B5`, `80:C2EF` |
| Low WRAM | $0600 | 256 | Each emitted cell contributes a six-byte packet. No publication on a wait or control byte. | `80:C2B8`, `80:C2BD`, `80:C2DC`, `80:C2E3`, `80:C2E8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:BCE4` | `62 C2` | `80` | `80:C262` | `80:BCE3` | Panel after phase dispatch. |
| `80:BE61` | `C9 C0` | `80` | `80:C0C9` | `80:BE60` | Movement producer. |
| `80:C26E` | `E1 89` | `80` | `80:89E1` | `80:C26D` | Rectangle request. |
| `86:9C17` | `27 9C` | `86` | `86:9C27` | `80:C289` | Stage 1. 67 cells, nine row breaks, first $FF at $86:9C73 on stream visit 222, excluding the priority clear. |
| `86:9C19` | `74 9C` | `86` | `86:9C74` | `80:C289` | Stage 2. 73 cells, nine row breaks, first $FF at $86:9CC6 on stream visit 240, excluding the priority clear. |
| `86:9C1B` | `C7 9C` | `86` | `86:9CC7` | `80:C289` | Stage 3. 71 cells, nine row breaks, first $FF at $86:9D17 on stream visit 234, excluding the priority clear. |
| `86:9C1D` | `18 9D` | `86` | `86:9D18` | `80:C289` | Stage 4. 67 cells, nine row breaks, first $FF at $86:9D64 on stream visit 222, excluding the priority clear. |
| `86:9C1F` | `65 9D` | `86` | `86:9D65` | `80:C289` | Stage 5. 63 cells, nine row breaks, first $FF at $86:9DAD on stream visit 210, excluding the priority clear. |
| `86:9C21` | `AE 9D` | `86` | `86:9DAE` | `80:C289` | Stage 6. 71 cells, nine row breaks, first $FF at $86:9DFE on stream visit 234, excluding the priority clear. |
| `86:9C23` | `FF 9D` | `86` | `86:9DFF` | `80:C289` | Stage 7. 72 cells, nine row breaks, first $FF at $86:9E50 on stream visit 237, excluding the priority clear. |
| `86:9C25` | `51 9E` | `86` | `86:9E51` | `80:C289` | Stage 8. 65 cells, nine row breaks, first $FF at $86:9E9B on stream visit 216, excluding the priority clear. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:9B93` | `031B93` | `80:C0DF` | 16 | 1 | 1 | 16 | Board IDs. The eight regular entries select streams. Seven negative entries and one nine do not. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:BCD1

M8/X8 and DBR $86. Stage selection in x1-stage-route.

```asm
; Source    M   X   Instruction       Interpretation
80:BCD1   8   8   PHD
80:BCD2   8   8   PEA $1E48
80:BCD5   8   8   PLD               ; D = $1E48 through both local calls.
80:BCD6   8   8   LDA $04
80:BCD8   8   8   STA $22
80:BCDA   8   8   LDA $07
80:BCDC   8   8   STA $24
80:BCDE   8   8   LDX $01
80:BCE0   8   8   JSR ($BCEF,X)     ; The phase may change before the panel pass.
80:BCE3   8   8   JSR $C262         ; Process requests before restoring D or composing display output.
80:BCE6   8   8   PLD
80:BCE7   8   8   JSL $81808F
80:BCEB   8   8   JSR $D585
80:BCEE   8   8   RTS
```

### 80:BCF7

First phase.

```asm
; Source    M   X   Instruction       Interpretation
80:BCF7   8   8   LDA #$02
80:BCF9   8   8   STA $01
80:BCFB   8   8   STZ $15
80:BCFD   8   8   STZ $1E
80:BCFF   8   8   STZ $0E
80:BD01   8   8   STZ $18           ; No pending rectangle.
80:BD03   8   8   STZ $16           ; No active stream.
80:BD05   8   8   STZ $17           ; Reset the stream index.
```

### 80:BE4A

Navigation in x1-shared-818000.

```asm
; Source    M   X   Instruction       Interpretation
80:BE4A   8   8   STZ $0A           ; Clear this visit's movement indicator.
80:BE4C   8   8   JSR $BF4C         ; Read cursor motion.
80:BE4F   8   8   LDA $00AC
80:BE52   8   8   AND #$40
80:BE54   8   8   BNE $80:BE5D
80:BE56   8   8   LDA $00AC
80:BE59   8   8   AND #$80
80:BE5B   8   8   BEQ $80:BE60
80:BE5D   8   8   JSR $BFE8         ; Apply confirmation if requested.
80:BE60   8   8   JSR $C0C9         ; Translate logical movement into panel state.
80:BE63   8   8   JSL $818000       ; An actor update still intervenes before the panel pass.
80:BE67   8   8   RTS
```

### 80:C0C9

Only the part of the existing navigation listing that writes the fields read here.

```asm
; Source    M   X   Instruction       Interpretation
80:C0C9   8   8   LDA $0A
80:C0CB   8   8   BEQ $80:C13B      ; No movement leaves this producer idle.
80:C0CD   8   8   LDA $03
80:C0CF   8   8   CMP #$04
80:C0D1   8   8   BNE $80:C0F1      ; Only page four selects the stage stream.
80:C0D3   8   8   INC $18           ; Request a full rectangle first.
80:C0D5   8   8   STZ $16           ; Cancel any previous stream.
80:C0D7   8   8   LDA $07
80:C0D9   8   8   ASL A
80:C0DA   8   8   ASL A
80:C0DB   8   8   CLC
80:C0DC   8   8   ADC $04           ; Cell = four times row plus column.
80:C0DE   8   8   TAX
80:C0DF   8   8   LDA $9B93,X
80:C0E2   8   8   BMI $80:C0F1      ; Negative entries do not request a new stream.
80:C0E4   8   8   CMP #$09
80:C0E6   8   8   BEQ $80:C0F1      ; Exclude the fortress cell too.
80:C0E8   8   8   DEC A
80:C0E9   8   8   STA $17           ; The remaining IDs one through eight yield zero through seven.
80:C0EB   8   8   INC $16           ; Positive means initialize on a later visit.
80:C0ED   8   8   LDA #$01
80:C0EF   8   8   STA $19           ; Temporary timer one is overwritten by initialization.
```

### 80:C24A

Page switch in x1-shared-808be4. Separate $0500 rectangle work precedes cancellation.

```asm
; Source    M   X   Instruction       Interpretation
80:C24A   8   8   PHA
80:C24B   8   8   LDA $03
80:C24D   8   8   STA $14
80:C24F   8   8   INC A
80:C250   8   8   ASL A
80:C251   8   8   TAY
80:C252   8   8   JSL $808BE4
80:C256   8   8   PLA
80:C257   8   8   STA $03           ; Change the page.
80:C259   8   8   ASL A
80:C25A   8   8   TAY
80:C25B   8   8   JSL $808BE4
80:C25F   8   8   STZ $16           ; Cancel even if the stream had reached its terminator.
80:C261   8   8   RTS
```

### 80:C032

End of the change to page 0.

```asm
; Source    M   X   Instruction       Interpretation
80:C032   8   8   LDA #$01
80:C034   8   8   STA $1D
80:C036   8   8   INC $18           ; Queue the rectangle pass. Multiple increments still request one pass.
80:C038   8   8   RTS
```

### 80:C088

End of the change to page 2.

```asm
; Source    M   X   Instruction       Interpretation
80:C088   8   8   INC $18           ; Queue the rectangle pass. Multiple increments still request one pass.
80:C08A   8   8   RTS
```

### 80:C0B8

End of the change to page 4.

```asm
; Source    M   X   Instruction       Interpretation
80:C0B8   8   8   INC $18           ; Queue the rectangle pass. Multiple increments still request one pass.
80:C0BA   8   8   RTS
```

### 80:C262

First priority. D = $1E48, byte registers, DBR $86. Arithmetic assumes decimal clear.

```asm
; Source    M   X   Instruction       Interpretation
80:C262   8   8   LDA $18
80:C264   8   8   BEQ $80:C274      ; Any nonzero value selects this pass.
80:C266   8   8   PHD
80:C267   8   8   PEA $0000
80:C26A   8   8   PLD               ; Temporarily switch to page zero for the inline writer.
80:C26B   8   8   LDA #$36
80:C26D   8   8   JSR $89E1         ; Ten packets of ten words each, from VRAM word $092B through the row at $0A4B.
80:C270   8   8   PLD               ; Restore controller D, setting N/Z from $1E48.
80:C271   8   8   STZ $18           ; Clear only the refresh request. Preserve +$16 and the timer.
80:C273   8   8   RTS               ; No stream byte can be processed in the same pass.
```

### 80:C274

No pending rectangle.

```asm
; Source    M   X   Instruction       Interpretation
80:C274   8   8   LDA $16
80:C276   8   8   BNE $80:C279      ; Test state before looking at the timer.
80:C278   8   8   RTS               ; Zero returns Z set without any change.
```

### 80:C279

Initialization and common countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:C279   8   8   BMI $80:C298      ; Negative values resume the existing stream.
80:C27B   8   8   LDA #$81
80:C27D   8   8   STA $16           ; Positive values become $81.
80:C27F   8   8   LDA #$03
80:C281   8   8   STA $19           ; Reload three before any decrement.
80:C283   8   8   LDA $17
80:C285   8   8   ASL A             ; Double the zero-based stream index in eight bits.
80:C286   8   8   TAX
80:C287   8   8   REP #$20
80:C289  16   8   LDA $9C17,X       ; Word pointer in DBR. No local bounds check.
80:C28C  16   8   STA $1C           ; +$1D is also the cached destination on page zero.
80:C28E  16   8   SEP #$20
80:C290   8   8   LDA #$09
80:C292   8   8   STA $1B           ; Start at row nine.
80:C294   8   8   LDA #$0B
80:C296   8   8   STA $1A           ; Column eleven, including after a row break.
80:C298   8   8   DEC $19           ; Spend one tick even after setup or a row change.
80:C29A   8   8   BEQ $80:C29D
80:C29C   8   8   RTS               ; If nonzero, N/Z reflect the remaining count.
```

### 80:C29D

Control values.

```asm
; Source    M   X   Instruction       Interpretation
80:C29D   8   8   LDA ($1C)         ; Read exactly one byte through the relative word in DBR.
80:C29F   8   8   CMP #$FF
80:C2A1   8   8   BEQ $80:C298      ; $FF jumps straight to DEC with zero in the timer. It wraps to $FF, leaving the pointer and active state intact.
80:C2A3   8   8   CMP #$FE
80:C2A5   8   8   BNE $80:C2B5      ; Every other value except $FE is an ordinary cell.
80:C2A7   8   8   REP #$20
80:C2A9  16   8   INC $1C           ; Consume the row break with a word increment.
80:C2AB  16   8   SEP #$20
80:C2AD   8   8   LDA #$03
80:C2AF   8   8   STA $19           ; Reload three.
80:C2B1   8   8   INC $1B           ; Next row.
80:C2B3   8   8   BRA $80:C294      ; Reset column eleven and immediately decrement three to two.
```

### 80:C2B5

One cell. No direct page change, so all queue accesses are absolute.

```asm
; Source    M   X   Instruction       Interpretation
80:C2B5   8   8   LDX $00A4         ; Resume at the global inline end.
80:C2B8   8   8   STA $0604,X       ; Write the data low byte before the header.
80:C2BB   8   8   LDA #$2C
80:C2BD   8   8   STA $0605,X       ; Fixed high byte $2C.
80:C2C0   8   8   REP #$20
80:C2C2  16   8   LDA $1A
80:C2C4  16   8   AND #$00FF
80:C2C7  16   8   STA $0000         ; Zero-extended column in global scratch.
80:C2CA  16   8   LDA $1B
80:C2CC  16   8   AND #$00FF
80:C2CF  16   8   ASL A             ; Five shifts give row times 32.
80:C2D0  16   8   ASL A
80:C2D1  16   8   ASL A
80:C2D2  16   8   ASL A
80:C2D3  16   8   ASL A
80:C2D4  16   8   CLC
80:C2D5  16   8   ADC $0000
80:C2D8  16   8   CLC
80:C2D9  16   8   ADC #$0800        ; VRAM word address $0800 + 32 times row + column.
80:C2DC  16   8   STA $0601,X       ; Word store into the header.
80:C2DF  16   8   SEP #$20
80:C2E1   8   8   LDA #$02
80:C2E3   8   8   STA $0603,X       ; Two inline bytes.
80:C2E6   8   8   LDA #$80
80:C2E8   8   8   STA $0600,X       ; VMAIN $80.
80:C2EB   8   8   TXA
80:C2EC   8   8   CLC
80:C2ED   8   8   ADC #$06
80:C2EF   8   8   STA $00A4         ; Publish the end plus six modulo 256. Absolute indexed writes do not wrap at the queue boundary.
80:C2F2   8   8   REP #$20
80:C2F4  16   8   INC $1C           ; Advance the DBR-relative pointer by one as a word.
80:C2F6  16   8   SEP #$20
80:C2F8   8   8   LDA #$03
80:C2FA   8   8   STA $19           ; Reset to three. The next call starts counting.
80:C2FC   8   8   INC $1A           ; Next column. N/Z from this increment, C/V from cursor addition. M8/X8 and D = $1E48 on return.
80:C2FE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-stage-route.md`
- `docs/parity/native-code/x1/x1-shared-818000.md`
- `docs/parity/native-code/x1/x1-shared-80c2ff.md`
- `docs/parity/native-code/x1/x1-shared-808be4.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `tools/parity/native_notes/x1-shared-8089e1.json`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. A movement on page four schedules the 240-byte refresh before the first character. Count the initialization visit as tick one. With a fresh queue after each pass, each of the eight streams reaches ten rows. The first end marker takes three times the cell count plus 21 visits, accounting for nine immediately decremented row breaks. A further 255 visits read the same end marker again.
- CampaignGameManager.StageSelectionLevelId and NativeStageExitRules govern the managed destination and eligibility. X1PauseMenuRaster.Put applies complete word updates immediately for a different menu. These APIs do not establish equivalent delayed stage information, interruption, or queue publication behavior.
- The source bytes were inspected as control data without exporting text or tiles. Confirm interrupt drain order, actual cancellations on fast movement, and the interpretation of the rectangle on a live display. No comparable X2 or X3 stage-panel timing has been verified.
