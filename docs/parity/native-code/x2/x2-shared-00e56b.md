# X2 — Configurable controller masks, conflict swaps and rising edges

Entry `$00:E56B` at file offset `$00656B` in the unheadered image. The ordinary $00:E52E caller packs eight nondirectional buttons in one byte, copies direction bits unchanged and enters the mapper with D=0, DBR=$06 and M8/X8. Six masks live at $7E:FFC0..FFC5. A nonzero mask matches only when every requested bit is present. A zero mask explicitly contributes zero. The outputs occupy bits 14, 15, 7, 5, 4 and 12 of the held word in directory order. The caller computes rising edges from the resulting held word and the previous mapped word. The setup editor selects the highest requested bit and swaps conflicting assignments. The matching algorithm can also accept multibit masks even though this editor writes only single bits.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FFC0 | 1 | Action mask 0, held bit 14. Default mask $40. | `00:E5BB`, `00:EBCE`, `00:EBE8`, `00:EBF3` |
| Bank $7E | $FFC1 | 1 | Action mask 1, held bit 15. Default mask $80. | `00:E5CC`, `00:EBCE`, `00:EBE8`, `00:EBF3` |
| Bank $7E | $FFC2 | 1 | Action mask 2, held bit 7. Default mask $20. | `00:E593`, `00:EBCE`, `00:EBE8`, `00:EBF3` |
| Bank $7E | $FFC3 | 1 | Action mask 3, held bit 5. Default mask $08. | `00:E580`, `00:EBCE`, `00:EBE8`, `00:EBF3` |
| Bank $7E | $FFC4 | 1 | Action mask 4, held bit 4. Default mask $04. | `00:E56F`, `00:EBCE`, `00:EBE8`, `00:EBF3` |
| Bank $7E | $FFC5 | 1 | Action mask 5, held bit 12. Default mask $01. | `00:E5A8`, `00:EBCE`, `00:EBE8`, `00:EBF3` |
| Bank $7E | $FF80 | 1 | Selected options row, zero through five in the assignment editor. | `00:EB54`, `00:EB8F`, `00:EBDE`, `00:EBEC` |
| Bank $7E | $FFA0 | 32 | Header mirror used to decide whether to reload defaults. | `00:8296`, `00:829A` |
| Direct page zero | $00 | 2 | Low and high action accumulators. The options path instead uses candidate and normalized mask bytes. | `00:E56B`, `00:E56D`, `00:E57E`, `00:E5A2`, `00:E5B7`, `00:E5DB`, `00:EB73`, `00:EBBA` |
| Direct page zero | $02 | 1 | Packed nondirectional buttons, ordered from bit zero as Start, Select, R, L, X, A, Y, B. | `00:E53E`, `00:E544`, `00:E54E`, `00:E578`, `00:E589`, `00:E59C`, `00:E5B1`, `00:E5C4`, `00:E5D5` |
| Direct page zero | $A8 | 2 | Raw held word. | `00:E538`, `00:E540`, `00:E546`, `00:E550` |
| Direct page zero | $AC | 2 | Raw edge word used by the editor. | `00:EB6D`, `00:EB75`, `00:EB7B`, `00:EB89` |
| Low WRAM | $0A0E | 2 | Mapped held word. High direction bits are installed before inserting actions. | `00:E530`, `00:E554`, `00:E562`, `00:E5A5`, `00:E5DE` |
| Low WRAM | $0A10 | 2 | Previous mapped word. | `00:E533`, `00:E55C` |
| Low WRAM | $0A12 | 2 | Mapped rising edges. | `00:E565` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EB5D` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Assignment row 0. |
| `00:EB5F` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Assignment row 1. |
| `00:EB61` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Assignment row 2. |
| `00:EB63` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Assignment row 3. |
| `00:EB65` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Assignment row 4. |
| `00:EB67` | `6D EB` | `00` | `00:EB6D` | `00:EB5A` | Assignment row 5. |
| `00:98F4` | `2E E5` | `00` | `00:E52E` | `00:98F3` | Map raw input before reading the pause state at $98F6. |
| `00:9BB8` | `2E E5` | `00` | `00:E52E` | `00:9BB7` | Invoke the same mapper directly. |
| `00:E558` | `6B E5` | `00` | `00:E56B` | `00:E557` | Merge six configurable actions into the current word. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `00:FFC0` | `007FC0` | `00:8292` | 32 | 1 | 1 | 32 | Header comparison span read at descending byte offsets 31 through zero. |
| `06:F1F9` | `0371F9` | `00:82A9` | 27 | 1 | 1 | 27 | Default control and adjacent initialization bytes. The comparison tests verify the footprint before using the first six. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:98EE

Ordinary call before pause routing.

```asm
; Source    M   X   Instruction       Interpretation
00:98EE   8   8   LDA $1F24
00:98F1   8   8   BNE $00:98F6      ; A nonzero player inhibit byte bypasses the entire history update.
00:98F3   8   8   JSR $E52E         ; Map raw input before reading the pause state at $98F6.
```

### 00:9BB7

Another stage call after the clock increment.

```asm
; Source    M   X   Instruction       Interpretation
00:9BB7   8   8   JSR $E52E         ; Invoke the same mapper directly.
```

### 00:E52E

Prepare the packed byte and preserve the full mapped history.

```asm
; Source    M   X   Instruction       Interpretation
00:E52E   8   8   REP #$20
00:E530  16   8   LDA $0A0E
00:E533  16   8   STA $0A10         ; Copy the complete previous held word.
00:E536  16   8   SEP #$30          ; Force byte A and indexes.
00:E538   8   8   LDA $A8
00:E53A   8   8   LSR A
00:E53B   8   8   LSR A
00:E53C   8   8   AND #$3C          ; Raw low bits 4..7 become compressed bits 2..5.
00:E53E   8   8   STA $02
00:E540   8   8   LDA $A9
00:E542   8   8   AND #$C0
00:E544   8   8   TSB $02           ; Keep high-byte bits 6..7 in those same positions.
00:E546   8   8   LDA $A9
00:E548   8   8   LSR A
00:E549   8   8   LSR A
00:E54A   8   8   LSR A
00:E54B   8   8   LSR A
00:E54C   8   8   AND #$03
00:E54E   8   8   TSB $02           ; High-byte bits 4..5 become compressed bits 0..1.
00:E550   8   8   LDA $A9
00:E552   8   8   AND #$0F
00:E554   8   8   STA $0A0F         ; Start the high held byte with the four directions only.
00:E557   8   8   JSR $E56B         ; Merge six configurable actions into the current word.
00:E55A   8   8   REP #$20
00:E55C  16   8   LDA $0A10         ; Read the previous mapped word after the mapper returns.
00:E55F  16   8   EOR #$FFFF
00:E562  16   8   AND $0A0E         ; Keep only rising bits of the newly composed word.
00:E565  16   8   STA $0A12         ; Publish edges as a word.
00:E568  16   8   SEP #$20
00:E56A   8   8   RTS               ; Return M8/X8, B:A equal to the edge word, N and Z from the full word AND. The mapping helper never changes X or Y.
```

### 00:E56B

Mask 4 contributes to held bit 4.

```asm
; Source    M   X   Instruction       Interpretation
00:E56B   8   8   STZ $00           ; Clear the two byte accumulators used to build the outputs.
00:E56D   8   8   STZ $01
00:E56F   8   8   LDA $7EFFC4       ; First test is mask four, assigned to low bit four.
00:E573   8   8   BNE $00:E578
00:E575   8   8   CLC               ; A disabled mask forces carry clear.
00:E576   8   8   BRA $00:E57E      ; Skip the comparison to avoid a false match on zero.
```

### 00:E578

Nonzero mask comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:E578   8   8   AND $02           ; Intersect the requested bits with the packed buttons.
00:E57A   8   8   CMP $7EFFC4       ; The intersection cannot exceed the mask. C set therefore means every requested bit is held.
```

