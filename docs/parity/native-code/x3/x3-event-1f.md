# X3 — BG2 half-speed reset at the camera boundary

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 ID $1F has one directory entry and no placements in the 15 inventoried stages ($00..$0E). The handler sets BG2 mode $02 before rejecting a duplicate. On acceptance it seeds current, previous, event-local and output coordinates from one of two presets according to unsigned camera X < $0800 versus X >= $0800. State $02 advances to $04 on the next dispatch, then the slot retires on the following dispatch. Neither state restores the old background. The independent BG2 update uses mode $02 to halve each camera coordinate, add offsets and correct movement against the previous position. It is not a call made from the event itself. This is static evidence of an available path, with no demonstrated stage activation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot direct page ($1D18 + $10 * index) | +$00 | 1 | Status in the sixteen-entry pool. The regular pass dispatches any nonzero byte. The alternate pass tests bit 7. Direct cleanup clears this byte and the state byte together. | `80:DB65`, `80:DB86`, `3D:F87B` |
| Type 2 slot direct page ($1D18 + $10 * index) | +$01 | 1 | Byte offset into the three-word phase table. $00 initializes, $02 advances and $04 releases. The rejected branch skips $02. | `3D:F802`, `3D:F81E`, `3D:F881` |
| Type 2 slot direct page ($1D18 + $10 * index) | +$03 | 1 | Written as one for an accepted initializer and cleared as part of the word at +$02 on release. Its independent purpose is unknown. | `3D:F822`, `3D:F87B` |
| Type 2 slot direct page ($1D18 + $10 * index) | +$05 | 2 | Local X is overwritten with $0000 or $0180 after acceptance. It is not used to choose the preset. | `3D:F838`, `3D:F870` |
| Type 2 slot direct page ($1D18 + $10 * index) | +$08 | 2 | Local Y is overwritten with $0000 or $0080 after acceptance. | `3D:F83A`, `3D:F862` |
| Type 2 slot direct page ($1D18 + $10 * index) | +$0A | 1 | Type 2 ID. Both dispatch passes double it to index the directory. The duplicate scan compares IDs and excludes the slot whose address is D. | `80:DB69`, `80:DB8A`, `3D:F812` |
| Absolute low WRAM | $1E5D | 2 | Unsigned camera X in pixels. The preset boundary is $0800. Mode $02 also uses this value as its horizontal target source. | `3D:F848`, `00:E28E` |
| Absolute low WRAM | $1E60 | 2 | Unsigned camera Y in pixels. It contributes to the vertical target without affecting preset selection. | `00:E298` |
| Absolute low WRAM | $00B9 | 2 | Current horizontal output. The event initializes this to zero or 384 before any later BG2 publication. | `3D:F835`, `3D:F86D` |
| Absolute low WRAM | $00BB | 2 | Current vertical output initialized to zero or 128. | `3D:F832`, `3D:F85F` |
| BG2 direct page ($1E98) | +$00 | 1 | Absolute $1E98. Acceptance clears the conditional call flag tested after the mode dispatch. Rejection leaves it unchanged. | `3D:F819` |
| BG2 direct page ($1E98) | +$01 | 1 | Absolute $1E99. Byte offset $02 selects the half-camera handler even when the event instance is subsequently rejected. | `3D:F80F`, `00:E0DA` |
| BG2 direct page ($1E98) | +$05 | 2 | Absolute $1E9D. Current BG2 X in pixels. First seeded with the event preset, later replaced by the target or a corrected step. | `3D:F83C`, `3D:F872`, `00:E295`, `00:E12F`, `00:E139`, `00:E151`, `00:E15B` |
| BG2 direct page ($1E98) | +$08 | 2 | Absolute $1EA0. Current BG2 Y in pixels, seeded and then corrected independently. | `3D:F83F`, `3D:F864`, `00:E29F`, `00:E174`, `00:E17E`, `00:E196`, `00:E1A0` |
| BG2 direct page ($1E98) | +$0A | 2 | Absolute $1EA2. Signed horizontal offset in pixels. $FF80 (-128) below the boundary, $FB80 (-1152) at or above it. Added modulo 65536. | `3D:F829`, `3D:F853`, `00:E293` |
| BG2 direct page ($1E98) | +$0C | 2 | Absolute $1EA4. Both presets set signed vertical offset $FD00 (-768) pixels. | `3D:F82F`, `3D:F859`, `00:E29D` |
| BG2 direct page ($1E98) | +$22 | 2 | Absolute $1EBA. Previous X is set to the same value as current X at initialization. Mode $02 compares and steps from this word. | `3D:F842`, `3D:F875`, `00:E11B`, `00:E134`, `00:E156` |
| BG2 direct page ($1E98) | +$24 | 2 | Absolute $1EBC. Previous Y is initialized to match current Y and later used for vertical correction. | `3D:F845`, `3D:F867`, `00:E160`, `00:E179`, `00:E19B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F70D` | `98 F7` | `80` | `80:F798` | `80:DB6D` | Directory word for ID $1F. The index is twice the event ID. Both passes read the same entry, also mirrored in bank $00. |
| `80:F799` | `00 F8 3D` | encoded | `3D:F800` | `80:F798` | The sole JSL operand for this target in the 35-entry X3 type 2 inventory. |
| `3D:F807` | `0D F8` | `3D` | `3D:F80D` | `3D:F804` | Initialization, state $00. |
| `3D:F809` | `7F F8` | `3D` | `3D:F87F` | `3D:F804` | Intermediate state $02. It occurs after the cleanup code in ROM address order. |
| `3D:F80B` | `7B F8` | `3D` | `3D:F87B` | `3D:F804` | Cleanup state $04, also reached directly on duplicate detection. |
| `3D:F813` | `E8 D3 04` | encoded | `04:D3E8` | `3D:F812` | Scan for other occupied slots carrying the current ID. |
| `3D:F87C` | `28 D9 02` | encoded | `02:D928` | `3D:F87B` | Long jump into the direct slot release, bypassing the source-marker reset. |
| `00:E0F5` | `12 E1` | `00` | `00:E112` | `00:E0DC` | Mode offset $02 at $00:E0F3 + 2. The BG2 direct page is installed separately from the event slot. |
| `00:E113` | `98 E2` | `00` | `00:E298` | `00:E112` | Compute half of camera Y plus the preset vertical offset. |
| `00:E116` | `8E E2` | `00` | `00:E28E` | `00:E115` | Compute half of camera X plus the preset horizontal offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB65

