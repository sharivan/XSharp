# X1 — Bee Blader wreck fragments and alternating display

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 1 ID $25 placements occur in the stage list. The impact code calls $82:BD0A at $82:BB43 and $82:BBA1. Both bursts stop on the first failed allocation. The second requires an initial successful $22/04 allocation. Group $36 is selected once, then gravity precedes motion and two distinct camera tests. The table values for all 13 variants match the six Wreck columns in HighwayImpactDebrisMotion.cs. Unlike the host guard, the native entry uses its byte index without a range check. The Rev 1 entry $82:F6F6 cited in the highway notes is seven bytes later than the verified $82:F6EF on this image.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 type 1 record at D | +$00 | 1 | Occupancy byte. The alternate dispatch additionally requires the sign bit. | `80:D363`, `80:D388` |
| X1 type 1 record at D | +$0A | 1 | Local ID $25 indexes the small-object directory. IDs in other pools are independent. | `80:D36B`, `80:D392` |
| X1 type 1 record at D | +$01 | 1 | Zero enters initialization. All nonzero values take the common moving path. | `82:F6EF`, `82:F6F3`, `82:839A` |
| X1 type 1 record at D | +$02 | 2 | Control pair cleared on release. | `82:839C` |
| X1 type 1 record at D | +$04 | 3 | X coordinate with eight fractional bits. Placement writes the upper two bytes only. | `82:F72A`, `82:F72C`, `82:820D`, `82:8211`, `82:821E` |
| X1 type 1 record at D | +$07 | 3 | Y coordinate with eight fractional bits. Positive upward speed is subtracted. | `82:F73D`, `82:F73F`, `82:8223`, `82:8227`, `82:823A` |
| X1 type 1 record at D | +$0B | 1 | Variant selects a row of six parameters and controls the display parity. | `82:F6FB`, `82:F704`, `82:F750` |
| X1 type 1 record at D | +$16 | 1 | Group $36 for the one-time pose selection. | `82:F6F9` |
| X1 type 1 record at D | +$18 | 1 | Reset when entering the handler for the first time. | `82:F6F5` |
| X1 type 1 record at D | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. | `82:F70E`, `82:F710`, `82:820F`, `82:8217` |
| X1 type 1 record at D | +$1C | 2 | Signed upward speed in 1/256 pixel units. | `82:F715`, `82:F717`, `82:81F1`, `82:81F7`, `82:8225` |
| X1 type 1 record at D | +$1E | 1 | Unsigned vertical deceleration, masked before use. | `82:F709`, `82:81EC`, `82:81EE` |
| X1 mirrored WRAM | $0B9C | 1 | Logic counter whose low bit controls display eligibility. | `82:F74D` |
| X1 mirrored WRAM | $1E4D | 2 | Camera X in whole pixels. | `82:8073`, `82:80B9` |
| X1 mirrored WRAM | $1E50 | 2 | Camera Y in whole pixels. | `82:8082`, `82:80C8` |
| X1 type 1 record at D | +$0E | 1 | Pool clears bit 7. The inner display test writes $81 on success and zero on failure. Skipping this test preserves the low bits. | `80:D369`, `82:F753`, `82:80D6`, `82:80DD`, `82:839E` |
| X1 type 1 record at D | +$12 | 1 | Byte offset in the shared display directory. Negative values select the final word. | `82:80E1`, `82:80E3`, `82:80E7` |
| X1 type 1 record at D | +$0F | 1 | Initial flags from the selection. Release clears this byte with +$0E. | `84:8F44`, `82:839E` |
| X1 type 1 record at D | +$13 | 1 | Timer loaded once and untouched by the repeating path. | `84:8F3E`, `82:F6F1` |
| X1 type 1 record at D | +$14 | 2 | Selection cursor after adding the relative offset. | `84:8F20`, `84:8F34`, `84:8F38` |
| X1 type 1 record at D | +$17 | 1 | Selection byte with bit 7 forced on. | `84:8F49`, `84:8F4D` |
| X1 parent at D and fragment at X | +$11 | 1 | Parent attributes copied with bit zero cleared. | `82:BD22`, `82:BD24`, `82:BD26` |
| X1 new small object at X | +$0A | 1 | Fragment kind $25 assigned to the newly allocated slot. | `82:BD17` |
| X1 new small object at X | +$0B | 1 | Variant from the descending burst counter plus base. | `82:BD1A`, `82:BD1C`, `82:BD1F` |
| X1 parent at D and fragment at X | +$05 | 2 | Parent X integer word copied to the fragment. | `82:BD2B`, `82:BD2D` |
| X1 parent at D and fragment at X | +$08 | 2 | Parent Y integer word copied to the fragment. | `82:BD30`, `82:BD32` |
| X1 scratch WRAM | $0000 | 1 | Low byte of the burst base, zero on first impact and six on the second. The latter store is a word. | `82:BB3E`, `82:BB9E`, `82:BD1C` |
| X1 parent at D | +$2B | 1 | Bit 2 after the parent update controls both bursts. | `82:BD4C`, `82:BD4E`, `82:BB29`, `82:BB4F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted loop. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal loop. |
| `80:F419` | `04 F5` | `80` | `80:F504` | `80:D36F` | ID $25 selects $F3CF plus twice its byte index. $80:D396 also reads this word. |
| `80:F505` | `EF F6 82` | encoded | `82:F6EF` | `80:F504` | Long-call operand for type 1 ID $25. |
| `82:F701` | `07 8F 84` | encoded | `84:8F07` | `82:F700` | Initialize a static selection. |
| `82:F744` | `E8 81 82` | encoded | `82:81E8` | `82:F743` | Gravity and position. |
| `82:F748` | `6E 80 82` | encoded | `82:806E` | `82:F747` | Lifetime test. |
| `82:F756` | `B4 80 82` | encoded | `82:80B4` | `82:F755` | Stricter display test. |
| `82:F75A` | `98 83 82` | encoded | `82:8398` | `82:F759` | Release the effect record. |
| `82:F6FE` | `4C DF` | `86` | `86:DF4C` | `82:F6FD` | Absolute indexed operand with DBR $86. Thirteen byte entries for selection. |
| `82:F71C` | `59 DF` | `86` | `86:DF59` | `82:F71B` | Absolute indexed operand with DBR $86. Thirteen byte entries for signed horizontal displacement. |
| `82:F72F` | `66 DF` | `86` | `86:DF66` | `82:F72E` | Absolute indexed operand with DBR $86. Thirteen byte entries for signed vertical displacement. |
| `82:F70C` | `73 DF` | `86` | `86:DF73` | `82:F70B` | Absolute indexed operand with DBR $86. Thirteen byte entries for signed whole horizontal speed. |
| `82:F713` | `80 DF` | `86` | `86:DF80` | `82:F712` | Absolute indexed operand with DBR $86. Thirteen byte entries for upward speed. |
| `82:F707` | `8D DF` | `86` | `86:DF8D` | `82:F706` | Absolute indexed operand with DBR $86. Thirteen byte entries for gravity. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Shared visibility dispatch for byte offset $00. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Shared visibility dispatch for byte offset $02. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Shared visibility dispatch for byte offset $04. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Shared visibility dispatch for byte offset $06. |
| `82:80F2` | `5F 81` | `82` | `82:815F` | `82:80E7` | Shared visibility dispatch for byte offset $08. |
| `82:80F4` | `F6 80` | `82` | `82:80F6` | `82:80E7` | Shared visibility dispatch for byte offset $0A. |
| `82:BB27` | `3B BD` | `82` | `82:BD3B` | `82:BB26` | Parent update and contact check. |
| `82:BB3B` | `07 8F 84` | encoded | `84:8F07` | `82:BB3A` | Parent selection. |
| `82:BB44` | `0A BD` | `82` | `82:BD0A` | `82:BB43` | First fragment emission. |
| `82:BB47` | `8F 80 82` | encoded | `82:808F` | `82:BB46` | Parent exit. |
| `82:BD0D` | `D3 82 82` | encoded | `82:82D3` | `82:BD0C` | Shared small-object allocation. |
| `82:BB4D` | `3B BD` | `82` | `82:BD3B` | `82:BB4C` | Second contact check. |
| `82:BB70` | `75 FE 83` | encoded | `83:FE75` | `82:BB6F` | Parent impact helper. |
| `82:BB74` | `D3 82 82` | encoded | `82:82D3` | `82:BB73` | Allocate a separate effect from the same pool. |
| `82:BBA2` | `0A BD` | `82` | `82:BD0A` | `82:BBA1` | Second fragment emission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Select the small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Check the restricted-pass flag in byte X.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary loop.
80:D298   8   8   JSR $D380         ; Otherwise step only records with the active sign bit set.
80:D29B   8   8   BRA $80:D2A0      ; Skip the ordinary loop after the alternate pass.
```