### 00:E57E

Mask 3 contributes to held bit 5.

```asm
; Source    M   X   Instruction       Interpretation
00:E57E   8   8   ROR $00           ; Rotate the prior carry into bit seven of the scratch byte.
00:E580   8   8   LDA $7EFFC3       ; Next test mask three.
00:E584   8   8   BNE $00:E589
00:E586   8   8   CLC               ; A disabled mask forces carry clear.
00:E587   8   8   BRA $00:E58F      ; Skip the comparison to avoid a false match on zero.
```

### 00:E589

Nonzero mask comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:E589   8   8   AND $02           ; Intersect the requested bits with the packed buttons.
00:E58B   8   8   CMP $7EFFC3       ; The intersection cannot exceed the mask. C set therefore means every requested bit is held.
```

### 00:E58F

Mask 2 contributes to held bit 7.

```asm
; Source    M   X   Instruction       Interpretation
00:E58F   8   8   ROR $00           ; Rotate the second result above the first.
00:E591   8   8   LSR $00           ; Reserve an unused bit before bringing in mask two.
00:E593   8   8   LDA $7EFFC2
00:E597   8   8   BNE $00:E59C
00:E599   8   8   CLC               ; A disabled mask forces carry clear.
00:E59A   8   8   BRA $00:E5A2      ; Skip the comparison to avoid a false match on zero.
```

### 00:E59C

Nonzero mask comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:E59C   8   8   AND $02           ; Intersect the requested bits with the packed buttons.
00:E59E   8   8   CMP $7EFFC2       ; The intersection cannot exceed the mask. C set therefore means every requested bit is held.
```