Type 2 regular pass, using the bank $80 mirror of the code at $00:DB65.

```asm
; Source    M   X   Instruction       Interpretation
80:DB65   8   8   LDA $00           ; The scan starting at $80:DB5D installs each $10-byte slot from $1D18 through $1E08 as D. SEP #$30 at $80:DB63 establishes byte widths.
80:DB67   8   8   BEQ $80:DB70      ; A zero status skips dispatch.
80:DB69   8   8   LDA $0A           ; Read the event ID from the current slot.
80:DB6B   8   8   ASL A             ; Double $1F into byte offset $3E.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; Program-bank indexed JSR reads the word at $80:F6CF + $3E = $80:F70D. The table has 35 inventoried entries, with no local bounds check.
```

### 80:DB86

Alternate pass uses the same directory for slots with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:DB86   8   8   LDA $00           ; The second scan starts at $80:DB7E with the same direct-page base and stride. SEP #$30 at $80:DB84 establishes byte widths.
80:DB88   8   8   BPL $80:DB91      ; Skip zero and all other nonnegative status bytes.
80:DB8A   8   8   LDA $0A           ; Use the same ID byte.
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; This indexed call also reads $80:F70D for ID $1F. Its target is listed once.
```

### 80:F798

The sole veneer for this handler in the type 2 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F798   8   8   JSL $3DF800       ; Enter the bank $3D handler with the current slot as direct page.
80:F79C   8   8   RTS               ; After the handler returns long, return to the slot scan with RTS.
```

### 3D:F800

Dispatch on the local state byte.

```asm
; Source    M   X   Instruction       Interpretation
3D:F800   8   8   SEP #$30          ; Force byte accumulator and index widths.
3D:F802   8   8   LDX $01           ; State is an even byte offset, already scaled for a word table.
3D:F804   8   8   JMP ($F807,X)     ; Index the three bank-$3D words at $F807 by $00, $02 or $04. There is no local bounds test.
```