### 80:D29D

Normal small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Call the ordinary pool loop.
```

### 80:D35B

Dispatch from the 31-record small-object pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; The first record begins at $1928.
80:D360  16   8   TCD               ; Set the current record as direct page.
80:D361  16   8   SEP #$30          ; Force byte accumulator and index widths on each dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip zero activity.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before calling the controller.
80:D36B   8   8   LDA $0A           ; Load the type-1 ID from this record.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The doubled byte indexes little-endian words in program bank $80.
80:D372   8   8   REP #$21          ; Clear carry and widen A for the next address.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Add a 32-byte stride.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below $1D08. Last base $1CE8.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

The alternate pass shares the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Use the same slot base as the ordinary loop.
80:D386  16   8   SEP #$30          ; Restore byte widths on each record.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero skips the slot.
80:D38C   8   8   BPL $80:D39B      ; Nonzero values with bit 7 clear take the display-only path.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the display flag before dispatch.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Only a negative active byte reaches this indexed JSR.
80:D399   8   8   BRA $80:D3A3      ; Continue with the stride calculation.
```

### 80:D39B

Handle the display-only path and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip a positive slot whose display bit is clear.
80:D39F   8   8   JSL $8280B4       ; Request the common display update without calling the assigned handler.
80:D3A3   8   8   REP #$21          ; Normalize A and clear carry.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Use the same $20 stride and $1D08 limit.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F504