### 00:E5A2

Mask 5 contributes to held bit 12.

```asm
; Source    M   X   Instruction       Interpretation
00:E5A2   8   8   LDA $00           ; LDA preserves the mask-two carry.
00:E5A4   8   8   ROR A             ; Position all three low-byte actions.
00:E5A5   8   8   STA $0A0E         ; Replace the complete low held byte.
00:E5A8   8   8   LDA $7EFFC5       ; Begin the high byte with mask five.
00:E5AC   8   8   BNE $00:E5B1
00:E5AE   8   8   CLC               ; A disabled mask forces carry clear.
00:E5AF   8   8   BRA $00:E5B7      ; Skip the comparison to avoid a false match on zero.
```

### 00:E5B1

Nonzero mask comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:E5B1   8   8   AND $02           ; Intersect the requested bits with the packed buttons.
00:E5B3   8   8   CMP $7EFFC5       ; The intersection cannot exceed the mask. C set therefore means every requested bit is held.
```

### 00:E5B7

Mask 0 contributes to held bit 14.

```asm
; Source    M   X   Instruction       Interpretation
00:E5B7   8   8   ROR $01           ; Bring mask five into the second scratch byte.
00:E5B9   8   8   LSR $01           ; Leave a gap before mask zero.
00:E5BB   8   8   LDA $7EFFC0
00:E5BF   8   8   BNE $00:E5C4
00:E5C1   8   8   CLC               ; A disabled mask forces carry clear.
00:E5C2   8   8   BRA $00:E5CA      ; Skip the comparison to avoid a false match on zero.
```

### 00:E5C4

Nonzero mask comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:E5C4   8   8   AND $02           ; Intersect the requested bits with the packed buttons.
00:E5C6   8   8   CMP $7EFFC0       ; The intersection cannot exceed the mask. C set therefore means every requested bit is held.
```

### 00:E5CA

Mask 1 contributes to held bit 15.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CA   8   8   ROR $01           ; Bring mask zero into the second scratch byte.
00:E5CC   8   8   LDA $7EFFC1       ; Test mask one last.
00:E5D0   8   8   BNE $00:E5D5
00:E5D2   8   8   CLC               ; A disabled mask forces carry clear.
00:E5D3   8   8   BRA $00:E5DB      ; Skip the comparison to avoid a false match on zero.
```

### 00:E5D5

Nonzero mask comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:E5D5   8   8   AND $02           ; Intersect the requested bits with the packed buttons.
00:E5D7   8   8   CMP $7EFFC1       ; The intersection cannot exceed the mask. C set therefore means every requested bit is held.
```

### 00:E5DB

Merge the action bits into the retained high direction nibble.