### 3D:F80D

Request half-speed BG2 before checking duplicate event IDs.

```asm
; Source    M   X   Instruction       Interpretation
3D:F80D   8   8   LDA #$02
3D:F80F   8   8   STA $1E99         ; Write mode $02 to $1E99 unconditionally, including on rejection.
3D:F812   8   8   JSL $04D3E8       ; $04:D3E8 scans sixteen $10-byte slots at $1D18..$1E17. It tests each two-byte header for nonzero, compares +$0A to the current ID and excludes D from the count. It returns M8/X8 with Y twice the other-match count.
3D:F816   8   8   TYA               ; Transfer the byte count to A to set the zero flag. The scan writes a candidate address before excluding self, so scratch contents alone cannot establish a match.
3D:F817   8   8   BNE $3D:F87B      ; Any other occupied slot with this ID goes directly to cleanup. Neither the source parameter nor the coordinates distinguish duplicates.
```

### 3D:F819

Initialize the low-camera preset before testing the boundary.

```asm
; Source    M   X   Instruction       Interpretation
3D:F819   8   8   STZ $1E98         ; Clear BG2 +$00 only after the duplicate test succeeds.
3D:F81C   8   8   LDA #$02
3D:F81E   8   8   STA $01           ; Set the next state to $02.
3D:F820   8   8   LDA #$01
3D:F822   8   8   STA $03           ; Write one to slot +$03. This handler does not read it back.
3D:F824   8   8   REP #$20          ; All preset values and coordinates below are 16-bit words.
3D:F826  16   8   LDA #$FF80
3D:F829  16   8   STA $1EA2         ; Horizontal offset $FF80 represents -128 pixels.
3D:F82C  16   8   LDA #$FD00
3D:F82F  16   8   STA $1EA4         ; Vertical offset $FD00 represents -768 pixels.
3D:F832  16   8   STZ $00BB         ; Zero the Y output word.
3D:F835  16   8   STZ $00B9         ; Zero the X output word.
3D:F838  16   8   STZ $05           ; Replace event-local X with zero.
3D:F83A  16   8   STZ $08           ; Replace event-local Y with zero.
3D:F83C  16   8   STZ $1E9D         ; Zero current BG2 X.
3D:F83F  16   8   STZ $1EA0         ; Zero current BG2 Y.
3D:F842  16   8   STZ $1EBA         ; Zero prior X.
3D:F845  16   8   STZ $1EBC         ; Zero prior Y.
3D:F848  16   8   LDA $1E5D         ; Read the main camera X word, not the slot X that was just replaced.
3D:F84B  16   8   CMP #$0800
3D:F84E  16   8   BCC $3D:F878      ; Unsigned X below $0800 keeps the zero seed. Equality takes the second preset.
```

### 3D:F850

Overwrite the preset for camera X at or above 2048 pixels.

```asm
; Source    M   X   Instruction       Interpretation
3D:F850  16   8   LDA #$FB80
3D:F853  16   8   STA $1EA2         ; Set X offset to $FB80 (-1152), a change of -1024 pixels.
3D:F856  16   8   LDA #$FD00
3D:F859  16   8   STA $1EA4         ; Repeat the same vertical offset of -768.
3D:F85C  16   8   LDA #$0080
3D:F85F  16   8   STA $00BB         ; Seed output Y to $0080 (128).
3D:F862  16   8   STA $08           ; Copy Y into the slot.
3D:F864  16   8   STA $1EA0         ; Copy Y into current BG2 Y.
3D:F867  16   8   STA $1EBC         ; Copy Y into the previous BG2 Y word.
3D:F86A  16   8   LDA #$0180
3D:F86D  16   8   STA $00B9         ; Seed output X to $0180 (384).
3D:F870  16   8   STA $05           ; Copy X into the slot.
3D:F872  16   8   STA $1E9D         ; Copy X into current BG2 X.
3D:F875  16   8   STA $1EBA         ; Copy X into the previous BG2 X word.
3D:F878  16   8   SEP #$20          ; Both presets leave A and indexes in byte mode.
3D:F87A   8   8   RTL               ; Return without calling the BG2 update or allocating a child.
```