Bridge the bank $80 table to the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F504   8   8   JSL $82F6EF       ; Enter with byte A and indices and D pointing at the current small object.
80:F508   8   8   RTS
```

### 82:F6EF

Initialize only a new wreck fragment.

```asm
; Source    M   X   Instruction       Interpretation
82:F6EF   8   8   LDA $01           ; Any nonzero phase goes straight to motion. No timer or secondary dispatch.
82:F6F1   8   8   BNE $82:F743
82:F6F3   8   8   INC $01           ; Mark the first update complete before selecting the pose.
82:F6F5   8   8   STZ $18           ; Clear the byte at +$18.
82:F6F7   8   8   LDA #$36
82:F6F9   8   8   STA $16           ; Use group $36.
82:F6FB   8   8   LDX $0B           ; The variant indexes six consecutive 13-byte columns at DBR $86. The handler never checks the index.
82:F6FD   8   8   LDA $DF4C,X       ; Read the selection byte from the first column.
82:F700   8   8   JSL $848F07       ; Initialize the selection once. This controller has no animation-step call.
82:F704   8   8   LDX $0B           ; Reload the variant after the helper.
82:F706   8   8   LDA $DF8D,X
82:F709   8   8   STA $1E           ; Unsigned gravity in subpixels per update squared.
82:F70B   8   8   LDA $DF73,X
82:F70E   8   8   STA $1B           ; Set signed whole-pixel horizontal speed.
82:F710   8   8   STZ $1A           ; Clear its fractional byte.
82:F712   8   8   LDA $DF80,X
82:F715   8   8   STA $1D           ; Set upward-positive whole-pixel speed.
82:F717   8   8   STZ $1C           ; Clear its fractional byte.
```

### 82:F719

Sign-extend the selected offsets and move the integer words.

```asm
; Source    M   X   Instruction       Interpretation
82:F719   8   8   REP #$20          ; Widen A alone. The index remains a byte.
82:F71B  16   8   LDA $DF59,X       ; This word spans adjacent values. Keep only the low byte.
82:F71E  16   8   AND #$00FF
82:F721  16   8   BIT #$0080
82:F724  16   8   BEQ $82:F729
82:F726  16   8   ORA #$FF00        ; Negative horizontal offsets receive a high byte of $FF.
82:F729  16   8   CLC
82:F72A  16   8   ADC $05
82:F72C  16   8   STA $05           ; Preserve the fractional byte at +$04.
82:F72E  16   8   LDA $DF66,X       ; Read and sign-extend the vertical offset the same way.
82:F731  16   8   AND #$00FF
82:F734  16   8   BIT #$0080
82:F737  16   8   BEQ $82:F73C
82:F739  16   8   ORA #$FF00
82:F73C  16   8   CLC
82:F73D  16   8   ADC $08
82:F73F  16   8   STA $08           ; Preserve the fractional byte at +$07.
82:F741  16   8   SEP #$20          ; Restore byte A and fall through immediately.
```

### 82:F743

Move, test the lifetime window, then alternate display eligibility.

```asm
; Source    M   X   Instruction       Interpretation
82:F743   8   8   JSL $8281E8       ; Apply gravity and move even on the first dispatch.
82:F747   8   8   JSL $82806E       ; Test the post-movement integer point against the outer camera rectangle.
82:F74B   8   8   BCS $82:F759      ; Carry set removes the fragment before testing parity.
82:F74D   8   8   LDA $0B9C         ; Read the logic counter.
82:F750   8   8   EOR $0B           ; Mix its low bit with the fragment variant.
82:F752   8   8   LSR A
82:F753   8   8   BCC $82:F75D      ; Equal low bits skip the display helper without suspending motion.
82:F755   8   8   JML $8280B4       ; Different parity tail-calls the inner rectangle test.
```

### 82:F759

Release the outlying record.

```asm
; Source    M   X   Instruction       Interpretation
82:F759   8   8   JML $828398       ; Clear the control words without following +$0C.
```

### 82:F75D

Skip display on this dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:F75D   8   8   RTL               ; Return with bit 7 of +$0E already cleared by the pool loop.
```