```asm
; Source    M   X   Instruction       Interpretation
00:E5DB   8   8   LDA $01
00:E5DD   8   8   ROR A             ; Rotate the final carry into high bit seven. Bit zero shifted out is always clear.
00:E5DE   8   8   TSB $0A0F         ; OR the action bits into the high byte. TSB sets Z from the previous intersection, zero for the normal disjoint direction bits.
00:E5E1   8   8   RTS               ; Return A containing the action high bits only. The caller immediately widens A.
```

### 00:828E

Default initialization when any of 32 header bytes differ.

```asm
; Source    M   X   Instruction       Interpretation
00:828E   8   8   LDX #$1F          ; Compare descending indices 31 down to zero.
00:8290   8   8   LDY #$00
00:8292   8   8   LDA $00FFC0,X     ; Load from the ROM header in bank zero.
00:8296   8   8   CMP $7EFFA0,X     ; Compare with the saved WRAM copy.
00:829A   8   8   STA $7EFFA0,X     ; Refresh it regardless of equality. STA preserves Z.
00:829E   8   8   BEQ $00:82A1
00:82A0   8   8   INY               ; Count mismatches in Y.
00:82A1   8   8   DEX
00:82A2   8   8   BPL $00:8292
00:82A4   8   8   DEY
00:82A5   8   8   BMI $00:82B9      ; Only an initial mismatch count of zero yields a negative result here.
00:82A7   8   8   LDX #$1A          ; On a difference copy 27 default bytes in descending order.
00:82A9   8   8   LDA $06F1F9,X     ; The first six bytes are $40,$80,$20,$08,$04,$01.
00:82AD   8   8   STA $7EFFC0,X     ; Replace all six masks and the adjacent 21 bytes.
00:82B1   8   8   DEX
00:82B2   8   8   BPL $00:82A9
```

### 00:EB54