### 3D:F87F

State $02 defers cleanup for one further dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3D:F87F   8   8   LDA #$04
3D:F881   8   8   STA $01           ; Change only the local state to $04. The BG2 mode and presets are left in place.
3D:F883   8   8   RTL               ; Return to the veneer.
```

### 3D:F87B

State $04 and duplicate rejection share the release path.

```asm
; Source    M   X   Instruction       Interpretation
3D:F87B   8   8   JML $02D928       ; Tail jump directly to $02:D928, clearing the words at slot +$00, +$02 and +$0E. This skips the source-marker clear at $02:D924 in the other release entry. There is no BG2 rollback.
```

### 00:E0DA

Independent BG2 update consumes the event mode from a different direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:E0DA  16   8   LDX $01           ; $00:E0C6..E0CD saves context, selects word A and sets D=$1E98. The normal byte-index caller reads $1E99 as X. When +$12 is zero, the preceding code copies current X/Y to +$22/+$24.
00:E0DC  16   8   JSR ($E0F3,X)     ; Mode $02 reads the second word at $00:E0F5. After return, a zero +$00 skips $00:B889 and the code at $00:E0E6..E0ED publishes X/Y to $00B9/$00BB.
```

### 00:E112

Mode $02 computes Y then X before correcting the horizontal delta.

```asm
; Source    M   X   Instruction       Interpretation
00:E112  16   8   JSR $E298         ; Compute the half-camera Y target and store it at BG2 +$08.
00:E115  16   8   JSR $E28E         ; Compute the half-camera X target and store it at BG2 +$05.
00:E118  16   8   SEC
00:E119  16   8   LDA $05
00:E11B  16   8   SBC $22           ; Subtract the saved X from the target in 16-bit arithmetic.
00:E11D  16   8   BMI $00:E13D      ; A negative difference selects the opposite correction direction.
00:E11F  16   8   CMP #$0010
00:E122  16   8   BMI $00:E15D      ; For a positive magnitude below 16 keep the target.
00:E124  16   8   CMP #$0108
00:E127  16   8   BMI $00:E133      ; Magnitudes 16 through 263 use the saved coordinate plus 16.
00:E129  16   8   SEC
00:E12A  16   8   LDA $05
00:E12C  16   8   SBC #$0100        ; At least 264 moves the target back one 256-pixel page.
00:E12F  16   8   STA $05           ; Store the corrected X.
00:E131  16   8   BRA $00:E15D      ; Continue with Y.
```

### 00:E133

Positive horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
00:E133  16   8   CLC
00:E134  16   8   LDA $22
00:E136  16   8   ADC #$0010        ; Add 16 pixels to the previous X.
00:E139  16   8   STA $05           ; Replace the raw target with that single step.
00:E13B  16   8   BRA $00:E15D      ; Proceed to the Y test.
```

### 00:E13D

Negative horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:E13D  16   8   EOR #$FFFF        ; Invert and increment to obtain the magnitude in a word.
00:E140  16   8   INC A
00:E141  16   8   CMP #$0010
00:E144  16   8   BMI $00:E15D      ; Below 16 keep the target X.
00:E146  16   8   CMP #$0108
00:E149  16   8   BMI $00:E155      ; Below 264 take a negative 16-pixel step.
00:E14B  16   8   CLC
00:E14C  16   8   LDA $05
00:E14E  16   8   ADC #$0100        ; For a larger separation add one page to the raw target.
00:E151  16   8   STA $05           ; Store the page-corrected X.
00:E153  16   8   BRA $00:E15D      ; Proceed to Y.
```

### 00:E155

Complete the negative X step and independently test the Y delta.