### 82:81E8

Subtract unsigned gravity from signed upward speed first.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Only the low byte of this word supplies gravity.
82:81EE  16   8   AND #$00FF
82:81F1  16   8   SBC $1C           ; Compute gravity minus old upward speed.
82:81F3  16   8   EOR #$FFFF        ; Negate the difference modulo 65536.
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store the new upward speed before moving.
82:81F9  16   8   BRA $82:820B      ; Enter the shared update after its PHP. The caller status is already saved.
```

### 82:820B

Integrate signed 8.8 speeds into 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Widen A and clear carry for X.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store the low 16 bits of X plus horizontal speed.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Test the sign of the speed without disturbing the low-word carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Add sign extension and carry to the top byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the new upward speed from Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Build the sign-extension byte in scratch RAM without losing the borrow.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow into the high byte of Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the saved byte widths.
```

### 82:823D

Finish the movement call.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Both axes are now updated.
```

### 82:806E

Return carry set outside the lifetime rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias X relative to the camera by 64 pixels.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Accept -64 through 319. Otherwise leave carry set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Accept Y from -64 through 287, also using unsigned word arithmetic.
82:808C  16   8   SEP #$20          ; Restore byte A and preserve the comparison carry.
82:808E   8   8   RTL
```

### 82:80B4

Display requires a tighter rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; The X bias is now 32 pixels.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Accept X from -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; The Y bias is 16 pixels.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept Y from -16 through 239.
```

### 82:8398

Free the slot without erasing the position and motion data.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and phase together.
82:839C  16   8   STZ $02           ; Reset +$02 and +$03.
82:839E  16   8   STZ $0E           ; Reset display and animation flags together.
82:83A0  16   8   SEP #$20          ; Return with byte A.
82:83A2   8   8   RTL
```

### 82:80D4

Outside only the display window.

```asm
; Source    M   X   Instruction       Interpretation
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear all display flags and keep the record alive.
82:80D8   8   8   RTL
```

### 82:80D9