Options dispatch in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
00:EB54   8   8   LDA $7EFF80       ; Read the selected row.
00:EB58   8   8   ASL A
00:EB59   8   8   TAX
00:EB5A   8   8   JMP ($EB5D,X)     ; Six rows select the same assignment editor. Other settings use different handlers.
```

### 00:EB6D

The editor compresses the edge pair like the held pair.

```asm
; Source    M   X   Instruction       Interpretation
00:EB6D   8   8   LDA $AC
00:EB6F   8   8   AND #$F0
00:EB71   8   8   LSR A
00:EB72   8   8   LSR A
00:EB73   8   8   STA $00           ; Place low high-nibble bits in positions two through five.
00:EB75   8   8   LDA $AD
00:EB77   8   8   AND #$C0
00:EB79   8   8   TSB $00           ; Insert the two high edge bits.
00:EB7B   8   8   LDA $AD
00:EB7D   8   8   LSR A
00:EB7E   8   8   LSR A
00:EB7F   8   8   LSR A
00:EB80   8   8   LSR A
00:EB81   8   8   AND #$03
00:EB83   8   8   TSB $00           ; Insert bits four and five in positions zero and one.
00:EB85   8   8   LDA $00
00:EB87   8   8   BNE $00:EBB8      ; Any button edge has priority over the directions.
00:EB89   8   8   LDA $AD
00:EB8B   8   8   BIT #$03
00:EB8D   8   8   BEQ $00:EBF7      ; No directional choice skips the change entirely.
00:EB8F   8   8   LDA $7EFF80
00:EB93   8   8   TAX
00:EB94   8   8   LDA $7EFFC0,X     ; Read the selected row under an eight-bit index.
00:EB98   8   8   BEQ $00:EBAA      ; Handle an unassigned row separately.
00:EB9A   8   8   STA $00
00:EB9C   8   8   LDA $AD
00:EB9E   8   8   BIT #$02
00:EBA0   8   8   BEQ $00:EBA6      ; Bit one takes precedence when both directions are present.
00:EBA2   8   8   ASL $00           ; Shift toward the next higher bit, discarding overflow.
00:EBA4   8   8   BRA $00:EBB8      ; Normalize even if the result became zero.
```

### 00:EBA6

Opposite direction on an assigned row.

```asm
; Source    M   X   Instruction       Interpretation
00:EBA6   8   8   LSR $00           ; Shift toward the low bit.
00:EBA8   8   8   BRA $00:EBB8      ; Normalize the result.
```

### 00:EBAA

Unassigned row.

```asm
; Source    M   X   Instruction       Interpretation
00:EBAA   8   8   LDA $AD
00:EBAC   8   8   BIT #$02
00:EBAE   8   8   BEQ $00:EBB4      ; Use the opposite extreme for the other direction.
00:EBB0   8   8   LDA #$01          ; Bit one chooses value one.
00:EBB2   8   8   BRA $00:EBB6
```

### 00:EBB4

Single-bit normalization.

```asm
; Source    M   X   Instruction       Interpretation
00:EBB4   8   8   LDA #$80          ; An unassigned row with bit zero direction begins at $80.
00:EBB6   8   8   STA $00
00:EBB8   8   8   LDA #$80
00:EBBA   8   8   STA $01           ; Start a parallel one-bit mask at the high bit.
00:EBBC   8   8   LDA $00
00:EBBE   8   8   LDX #$00
00:EBC0   8   8   ASL A
00:EBC1   8   8   BCS $00:EBCC      ; The first shifted-out one selects the highest requested button.
00:EBC3   8   8   LSR $01           ; Move the mask toward bit zero.
00:EBC5   8   8   INX
00:EBC6   8   8   CPX #$07
00:EBC8   8   8   BCS $00:EBCC      ; After seven shifts accept one, including a zero candidate after overflow.
00:EBCA   8   8   BRA $00:EBC0      ; Continue searching only until the first set bit.
```

### 00:EBCC

Search existing owners from row five down to zero.

```asm
; Source    M   X   Instruction       Interpretation
00:EBCC   8   8   LDX #$05
00:EBCE   8   8   LDA $7EFFC0,X
00:EBD2   8   8   BEQ $00:EBD8      ; A zero row cannot conflict.
00:EBD4   8   8   CMP $01
00:EBD6   8   8   BEQ $00:EBDD      ; Stop on the first matching owner.
00:EBD8   8   8   DEX
00:EBD9   8   8   BPL $00:EBCE
00:EBDB   8   8   BRA $00:EBEC      ; No match proceeds directly to the final store.
```

### 00:EBDD

Transfer the old mask to a conflicting row before assigning the new mask.

```asm
; Source    M   X   Instruction       Interpretation
00:EBDD   8   8   PHX               ; Preserve the conflicting row index.
00:EBDE   8   8   LDA $7EFF80
00:EBE2   8   8   TAX
00:EBE3   8   8   LDA $7EFFC0,X     ; Read the selected row prior to modification.
00:EBE7   8   8   PLX
00:EBE8   8   8   STA $7EFFC0,X     ; Give the conflict owner the old mask.
00:EBEC   8   8   LDA $7EFF80       ; Reselect the requested row whether or not there was a conflict.
00:EBF0   8   8   TAX
00:EBF1   8   8   LDA $01
00:EBF3   8   8   STA $7EFFC0,X     ; Install the normalized mask before the display helper at $EBF7.
```

## Sources

- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-actor-pararoid-r5.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-actor-4d.md`
- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `XSharp/Engine/Demos/Bk2MovieFile.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuClock.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- Bk2MovieFile.Buttons translates physical SNES controls into host Keys, including X and Select. The six default masks here preserve the raw word masked by $DFB0, excluding those two buttons. AdvanceNativePauseInput pushes host keys at mapped-input sampling points. Validate the active gameplay binding layer before treating movie-button parsing as equivalent to this configurable step.
- Test every compressed byte with the ROM defaults and again with zero, overlapping and multibit masks. Direction bits survive and the low four raw bits are dropped. The options path exercises all six rows, simultaneous buttons, a collision swap and directional choices. The $1F24 bypass leaves all three history words intact.
- The options test stops before the display and scheduler calls. Confirm when actual raw inputs are accepted, which of the stored settings persist across resets and how temporary capsule remapping interacts with paused input. The header comparison establishes only the observed default-copy condition.