```asm
; Source    M   X   Instruction       Interpretation
00:E155  16   8   SEC
00:E156  16   8   LDA $22
00:E158  16   8   SBC #$0010        ; Subtract 16 from the previous X.
00:E15B  16   8   STA $05           ; Commit the corrected X.
00:E15D  16   8   SEC
00:E15E  16   8   LDA $08
00:E160  16   8   SBC $24           ; Subtract previous Y from the raw vertical target.
00:E162  16   8   BMI $00:E182      ; Branch on the sign of the word difference.
00:E164  16   8   CMP #$0010
00:E167  16   8   BMI $00:E1A2      ; Return unchanged for a magnitude below 16.
00:E169  16   8   CMP #$0108
00:E16C  16   8   BMI $00:E178      ; Below 264 use the positive step.
00:E16E  16   8   SEC
00:E16F  16   8   LDA $08
00:E171  16   8   SBC #$0100        ; Otherwise subtract 256 from the raw target.
00:E174  16   8   STA $08           ; Store the adjusted Y.
00:E176  16   8   BRA $00:E1A2      ; Return to the background update.
```

### 00:E178

Positive vertical step.

```asm
; Source    M   X   Instruction       Interpretation
00:E178  16   8   CLC
00:E179  16   8   LDA $24
00:E17B  16   8   ADC #$0010        ; Advance the previous Y by 16.
00:E17E  16   8   STA $08           ; Write the adjusted Y.
00:E180  16   8   BRA $00:E1A2      ; Join the return.
```

### 00:E182

Negative vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:E182  16   8   EOR #$FFFF        ; Form the magnitude by taking the two's complement of the negative delta.
00:E185  16   8   INC A
00:E186  16   8   CMP #$0010
00:E189  16   8   BMI $00:E1A2      ; Keep the target when below 16.
00:E18B  16   8   CMP #$0108
00:E18E  16   8   BMI $00:E19A      ; Below 264 use the negative step.
00:E190  16   8   CLC
00:E191  16   8   LDA $08
00:E193  16   8   ADC #$0100        ; Otherwise add 256 to the raw target.
00:E196  16   8   STA $08           ; Store the corrected Y.
00:E198  16   8   BRA $00:E1A2      ; Join the return.
```

### 00:E19A

Negative vertical step and shared mode return.

```asm
; Source    M   X   Instruction       Interpretation
00:E19A  16   8   SEC
00:E19B  16   8   LDA $24
00:E19D  16   8   SBC #$0010        ; Subtract 16 from the previous Y.
00:E1A0  16   8   STA $08           ; Commit the adjusted Y.
00:E1A2  16   8   RTS               ; Return with word A and byte indexes.
```

### 00:E28E

Horizontal target in BG2 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:E28E  16   8   LDA $1E5D         ; Read camera X from the low WRAM mirror.
00:E291  16   8   LSR A             ; Logical right shift halves the unsigned camera coordinate and discards its low bit.
00:E292  16   8   CLC
00:E293  16   8   ADC $0A           ; Add the horizontal offset word at $1EA2 with carry cleared.
00:E295  16   8   STA $05           ; Write the target modulo 65536.
00:E297  16   8   RTS
```

### 00:E298

Vertical target in BG2 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:E298  16   8   LDA $1E60         ; Read camera Y.
00:E29B  16   8   LSR A             ; Use the same unsigned half-coordinate rule.
00:E29C  16   8   CLC
00:E29D  16   8   ADC $0C           ; Add the vertical offset word at $1EA4 with carry cleared.
00:E29F  16   8   STA $08           ; Write the target modulo 65536.
00:E2A1  16   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/native-level-animation.md`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp/Engine/Entities/Triggers/BackgroundScrollTrigger.cs`

## Open questions

- The reviewed inventory contains no placement of ID $1F in stages $00..$0E. The event does not read +$0B or compare a stage number. The camera boundary selects a preset only after dispatch. Dynamic creation, alternate data sets and the actual interval between dispatches remain unconfirmed.
- BackgroundFollow.Advance and Track implement the corresponding half-speed, 16-pixel step and 264-pixel page-correction rules for ordinary coordinates. They use host integers and arithmetic shifts, whereas this ROM path uses word wrapping and logical shifts. This does not establish equivalence outside the ordinary camera range or an enabled ID $1F controller. The documented BackgroundScrollTrigger route is ID $04.
- The exact point within a frame when the background update next consumes the preset, the role of slot +$03 outside this handler and final display effects have not been observed. No emulator or runtime tests were run.