Publish visibility and route the record to the display list.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Assign $81 only on success.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use the byte at +$12 as a word-table offset, with negative values redirected to $0A.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Index into the six program-bank words at $82:80EA. There is no general range check.
```

### 80:801B

Establish the default X1 data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load the byte $86 for DBR. The six absolute indexed column reads rely on this bank being restored by helpers.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 84:8F07

Resolve the static selection and restore both bank and widths.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the input selection. Only the low byte is subsequently used.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX               ; The group byte gives a three-byte directory index after multiplying by three.
84:8F1C  16  16   LDA $AFA000,X
84:8F20  16  16   STA $14           ; Cache the word portion of the selected entry.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Use the bank from the third byte of the directory entry.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read a relative word indexed by twice the selection.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Cache the computed cursor.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Store the first byte as the timer.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the flag byte.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Set the image selector.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore DBR before the remaining column reads.
84:8F50   8   8   PLP               ; Restore caller widths.
```

### 84:8F51

Return to the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The wreck controller reloads X after this call.
```

### 82:82D3

Scan for a free small-object record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Widen both A and indices. Y retains the remaining fragment count.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; The allocator checks both +$00 and +$01 together.
82:82DB  16  16   BEQ $82:833B      ; Z set means the slot at X is free.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop at the exclusive limit $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; On exhaustion return byte A = 1 and Z clear. Indices remain wide.
82:82EC   8  16   RTL
```

### 82:833B

Success path out of the allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore byte A. The returned X remains a word.
82:833D   8  16   RTL
```

### 82:BB24

First parent impact and first fragment burst.

```asm
; Source    M   X   Instruction       Interpretation
82:BB24   8   8   LDA #$07
82:BB26   8   8   JSR $BD3B         ; Call the parent update and contact test.
82:BB29   8   8   BEQ $82:BB46      ; A zero result goes to the shared return path without emission.
82:BB2B   8   8   REP #$20
82:BB2D  16   8   LDA #$0220
82:BB30  16   8   STA $1C           ; Install the parent bounce speed of $0220.
82:BB32  16   8   SEP #$20
82:BB34   8   8   LDA #$06
82:BB36   8   8   STA $02           ; Switch parent substate to six.
82:BB38   8   8   LDA #$01
82:BB3A   8   8   JSL $848F07       ; Reset the parent selection.
82:BB3E   8   8   STZ $0000         ; Set the fragment variant base to zero.
82:BB41   8   8   LDY #$05          ; Start at Y = 5 with byte indices.
82:BB43   8   8   JSR $BD0A         ; Request six fragments, 5 down to 0.
82:BB46   8   8   JML $82808F       ; Continue through the parent exit.
```

### 82:BD0A

Request a fragment slot.

```asm
; Source    M   X   Instruction       Interpretation
82:BD0A   8   8   SEP #$20          ; First burst enters with byte Y. Second burst and back edges use word Y. Byte A is forced before each allocation.
82:BD0C   8   8   JSL $8282D3       ; The allocator widens both indices, preserving Y.
```

### 82:BD10

Initialize one fragment and iterate while Y is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
82:BD10   8  16   BNE $82:BD38      ; Any allocation failure truncates the burst immediately.
82:BD12   8  16   INC $0000,X       ; Set child activity from zero to one.
82:BD15   8  16   LDA #$25
82:BD17   8  16   STA $000A,X       ; Write ID $25 into the small-object record.
82:BD1A   8  16   TYA               ; Copy the low byte of Y into A.
82:BD1B   8  16   CLC
82:BD1C   8  16   ADC $0000
82:BD1F   8  16   STA $000B,X       ; Variant is Y plus the low byte of the caller-supplied base.
82:BD22   8  16   LDA $11
82:BD24   8  16   AND #$FE
82:BD26   8  16   STA $0011,X       ; Copy parent attributes except bit zero.
82:BD29   8  16   REP #$20
82:BD2B  16  16   LDA $05
82:BD2D  16  16   STA $0005,X       ; Copy integer X only.
82:BD30  16  16   LDA $08
82:BD32  16  16   STA $0008,X       ; Copy integer Y only. Neither fractional byte is initialized.
82:BD35  16  16   DEY               ; Decrement word Y after a successful spawn.
82:BD36  16  16   BPL $82:BD0A      ; Loop including zero, then stop at $FFFF.
82:BD38  16  16   SEP #$30          ; Restore both byte widths on failure or success.
82:BD3A   8   8   RTS
```

### 82:BD3B

Return the parent contact bit after the common updates.

```asm
; Source    M   X   Instruction       Interpretation
82:BD3B   8   8   JSR $BCA9
82:BD3E   8   8   JSR $BBBC
82:BD41   8   8   JSL $8491BE
82:BD45   8   8   JSL $84AB77
82:BD49   8   8   JSR $BCCD
82:BD4C   8   8   LDA $2B           ; Load the updated parent collision flags.
82:BD4E   8   8   AND #$04          ; Both burst sites test bit 2 using the returned Z flag.
82:BD50   8   8   RTS
```

### 82:BB4A

Final parent contact first requests a separate stationary effect.

```asm
; Source    M   X   Instruction       Interpretation
82:BB4A   8   8   LDA #$07
82:BB4C   8   8   JSR $BD3B         ; The same parent contact check gates the second burst.
82:BB4F   8   8   BEQ $82:BBB4      ; No contact skips both allocations.
82:BB51   8   8   REP #$20
82:BB53  16   8   LDA $05
82:BB55  16   8   SEC
82:BB56  16   8   SBC #$0044
82:BB59  16   8   STA $002C         ; Prepare parent X minus $44 in scratch.
82:BB5C  16   8   LDA $08
82:BB5E  16   8   SEC
82:BB5F  16   8   SBC #$0020
82:BB62  16   8   STA $002E         ; Prepare parent Y minus $20.
82:BB65  16   8   SEP #$20
82:BB67   8   8   LDA #$02
82:BB69   8   8   STA $0001
82:BB6C   8   8   STZ $0000
82:BB6F   8   8   JSL $83FE75       ; Call the separate impact helper before allocating the stationary effect.
82:BB73   8   8   JSL $8282D3       ; A free small-object slot is required before the second scattering call.
```

### 82:BB77

Seed the stationary effect and then emit the remaining seven fragments.

```asm
; Source    M   X   Instruction       Interpretation
82:BB77   8  16   BNE $82:BBA4      ; Allocation failure skips straight to $82:BBA4, bypassing the fragment call.
82:BB79   8  16   INC $0000,X
82:BB7C   8  16   LDA #$22
82:BB7E   8  16   STA $000A,X       ; This first record is kind $22.
82:BB81   8  16   LDA #$04
82:BB83   8  16   STA $000B,X       ; Set its variant to four.
82:BB86   8  16   STZ $0011,X
82:BB89   8  16   REP #$20
82:BB8B  16  16   LDA $05
82:BB8D  16  16   STA $0005,X
82:BB90  16  16   LDA $08
82:BB92  16  16   CLC
82:BB93  16  16   ADC #$0010
82:BB96  16  16   STA $0008,X       ; Set its integer Y 16 pixels below the parent. The later fragments use the original parent position.
82:BB99  16  16   SEP #$20
82:BB9B   8  16   LDY #$0006        ; Word Y starts at six.
82:BB9E   8  16   STY $0000         ; Write a word base of six to scratch.
82:BBA1   8  16   JSR $BD0A         ; Request variants 12 down through 6. Return with byte widths.
```

## Sources

- `XSharp.Bosses.X1/Module.cs`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/HighwayImpactDebris.cs`
- `XSharp.Bosses.X1/HighwayImpactDebrisMotion.cs`
- `docs/parity/x1-intro/highway-graphics.md`

## Open questions

- The C# caller supplies attributes $28. The native loop derives them from the parent by clearing bit zero. The actual parent byte, display-list offset +$12, pool availability and surviving slot fractions were not measured live.
- No runtime check of camera timing, parent collision generation, full display queue processing or logic-counter alignment was performed. Only the identified parent calls and the $1928 pool are attributed to this effect. The immediate $25 stores following $82:8321 and $82:8358 use different pools.
